using System;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector3 = UnityEngine.Vector3;
public class Paddle : MonoBehaviour
{
    public float paddleSpeed = 15.0f;
    public float maxZ = 6f;
    public float direction;
    public TextMeshProUGUI pOneCountText;
    public TextMeshProUGUI pTwoCountText;

    public GameObject cylinderPU;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    // Update is called once per frame, recording input here
    void Update()
    {
        int pOneScore = int.Parse(pOneCountText.text);
        int pTwoScore = int.Parse(pTwoCountText.text);
        direction = 0;
        Rigidbody rb = GetComponent<Rigidbody>();
        //left paddle
        if (rb.position.x < 0)
        {
            //Compare Score and Update Speed
            if(pOneScore < pTwoScore)
            {
                paddleSpeed = 30.0f;
            }
            else
            {
                paddleSpeed= 15.0f;
            }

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
            //Compare Score and Update Speed
            if(pOneScore > pTwoScore)
            {
                paddleSpeed = 30.0f;
            }
            else
            {
                paddleSpeed= 15.0f;
            }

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
