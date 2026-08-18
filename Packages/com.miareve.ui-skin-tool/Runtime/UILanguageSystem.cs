using System;
using System.Collections.Generic;
using UnityEngine;

namespace Miareve.UISkinTool
{
    public enum UILanguage
    {
        Korean,
        English,
        Japanese
    }

    [Serializable]
    public class LocalizedText
    {
        public string key;
        [TextArea] public string korean;
        [TextArea] public string english;
        [TextArea] public string japanese;

        public string Get(UILanguage language)
        {
            switch (language)
            {
                case UILanguage.Korean: return korean;
                case UILanguage.Japanese: return japanese;
                default: return english;
            }
        }
    }

    [CreateAssetMenu(menuName = "Miareve/UI Skin/Language Table", fileName = "LanguageTable")]
    public class UILanguageTable : ScriptableObject
    {
        public List<LocalizedText> entries = new List<LocalizedText>();

        public string Get(string key, UILanguage language, string fallback = "")
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].key == key)
                    return entries[i].Get(language);
            }
            return string.IsNullOrEmpty(fallback) ? key : fallback;
        }
    }

    public static class UILanguageManager
    {
        public static event Action<UILanguage> LanguageChanged;
        public static UILanguage CurrentLanguage { get; private set; } = UILanguage.Korean;
        public static UILanguageTable Table { get; private set; }

        public static void Initialize(UILanguageTable table, UILanguage initialLanguage = UILanguage.Korean)
        {
            Table = table;
            SetLanguage(initialLanguage);
        }

        public static void SetLanguage(UILanguage language)
        {
            CurrentLanguage = language;
            LanguageChanged?.Invoke(language);
        }

        public static string Get(string key, string fallback = "")
        {
            return Table == null ? (string.IsNullOrEmpty(fallback) ? key : fallback) : Table.Get(key, CurrentLanguage, fallback);
        }
    }

    public class UILanguageBootstrap : MonoBehaviour
    {
        public UILanguageTable table;
        public UILanguage initialLanguage = UILanguage.Korean;

        private void Awake() => UILanguageManager.Initialize(table, initialLanguage);
    }
}
