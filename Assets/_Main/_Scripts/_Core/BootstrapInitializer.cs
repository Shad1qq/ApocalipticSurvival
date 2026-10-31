using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapInitializer : MonoBehaviour
{
    private static GameObject serviceHolder;


    private async void Awake()
    {
        AudioConfig.audioConfig = Resources.Load<AudioConfig>("AudioConfig");

        serviceHolder = new GameObject("===Services===");
        Object.DontDestroyOnLoad(serviceHolder);

        CreateSimpleService<AudioManager>();

        //
        int hz = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
        Application.targetFrameRate = hz;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;

        if(SceneManager.sceneCountInBuildSettings > 1)
        {
            var gameScene = SceneManager.LoadSceneAsync(1);             
        
            gameScene.allowSceneActivation = false;

            var hudScene = SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
            await hudScene;

            if(hudScene.isDone) gameScene.allowSceneActivation = true;
        }
    }

    private static T CreateSimpleService<T>() where T : Component, IService
    {
        GameObject g = new(typeof(T).ToString());

        g.transform.parent = serviceHolder.transform;
        T t = g.AddComponent<T>();
        t.Init();
        return g.GetComponent<T>();
    }
}

public interface IService
{
    public void Init();
}