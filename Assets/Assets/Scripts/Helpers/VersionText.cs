using TMPro;
using UnityEngine;

namespace Assets.Scripts.Helpers
{
    public class VersionText : MonoBehaviour
    {
        private void Awake() => 
            GetComponent<TextMeshProUGUI>().text = GetVersionText();

        private static string GetVersionText()
        {
#if UNITY_EDITOR
            return "EDITOR";
#else
            return Application.version;
#endif
        }
    }
}