using UnityEngine;

namespace Miareve.UISkinTool.Samples
{
    public class BasicDemoController : MonoBehaviour
    {
        public UIStyleSheet style;
        public UILanguageTable languageTable;
        public UILanguage initialLanguage = UILanguage.Korean;

        private void Awake()
        {
            UILanguageManager.Initialize(languageTable, initialLanguage);
            ApplySkinToScene();
        }

        public void SetKorean() => UILanguageManager.SetLanguage(UILanguage.Korean);
        public void SetEnglish() => UILanguageManager.SetLanguage(UILanguage.English);
        public void SetJapanese() => UILanguageManager.SetLanguage(UILanguage.Japanese);

        public void ApplySkinToScene()
        {
            if (style == null) return;
            var targets = FindObjectsOfType<UISkinTarget>(true);
            foreach (var target in targets)
            {
                target.style = style;
                target.Apply();
            }
        }
    }
}
