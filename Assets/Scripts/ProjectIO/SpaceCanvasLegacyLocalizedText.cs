using UnityEngine;

namespace SpaceCanvas.ProjectIO
{
    [DisallowMultipleComponent]
    public sealed class SpaceCanvasLegacyLocalizedText : MonoBehaviour
    {
        [SerializeField] private string source;
        [SerializeField] private bool localize = true;
        private UnityEngine.UI.Text text;

        private void Awake()
        {
            text = GetComponent<UnityEngine.UI.Text>();
            if (string.IsNullOrEmpty(source) && text != null) source = text.text;
        }

        private void OnEnable()
        {
            SpaceCanvasLocalization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable() { SpaceCanvasLocalization.LanguageChanged -= Refresh; }

        public void SetSource(string value)
        {
            source = value ?? string.Empty;
            localize = true;
            Refresh();
        }

        public void SetLiteral(string value)
        {
            source = value ?? string.Empty;
            localize = false;
            Refresh();
        }

        public void CaptureCurrent()
        {
            if (text == null) text = GetComponent<UnityEngine.UI.Text>();
            if (text == null) return;
            source = text.text;
            localize = true;
            Refresh();
        }

        public void Refresh()
        {
            if (text == null) text = GetComponent<UnityEngine.UI.Text>();
            if (text == null) return;
            if (string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(text.text)) source = text.text;
            text.text = localize ? SpaceCanvasLocalization.Localize(source) : source;
        }
    }
}
