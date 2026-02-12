using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;
using NUnit.Framework;
using UnityEditor.Callbacks;

public class Ball : MonoBehaviour
{
    public GameObject gameOverTextObject;
    public GameObject cylinderPrefab;
    public GameObject cubePrefab;
    public TextMeshProUGUI pOneCountText;
    public TextMeshProUGUI pTwoCountText;
    public int pOneScore = 0;
    public int pTwoScore = 0;
    public Vector3 baseSize;
    public float multiplier = 1f;
    public float speed = 250f;
    public float maxAngle = 60f;

    public int round = 0;

    //Audio
    public AudioClip topPaddleCollision;
    public AudioClip bottomPaddleCollision;
    //public AudioClip wallCollision;
    public AudioClip clapping;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        baseSize = pOneCountText.rectTransform.localScale;

    }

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
        float scale = Mathf.Lerp(1f - 0.15f, 1f + 0.15f, Mathf.PerlinNoise(0f, Time.time * 1.0f));
        pOneCountText.rectTransform.localScale = baseSize * scale;
        pTwoCountText.rectTransform.localScale = baseSize * scale;   
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Right Paddle"))
        {
            //Debug.Log("Paddle and Ball Collision!");
            Rigidbody rb = GetComponent<Rigidbody>();
            //calculate the collision distance from center of paddle, between a range of -1 to 1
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

                //Audio
                audioSource.PlayOneShot(topPaddleCollision);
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

                //Audio
                audioSource.PlayOneShot(bottomPaddleCollision);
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

                //Audio
                audioSource.PlayOneShot(topPaddleCollision);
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

                //Audio
                audioSource.PlayOneShot(bottomPaddleCollision);
            }
        }

        if (collision.gameObject.CompareTag("North Wall") || collision.gameObject.CompareTag("South Wall")){
            Rigidbody rb = GetComponent<Rigidbody>();
            Vector3 velocity = rb.linearVelocity;
            float currentSpeed = velocity.magnitude;
            velocity.z = velocity.z * -1f;
            rb.linearVelocity = velocity.normalized * currentSpeed;

            //Audio
            //audioSource.PlayOneShot(wallCollision);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        //Trigger with Cylinder Power Up - Reverse Direction
        if (other.gameObject.CompareTag("CylinderPU"))
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.linearVelocity = -rb.linearVelocity;
            Destroy(other.gameObject);
        }
        //Trigger with Cube Power Up - Double Current Velocity
        else if (other.gameObject.CompareTag("CubePU"))
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.linearVelocity = rb.linearVelocity * 2.0f;
            Destroy(other.gameObject);
        }
        //Trigger with Goal (West/East Wall)
        else
        {
            round++;
            multiplier = 1f;
            Rigidbody rb = GetComponent<Rigidbody>();
            //reset velocity and position
            rb.linearVelocity = Vector3.zero;
            rb.MovePosition(new Vector3(0f,0f,0f));

            //Audio
            audioSource.PlayOneShot(clapping);

            //Cylinder Power every 2 rounds
            if((round%2) == 0)
            {
                    int randomX = Random.Range(-15,16);
                    int randomZ = Random.Range(-6,7);
                    Vector3 newPosition = new Vector3(randomX, 0.0f, randomZ);
                    Transform cylinderInstance = Instantiate(cylinderPrefab).transform;
                    cylinderInstance.position = newPosition;
                
            }
            //Cube Power Up every 3 rounds
            if((round % 3) == 0)
            {
                    int randomX = Random.Range(-15,16);
                    int randomZ = Random.Range(-6,7);
                    Vector3 newPosition = new Vector3(randomX, 0.0f, randomZ);
                    Transform cubeInstance = Instantiate(cubePrefab).transform;
                    cubeInstance.position = newPosition;
            }


            if (other.gameObject.CompareTag("West Wall"))
            {
            //ball goes left
            Vector3 movement = new Vector3(-speed,0,0);
            rb.AddForce(movement);
            pTwoScore += 1;
            pTwoCountText.text = pTwoScore.ToString();
            //Changes color from white to gold as score reaches 11
            pTwoCountText.color = Color.Lerp(Color.white, new Color(1f, 0.84f, 0f, 1f), Mathf.InverseLerp(0f, 11f, pTwoScore));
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
            //Changes color from white to gold as score reaches 11
            pOneCountText.color = Color.Lerp(Color.white, new Color(1f, 0.84f, 0f, 1f), Mathf.InverseLerp(0f, 11f, pOneScore));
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
}
