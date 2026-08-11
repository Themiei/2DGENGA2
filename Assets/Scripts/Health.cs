using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int health;
    public int maxHealth;
    public UnityEvent onDeath;
    public UnityEvent onHit;
    public bool isHitstunned = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (health > maxHealth)
        {
            health = maxHealth;   
        }
    }

    public void takeDamage(int damage) 
    {
        if(isHitstunned) 
        { 
            return; 
        }

        health -= damage;
        Debug.Log("Damage Taken:  " + damage);
        onHit.Invoke();

        if (health <= 0)
        {
            onDeath.Invoke();
        }
        
    }
}
