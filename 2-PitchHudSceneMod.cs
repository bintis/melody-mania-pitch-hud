using UnityEngine;

public class PitchHudSceneMod : ISceneMod
{
    [UniInject.Inject]
    private PitchHudModSettings modSettings;

    public void OnSceneEntered(SceneEnteredContext sceneEnteredContext)
    {
        if (sceneEnteredContext.Scene != EScene.SingScene)
        {
            return;
        }

        Debug.Log("PitchHud - entering SingScene");

        // Wait one frame so SingScene injection is finished.
        AwaitableUtils.ExecuteAfterDelayInFramesAsync(1, () =>
        {
            GameObject host = new GameObject("PitchHudControl");
            PitchHudControl control = host.AddComponent<PitchHudControl>();
            sceneEnteredContext.SceneInjector
                .WithBindingForInstance(modSettings)
                .Inject(control);
        });
    }
}
