using UnityEngine;

public class Health : MonoBehaviour
{
    public int MaxHealth = 100;
    private int CurrentHealth;

    void Start()
    {
        ResetHealth();
    }

    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
    }

    public void ApplyDamage(int amount)
    {
        CurrentHealth -= amount;

        if (CurrentHealth < 0)
            CurrentHealth = 0;
    }

    public void ApplyHealing(int amount)
    {
        CurrentHealth += amount;

        if (CurrentHealth > MaxHealth)
            CurrentHealth = MaxHealth;
    }

    public int GetHealth()
    {
        return CurrentHealth;
    }

    public bool RequiresHealing()
    {
        return CurrentHealth < MaxHealth;
    }
}
