using UnityEngine;

public class PlayerBulletBehavior : MonoBehaviour
{
    [SerializeField] public int dmg = 1;
    [SerializeField] public float speed = 20f;
    public Vector2 dir = Vector2.right; // will be set on creation by playerz
    int c = 0;
    // Awake will run too quickly, thus causing
    // Caller to miss the chance to set dir to required value
    void Awake(){

    }
    void Start()
    {
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        dir = Vector2.Normalize(dir);
        body.linearVelocity = dir * speed;
    }

    private void FixedUpdate() {
        c++;
        if(c>=125){
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //Debug.Log("AAAAAAAAAAAAAAAAAAAAAAAA");
        GameObject obj = collision.gameObject;
        HealthComponent health = obj.GetComponent<HealthComponent>();
        if (health) health.TakeDamage(dmg);
        Destroy(gameObject); // despawn self
    }
}
