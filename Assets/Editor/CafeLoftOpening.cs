using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class CafeLoftOpening
{
    private const string ScenePath = "Assets/Scenes/CafeLoft.unity";
    private const string ShownKey = "CafeLoft.InteriorShown";

    [InitializeOnLoadMethod]
    private static void Register()
    {
        if (!Application.isBatchMode && !SessionState.GetBool(ShownKey, false))
            EditorApplication.delayCall += ShowInterior;
    }

    private static void ShowInterior()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1)
            return;

        var scene = SceneManager.GetActiveScene();
        if (scene.isDirty || (!string.IsNullOrEmpty(scene.path) && scene.path != ScenePath))
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            return;

        if (scene.path != ScenePath)
            EditorSceneManager.OpenScene(ScenePath);

        SessionState.SetBool(ShownKey, true);
        EditorApplication.ExecuteMenuItem("Window/General/Game");
    }
}
