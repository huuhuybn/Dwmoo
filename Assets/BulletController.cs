using Fusion;
using UnityEngine;

public class BulletController : NetworkBehaviour
{
    private float speed = 20f;
    public int direction = 1;

    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority)
            return;
        Vector3 movement = Vector3.right * direction * speed * Time.deltaTime;
        transform.position += movement;
    }
}
