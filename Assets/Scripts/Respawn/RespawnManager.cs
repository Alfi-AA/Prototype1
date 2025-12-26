using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }
    private List<Health> respawnableObjects = new List<Health>();

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnDayAdvanced += HandleDayAdvanced;
    }

    private void OnDisable()
    {
        GameEvents.OnDayAdvanced -= HandleDayAdvanced;
    }

    public void RegisterObject(Health objHealth)
    {
        if (!respawnableObjects.Contains(objHealth))
        {
            respawnableObjects.Add(objHealth);
        }
    }

    private void HandleDayAdvanced(int day)
    {
        Debug.Log($"[RespawnManager] Matahari terbit (Day {day}). Membangkitkan {respawnableObjects.Count} objek...");

        foreach (var h in respawnableObjects)
        {
            if (h == null) continue;

            if (!h.gameObject.activeSelf)
            {
                h.ResetHealth();
            }
        }
    }

    private void Update()
    {
        // CHEAT: Tekan 'P' untuk paksa ganti hari
        if (Input.GetKeyDown(KeyCode.P))
        {
            GameEvents.RaiseDayAdvanced(99); // Dummy day
        }
    }
}
