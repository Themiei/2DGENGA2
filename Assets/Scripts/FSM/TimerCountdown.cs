using UnityEngine;

[CreateAssetMenu(fileName = "Timer", menuName = "Scriptable Objects/Decisions/Timer")]
public class Timer : StateDecision
{
    public float time;

    public override bool Decide(StateController controller)
    {
        if (!controller.decisionTimers.ContainsKey(this))
        {
            controller.decisionTimers[this] = 0f;
        }

        controller.decisionTimers[this] += Time.deltaTime;
        Debug.Log($"Timer '{name}' on {controller.gameObject.name}: {controller.decisionTimers[this]:F2} / {time}");

        if (controller.decisionTimers[this] < time)
        {
            return false;
        }
        else
        {
            controller.decisionTimers[this] = 0f;
            return true;
        }
    }
}