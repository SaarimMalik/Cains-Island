using System.Collections;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using UnityEngine.SceneManagement;
using System.Net.NetworkInformation;
using System.Security.Permissions;

public class PlayerStateManager : MonoBehaviour
{
    [HideInInspector] public Global g;

    //--------OTHER SCRIPTS-------------------------
    [Header("Reference Scripts")]
    public InputHandler inputHandler;
    public PlayerStats stats;
    public Weapon weapon;
    public PlayerAudio playerAudio;

    //--------STATE VARIABLES----------------------
    private PlayerBaseState currentState;
    private PlayerBaseState currentTownState;
    public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerRunningState runningState = new PlayerRunningState();
    public PlayerAirborneState airborneState = new PlayerAirborneState();
    public PlayerDashingState dashingState = new PlayerDashingState();
    public PlayerGrapplingState grapplingState = new PlayerGrapplingState();
    public PlayerHitStunnedState hitStunnedState = new PlayerHitStunnedState();
    public PlayerAttackOneState attackOneState = new PlayerAttackOneState();
    public PlayerAttackTwoState attackTwoState = new PlayerAttackTwoState();
    public PlayerAttackThreeState attackThreeState = new PlayerAttackThreeState();
    public PlayerAirAttackOneState airAttackOneState = new PlayerAirAttackOneState();
    public PlayerAirAttackTwoState airAttackTwoState = new PlayerAirAttackTwoState();
    public PlayerAirAttackThreeState airAttackThreeState = new PlayerAirAttackThreeState();
    public PlayerSpikeState spikeState = new PlayerSpikeState();
    public PlayerTownIdle townIdleState = new PlayerTownIdle(); 
    public PlayerTownMove townMoveState = new PlayerTownMove();

    public PlayerDyingState dyingState = new PlayerDyingState();

    //--------COMPONENTS---------------------------
    [Header("Reference Components")]
    public Rigidbody rb;
    public CapsuleCollider playerCollider;
    public MultiAimConstraint aimIK;
    public Animator animator;
    public PhysicsMaterial playerMaterial;
    public PhysicsMaterial playerTownMaterial;

    //--------GAMEOBJECTS--------------------------
    [Header("Referemce Transforms")]
    public Transform aimTarget;
    public Transform gunAimPoint;
    public Transform meleePoint;

    public Transform tempMeleePoint;
    public Transform tempKickPoint;

    [HideInInspector] public Vector3 grapplePoint;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform ledgeDetectPos;
    [SerializeField] private Transform wallDetectPos;
    [HideInInspector] public Vector3 pushVelocity;
    private Vector3 mouseWorldposition;

    public Transform weaponAttackTransform;
    public Transform weaponAimTransform;

    public GameObject healthPickupPrefab;

    //--------TRACKER VARIABLES-------------------
    [Header("Debug Stats")]
    public int currentHealth;
    public int healBar;
    public bool canDash = true;
    public int airJumpCounter = 0;
    public bool facingRight = true;
    public int direction = 1;
    public Vector3 aimDir = Vector3.zero;
    public bool aiming = false;
    public bool canGrapple = false;
    public float hitStun = 0f;
    public bool hitStunned = false;
    private float iFrames = 0;
    public bool dashDisabled = false;
    public Coroutine dashCDRoutine = null;
    public bool inTown = false;
    public bool lastAttackHit = false;
    public bool hookDisabled = true;   
    public bool ledgeDetected = false;

    public float jumpTime = 0f;

    public float comboBufferWindow;
    public float comboResetTime;
    public int comboStep = 0;

    //------UNITY BUILT-IN METHODS-----------
    private void Start()
    {
        currentHealth = stats.maxHealth;

        g = Global.Instance;
        //Set start state
        currentState = idleState;
        currentState.EnterState(this);
        currentTownState = townIdleState;
        currentTownState.EnterState(this);
        hookDisabled = true;
    }

    public void Reset()
    {
        if(!inTown)
        {
            //back to idle
            currentState.ExitState(this);
            currentState = idleState;
            currentState.EnterState(this);
            facingRight = true;
            direction = 1;
            canDash = true;
            aiming = false;
            lastAttackHit = false;
            ledgeDetected = false;
            airJumpCounter = 0;
            StopAllCoroutines();
            currentHealth = stats.maxHealth;
        }
        
    }

    public void ResetPosition(Vector3 position)
    {
        transform.position = position;
    }

