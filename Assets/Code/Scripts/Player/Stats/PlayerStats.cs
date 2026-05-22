using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/PlayerStats")]
public class PlayerStats :ScriptableObject
{
    [Header("Basic Stats")]
    public int maxHealth;
    public float speed;
    public LayerMask whatIsWalkable;

    [Header("Jumping")]
    public float jumpPower;
    public float airJumpPower;
    public float superJumpPower;
    public float fallGravity;
    public float jumpHoldTime;

    [Header("Dashing")]
    public float dashSpeed;
    public float dashTime;
    public float dashCooldown;

    [Header("Damage")]
    public int bulletDamage;
    public int Attack1Damage;
    public int Attack2Damage;
    public int Attack3Damage;

    [Header("HitStun")]
    public float stunnnedTime;

    [Header("Grappling")]
    public LayerMask whatIsGrapplable;

    [Header("Pushing")]
    public int pushDamage;
    public float pushPower;
    public float pushDecay;
    public float pushRadius;

    [Header("AttackVelocity")]
    public float Attack1VelX;
    public float Attack2VelX;
    public float Attack3VelX;

    [Header("Air Attacks")]

    public float AirAttack1ForceX, AirAttack1ForceY;
    public float AirAttack2ForceX, AirAttack2ForceY;
    public float AirAttack3ForceX, AirAttack3ForceY;
    public float SpikeForceX, SpikeForceY;

    public int AirAttack1Damage;
    public int AirAttack2Damage;
    public int AirAttack3Damage;
    public int SpikeDamage;

}
