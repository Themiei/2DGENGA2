using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Combat/AttackData")]

[System.Serializable]

public class AttackData : ScriptableObject
{
    [Header("Identity")]
    public string attackName;
    public AnimationClip clip;

    [Header("Combo")]
    public AttackData[] cancelInto;
    public MotionInputData motionInputs;


    [Header("Damage")]
    public int damage;
    public Vector2 knockback;
    public float hitstunDuration;
    public float blockstunDuration;
    public Vector2 offset;       
    public Vector2 size;
}
