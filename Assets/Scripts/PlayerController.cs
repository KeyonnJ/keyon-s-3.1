using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
   // Output output;
    AudioClip jumpClip;
    AudioSource audioSource;
    public bool gameOver = false;
    //declare a variable to control gravity within the game
    public float gravityModifier;
    //players health
    public int Health = 3;
    /* make a private rigidbody variable to use the 
    components of rigidbody throughout the code */
    Rigidbody playerRB;
    //make a variable to use throughout your project
    public float horizontalInput;
    public float Jump = 5.5f;
    public float Speed = 10.0f; 
    //identify your player throughout different scripts
    public GameObject player;
    public bool Grounded;

    Animator playerAnim;
    // Start is called before the first frame update
    void Start()
    {
        //update the scenes gravity
       // Physics.gravity = gravityModifier;
        //gets the information of the rigidbody form unity.
        playerRB = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        //output = GetComponent<Output>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Grounded == false)
        {
            playerRB.AddForce(Vector3.down * 0.02f, ForceMode.Impulse);

        }
       horizontalInput = Input.GetAxis("Horizontal");
       transform.Translate(Vector3.forward * Time.deltaTime * Speed * horizontalInput);
       
       //if player is touching the ground, allow them to jump
       if(Grounded == true)
       { 
        if(Input.GetKeyDown(KeyCode.Space) && gameOver == false)
        {
            /*allows the player to jump based on 
            the amount of force added(the 10.0 being multiplied)
            and which direction force is being applied
            */
            playerRB.AddForce(Vector3.up * 10.0f, ForceMode.Impulse);
            
            //if player isnt grounded, turn 'grounded' false and restrict code from playing
            Grounded = false;
            
        }
        if(Input.GetKeyDown(KeyCode.Space) && Grounded == false)
        {
            audioSource.PlayOneShot(jumpClip);
        }
       }
        
        
    }

    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.CompareTag("Ground"))
        {
            Grounded = true;
        }
        if(other.gameObject.CompareTag("Obstacle"))
        {
            gameOver = true;
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            Debug.Log("Game over!");
        }
                
    }
}

