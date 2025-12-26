using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class Respawnable : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Health health = GetComponent<Health>();

        health.destroyOnDeath = false;

        if (RespawnManager.Instance != null)
        {
            RespawnManager.Instance.RegisterObject(health);
        }
        else
        {
            Debug.LogWarning("RespawnManager belum ada di Scene!");
        }
    }
}
