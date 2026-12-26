using System;
using System.Collections;
using System.Collections.Generic;
using Unity.InferenceEngine;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;


public class BoatEnemy : MonoBehaviour
{
    private bool healthLoaded = false;
    [SerializeField] private string enemyID;

public string EnemyID => enemyID;
public bool IsDead { get; private set; }
    public float health;
    [SerializeField] private float startingHealth = 25;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float deceleration;
    private float currentSpeed = 0f;
    private float rotationSpeed = 50;
    [SerializeField] private float movingRotationSpeed;
    [SerializeField] private float stoppedRotationSpeed;

    [SerializeField] private SpriteRenderer boatSprite;

    public bool sail = false;
    private Rigidbody2D boat;
    private Transform boatTransform;

    public float lookAheadRange;
    public LayerMask island;

    [SerializeField] private float reloadTime = 2f;
    private float nextShot = 0;
    public GameObject cannonball;
    public Sprite[] boatAngles;
    public Sprite[] sailUp;

    private int index = 0;

    [SerializeField] private float knockback;
    [SerializeField] private bool collided = false;

    [SerializeField] private bool landAhead = false;

    public Transform player;
    [SerializeField] private bool playerInRange = false;
    [SerializeField] private bool cannonInRange = false;
    [SerializeField] private bool rammingInRange = false;
    [SerializeField] private float detectionRange;
    [SerializeField] private float cannonRange;
    [SerializeField] private float rammingRange;


    private int highDegL;
    private int highDegR;

    void Start()
    {
        boat = GetComponent<Rigidbody2D>();
        boatTransform = GetComponent<Transform>();

        boatAngles = Resources.LoadAll<Sprite>("SailDown");
        sailUp = Resources.LoadAll<Sprite>("SailUp");
        if (!healthLoaded)
{
    health = startingHealth;
}

    }

