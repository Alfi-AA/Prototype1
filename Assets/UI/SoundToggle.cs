using UnityEngine;
using UnityEngine.UI;

public class SoundToggle : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource bgm;

    [Header("Icons")]
    public Sprite iconSoundOn;
    public Sprite iconSoundOff;

    private Image iconImage;
    private bool isMuted = false;

    private void Awake()
    {
    
        iconImage = GetComponentInChildren<Image>();
    }

    public void ToggleSound()
    {
        isMuted = !isMuted;
        bgm.mute = isMuted;

        if (isMuted)
            iconImage.sprite = iconSoundOff;
        else
            iconImage.sprite = iconSoundOn;
    }
}
