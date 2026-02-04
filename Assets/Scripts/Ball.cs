using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class Ball : MonoBehaviour
{
    public GameObject gameOverTextObject;
    public TextMeshProUGUI pOneCountText;
    public TextMeshProUGUI pTwoCountText;
    public int pOneScore = 0;
    public int pTwoScore = 0;
    public float multiplier = 1f;
    public float speed = 250f;
    public float maxAngle = 60f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverTextObject.SetActive(false);
        int random = Random.Range(0,2);
        if(random == 0)
        {
            //ball goes left
            Rigidbody rb = GetComponent<Rigidbody>();
            Vector3 movement = new Vector3(-speed,0,0);
            rb.AddForce(movement);
        }
        else
        {
            //ball goes to right
            Rigidbody rb = GetComponent<Rigidbody>();
            Vector3 movement = new Vector3(speed,0,0);
            rb.AddForce(movement);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Right Paddle"))
        {
            //Debug.Log("Paddle and Ball Collision!");
            Rigidbody rb = GetComponent<Rigidbody>();
            //calculate the collision distance from center of paddle
            Rigidbody paddle = collision.gameObject.GetComponent<Rigidbody>();
            float distanceFromCenter = (rb.position.z - paddle.position.z)/2.5f;
            if (distanceFromCenter > 0)
            {
                //Debug.Log("Top of Right hit!");
                //increase multiplier for faster velocity
                multiplier += 5f;
                //Calculate direction of rebound
                Vector3 left = Vector3.left;
                Quaternion rotation = Quaternion.Euler(0f,maxAngle*distanceFromCenter,0f);
                Vector3 rotatedVector = rotation * left;
                //change linear velocity of the ball to direction of rotated vector
                rb.linearVelocity = rotatedVector.normalized * multiplier;
            }
            else
            {
                //Debug.Log("Bottom of Right hit!");
                //increase multiplier for faster velocity
                multiplier += 5f;
                //Calculate direction of rebound
                Vector3 left = Vector3.left;
                Quaternion rotation = Quaternion.Euler(0f,maxAngle*distanceFromCenter,0f);
                Vector3 rotatedVector = rotation * left;
                //change linear velocity of the ball to direction of rotated vector
                rb.linearVelocity = rotatedVector.normalized * multiplier;
            }
        }
        if (collision.gameObject.CompareTag("Left Paddle"))
        {
            //Debug.Log("Paddle and Ball Collision!");
            Rigidbody rb = GetComponent<Rigidbody>();
            //calculate the collision distance from center of paddle
            Rigidbody paddle = collision.gameObject.GetComponent<Rigidbody>();
            float distanceFromCenter = (rb.position.z - paddle.position.z)/2.5f;
            if (distanceFromCenter > 0)
            {
                //Debug.Log("Top of Left hit!");
                //increase multiplier for faster velocity
                multiplier += 5f;
                //Calculate direction of rebound
                Vector3 right = Vector3.right;
                Quaternion rotation = Quaternion.Euler(0f,-maxAngle*distanceFromCenter,0f);
                Vector3 rotatedVector = rotation * right;
                //change linear velocity of the ball to direction of rotated vector
                rb.linearVelocity = rotatedVector.normalized * multiplier;
            }
            else
            {
                //Debug.Log("Bottom of Left hit!");
                //increase multiplier for faster velocity
                multiplier += 5f;
                //Calculate direction of rebound
                Vector3 right = Vector3.right;
                Quaternion rotation = Quaternion.Euler(0f,-maxAngle*distanceFromCenter,0f);
                Vector3 rotatedVector = rotation * right;
                //change linear velocity of the ball to direction of rotated vector
                rb.linearVelocity = rotatedVector.normalized * multiplier;
            }
        }

        if (collision.gameObject.CompareTag("North Wall") || collision.gameObject.CompareTag("South Wall")){
            Rigidbody rb = GetComponent<Rigidbody>();
            Vector3 velocity = rb.linearVelocity;
            float currentSpeed = velocity.magnitude;
            velocity.z = velocity.z * -1f;
            rb.linearVelocity = velocity.normalized * currentSpeed;
        }
    }

    void OnTriggerEnter(Collider other)
    {   
        multiplier = 1f;
        Rigidbody rb = GetComponent<Rigidbody>();
        //reset velocity and position
        rb.linearVelocity = Vector3.zero;
        rb.MovePosition(new Vector3(0f,0f,0f));
        if (other.gameObject.CompareTag("West Wall"))
        {
            //ball goes left
            Vector3 movement = new Vector3(-speed,0,0);
            rb.AddForce(movement);
            pTwoScore += 1;
            pTwoCountText.text = pTwoScore.ToString();
            Debug.Log($"Right Paddle scored. Current Score: {pOneScore} - {pTwoScore}");
            if (pTwoScore >= 11)
            {
                gameObject.SetActive(false);
                gameOverTextObject.SetActive(true);
                gameOverTextObject.GetComponent<TextMeshProUGUI>().text = "Game Over\nRight Paddle Wins!";
                Debug.Log("Game Over\nRight Paddle Wins!");
                pOneScore = 0;
                pOneCountText.text = pOneScore.ToString();
                pTwoScore = 0;
                pTwoCountText.text = pTwoScore.ToString();
            }

        }
        else
        {
            //ball goes to right
            Vector3 movement = new Vector3(speed,0,0);
            rb.AddForce(movement);
            pOneScore += 1;
            pOneCountText.text = pOneScore.ToString();
            Debug.Log($"Left Paddle scored. Current Score: {pOneScore} - {pTwoScore}");
            if (pOneScore >= 11)
            {
                gameObject.SetActive(false);
                gameOverTextObject.SetActive(true);
                gameOverTextObject.GetComponent<TextMeshProUGUI>().text = "Game Over\nLeft Paddle Wins!";
                Debug.Log("Game Over\nLeft Paddle Wins!");
                pOneScore = 0;
                pOneCountText.text = pOneScore.ToString();
                pTwoScore = 0;
                pTwoCountText.text = pTwoScore.ToString();
            }
        }
    }
}
