using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(SkinSceneBootstrap))]
public class SkinSceneBootstrapEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();

        if (GUILayout.Button("Rebuild Skin Scene"))
        {
            foreach (var targetObject in targets)
            {
                if (targetObject is not SkinSceneBootstrap bootstrap)
                {
                    continue;
                }

                Undo.RegisterFullObjectHierarchyUndo(bootstrap.gameObject, "Rebuild Skin Scene");
                bootstrap.RebuildSceneInEditor();
                EditorUtility.SetDirty(bootstrap.gameObject);
                EditorSceneManager.MarkSceneDirty(bootstrap.gameObject.scene);
            }
        }
    }
}
