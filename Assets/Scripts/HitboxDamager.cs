using UnityEngine;
using UnityEngine.Events;

public class HitboxDamager : MonoBehaviour
{
    [SerializeField] private LayerMask damaged;
    public int damage { get; set; }
    public UnityEvent<int> dmgTaken;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.layer == damaged)
        {
            dmgTaken.Invoke(damage);
        }
    }
}
