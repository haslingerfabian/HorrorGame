using UnityEngine;
using System.Collections;
using GeekGame.Input;

public class CubeControl : MonoBehaviour
{

    public float speed = .1f;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(JoystickMove.instance.horizontal, 0f, JoystickMove.instance.vertical) * speed * Time.deltaTime);


        transform.LookAt(transform.position + new Vector3(JoystickRotate.instance.horizontal, 0f, JoystickRotate.instance.vertical));

        if (JoystickFire.instance.Fire)
        {
            Debug.Log("fire");
        }
    }
}
