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
    public float fallGravity;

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

}
