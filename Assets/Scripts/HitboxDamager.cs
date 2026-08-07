using UnityEngine;
using UnityEngine.Events;

public class HitboxDamager : MonoBehaviour
{
    [SerializeField] private LayerMask damaged;
    public int damage { get; set; }
    public UnityEvent<int> dmgTaken;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & damaged.value) != 0)
        {   
            dmgTaken.Invoke(damage);
            Debug.Log("Hit Registered");
            Health hp = other.gameObject.GetComponent<Health>();
            hp.takeDamage(damage);
        }
    }
}
