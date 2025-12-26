using UnityEngine;
using UnityEngine.UI; // Penting untuk mengakses komponen Slider
using UnityEngine.Audio; // Penting untuk mengakses Audio Mixer

public class VolumeController : MonoBehaviour
{
    // Hubungkan ini di Inspector (tarik Audio Mixer dari Project)
    public AudioMixer masterMixer;

    // Hubungkan ini di Inspector (tarik Slider dari Hierarchy)
    public Slider musicSlider;
    public Slider soundSlider;

    // Nama parameter yang sudah di Expose di Audio Mixer
    private const string MusicParam = "MusicVol";
    private const string SFXParam = "SFXVol";

    void Start()
    {
        // 1. Muat pengaturan volume saat scene dimulai
        LoadVolumeSettings();
        
        // 2. Tambahkan Listener agar fungsi dipanggil saat slider digeser
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        soundSlider.onValueChanged.AddListener(SetSFXVolume);
    }
    
    // Fungsi untuk mengatur volume musik
    public void SetMusicVolume(float volume)
    {
        // Konversi dari nilai linier (0-1) slider ke skala desibel (dB) yang digunakan Mixer.
        // Formula: dB = 20 * log10(volume)
        float volume_dB = volume > 0 ? 20f * Mathf.Log10(volume) : -80f; 
        // -80f digunakan untuk mewakili "silent" (bisu) tanpa menyebabkan Log10(0)
        
        masterMixer.SetFloat(MusicParam, volume_dB);
        
        // Simpan nilai slider (0-1) menggunakan PlayerPrefs
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save(); // Simpan ke disk
    }

    // Fungsi untuk mengatur volume Sound Effects
    public void SetSFXVolume(float volume)
    {
        float volume_dB = volume > 0 ? 20f * Mathf.Log10(volume) : -80f;
        
        masterMixer.SetFloat(SFXParam, volume_dB);
        
        PlayerPrefs.SetFloat("SoundVolume", volume);
        PlayerPrefs.Save();
    }

    // Fungsi untuk memuat dan menerapkan pengaturan saat game dimulai
    void LoadVolumeSettings()
    {
        // Ambil nilai yang tersimpan, default ke 0.75 jika belum ada
        float muatanMusik = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float muatanSuara = PlayerPrefs.GetFloat("SoundVolume", 0.75f);

        // Atur posisi slider
        musicSlider.value = muatanMusik;
        soundSlider.value = muatanSuara;
        
        // Terapkan volume ke Audio Mixer
        SetMusicVolume(muatanMusik);
        SetSFXVolume(muatanSuara);
    }
}