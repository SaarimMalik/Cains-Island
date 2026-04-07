using UnityEngine;

public class AnimationRefferences : MonoBehaviour
{
    [SerializeField] PlayerMovement PlayerMovement;

    private void LedgeClimbOver()
    {
        PlayerMovement.LedgeClimbOver();
        //Debug.Log("Finished Ledge Climb");
    }
}
