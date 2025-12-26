using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootDropper : MonoBehaviour
{
    [System.Serializable]
    public class LootEntry
    {
        public ItemData item;
        [Range(0f, 100f)]
        public float dropChance = 100f;
        public int minAmount = 1;
        public int maxAmount = 1;
    }

    [Header("Loot Setting")]
    public List<LootEntry> lootTable;
    public float scatterRadius = 1.5f;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDeath += DropLoot;
        }
    }

    private void OnDisable()
    {
        if (health != null) 
            health.OnDeath -= DropLoot;
    }

    private void DropLoot()
    {
        foreach (var entry in lootTable)
        {
            if (Random.Range(0f, 100f) <= entry.dropChance)
            {
                int amountToDrop = Random.Range(entry.minAmount, entry.maxAmount + 1);
                
                SpawnItem(entry.item, amountToDrop);
            }
        }
    }

    private void SpawnItem(ItemData itemData, int amount)
    {
        if (itemData == null || itemData.worldPrefab == null)
        {
            Debug.LogWarning($"[LootDropper] Gagal drop. ItemData kosong atau WorldPrefab belum di-assign di ItemData {itemData?.itemName}");
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            Vector3 randomOffset = Random.insideUnitSphere * scatterRadius;
            randomOffset.y = 0.5f; 
            Vector3 dropPos = transform.position + randomOffset;

            GameObject droppedItem = Instantiate(itemData.worldPrefab, dropPos, Quaternion.identity);

            Rigidbody rb = droppedItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Lontar ke atas dan sedikit ke arah acak
                rb.AddForce(Vector3.up * 3f + Random.insideUnitSphere * 2f, ForceMode.Impulse);
            }
        }
    }
}
