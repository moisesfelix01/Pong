using System.Numerics;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector3 = UnityEngine.Vector3;
public class Paddle : MonoBehaviour
{
    public float paddleSpeed = 2f;
    public float maxZ = 6f;
    public float direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame, recording input here
    void Update()
    {
        direction = 0;
        Rigidbody rb = GetComponent<Rigidbody>();
        //left paddle
        if (rb.position.x < 0)
        {
            //record direction
            if (Keyboard.current.wKey.isPressed)
            {
                direction += 1f;
            }
            if (Keyboard.current.sKey.isPressed)
            {
                direction -= 1f;
            }
        }
        //right paddle
        else
        {
            //record direction
            if (Keyboard.current.upArrowKey.isPressed)
            {
                direction += 1f;
            }
            if (Keyboard.current.downArrowKey.isPressed)
            {
                direction -= 1f;
            }    
        }
    }

    //updates physics/position of paddle
    void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 position = rb.position;
        //updates the z position of the paddles with a max limit of 6 above and below
        position.z = Mathf.Clamp(position.z + direction * paddleSpeed * Time.fixedDeltaTime, -maxZ, maxZ);
        rb.MovePosition(position);
    }


}
