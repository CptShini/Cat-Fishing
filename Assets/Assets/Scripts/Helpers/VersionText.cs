using TMPro;
using UnityEngine;

namespace Assets.Scripts.Helpers
{
    public class VersionText : MonoBehaviour
    {
        private TextMeshProUGUI _text;
        
        private void Awake()
        {
            _text = GetComponent<TextMeshProUGUI>();

#if UNITY_EDITOR
            _text.text = "EDITOR";
#elif DEVELOPMENT_BUILD
            var version = Application.version;

            Debug.Log(
                $"Application.version: [{version.Replace("\r", "<CR>").Replace("\n", "<LF>")}]"
            );

            _text.text = $"v{version} (pre-release)";
#else
            _text.text = $"v{Application.version}";
#endif

            _text.ForceMeshUpdate();

            Debug.Log(
                $"TMP Text: [{_text.text.Replace("\r", "<CR>").Replace("\n", "<LF>")}]\n" +
                $"Wrapping: {_text.textWrappingMode}\n" +
                $"Lines: {_text.textInfo.lineCount}\n" +
                $"Rect width: {_text.rectTransform.rect.width}\n" +
                $"Preferred width: {_text.preferredWidth}"
            );
        }
    }
}