using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video; // <--- WAJIB TAMBAH INI (Untuk akses Video)

public class LoadingController : MonoBehaviour
{
    private VideoPlayer videoPlayer; // Referensi ke video player

    void Start()
    {
        // 1. Ambil komponen VideoPlayer secara otomatis
        videoPlayer = GetComponent<VideoPlayer>();

        if (string.IsNullOrEmpty(LevelLoader.nextSceneName))
        {
            return;
        }

        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(LevelLoader.nextSceneName);

        // Tahan scene biar gak langsung muncul
        operation.allowSceneActivation = false;

        // 2. Tentukan durasi loading berdasarkan panjang video
        float videoDuration = 0f;

        // Cek apakah ada Video Player dan ada klip videonya?
        if (videoPlayer != null && videoPlayer.clip != null)
        {
            videoDuration = (float)videoPlayer.length; // Ambil durasi asli video
        }
        else
        {
            // Fallback: Kalau lupa pasang video, pakai waktu default 3 detik biar gak error
            videoDuration = 3f; 
        }

        float timer = 0f;

        while (!operation.isDone)
        {
            timer += Time.deltaTime;

            // Syarat pindah scene:
            // A. Loading aset game sudah 90% (0.9f)
            // B. Durasi video sudah terlewati
            
            if (operation.progress >= 0.9f)
            {
                if (timer >= videoDuration)
                {
                    operation.allowSceneActivation = true;
                }
            }

            yield return null;
        }
    }
}