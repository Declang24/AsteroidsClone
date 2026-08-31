using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public float maxhealth;
    public float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxhealth;
    }
}
