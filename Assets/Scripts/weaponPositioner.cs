using UnityEngine;
using UnityEngine.InputSystem;

public class weaponPositioner : MonoBehaviour
{
    [SerializeField] GameObject weapon;
    [SerializeField] float radius = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        //Time.timeScale = 0.1f;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate() {
        // get mouse position on screen, but it may differ in the world
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();

        // get mouse position in the world coordinates
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreenPos.x, mouseScreenPos.y, Camera.main.nearClipPlane)
        );
        Vector2 rot = Vector2.Normalize(mouseWorldPos - transform.position);
        float deg = (Mathf.Atan(rot.y/rot.x)*180)/Mathf.PI;
        weapon.transform.localPosition = rot*radius;
        // weapon.transform.localRotation = Quaternion.LookRotation(rot, Vector2.up);
        // weapon.transform.rotation = Quaternion.LookRotation(new Vector3(0,0,weapon.transform.rotation.z));
        Debug.Log(deg);
        weapon.transform.rotation = Quaternion.Euler(0, 0,deg);
    }
}
