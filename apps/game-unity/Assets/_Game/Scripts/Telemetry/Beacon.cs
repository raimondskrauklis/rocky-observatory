using UnityEngine;
using UnityEngine.Networking;

namespace Observatory.Greybox
{
    /// <summary>
    /// Reports smoke results. Empty endpoint (the default) only logs, so offline play makes no network call.
    /// Sends {event, version, step, elapsed_ms}: no personal data, no credentials (D-004).
    /// </summary>
    public class Beacon : MonoBehaviour
    {
        [SerializeField] string endpoint = "";

        public string Endpoint { get => endpoint; set => endpoint = value; }

        /// <summary>Wire format. Field names are the JSON keys; JsonUtility escapes every string.</summary>
        [System.Serializable]
        struct Payload
        {
            public string @event;
            public string version;
            public int step;
            public long elapsed_ms;
        }

        public static string ToJson(string eventName, string version, int step, long elapsedMs) =>
            JsonUtility.ToJson(new Payload { @event = eventName, version = version, step = step, elapsed_ms = elapsedMs });

        public void Send(string eventName, int step, long elapsedMs)
        {
            string json = ToJson(eventName, Application.version, step, elapsedMs);
            Debug.Log("[beacon] " + json);
            if (string.IsNullOrEmpty(endpoint)) return;
            UnityWebRequest request = null;
            try
            {
                // Raw UTF-8 JSON body with an explicit Content-Type: no form encoding on any Unity version.
                request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST)
                {
                    uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json)),
                    downloadHandler = new DownloadHandlerBuffer(),
                };
                request.SetRequestHeader("Content-Type", "application/json");
                request.timeout = 10;   // seconds: a slow endpoint must not hang around for the session
                var op = request.SendWebRequest();
                op.completed += _ =>
                {
                    if (request.result != UnityWebRequest.Result.Success)
                        Debug.LogWarning("[beacon] post failed: " + request.error);
                    request.Dispose();
                };
            }
            catch (System.Exception e)
            {
                // A bad endpoint must never break the game or the smoke run; the console line above already went out.
                Debug.LogWarning("[beacon] could not post: " + e.Message);
                request?.Dispose();
            }
        }
    }
}
