// public class MovementTemplate : MonoBehaviour
// {
//     [SerializeField] float checkSize = 0.02f;
//     [SerializeField] int raycastAmount = 5;
//     [SerializeField] bool drawDebugRays = true;
//     [SerializeField] float movementSpeed = 9f;
//     [SerializeField] float defaultSpeed = 9f;
//     [SerializeField] float jumpForce = 15f;
//     [SerializeField] float groundFriction = -0.1f;
//     [SerializeField] float airFriction = -0.05f;
//     BoxCollider2D hitbox;
//     Rigidbody2D body;
//     bool isGrounded;

//     void MyAwake()
//     {
//         body = GetComponent<Rigidbody2D>();
//         hitbox = GetComponent<BoxCollider2D>();
//     }
//     void MyFixedUpdate(string GCmethod)
//     {
//         GCmethod = GCmethod.ToLower();
//         if (GCmethod == "raycast"){
//             UpdateJumpStates_Raycast();
//         }
//     }


//     UpdateJumpStates_Collider()
//     {
//         if (!Mathf.Approximately(body.linearVelocityY, 0f))
//         {
//             isGrounded = false;
//             return;
//         }

//         Vector2 hitboxPosition = transform.position;
//         hitboxPosition += hitbox.offset;
//         Vector2 hitboxSize = hitbox.size;

//         // 0.01f needed to avoid border collission with player hitbox
//         hitboxPosition.y -= hitboxSize.y * (0.5f + checkSize / 2) + 0.01f;
//         hitboxSize.y = hitboxSize.y * checkSize;
//         isGrounded = Physics2D.OverlapBox(hitboxPosition, hitboxSize, 0f) != null;

//         if (drawDebugRays)
//         {
//             hitboxPosition.y += checkSize / 2;
//             hitboxPosition.x -= hitboxSize.x / 2;
//             Debug.DrawRay(hitboxPosition, Vector2.down, Color.red);
//             hitboxPosition.x += hitboxSize.x;
//             Debug.DrawRay(hitboxPosition, Vector2.down, Color.red);
//         }
//     }

//     void UpdateJumpStates_Raycast()
//     {
//         if (!Mathf.Approximately(body.linearVelocityY, 0f))
//         {
//             isGrounded = false;
//             return;
//         }

//         Vector2 hitboxPosition = transform.position;
//         hitboxPosition += hitbox.offset;
//         Vector2 hitboxSize = hitbox.size;

//         // 0.01f needed to avoid border collission with player hitbox
//         hitboxPosition.y -= hitboxSize.y * 0.5f + 0.01f;
//         hitboxPosition.x -= hitboxSize.x / 2;

//         float delta = hitboxSize.x / (raycastAmount - 1);
//         for (int i = 0; i < raycastAmount; i++)
//         {
//             isGrounded = Physics2D.Raycast(hitboxPosition, Vector2.down, checkSize);
//             if (drawDebugRays)
//             {
//                 Debug.DrawRay(hitboxPosition, Vector2.down, Color.red);
//             }
//             if (isGrounded) break;
//             hitboxPosition.x += delta;
//         }
//     }

// }
