using TMPro;
using UnityEngine;

public class PlayerDebugger : MonoBehaviour
{
    [SerializeField] private PlayerStateManager playerStateManager;

    [SerializeField] private TextMeshPro stateText;

    [SerializeField] private Transform ledgeDetectPos;

    private void Start()
    {
    }

    private void Update()
    {
        //Current State display
        string currentStateText = playerStateManager.GetCurrentState().ToString();
        stateText.text = currentStateText/*.Remove(currentStateText.Length - 5)*/.Remove(0, 6);

        transform.rotation = Quaternion.Euler(0f, 0f, 0f);

        
    }
}
