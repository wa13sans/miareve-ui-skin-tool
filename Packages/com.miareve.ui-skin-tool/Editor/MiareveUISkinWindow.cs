#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Miareve.UISkinTool.Editor
{
    public class MiareveUISkinWindow : EditorWindow
    {
        private UIStyleSheet style;
        private UILanguageTable languageTable;
        private UILanguage language = UILanguage.Korean;
        private Vector2 scroll;

        [MenuItem("Miareve/UI Skin Tool")]
        public static void Open() => GetWindow<MiareveUISkinWindow>("UI Skin Tool");

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Miareve UI Skin Tool", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("현재 열린 씬의 UI를 선택한 언어와 스킨으로 갱신합니다. 적용 전 Undo가 자동으로 기록됩니다.", MessageType.Info);

            style = (UIStyleSheet)EditorGUILayout.ObjectField("Style Sheet", style, typeof(UIStyleSheet), false);
            languageTable = (UILanguageTable)EditorGUILayout.ObjectField("Language Table", languageTable, typeof(UILanguageTable), false);
            language = (UILanguage)EditorGUILayout.EnumPopup("Language", language);

            EditorGUILayout.Space(8);
            using (new EditorGUI.DisabledScope(style == null && languageTable == null))
            {
                if (GUILayout.Button("Apply To Open Scene", GUILayout.Height(32))) ApplyToScene();
            }
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Quick Guide", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("1. UIStyleSheet와 UILanguageTable을 생성합니다.");
            EditorGUILayout.LabelField("2. Canvas 또는 UI 오브젝트에 관련 컴포넌트를 추가합니다.");
            EditorGUILayout.LabelField("3. 언어 변경 버튼의 OnClick에 UILanguageButton.ChangeLanguage를 연결합니다.");
            EditorGUILayout.EndScrollView();
        }

        private void ApplyToScene()
        {
            if (languageTable != null) UILanguageManager.Initialize(languageTable, language);

            var localized = FindObjectsOfType<UILocalizedText>(true);
            foreach (var item in localized)
            {
                Undo.RecordObject(item, "Refresh Localized UI");
                item.Refresh();
                EditorUtility.SetDirty(item);
            }

            if (style != null)
            {
                var targets = FindObjectsOfType<UISkinTarget>(true);
                foreach (var target in targets)
                {
                    Undo.RecordObject(target.gameObject, "Apply UI Skin");
                    target.style = style;
                    target.Apply();
                    EditorUtility.SetDirty(target.gameObject);
                }
            }

            SceneView.RepaintAll();
            Debug.Log("Miareve UI Skin Tool: Scene UI updated.");
        }
    }
}
#endif
