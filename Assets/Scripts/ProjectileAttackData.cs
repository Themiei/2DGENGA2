using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileAttackData", menuName = "Combat/AttackData/ProjectileAttack")]

public class ProjectileAttackData : AttackData
{
    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;
    public ProjectileSpawnPoint[] spawnPattern;
}



