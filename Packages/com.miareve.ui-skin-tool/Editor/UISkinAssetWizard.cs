#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Miareve.UISkinTool.Editor
{
    public static class UISkinAssetWizard
    {
        [MenuItem("Assets/Create/Miareve UI Skin/Create Starter Assets", false, 20)]
        public static void CreateStarterAssets()
        {
            string folder = "Assets/MiareveUI";
            EnsureFolder("Assets", "MiareveUI");

            var language = ScriptableObject.CreateInstance<UILanguageTable>();
            language.entries.Add(new LocalizedText { key = "title", korean = "나의 UI", english = "My UI", japanese = "マイUI" });
            language.entries.Add(new LocalizedText { key = "description", korean = "간단하고 예쁜 다국어 UI", english = "A simple multilingual UI", japanese = "シンプルな多言語UI" });
            language.entries.Add(new LocalizedText { key = "change_language", korean = "언어 변경", english = "Change Language", japanese = "言語を変更" });
            language.entries.Add(new LocalizedText { key = "korean", korean = "한국어", english = "Korean", japanese = "韓国語" });
            language.entries.Add(new LocalizedText { key = "english", korean = "영어", english = "English", japanese = "英語" });
            language.entries.Add(new LocalizedText { key = "japanese", korean = "일본어", english = "Japanese", japanese = "日本語" });
            AssetDatabase.CreateAsset(language, folder + "/LanguageTable.asset");

            var style = ScriptableObject.CreateInstance<UIStyleSheet>();
            AssetDatabase.CreateAsset(style, folder + "/DefaultStyle.asset");
            AssetDatabase.SaveAssets();
            Selection.activeObject = language;
            EditorGUIUtility.PingObject(language);
            Debug.Log("Miareve UI Skin Tool: Starter assets created in Assets/MiareveUI.");
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
