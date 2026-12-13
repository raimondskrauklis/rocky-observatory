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
            var request = UnityWebRequest.Post(endpoint, json, "application/json");
            request.SendWebRequest().completed += _ =>
            {
                if (request.result != UnityWebRequest.Result.Success)
                    Debug.LogWarning("[beacon] post failed: " + request.error);
                request.Dispose();
            };
        }
    }
}
