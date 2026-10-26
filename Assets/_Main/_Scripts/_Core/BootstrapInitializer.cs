using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapInitializer : MonoBehaviour
{

    private async void Awake()
    {
        AudioConfig.audioConfig = Resources.Load<AudioConfig>("AudioConfig");

        int hz = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
        Application.targetFrameRate = hz;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;

        //
        if(SceneManager.sceneCountInBuildSettings > 1)
        {
            var gameScene = SceneManager.LoadSceneAsync(1);
            await gameScene; 
        
            gameScene.allowSceneActivation = false;

            var hudScene = SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
            await hudScene;

            if(hudScene.isDone) gameScene.allowSceneActivation = true;
        }

    }
}
