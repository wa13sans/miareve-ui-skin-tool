#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Miareve.UISkinTool.Editor
{
    public static class UISkinUpdateUtility
    {
        private const string CurrentPackagePath = "Packages/com.miareve.ui-skin-tool";
        private static readonly string[] LegacyPaths =
        {
            "Assets/MiareveUISkinTool",
            "Assets/Miareve/UI Skin Tool",
            "Assets/MiareveUI/Legacy"
        };

        [MenuItem("Miareve/UI Skin Tool/Clean Legacy Files")]
        public static void CleanLegacyFiles()
        {
            int found = 0;
            foreach (var path in LegacyPaths)
            {
                if (!AssetDatabase.IsValidFolder(path)) continue;
                found++;
                if (EditorUtility.DisplayDialog("Remove legacy UI Skin files?", path + " 폴더를 삭제합니다. 이 작업은 Undo할 수 없습니다.", "Delete", "Cancel"))
                {
                    AssetDatabase.DeleteAsset(path);
                    Debug.Log("Miareve UI Skin Tool: Removed legacy folder " + path);
                }
            }

            if (found == 0) Debug.Log("Miareve UI Skin Tool: No known legacy folders found.");
            AssetDatabase.Refresh();
        }

        [MenuItem("Miareve/UI Skin Tool/Show Current Package Path")]
        public static void ShowCurrentPackagePath()
        {
            EditorUtility.DisplayDialog("Current package path", Path.GetFullPath(CurrentPackagePath), "OK");
        }
    }
}
#endif
