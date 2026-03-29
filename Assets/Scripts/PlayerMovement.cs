using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Vector2 movementInput;
    Rigidbody2D playerRigidBody;
    Animator playerAnimator;
    CapsuleCollider2D playerCapsuleCollider;
    BoxCollider2D playerFeetCollider;
    float gravityAtStart;
    bool bIsAlive = true;

    bool bIsSprinting = false;

    [SerializeField] float XmovementSpeed = 0f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float climbSpeed = 3f;
    [SerializeField] int maxJumps = 2;
    [SerializeField] Vector2 reaperTouch = new Vector2(10f, 15f);
    [SerializeField] GameObject bullet;
    [SerializeField] Transform gun;
    [SerializeField] float waterGravity = 3f;

    string groundLayer;
    string enemyLayer;
    string hazardLayer;
    string climbingLayer;
    string waterLayer;

    void Start()
    {
        playerRigidBody = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        playerCapsuleCollider = GetComponent<CapsuleCollider2D>();
        gravityAtStart = playerRigidBody.gravityScale;
        playerFeetCollider = GetComponent<BoxCollider2D>();

        waterLayer = LayerMask.LayerToName(4);
        groundLayer = LayerMask.LayerToName(6);
        climbingLayer = LayerMask.LayerToName(7);
        enemyLayer = LayerMask.LayerToName(11);
        hazardLayer = LayerMask.LayerToName(12);
    }

    void Update()
    {
        if (!bIsAlive) return;
        Run();
        FlipSprite();
        ClimbLadder();
        Die();
        Debug.Log(bIsSprinting.ToString());
    }
    void OnMove(InputValue inputValue)
    {
        if (!bIsAlive) return;
        movementInput = inputValue.Get<Vector2>();
    }

    void OnJump(InputValue inputValue)
    {
        bool bInWater = playerCapsuleCollider.IsTouchingLayers(LayerMask.GetMask(waterLayer));
        bool bOnGround = playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(groundLayer));
        bool bOnAir = !bOnGround && !bInWater;
        playerAnimator.SetBool("bIsSwimming", bInWater);
        if (bOnAir) return;
        else if (inputValue.isPressed && bOnGround && !bInWater)
        {
            playerRigidBody.linearVelocity += new Vector2(0f, jumpSpeed);
        }
        else if (inputValue.isPressed && bOnGround && bInWater)
        {
            playerRigidBody.gravityScale = waterGravity;
            playerRigidBody.linearVelocity += new Vector2(0f, jumpSpeed/1.5f);
        }
        else if (inputValue.isPressed && !bOnGround && bInWater)
        {
            playerRigidBody.gravityScale = waterGravity;
            playerRigidBody.linearVelocity += new Vector2(0f, jumpSpeed/2);
        }
        
    }

    void OnAttack(InputValue inputValue)
    {
        if (!bIsAlive) return;
        Instantiate(bullet, gun.position, transform.rotation);
    }

    void Run()
    {
        float playerXVelocity = movementInput.x;
        //Vector2 playerVelocity = new Vector2(movementInput.x, 0f); 
        playerRigidBody.linearVelocity = new Vector2(playerXVelocity * XmovementSpeed, playerRigidBody.linearVelocity.y);
        //playerRigidBody.linearVelocityY = playerYVelocity;
         playerAnimator.SetBool("bIsRunning", Mathf.Abs(playerRigidBody.linearVelocity.x) > Mathf.Epsilon);
        
        
    }

    void FlipSprite()
    {
        bool bHasHorizontalSpeed = Mathf.Abs(playerRigidBody.linearVelocity.x) > Mathf.Epsilon;
        if (bHasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(playerRigidBody.linearVelocityX), 1f);    
        }
        
    }

    void ClimbLadder()
    {
        bool IsClimbing = playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(climbingLayer));
        if (!IsClimbing)
        {
            playerRigidBody.gravityScale = gravityAtStart;
            playerAnimator.SetBool("bIsClimbing", IsClimbing);
            return;    
        }
        
        playerRigidBody.gravityScale = 0f;
        playerAnimator.SetBool("bIsClimbing", IsClimbing);
        Vector2 climbVelocity = new Vector2(playerRigidBody.linearVelocity.x, movementInput.y * climbSpeed);
        playerRigidBody.linearVelocity = climbVelocity;
        if (climbVelocity.y <= Mathf.Epsilon)
        {
            StopAnimation();
        }
        else
        {
            PlayAnimation();
        }
    }

    void Die()
    {
        if (playerCapsuleCollider.IsTouchingLayers(LayerMask.GetMask(enemyLayer, hazardLayer)))
        {
            bIsAlive = false;
            playerAnimator.SetTrigger("Dying");
            //await Task.Delay(2000);
            //Destroy(gameObject);
            playerRigidBody.linearVelocity = reaperTouch;
            FindAnyObjectByType<GameSession>().ProcessPlayerDeath();
        }
    }

    void StopAnimation()
    {
        playerAnimator.speed = 0f;
    }

    void PlayAnimation()
    {
        playerAnimator.speed = 1f;
    }
}
