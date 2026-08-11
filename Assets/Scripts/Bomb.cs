using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private float fuseTime = 1f;
    [SerializeField] private GameObject explosionCrossPrefab;
    [SerializeField] private float gravityStrength = 9.8f;

    private Vector2 velocity;
    private float timer;

    public void Init(Vector2 initialVelocity)
    {
        velocity = initialVelocity;
    }

    void Update()
    {
        velocity += Vector2.down * gravityStrength * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= fuseTime)
        {
            Explode();
        }
    }

    void Explode()
    {
        if (explosionCrossPrefab != null)
        {
            Instantiate(explosionCrossPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    
    void OnCollisionEnter2D(Collision2D collision)
    {
        Explode();
    }
}