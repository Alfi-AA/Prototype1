using UnityEngine;

public class UIMouseClick : MonoBehaviour
{
    private AudioSource audioSource;

    // Pastikan AudioClip sudah diatur di Inspector pada AudioSource!

    void Start()
    {
        // Ambil komponen AudioSource dari GameObject ini
        audioSource = GetComponent<AudioSource>();

        // Pastikan kita memiliki AudioClip untuk diputar
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogError("UISFXPlayer tidak memiliki AudioSource atau AudioClip yang terpasang!");
        }
    }

    // Fungsi publik yang akan dipanggil oleh Tombol (Button)
    public void PlayClickSound()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            // Memutar AudioClip yang sudah diatur di Inspector
            audioSource.Play();
        }
    }
}