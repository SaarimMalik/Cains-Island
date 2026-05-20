using Unity.VisualScripting;
using UnityEngine;

public abstract class PlayerBaseState 
{
    public abstract void EnterState(PlayerStateManager stateManager);

    public abstract void UpdateState(PlayerStateManager stateManager);
    public abstract void FixedUpdateState(PlayerStateManager stateManager);

    public abstract void ExitState(PlayerStateManager stateManager);

    public abstract void OnCollisionEnter(PlayerStateManager stateManager, Collision other);

    public abstract void OnTriggerEnter(PlayerStateManager stateManager, Collider other);
}
