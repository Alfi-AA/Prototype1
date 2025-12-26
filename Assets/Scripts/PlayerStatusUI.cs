using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("Player Components")]
    public Health playerHealth;
    public Hunger playerHunger;
    public Thirst playerThirst;

    [Header("UI Sliders")]
    public Slider healthSlider;
    public Slider hungerSlider;
    public Slider thirstSlider;


    // Start is called before the first frame update
    void Start()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
                playerHunger = player.GetComponent<Hunger>();
                playerThirst = player.GetComponent<Thirst>();
            }
        }

        // health
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthBar;

            UpdateHealthBar(playerHealth.currentHealth, playerHealth.maxHealth);
        }

        // hunger
        if (playerHunger != null)
        {
            playerHunger.OnHungerChanged += UpdateHungerBar;
            UpdateHungerBar(playerHunger.currentHunger, playerHunger.maxHunger);
        }

        // thirst
        if (playerThirst != null)
        {
            playerThirst.OnThirstChanged += UpdateThirstBar;
            UpdateThirstBar(playerThirst.currentThirst, playerThirst.maxThirst);
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnHealthChanged -= UpdateHealthBar;
        if (playerHunger != null) playerHunger.OnHungerChanged -= UpdateHungerBar;
        if (playerThirst != null) playerThirst.OnThirstChanged -= UpdateThirstBar;
    }

    void UpdateHealthBar(int current, int max)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }
    }

    void UpdateHungerBar(float current, float max)
    {
        if (hungerSlider != null)
        {
            hungerSlider.maxValue = max;
            hungerSlider.value = current;
        }
    }

    void UpdateThirstBar(float current, float max)
    {
        if (thirstSlider != null)
        {
            thirstSlider.maxValue = max;
            thirstSlider.value = current;
        }
    }
}
