using UnityEngine;
using UnityEngine.SceneManagement;

public static class Init
{
    public static bool initialized = false;
    public static string startSceneName = "";

    public static bool trueIfFirstInit = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
        if (!initialized)
        {
            startSceneName = SceneManager.GetActiveScene().name;

            initialized = true;
            trueIfFirstInit = true;
            SceneManager.LoadScene("Initialize");
        }
    }
}
