using UnityEngine;
using System.Collections.Generic;
public class Player : MonoBehaviour, IStunnable, IIceBehaivior, ILevelStartHandler
{
	private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
	public const string PLAYERTAG = "Player";

    [SerializeField] Animator animator;
    [SerializeField] float movementSpeed;
    [SerializeField] float maxSpeed;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] AudioSource src;

    [Header("Dash")]
    [SerializeField] AudioClip dashSound;
    [SerializeField] float dashSpeed;
    [SerializeField] float dashTime;
    [SerializeField] float dashCooldown;
    [SerializeField] float slowDownRate;
    
    bool canDash;
    bool isDashing;

    float Modifier = 1;
    float superDashModifier = 1;

    Vector2 movementInput;

    bool stunned;
    bool onIce;

    float currentSpeed;
    bool slowDown;

    public Vector2 MovementVector => rb.linearVelocity;


    void Start()
    {
        currentSpeed = movementSpeed;
    }

    void Update()
    {
        if (UIBehaiv.LevelEnded)
        {
            movementInput *= 0;
            src.Stop();
            animator.SetBool(IsMovingHash, false);
            return;
        }

        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
        movementInput = movementInput.normalized;

        animator.SetBool(IsMovingHash, movementInput.magnitude != 0);

        var mouseDir = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var dir = (Vector2)mouseDir - (Vector2)transform.position;
        transform.up = dir;

        if (canDash && Input.GetKeyDown(KeyCode.Space))
            Dash();
    }

    void LateUpdate()
    {
        if (isDashing)
            return;

        if (stunned || onIce)
        {
            if (rb.linearVelocity.magnitude >= movementSpeed * Modifier)
                return;

            //rb.AddForce(movementInput * movementSpeed * Modifier * 0.5f, ForceMode2D.Impulse);
            rb.AddForce(movementInput * Modifier, ForceMode2D.Impulse);
            return;
        }
        rb.linearVelocity = movementInput * currentSpeed * Modifier * superDashModifier;

        if (currentSpeed > movementSpeed) 
        {
            currentSpeed = Mathf.Clamp(rb.linearVelocity.magnitude, movementSpeed, currentSpeed);
        }

        if (slowDown)
        {
            currentSpeed -= slowDownRate;
            currentSpeed = Mathf.Clamp(currentSpeed, movementSpeed, maxSpeed);
            if (currentSpeed == movementSpeed)
                slowDown = false;
        }
    }
    public void Buff(float newModifier, float time)
    {
        ResetMovementModifiers();
        Modifier = newModifier;
        canDash = false;
        Invoke(nameof(EnableDash), time);
        Invoke(nameof(SetNormalModifier), time);
    }

    public void SpeedBoost(float additionalSpeed, float time)
    {
        ResetMovementModifiers();
        canDash = false;
        slowDown = false;
        currentSpeed += additionalSpeed;
        if (currentSpeed > maxSpeed)
            currentSpeed = maxSpeed;

        Invoke(nameof(EnableDash), dashCooldown);
        Invoke(nameof(SlowDown), 1f);
    }

    public void OnLevelStarted()
    {
        canDash = true;
    }

    void SlowDown() => slowDown = true;

    public void SetNormalModifier()
    {
        Modifier = 1;
    }

    void ResetMovementModifiers()
    {
        CancelInvoke();
        isDashing = false;
        stunned = false;
        superDashModifier = 1;
    }

    #region Dash

    void Dash()
	{
		var dashDir = movementInput;
        canDash = false;
        isDashing = true;

        Physics2D.IgnoreLayerCollision(gameObject.layer, 6, true);
        
        if (movementInput.magnitude < 0.001f)
            dashDir = transform.up;

        src.PlayOneShot(dashSound);

		rb.linearVelocity = dashDir * dashSpeed;

        this.Co_DelayedExecute(StopDash, dashTime);
    }

    void StopDash()
    {
        Physics2D.IgnoreLayerCollision(gameObject.layer, 6, false);
        isDashing = false;
		this.Co_DelayedExecute(EnableDash, dashCooldown);
    }

    void EnableDash()
    {
        if (UIBehaiv.LevelEnded)
            return;

        canDash = true;
    }

    #endregion

    #region Stun
    public void DisableMovement(float time)
    {
        CancelInvoke(nameof(EnableMovement));

        stunned = true;
        Invoke(nameof(EnableMovement), time);
    }

    void EnableMovement()
    {
        stunned = false;
    }
    #endregion

    #region Ice
    float initialDrag;
    public void OnIceEnter()
    {
        onIce = true;
        initialDrag = rb.linearDamping;
        rb.linearVelocity *= 0.5f;
        rb.linearDamping *= 0.2f;
    }

    public void OnIceExit()
    {
        onIce = false;
        rb.linearDamping = initialDrag;
    }
    #endregion
}
