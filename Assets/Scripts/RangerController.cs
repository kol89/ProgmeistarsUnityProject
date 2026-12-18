using UnityEngine;

public class RangerController : MonoBehaviour
{
    [SerializeField] float checkSize = 0.02f;
    [SerializeField] int dmg = 3;
    [SerializeField] int raycastAmount = 5;
    [SerializeField] bool drawDebugRays = true;
    [SerializeField] float speed = 5f;
    [SerializeField] float sightDistance = 20f;
    [SerializeField] float scareDistance = 9f;
    [SerializeField] float panicDistance = 3f;
    [SerializeField] float factorOfTerror = 1.3f;
    [SerializeField] float jumpForce = 10f;
    [SerializeField] int attackFrames = 10;
    [SerializeField] int frameSkipAmount = 10;
    int fram;
    float distance;
    float defaultSpeed;
    Color defaultColor;
    //int defaultSpeed;
    float defaultJumpForce;
    GameObject target;
    Vector2 direction;
    bool isGrounded;
    bool isPanicking;
    //bool isAgressive;
    BoxCollider2D hitbox;
    Rigidbody2D body;
    SpriteRenderer sprite;
    int attackDelay = 0;

    void Start()
    {
        GetComponent<HealthComponent>().Died += OnDeath; // subscribe
    }

    void OnDeath()
    {
        Destroy(gameObject);
        //GetComponent<HealthComponent>().Died -= OnDeath; // unsubscribe
        //body.bodyType = RigidbodyType2D.Static; // disables all movements
        //enabled = false;
    }


    void Awake()
    {
        transform.position = new Vector2(Random.Range(-1f,1f),Random.Range(-1f,1f));
        fram = frameSkipAmount + Random.Range(-2,2);
        attackFrames/=frameSkipAmount;
        defaultJumpForce = jumpForce;
        defaultSpeed = speed;
        target = GameObject.FindWithTag("Player");
        hitbox = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        defaultColor = sprite.color;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void DebugPrint()
    {
        Debug.Log("-ChasserController- " + gameObject);
        Debug.Log($">>>body.linearVelocityY = {body.linearVelocityY}");
        Debug.Log($">>>body.linearVelocityX = {body.linearVelocityX}");
        Debug.Log($">>>isGrounded = {isGrounded}");
        Debug.Log($">>>attackDelay = {attackDelay}");
        Debug.ClearDeveloperConsole();
    }

    void FixedUpdate()
    {
        fram--;
        if (fram>0) {
            return;
        }
        distance = (target.transform.position - transform.position).magnitude;
        isPanicking = distance<=panicDistance;
        fram = frameSkipAmount;
        isGrounded = true;
        direction = Vector2.Normalize(target.transform.position - transform.position);
        DebugPrint();
        UpdateJumpStates_Raycast();
        //UpdateJumpStates_Collider();
        if(attackDelay<=0){
            //HandleDashing();
            HandleVerticalMovement();
            HandleHorizontalMovement();
        }else{
            attackDelay--;
            body.linearVelocityX/=1.2f;
        }
        HandleColloring();
    }

    void HandleHorizontalMovement()
    {
        if(isPanicking){
            speed=defaultSpeed*factorOfTerror;
        }
        if (distance<scareDistance)
        {
            body.linearVelocity = new Vector2(-(direction.x + 0.001f) * speed,body.linearVelocity.y);
        }
        else
        {
            if((target.transform.position - transform.position).magnitude>sightDistance)
            {
                body.linearVelocity = new Vector2((direction.x + 0.001f) * speed,body.linearVelocity.y);
            }
            else
            {
                body.linearVelocity = new Vector2(0.001f, body.linearVelocity.y);
            }
        }
        Debug.Log(target.transform.position.x);
    }

    void HandleVerticalMovement()
    {
        if(isGrounded && (Mathf.Abs(body.linearVelocityX)<0.001f) || isPanicking)
        {
            body.linearVelocityY = jumpForce;
            isGrounded = false;
        }
        Debug.Log(jumpForce);
    }

    void UpdateJumpStates_Raycast()
    {
        //isGrounded = true;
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

    void UpdateJumpStates_Collider()
    {
        if (!Mathf.Approximately(body.linearVelocityY, 0f))
        {
            //Debug.Log("FUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUCK!!!!!!!!!!!!!!!!!!");
            isGrounded = false;
            return;
        }

        Vector2 hitboxPosition = transform.position;
        hitboxPosition += hitbox.offset;
        Vector2 hitboxSize = hitbox.size;

        // 0.01f needed to avoid border collission with player hitbox
        hitboxPosition.y -= hitboxSize.y * (0.5f + checkSize / 2) + 0.01f;
        hitboxSize.y = hitboxSize.y * checkSize;
        isGrounded = Physics2D.OverlapBox(hitboxPosition, hitboxSize, 0f) != null;

        if (drawDebugRays)
        {
            hitboxPosition.y += checkSize / 2;
            hitboxPosition.x -= hitboxSize.x / 2;
            Debug.DrawRay(hitboxPosition, Vector2.down, Color.red);
            hitboxPosition.x += hitboxSize.x;
            Debug.DrawRay(hitboxPosition, Vector2.down, Color.red);
        }
    }

    // void OnCollisionEnter2D(Collision2D collision)
    // {
    //     //Debug.Log("AAAAAAAAAAAAAAAAAAAAAAAA");
    //     if(!(attackDelay>0)){
    //         GameObject obj = collision.gameObject;
    //         HealthComponent health = obj.GetComponent<HealthComponent>();
    //         if (health){
    //             PlayerMovement test = obj.GetComponent<PlayerMovement>();
    //             if (test){
    //                 body.linearVelocity = new Vector2(-(direction.x + 0.001f) * speed*bounceForceMultiplier,body.linearVelocity.y);
    //                 attackDelay = attackFrames;
    //                 speed = Random.Range(3f, 10f);
    //             }
    //             health.TakeDamage(dmg);
    //         }
    //         //Destroy(gameObject); // despawn self
    //     }
    // }

    void HandleColloring()
    {
        if(attackDelay > 0){
            sprite.color = defaultColor*0.6f;
        }else{
            sprite.color = defaultColor;
        }
    }
}
