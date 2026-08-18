using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Miareve.UISkinTool
{
    [DisallowMultipleComponent]
    public class UILocalizedText : MonoBehaviour
    {
        public string key;
        [TextArea] public string fallbackText;
        public bool useTextMeshPro = true;

        private Text legacyText;
        private TMP_Text tmpText;

        private void Awake()
        {
            legacyText = GetComponent<Text>();
            tmpText = GetComponent<TMP_Text>();
            Refresh();
        }

        private void OnEnable()
        {
            UILanguageManager.LanguageChanged += OnLanguageChanged;
            Refresh();
        }

        private void OnDisable() => UILanguageManager.LanguageChanged -= OnLanguageChanged;

        private void OnLanguageChanged(UILanguage language) => Refresh();

        public void Refresh()
        {
            string value = UILanguageManager.Get(key, fallbackText);
            if (useTextMeshPro && tmpText != null) tmpText.text = value;
            else if (legacyText != null) legacyText.text = value;
        }
    }

    public class UILanguageButton : MonoBehaviour
    {
        public UILanguage language;

        public void ChangeLanguage()
        {
            UILanguageManager.SetLanguage(language);
        }
    }
}
