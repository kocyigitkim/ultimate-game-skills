#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AGDL.Reference.Editor
{
    public static class PrefabAudit
    {
        // Read-only scan of a declared prefab folder. Missing fields require project-specific contracts.
        public static List<string> FindMissingScripts(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder)) throw new System.ArgumentException("Invalid asset folder");
            var failures = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[]{folder}))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) { failures.Add(path + ": load failed"); continue; }
                foreach (Transform node in root.GetComponentsInChildren<Transform>(true))
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject) > 0)
                        failures.Add(path + ": " + node.name + " has missing scripts");
            }
            failures.Sort(System.StringComparer.Ordinal);
            return failures;
        }
    }
}
#endif
