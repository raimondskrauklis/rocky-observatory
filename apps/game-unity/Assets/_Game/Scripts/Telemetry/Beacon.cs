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

        public void Send(string eventName, int step, long elapsedMs)
        {
            string json = "{\"event\":\"" + eventName + "\",\"version\":\"" + Application.version +
                          "\",\"step\":" + step + ",\"elapsed_ms\":" + elapsedMs + "}";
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
