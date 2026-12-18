using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);
    }
}
