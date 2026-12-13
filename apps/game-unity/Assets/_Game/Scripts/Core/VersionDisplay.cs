using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>Draws Application.version in the bottom-left corner.</summary>
    public class VersionDisplay : MonoBehaviour
    {
        string label;

        void Awake() => label = "v" + Application.version;

        void OnGUI()
        {
            GUI.Label(new Rect(8, Screen.height - 24, 200, 20), label);
        }
    }
}
