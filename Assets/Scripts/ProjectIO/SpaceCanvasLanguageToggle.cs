using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceCanvas.ProjectIO
{
    [DisallowMultipleComponent]
    public sealed class SpaceCanvasLanguageToggle : MonoBehaviour
    {
        [SerializeField] private TMP_Text caption;
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (caption == null) caption = GetComponentInChildren<TMP_Text>(true);
            if (button != null) button.onClick.AddListener(SpaceCanvasLocalization.ToggleLanguage);
            Refresh();
        }

        private void OnEnable()
        {
            SpaceCanvasLocalization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable() { SpaceCanvasLocalization.LanguageChanged -= Refresh; }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(SpaceCanvasLocalization.ToggleLanguage);
        }

        private void Refresh()
        {
            if (caption != null) SpaceCanvasLocalization.SetLiteral(caption, SpaceCanvasLocalization.LanguageToggleText);
        }
    }
}
