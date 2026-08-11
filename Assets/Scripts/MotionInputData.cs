using UnityEngine;
using static CombatController;

[CreateAssetMenu(menuName = "Combat/MotionInput")]
public class MotionInputData : ScriptableObject
{
    public InputDirection[] sequence; 
}