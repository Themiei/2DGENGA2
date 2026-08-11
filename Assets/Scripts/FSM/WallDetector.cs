using UnityEngine;

public class WallDetector : MonoBehaviour
{
    public bool isTouchingWall;

    void OnTriggerEnter2D(Collider2D other) => isTouchingWall = true;
    void OnTriggerExit2D(Collider2D other) => isTouchingWall = false;
}