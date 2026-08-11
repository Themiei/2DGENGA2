using UnityEngine;

public class EdgeDetector : MonoBehaviour
{
    public bool isTouchingGround;

    void OnTriggerEnter2D(Collider2D other) => isTouchingGround = true;
    void OnTriggerExit2D(Collider2D other) => isTouchingGround = false;
}