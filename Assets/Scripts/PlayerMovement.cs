using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float checkSize = 0.02f;
    [SerializeField] int raycastAmount = 5;
    [SerializeField] bool drawDebugRays = true;
    [SerializeField] float movementSpeed = 9f;
    [SerializeField] float defaultSpeed = 9f;
    [SerializeField] float slideSpeed = 10f;
    [SerializeField] float jumpForce = 15f;
    [SerializeField] float slamForce = -30f;
    [SerializeField] float dashForce = 25f;
    [SerializeField] int coyoteFrames = 5;
    [SerializeField] int dashFrames = 10;
    [SerializeField] int powerJumpDelay = 10;
    [SerializeField] int doubleJumpCount = 1;
    [SerializeField] float groundFriction = -0.1f;
    [SerializeField] float airFriction = -0.05f;
    int jumpsLeft;
    InputSystem_Actions controls;
    int airTime;
    int dashTime;
    int powerJumpTime;
    float slideDirection;
    BoxCollider2D hitbox;
    SpriteRenderer sprite;
    InputAction moveAction;
    InputAction jumpAction;
    InputAction slideAction;
    InputAction dashAction;
    Rigidbody2D body;
    bool jumpJustPressed;
    bool jumpJustReleased;
    bool slideJustPressed;
    bool slideJustReleased;
    bool dashJustPressed;
    bool isGrounded;
    bool canPowerJump;
    bool canMove;
    bool isDirectionAssigned = false;
    public static PlayerMovement Instance;

    void Start()
    {
        GetComponent<HealthComponent>().Died += OnDeath; // subscribe
    }

    void OnDeath()
    {
        GetComponent<HealthComponent>().Died -= OnDeath; // unsubscribe
        body.bodyType = RigidbodyType2D.Static; // disables all movements
        enabled = false;
    }

    void Awake()
    {
        Instance = this;
        controls = new InputSystem_Actions();
        jumpAction = controls.Player.Jump;
        slideAction = controls.Player.Slide;
        dashAction = controls.Player.Dash;
        moveAction = controls.Player.Move;
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        // body.gravityScale = 0f; // can also be disabled in the editor
    }

    void Update()
    {
        jumpJustPressed = jumpJustPressed || jumpAction.WasPressedThisFrame();
        jumpJustReleased = jumpJustReleased || jumpAction.WasReleasedThisFrame();
        slideJustPressed = slideJustPressed || slideAction.WasPressedThisFrame();
        slideJustReleased = slideJustReleased || slideAction.WasReleasedThisFrame();
        dashJustPressed = dashJustPressed || dashAction.WasPressedThisFrame();
        HandleColloring();
    }

    void FixedUpdate()
    {
        isGrounded = true;
        UpdateJumpStates_Raycast();
        HandleHorizontalMovement();
        HandleVerticalMovement();
        DebugPrint();
    }

    void UpdateJumpStates_Raycast()
    {
        if (!Mathf.Approximately(body.linearVelocityY, 0f))
        {
            isGrounded = false;
            return;
        }

        Vector2 hitboxPosition = transform.position;
        hitboxPosition += hitbox.offset;
        Vector2 hitboxSize = hitbox.size;

        // 0.01f needed to avoid border collission with player hitbox
        hitboxPosition.y -= hitboxSize.y * 0.5f + 0.01f;
        hitboxPosition.x -= hitboxSize.x / 2;

        float delta = hitboxSize.x / (raycastAmount - 1);
        for (int i = 0; i < raycastAmount; i++)
        {
            isGrounded = Physics2D.Raycast(hitboxPosition, Vector2.down, checkSize);
            if (drawDebugRays)
            {
                Debug.DrawRay(hitboxPosition, Vector2.down, Color.red);
            }
            if (isGrounded) break;
            hitboxPosition.x += delta;
        }
    }

    void HandleVerticalMovement(){
        if (!(isGrounded || airTime<=coyoteFrames) && slideJustPressed)
        {
            body.linearVelocityY = slamForce;
            jumpsLeft = 0;
            slideJustPressed = false;
            canPowerJump = true;
        }
        if (isGrounded){
            jumpsLeft = doubleJumpCount;
        }
        if (isGrounded || airTime<=coyoteFrames || jumpsLeft>0)
        {
            if(canPowerJump)
            {
                powerJumpTime = powerJumpDelay;
                canPowerJump = false;
            }
            if (jumpJustPressed)
            {
                if(powerJumpTime>0)
                {
                    if(Mathf.Abs(body.linearVelocityX)>defaultSpeed){
                        body.linearVelocityX*=1.3f;
                    }
                    powerJumpTime=0;
                    body.linearVelocityY = jumpForce*1.3f;
                    jumpJustPressed = false;
                }
                else
                {
                    if(Mathf.Abs(body.linearVelocityX)>defaultSpeed){
                        body.linearVelocityX*=1.3f;
                    }
                    body.linearVelocityY = jumpForce;
                    jumpJustPressed = false;
                }
                jumpsLeft--;
            }
        }


        if(powerJumpTime>=0){powerJumpTime--;}//else{canPowerJump=false;}
        if(airTime<=coyoteFrames+1){airTime++;}
        if(isGrounded){
            airTime=0;
        }
        if(jumpJustReleased){jumpJustPressed=false;}
        jumpJustReleased = false;
    }

    void HandleHorizontalMovement(){
        float dir = 0;
        if(canMove){
            dir = (Vector2.Normalize(moveAction.ReadValue<Vector2>())).x;
        }
        float mov = dir * movementSpeed;
        canMove = dashTime<=0;

        if(Mathf.Abs(body.linearVelocityX)>defaultSpeed){
            if(isGrounded){
                body.linearVelocityX*=groundFriction;
            }else{
                body.linearVelocityX*=airFriction;
            }

        }

        if(Mathf.Abs(body.linearVelocityX)<0.001){
            body.linearVelocityX=0;
        }

        if (slideJustReleased)
        {
            slideJustReleased = false;
            slideJustPressed = false;
            isDirectionAssigned = false;
            dashJustPressed = false;
        }
        if (slideJustPressed || dashJustPressed)
        {
            if (!isDirectionAssigned)
            {
                slideDirection = dir;
                isDirectionAssigned = true;
            }
            if (slideJustPressed){
                body.linearVelocityX = slideDirection * slideSpeed;
            }
            else if(dashJustPressed){
                body.linearVelocityX = slideDirection * dashForce;
                dashTime = dashFrames;
                slideJustReleased = true;
            }
        }
        else
        {
            if(Mathf.Abs(body.linearVelocityX)<=movementSpeed){
                body.linearVelocityX = mov;
            }
            else{
                // if ((body.linearVelocityX>0 && dir<0)||(body.linearVelocityX<0 && dir>0)){
                //     body.linearVelocityX+=mov;
                // }
                // else if((body.linearVelocityX>0 && dir>0) || (body.linearVelocityX<0 && dir<0)){
                //     body.linearVelocityX-=mov;
                // }
            }
        }
        if(dashTime>=0){dashTime--;}
    }

    void HandleColloring(){
        sprite.color = new Color(255,255,255);
        if (slideJustPressed){
            sprite.color = new Color(255,0,0);
        }
        if(powerJumpTime>0){
            sprite.color = new Color(0,0,255);
        }
        //sprite.color = sprite.color * new Color(0.5,,0.5);
    }

    void DebugPrint(){
        Debug.Log(jumpJustPressed);
        //Debug.Log(slideJustPressed);
        //Debug.Log(slideJustReleased);
        //Debug.Log(canPowerJump);
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void OnDestroy()
    {
        controls.Dispose();
    }
}
