using UnityEngine;
public class CrossExplosion : MonoBehaviour
{
    [SerializeField] private int damage = 15;
    [SerializeField] private LayerMask damaged;
    [SerializeField] private float lifetime = 0.3f;

    private bool hasHitPlayer; 

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHitPlayer) 
            return;
        if (((1 << other.gameObject.layer) & damaged.value) == 0)
            return;

        Health hp = other.GetComponentInParent<Health>();
        if (hp == null) 
            return;

        hp.takeDamage(damage);
        hasHitPlayer = true;
    }
}