    void Update()
    {
       if (health <= 0 && !IsDead)
{
    IsDead = true;

    if (SaveController.Instance != null)
        SaveController.Instance.SaveGame();

    if (player != null)
    {
        BoatMovement boatMovement =
            player.GetComponent<BoatMovement>();

        if (boatMovement != null)
            boatMovement.sequence++;
    }

    Destroy(gameObject);
    return;
}
        
        rotationSpeed = movingRotationSpeed;
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up, lookAheadRange, island);
        RaycastHit2D hit2L = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, 2f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit4L = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, 4f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit6L = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, 6f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit8L = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, 8f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit10L = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, 10f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit12L = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, 12f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit2R = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, -2f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit4R = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, -4f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit6R = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, -6f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit8R = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, -8f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit10R = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, -10f) * transform.up), lookAheadRange, island);
        RaycastHit2D hit12R = Physics2D.Raycast(transform.position, (Quaternion.Euler(0, 0, -12f) * transform.up), lookAheadRange, island);

        highDegL = 0;
        highDegR = 0;

        if(hit2L.collider != null)
        {
            highDegL = 5;
        }
        if (hit4L.collider != null)
        {
            highDegL = 10;
        }
        if (hit6L.collider != null)
        {
            highDegL = 15;
        }
        if (hit8L.collider != null)
        {
            highDegL = 20;
        }
        if (hit10L.collider != null)
        {
            highDegL = 25;
        }
        if (hit12L.collider != null)
        {
            highDegL = 30;
        }

        if (hit2R.collider != null)
        {
            highDegR = 5;
        }
        if (hit4R.collider != null)
        {
            highDegR = 10;
        }
        if (hit6R.collider != null)
        {
            highDegR = 15;
        }
        if (hit8R.collider != null)
        {
            highDegR = 20;
        }
        if (hit10R.collider != null)
        {
            highDegR = 25;
        }
        if (hit12R.collider != null)
        {
            highDegL = 30;
        }



        if (hit.collider == null && hit2L.collider == null && hit2R.collider == null)
        {
            landAhead = false;
        }
        else
        {
            landAhead = true;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance < detectionRange)
        {
            playerInRange = true;
        }
        else
        {
            playerInRange= false;
        }

        if(distance < cannonRange)
        {
            cannonInRange = true;
        }
        else
        {
            cannonInRange = false;
        }

        if(distance < rammingRange)
        {
            rammingInRange = true;
        }
        else
        {
            rammingInRange = false; 
        }
        
        
        

       

        index = Mathf.FloorToInt(Mathf.Repeat(boat.rotation, 360f));
        if (index == 360)
        {
            index = 0;
        }

        if (sail)
        {
            boatSprite.sprite = boatAngles[index];
        }
        else
        {
            boatSprite.sprite = sailUp[index];
        }

    }

    void FixedUpdate()
    {
        if (collided == false)
        {



            if (landAhead == true)
            {
                currentSpeed = maxSpeed / 4;
                
                if(highDegL > highDegR)
                {
                    boat.MoveRotation(boat.rotation - rotationSpeed * 2 * Time.deltaTime);
                }
                else
                {
                    boat.MoveRotation(boat.rotation + rotationSpeed * 2 * Time.deltaTime);
                }
            }
            else if (rammingInRange)
            {
                Vector2 toPlayer = (player.position - transform.position).normalized;
                float angle = Vector2.SignedAngle(transform.up, toPlayer);
                currentSpeed = maxSpeed;
                if (angle > 0)
                {
                    boat.MoveRotation(boat.rotation + rotationSpeed * Time.deltaTime);
                }
                else
                {
                    boat.MoveRotation(boat.rotation - rotationSpeed * Time.deltaTime);
                }
            }
            else if (cannonInRange) 
            {
                Vector2 toPlayer = (player.position - transform.position).normalized;
                float angle = Vector2.SignedAngle(transform.right, toPlayer);
                currentSpeed = maxSpeed;
                if (angle > 10)
                {
                    boat.MoveRotation(boat.rotation + rotationSpeed * Time.deltaTime);
                }
                else if(angle < -10)
                {
                    boat.MoveRotation(boat.rotation - rotationSpeed * Time.deltaTime);
                }
                else
                {
                    int randomNumber = UnityEngine.Random.Range(0, 2);
                    if(randomNumber == 0)
                    {
                        boat.MoveRotation(boat.rotation + rotationSpeed * Time.deltaTime);
                    }
                    else
                    {
                        boat.MoveRotation(boat.rotation - rotationSpeed * Time.deltaTime);
                    }

                }
                if(-5 < angle && angle < 5 && Time.time >= nextShot)
                {
                    nextShot = Time.time + reloadTime;
                    Instantiate(cannonball, boatTransform.position, boatTransform.rotation);
                }
            }
            else if (playerInRange)
            {
                Vector2 toPlayer = (player.position - transform.position).normalized;
                float angle = Vector2.SignedAngle(transform.up, toPlayer);
                currentSpeed = maxSpeed;
                if (angle > 0)
                {
                    boat.MoveRotation(boat.rotation + rotationSpeed * Time.deltaTime);
                }
                else
                {
                    boat.MoveRotation(boat.rotation - rotationSpeed * Time.deltaTime);
                }
            }
            else
            {
                currentSpeed = maxSpeed;
                boat.MoveRotation(boat.rotation - rotationSpeed / 4 * Time.deltaTime); //gotta code in a idle patrol behavior
            }

            boat.linearVelocity = transform.up * currentSpeed;




        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collided = true;
            sail = false;
            StartCoroutine(ChangeAfterDelay());
            boat.angularVelocity = 0f;
            boat.linearVelocity = Vector2.zero;
            boat.AddForce(collision.GetContact(0).normal * knockback, ForceMode2D.Impulse);
            health -= 15;
            

        }
    }

    IEnumerator ChangeAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        collided = false;
        sail = true;

    }

public void RestoreHealth(float savedHealth)
{
    health = Mathf.Clamp(savedHealth, 0f, startingHealth);
    healthLoaded = true;
    IsDead = false;
}

public void RestoreDeadState()
{
    IsDead = true;
    Destroy(gameObject);
}

}