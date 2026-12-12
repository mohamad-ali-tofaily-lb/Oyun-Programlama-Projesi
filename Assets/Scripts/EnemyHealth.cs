using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth { get; private set; }

    [Header("Gadgets")]
    public int maxHealingGadgets = 3;
    public int currentHealingGadgets { get; private set; }

    private EnemyAI ai;

    void Start()
    {
        currentHealth = maxHealth;
        currentHealingGadgets = maxHealingGadgets; 
        ai = GetComponent<EnemyAI>();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log("<color=red>ENEMY HIT! Health: " + currentHealth + "</color>");
        if (ai != null) ai.ReceiveReward(-10f); 

        if (currentHealth <= 0) Die();
    }

    // Changed to return a bool
    public bool Heal(float amount)
    {
        if (currentHealingGadgets <= 0)
        {
            if (ai != null) ai.ReceiveReward(-5f); 
            return false; // Heal failed
        }

        if (currentHealth >= maxHealth)
        {
            if (ai != null) ai.ReceiveReward(-5f); 
            return false; // Heal failed
        }

        currentHealingGadgets--;
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        
        Debug.Log("<color=green>ENEMY HEALED! Health: " + currentHealth + " | Gadgets Left: " + currentHealingGadgets + "</color>");
        if (ai != null) ai.ReceiveReward(10f); 
        
        return true; // Heal successful
    }

    void Die()
    {
        Debug.Log("Enemy Died!");
        gameObject.SetActive(false); 
    }
}