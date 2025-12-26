using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelLoader 
{
    public static string nextSceneName;

    public static void LoadLevel(string sceneName)
    {
        nextSceneName = sceneName;
        // Pindah ke scene loading dulu
        SceneManager.LoadScene("LoadingScene"); 
    }
}
