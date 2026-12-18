using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [SerializeField] GameObject playerBulletPrefab;
    [SerializeField] string starterWeapon;
    [SerializeField] bool attackAutomatically = false;
    int reloadTimer;
    string weaponUsing;
    Transform transf;
    InputSystem_Actions controls;
    InputAction attackAction;
    Vector3 mouseScreenPos;
    Vector3 mouseWorldPos;
    bool attackQueued = false;
    bool attackReleased = false;

    void Start()
    {
        //GetComponent<HealthComponent>().Died += OnDeath; // subscribe
    }

    void OnDeath()
    {
        GetComponent<HealthComponent>().Died -= OnDeath; // unsubscribe
        enabled = false;
    }

    void Awake()
    {
        if (starterWeapon != ""){
            weaponUsing = starterWeapon;
        }
        transf = GetComponent<Transform>();
        controls = new InputSystem_Actions();
        attackAction = controls.Player.Attack;
    }

    void Update()
    {
        attackQueued = attackQueued || attackAction.WasPressedThisFrame();
        attackReleased = attackReleased || attackAction.WasReleasedThisFrame();
    }

    void FixedUpdate()
    {
        reloadTimer--;
        if ((!attackQueued && !attackAutomatically) || reloadTimer>0) return;
        if(attackReleased){
            attackQueued = false;
            attackReleased = false;
            return;
        }
        switch(weaponUsing){
            case "pistol":
                PistolBehavior();
                break;
            default:
                Debug.Log("No weapon detected!");
                break;
        }
    }

    void PistolBehavior()
    {
        reloadTimer=2;
        GameObject obj = Instantiate(playerBulletPrefab, transform.position, transform.rotation);
        PlayerBulletBehavior script = obj.GetComponent<PlayerBulletBehavior>();
        if (script == null) return;
        UpdateMousePos();
        // get mouse position relative to current object
        script.dir = Vector2.Normalize(mouseWorldPos - transform.position);
    }

    void UpdateMousePos(){
        // get mouse position on screen, but it may differ in the world
        mouseScreenPos = Mouse.current.position.ReadValue();
        // get mouse position in the world coordinates
        mouseWorldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreenPos.x, mouseScreenPos.y, Camera.main.nearClipPlane)
        );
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
