using UnityEngine;

[CreateAssetMenu(fileName = "BombAttackData", menuName = "Combat/AttackData/BombAttack")]
public class BombAttackData : AttackData
{
    public GameObject bombPrefab;
    public Vector2 launchVelocity = new Vector2(4f, 6f); 
    public Vector2 spawnOffset = new Vector2(0f, 0.5f);
}