    private void Update()
    {
        if (g.player_inputHandler.CheckHeal())
        {
            UseHealBar();
        }

       

        if(!inTown)
        {
            if (iFrames > 0)
                iFrames -= Time.deltaTime;

            //if (stunTimer > 0f)
            //    stunTimer -= Time.deltaTime;

            pushVelocity = Vector3.MoveTowards(pushVelocity, Vector3.zero, stats.pushDecay * Time.deltaTime);

            
            DetectLedge();
            currentState.UpdateState(this);

            g.ui_manager.playerHPSlider.value = currentHealth;
        }
        else
        {
            //CheckEnemyCollision();
            currentTownState.UpdateState(this);
        }
    }

    private void FixedUpdate()
    {
        CheckEnemyCollision();
        if (!inTown)
        {
            currentState.FixedUpdateState(this);
        }
        else
        {
            currentTownState.FixedUpdateState(this);
        }
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("LoadZone"))
        {
            if (g.room_loader.isLoadingRoom)
                return;

            LoadZone loadZone = collision.gameObject.GetComponent<LoadZone>();

            StartCoroutine(g.room_loader.LoadRoom(loadZone.roomToLoad, loadZone.newRoomSpawnPointIndex, loadZone.exitDirection));
            canGrapple = false;
        }
        else if(collision.CompareTag("Bone"))
        {
            Vector2 damageDir = transform.position.x < collision.transform.position.x? Vector2.left: Vector2.right;

            DamagePlayer(20, damageDir);

            Destroy(collision.gameObject);
        }
    }

    void CheckEnemyCollision()
    {
        float halfHeight = (playerCollider.height / 2f) - playerCollider.radius;
        Vector3 capsuleCenter = transform.position + playerCollider.center;
        Vector3 point0 = capsuleCenter + Vector3.up * halfHeight;
        Vector3 point1 = capsuleCenter - Vector3.up * halfHeight;
        
        Collider[] hits = Physics.OverlapCapsule(point0, point1, playerCollider.radius, LayerMask.GetMask("Enemy"));

        foreach(Collider hit in hits)
        {
            Vector3 pushDir = (capsuleCenter - hit.ClosestPoint(capsuleCenter));
            pushDir.y = 0;
            pushDir.Normalize();

            float velocityIntoEnemy = Vector3.Dot(rb.linearVelocity, -pushDir);
            if (velocityIntoEnemy > 0)
            {
                rb.linearVelocity -= -pushDir * velocityIntoEnemy;
            }

            float overlapDepth = Vector3.Distance(capsuleCenter, hit.ClosestPoint(capsuleCenter));

            rb.MovePosition(transform.position + pushDir * overlapDepth);   
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        currentState.OnCollisionEnter(this, collision);
    }

    //------HEALTH RELATED METHODS-------
    public void FillHealBar(int amount)
    {
        healBar = g.math.CapInteger(healBar + amount, 0, 100);
    }

    public void UseHealBar()
    {
        if (healBar >= 100)
        {
            currentHealth = g.math.CapInteger(currentHealth + 50, 0, 100);
            healBar = 0;
        }
    }

    public void DamagePlayer(int damage, Vector2 damageDirection)
    {
        if (iFrames > 0)
            return;

        currentHealth -= damage;
        iFrames = 1f;


        if (currentHealth <= 0)
        {
            g.player_stateManager.hitStun += 0.2f;

            currentHealth = 0;
            //KillPlayer();
        }
        else
        {
            g.player_stateManager.hitStun += 0.1f;

            g.player_stateManager.rb.AddForce((Vector3)(damageDirection + Vector2.up).normalized * 750f);

            g.particle_manager.PlayParticleSystem(Particle.Alvar_TakeDamage, transform.position, transform.rotation);
        }
    }
    public void KillPlayer()
    {
        g.particle_manager.PlayParticleSystem(Particle.Alvar_LethalDamage, transform.position, transform.rotation);

        if (g.immortal)
            return;

        g.ui_manager.playerHPSlider.value = 0;

        gameObject.SetActive(false);
        rb.isKinematic = true;
    }

    public void SpawnHealthPickup(Vector2 spawnPos, Vector2 initialDir)
    {
        HealthPickup p = Instantiate(healthPickupPrefab, spawnPos, healthPickupPrefab.transform.localRotation).GetComponent<HealthPickup>();

        p.initialDirection = initialDir;

        p.topSpeed = Random.Range(15f, 20f);
        p.decelDuration = 0.15f;
        p.accelDuration = 0.4f;

        p.transform.localScale *= Random.Range(1f, 1.4f);
    }

    //------STATE METHODS--------
    public PlayerBaseState GetCurrentState()
    {
        if(!inTown)
        {
                       return currentState;
        }
        return currentTownState;
    }

    public void SwitchState(PlayerBaseState nextState)
    {
        if(!inTown)
        {
            rb.angularVelocity = Vector3.zero;
            currentState.ExitState(this); //order of priority: perform cleanups of currentstate, change to the next state and then call the enterstate for that nextstate
            currentState = nextState;
            nextState.EnterState(this);
        }
        else
        {
            currentTownState.ExitState(this);
            currentTownState = nextState;
            nextState.EnterState(this);
        }
          
    }
    public void CheckAiming()
    {

        aiming = inputHandler.CheckAiming();

        if (aiming)
        {
            weapon.transform.position = weaponAimTransform.position;
            weapon.transform.rotation = weaponAimTransform.rotation;
            animator.SetLayerWeight(1, 1);
            aimIK.weight = 1;
        }
        else
        {
            weapon.transform.position = weaponAttackTransform.position;
            weapon.transform.rotation = weaponAttackTransform.rotation;
            animator.SetLayerWeight(1, 0);
            aimIK.weight = 0;
        }

        Plane aimPlane = new Plane(Vector3.forward, transform.position);
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distance;
        Vector3 mouseWorldPos = transform.position; // fallback
        if (aimPlane.Raycast(mouseRay, out distance))
        {
            mouseWorldPos = mouseRay.GetPoint(distance);
        }
        mouseWorldposition = mouseWorldPos;

        if (g.input.onController)
        {
            aimDir = g.math.AToB(transform.position, transform.position + new Vector3(g.input.look.x, g.input.look.y).normalized);

            float moveDir = g.input.move.rawX;

            if (moveDir > 0 && aimDir.magnitude == 0)
                aimDir = Vector3.right + (Vector3.up * 0.2f);
            else if (aimDir.magnitude == 0)
                aimDir = Vector3.left + (Vector3.up * 0.2f);

            aimTarget.position = transform.position + (aimDir * 20f);

            CheckFlip(moveDir);
        }
        else
        {
            aimTarget.position = mouseWorldposition;
        }
    }

    //------BASIC MOVEMENT METHODS------
    public void CheckFlip(float moveInput)
    {
        if (aiming)
        {
            if (g.input.onController)
            {
                if (g.input.look.x > 0)  //cursor to your right
                {
                    transform.rotation = Quaternion.Euler(0, 270, 0);
                    direction = 1;
                }
                else if (g.input.look.x < 0)
                {
                    transform.rotation = Quaternion.Euler(0, 90, 0);
                    direction = -1;
                }
                else
                {
                    if (g.input.move.x > 0)
                    {
                        transform.rotation = Quaternion.Euler(0, 270, 0);
                        direction = 1;
                    }
                    else
                    {
                        transform.rotation = Quaternion.Euler(0, 90, 0);
                        direction = -1;
                    }
                }
            }
            else
            {
                if (mouseWorldposition.x > transform.position.x)  //cursor to your right
                {
                    transform.rotation = Quaternion.Euler(0, 270, 0);
                    direction = 1;
                }
                else
                {
                    transform.rotation = Quaternion.Euler(0, 90, 0);
                    direction = -1;
                }
            }
            
            return;
        }

        if (facingRight && moveInput < 0 || !facingRight && moveInput > 0)
        {
            facingRight = !facingRight;
            
        }

        if (facingRight)
        {
            transform.rotation = Quaternion.Euler(0, 270, 0);
            direction = 1;
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 90, 0);
            direction = -1;
        }
    }

    public void FlipDir()
    {
        facingRight = !facingRight;
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, stats.jumpPower, 0f);
        if (airJumpCounter < 1) //do not play audio on double jump
        {
            playerAudio.PlayJump();
            jumpTime = stats.jumpHoldTime;
        }
        if ((currentState == dashingState || currentState == airborneState) && airJumpCounter > 0)
        {
            if (dashCDRoutine != null)
            {
                StopCoroutine(dashCDRoutine);
            }
            canDash = true;
        }
    }

    public void SuperJump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, stats. jumpPower * 2, 0f);
        if ((currentState == dashingState || currentState == airborneState) && airJumpCounter == 0)
        {
            if (dashCDRoutine != null)
            {
                StopCoroutine(dashCDRoutine);
            }
            canDash = true;
        }
    }

    private void DetectLedge()
    {
        bool hitwall;
        bool hitLedge;

        if (Physics.Raycast(wallDetectPos.position, Vector3.right * direction, 0.5f, stats.whatIsWalkable))
        {
            Debug.DrawRay(wallDetectPos.position, 0.5f * direction * Vector3.right, Color.green);
            hitwall = true;
        }
        else
        {
            Debug.DrawRay(wallDetectPos.position, 0.5f * direction * Vector3.right, Color.red);
            hitwall = false;
        }

        if (!Physics.Raycast(ledgeDetectPos.position, Vector3.right * direction, 1.5f, stats.whatIsWalkable))
        {
            Debug.DrawRay(ledgeDetectPos.position, 1.5f * direction * Vector3.right, Color.green);
            hitLedge = true;
        }
        else
        {
            Debug.DrawRay(ledgeDetectPos.position, 1.5f * direction * Vector3.right, Color.red);
            hitLedge = false;
        }

        if(hitwall && hitLedge)
        {
            ledgeDetected = true;
        }
        else
        {
            ledgeDetected = false;
        }
    }

    //----------HELPER METHODS-------------
    public bool GroundCheck()
    {
        Collider[] hits = Physics.OverlapSphere(groundCheck.position, 0.2f, stats.whatIsWalkable);
        return hits.Length > 0;
    }
    public void ApplyJumpVel()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, stats.jumpPower, 0f);
    }

    public void DealMeleeDamage(int damage)
    {
        g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Enemy,
            g.hitbox_manager.HitboxAdditionalDataString(damage, 1f, true, Vector2.right * direction), 
            meleePoint.position,
            Quaternion.identity,
            new Vector3(1f,1f,2f), 
            0.2f,
            meleePoint.gameObject, true);
    }

    public void DealAirDMG(int damage)
    {
        g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Enemy, 
            g.hitbox_manager.HitboxAdditionalDataString(damage, 1f, true, Vector2.right * direction),
            tempMeleePoint.position,
            Quaternion.identity,
            new Vector3(2f, 2f, 5f),
            0.25f,
            tempMeleePoint.gameObject, true);
    }

    public void DealKickDMG(int damage)
    {
        g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Enemy,
            g.hitbox_manager.HitboxAdditionalDataString(damage, 1f, true, Vector2.right * direction),
            tempKickPoint.position,
            Quaternion.identity,
            new Vector3(2f, 2f, 5f),
            0.25f,
            tempKickPoint.gameObject, true);
    }

    public void ApplyAttack1Force()
    {
        rb.linearVelocity = new Vector3(direction * stats.Attack1VelX, rb.linearVelocity.y, 0f);
    }

    public void ApplyAttack2Force()
    {
        rb.linearVelocity = new Vector3(direction * stats.Attack2VelX, rb.linearVelocity.y, 0f);
    }

    public void ApplyAttack3Force()
    {
        rb.linearVelocity = new Vector3(direction * stats.Attack3VelX, rb.linearVelocity.y, 0f);
    }

    public void ApplyAirAttackVelocity(float forceX, float forceY)
    {
        rb.linearVelocity = new Vector3(direction * forceX, forceY, 0f);
    }

    public void AirAttack1Force()
    {
        ApplyAirAttackVelocity(stats.AirAttack1ForceX, stats.AirAttack1ForceY);
    }

    public void AirAttack2Force()
    {
        if(lastAttackHit)
        {
            ApplyAirAttackVelocity(stats.AirAttack2ForceX, stats.AirAttack2ForceY);
            lastAttackHit = false;
        }
    }

    public void AirAttack3Force()
    {
        if(lastAttackHit)
        {
            ApplyAirAttackVelocity(stats.AirAttack3ForceX, stats.AirAttack3ForceY);
            lastAttackHit = false;
        }
    }
    public void SpikeForce()
    {
        if(lastAttackHit)
        {
            ApplyAirAttackVelocity(stats.SpikeForceX, stats.SpikeForceY);
            lastAttackHit = false;
        }
    }

    public void PlayerInTown()
    {
        inTown = true;
        rb.isKinematic = false;
        inputHandler.inputDisabled = false;
        rb.constraints &= ~RigidbodyConstraints.FreezePositionZ; //unfreeze z position in town
        currentTownState = townIdleState;
        currentTownState.EnterState(this);
        playerCollider.material = playerTownMaterial;
    }

    public void PlayerOutOfTown()
    {
        inTown = false;
        rb.isKinematic = false;
        inputHandler.inputDisabled = false;
        rb.constraints |= RigidbodyConstraints.FreezePositionZ;//freeze z position outside of town
        rb.linearVelocity = Vector3.zero;
        currentState = idleState;
        currentState.EnterState(this);
        playerCollider.material = playerMaterial;
    }

    public void PlayerInMenu()
    {
        rb.isKinematic = true;
        inputHandler.inputDisabled = true;
    }
    private IEnumerator DashCD()
    {
        canDash = false;
        yield return new WaitForSeconds(stats.dashCooldown);
        canDash = true;
    }

    public void StartDashCD()
    {
        dashCDRoutine = StartCoroutine(DashCD());
    }

    public void FreezePlayer()
    {
        
        inputHandler.inputDisabled = true;
        SwitchState(idleState);
    }

    public void UnfreezePlayer()
    {
        
        inputHandler.inputDisabled = false;
    }
}
