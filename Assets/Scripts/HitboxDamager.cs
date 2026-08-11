using UnityEngine;


public class HitboxDamager : MonoBehaviour
{
    [SerializeField] private LayerMask damaged;
    public int damage;
    public bool isActive = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive)
            return;
        Debug.Log($"Collision with {other.gameObject.name}, layer={other.gameObject.layer} ({LayerMask.LayerToName(other.gameObject.layer)}), damaged mask={damaged.value}");
        if (((1 << other.gameObject.layer) & damaged.value) != 0)
        {   
            
            Debug.Log("Hit Registered");
            Health hp = other.GetComponentInParent<Health>();

            if (hp == null)
                return;

            hp.takeDamage(damage);
        }
    }
}
