using UnityEngine;

public class ScarePlayerController : MonoBehaviour
{
    Rigidbody rb;
    GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        rb.MoveRotation(LookAtY(player.transform));
    }

    private Quaternion LookAtY(Transform other)
    {
        Vector3 rotation = Quaternion.LookRotation(player.transform.position - transform.position).eulerAngles;
        rotation.x = 0;
        rotation.z = 0;
        return Quaternion.Lerp(transform.rotation, Quaternion.Euler(rotation), 14 * Time.deltaTime);
    }
}
