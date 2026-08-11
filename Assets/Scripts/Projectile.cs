using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private LayerMask hitLayer;

    private Vector2 direction;
    private int damage;

    public void Init(Vector2 dir, int dmg)
    {
        direction = dir.normalized;
        damage = dmg;
        Destroy(gameObject, lifetime); 
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & hitLayer.value) == 0)
        {
            return;
        }

        var health = other.GetComponent<Health>();
        if (health != null)
        {
            health.takeDamage(damage);
        }

        Destroy(gameObject); 
    }
}