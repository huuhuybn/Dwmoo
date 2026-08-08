using Fusion;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    private float speed = 15f;
    public NetworkObject Bullet;
    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority)
         return;
        float horizontal = Input.GetAxis("Horizontal");
        Vector3 movement = Vector3.right * horizontal * speed * Time.deltaTime;
        transform.position += movement;
        if (Input.GetKey(KeyCode.Space))
        {
            Runner.Spawn(Bullet, 
                transform.position,
                Quaternion.identity);
        }
    }
}
