using UnityEngine;

/// <summary>
/// Shared utility functions used across scripts (based on the class implementation).
/// </summary>
public class UtilityFunctions : MonoBehaviour
{
    /// <summary>
    /// Checks whether the specified animation state on layer 0 has finished playing.
    /// Returns true if the Animator is null, if it is not currently in the named state,
    /// or if the state's normalizedTime has reached 1.0f.
    /// </summary>
    public static bool IsAnimationFinished(Animator animator, string animationName)
    {
        if (animator == null)
        {
            return true;
        }

        // Get the current state info on the base layer (layer 0)
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(animationName))
        {
            // Animation is complete once normalizedTime reaches 1.0 (100%)
            return stateInfo.normalizedTime >= 1.0f;
        }

        return true;
    }
}
