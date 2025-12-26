using TMPro;
using System.Collections;
using UnityEngine;

public class DayCycleUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI dayText;
    public CanvasGroup uiCanvasGroup;

    [Header("Animation Settings")]
    public float fadeDuration = 1.0f;   // Durasi muncul/hilang
    public float displayDuration = 3.0f; // Berapa lama teks diam di layar

    private void Awake()
    {
        if(uiCanvasGroup != null)
        {
            uiCanvasGroup.alpha = 0;
            uiCanvasGroup.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        // Dengar teriakan "Ganti Hari" dari QuestManager
        GameEvents.OnDayAdvanced += ShowDayNotification;
    }

    private void OnDisable()
    {
        GameEvents.OnDayAdvanced -= ShowDayNotification;
    }

    // Start is called before the first frame update
    void Start()
    {
        int startDay = QuestManager.Instance != null ? QuestManager.Instance.currentDay : 1;
        ShowDayNotification(startDay);
    }

    private void ShowDayNotification(int dayIndex)
    {
        if (dayText != null)
        {
            dayText.text = "DAY " + dayIndex; 
        }

        StopAllCoroutines(); 
        StartCoroutine(FadeRoutine());
    }

    IEnumerator FadeRoutine()
    {
        float timer = 0;
        while(timer < fadeDuration)
        {
            timer += Time.deltaTime;
            uiCanvasGroup.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
            yield return null;
        }
        uiCanvasGroup.alpha = 1; // Pastikan mentok di 1

        yield return new WaitForSeconds(displayDuration);

        timer = 0;
        while(timer < fadeDuration)
        {
            timer += Time.deltaTime;
            uiCanvasGroup.alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            yield return null;
        }
        uiCanvasGroup.alpha = 0; 
    }
}
