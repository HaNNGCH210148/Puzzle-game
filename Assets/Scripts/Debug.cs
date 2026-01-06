using UnityEditor;
using UnityEngine;

public class FindMissingScripts : EditorWindow
{
    [MenuItem("Tools/Find Missing Scripts")]
    public static void Find()
    {
        var all = Resources.FindObjectsOfTypeAll<GameObject>();
        int count = 0;

        foreach (var go in all)
        {
            var components = go.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] == null)
                {
                    Debug.LogError("Missing script in object: " + go.name, go);
                    count++;
                }
            }
        }

        Debug.Log("<color=green>Done! Missing count: " + count + "</color>");
    }
}
