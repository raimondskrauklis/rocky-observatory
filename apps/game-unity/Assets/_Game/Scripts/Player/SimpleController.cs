using UnityEngine;
using UnityEngine.InputSystem;

namespace Observatory.Greybox
{
    /// <summary>One frame of player intent. Keyboard and mouse fill it in play; smoke and tests set it in code.</summary>
    public struct PlayerIntent
    {
        public Vector2 move;     // x = strafe right, y = forward; clamped to length 1
        public Vector2 look;     // pixels of mouse delta this frame
        public float turn;       // -1..1 keyboard turn (left/right arrows), scaled by turnSpeed
        public float tilt;       // -1..1 keyboard look down/up (F/R), scaled by tiltSpeed
        public bool interact;    // held this frame
    }

    /// <summary>
    /// Sofi: child-scale first-person walker. Pivot at the feet, 1.2 m capsule, camera rig 1.0 m up.
    /// Yaw turns the body, pitch turns the rig, the step bob moves only the camera.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class SimpleController : MonoBehaviour
    {
        [SerializeField] float walkSpeed = 2.0f;
        [SerializeField] float lookDegreesPerPixel = 0.1f;
        [SerializeField] float turnSpeed = 120f;   // degrees per second for the arrow keys
        [SerializeField] float tiltSpeed = 60f;    // degrees per second for R/F
        [SerializeField] float pitchLimit = 80f;
        [SerializeField] float bobAmplitude = 0.02f;
        [SerializeField] float bobFrequency = 1.8f;
        [SerializeField] Transform cameraRig;
        [SerializeField] Transform cameraTransform;

        /// <summary>When set, replaces keyboard and mouse (smoke mode, tests).</summary>
        public PlayerIntent? overrideIntent;

        public PlayerIntent Intent { get; private set; }
        public float WalkSpeed => walkSpeed;
        public float Yaw => yaw;
        public Transform CameraRig { get => cameraRig; set => cameraRig = value; }
        public Transform CameraTransform { get => cameraTransform; set => cameraTransform = value; }

        Rigidbody body;
        float yaw, pitch, bobPhase, bobOffset;
        Vector3 cameraRest;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            yaw = transform.eulerAngles.y;
            if (cameraTransform != null) cameraRest = cameraTransform.localPosition;
        }

        void Update()
        {
            Intent = overrideIntent ?? ReadDevices();
            yaw += Intent.look.x * lookDegreesPerPixel + Mathf.Clamp(Intent.turn, -1f, 1f) * turnSpeed * Time.deltaTime;
            pitch -= Intent.look.y * lookDegreesPerPixel + Mathf.Clamp(Intent.tilt, -1f, 1f) * tiltSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);
            if (cameraRig != null) cameraRig.localRotation = Quaternion.Euler(pitch, 0, 0);
            UpdateBob();
        }

        void FixedUpdate()
        {
            var facing = Quaternion.Euler(0, yaw, 0);
            body.angularVelocity = Vector3.zero;
            body.MoveRotation(facing);
            var move = Vector2.ClampMagnitude(Intent.move, 1f);
            var velocity = facing * new Vector3(move.x, 0, move.y) * walkSpeed;
            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;
        }

        void UpdateBob()
        {
            if (cameraTransform == null) return;
            var flat = body.linearVelocity;
            flat.y = 0;
            if (flat.magnitude > 0.1f)
            {
                // Wrapped to one cycle: an unbounded float would lose Sin precision over a long session.
                bobPhase = (bobPhase + Time.deltaTime * bobFrequency * 2f * Mathf.PI) % (2f * Mathf.PI);
                bobOffset = Mathf.Sin(bobPhase) * bobAmplitude;
            }
            else
            {
                // Ease back to rest instead of snapping; restart the phase once settled.
                bobOffset = Mathf.MoveTowards(bobOffset, 0f, bobAmplitude * 8f * Time.deltaTime);
                if (Mathf.Approximately(bobOffset, 0f)) bobPhase = 0;
            }
            cameraTransform.localPosition = cameraRest + Vector3.up * bobOffset;
        }

        static PlayerIntent ReadDevices()
        {
            var intent = new PlayerIntent();
            var mouse = Mouse.current;
            if (mouse != null)
            {
                // First click locks the pointer (no on-screen hint; Q11 open). Esc releases it in the browser.
                if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
                    Cursor.lockState = CursorLockMode.Locked;
                if (Cursor.lockState == CursorLockMode.Locked) intent.look = mouse.delta.ReadValue();
            }
            var kb = Keyboard.current;
            if (kb != null)
            {
                // A/D sidestep; left/right arrows turn (so the keyboard alone can steer).
                float x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
                float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1 : 0) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1 : 0);
                intent.move = new Vector2(x, y);
                intent.turn = (kb.rightArrowKey.isPressed ? 1 : 0) - (kb.leftArrowKey.isPressed ? 1 : 0);
                intent.tilt = (kb.rKey.isPressed ? 1 : 0) - (kb.fKey.isPressed ? 1 : 0);   // R up, F down
                intent.interact = kb.eKey.isPressed;
            }
            return intent;
        }
    }
}
