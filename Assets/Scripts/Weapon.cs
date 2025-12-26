using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public int damage = 10;

    [Header("Audio")]
    public AudioClip hitSound; // <--- Drag file suara (mp3/wav) ke sini nanti di Inspector
    private AudioSource audioSource;

    private Collider weaponCollider;
    private GameObject owner;
    private List<GameObject> hitEnemies = new List<GameObject>();

    private void Awake()
    {
        weaponCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
        }
    }

    public void Initialize(GameObject weaponOwner)
    {
        owner = weaponOwner;

        if (weaponCollider != null)
        {
            weaponCollider.isTrigger = true; 
            weaponCollider.enabled = false; 
        }
    }

    public void EnableHitbox()
    {
        hitEnemies.Clear(); 
        if (weaponCollider != null) weaponCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        if (weaponCollider != null) weaponCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == owner) return;

        if (hitEnemies.Contains(other.gameObject)) return;

        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth != null)
        {
            hitEnemies.Add(other.gameObject); 
            
            targetHealth.TakeDamage(damage);
            Debug.Log($"Weapon hit: {other.name} for {damage} dmg");

            if (audioSource != null && hitSound != null)
            {
                audioSource.PlayOneShot(hitSound);
            }
        }
    }
}
