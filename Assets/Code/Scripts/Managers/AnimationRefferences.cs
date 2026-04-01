using UnityEngine;

public class AnimationRefferences : MonoBehaviour
{
    [SerializeField] PlayerMovement PlayerMovement;

    private void LedgeClimbFinish()
    {
        PlayerMovement.LedgeClimbOver();
        Debug.Log("Finished Ledge Climb");
    }
}
