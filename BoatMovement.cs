using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.InferenceEngine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.SceneManagement;

public class BoatMovement : MonoBehaviour
{
    private bool healthLoaded = false;
    public float health;
    private bool isDead = false;
    [SerializeField] private float startingHealth = 100;

    [SerializeField] private float maxSpeed;
    [SerializeField] private float deceleration;
    private float currentSpeed = 0f;
    private float rotationSpeed = 50;
    [SerializeField] private float movingRotationSpeed;
    [SerializeField] private float stoppedRotationSpeed;
    [SerializeField] private Transform boatCamera;

    [SerializeField] private SpriteRenderer boatSprite;

    [SerializeField] private GameObject healthbar;

    public bool sail = false;
    private Rigidbody2D boat;
    private Transform boatTransform;

    [SerializeField] private float reloadTime = 200;
    private float nextShot = 0;
    public GameObject cannonball;
    public Sprite[] boatAngles;
    public Sprite[] sailUp;

    private int index = 0;

    private bool canSail = false;

    private bool canShoot = false;
    public int sequence = 0;

    [SerializeField] private float knockback;
    [SerializeField] private bool collided = false;

    [SerializeField] private TextMeshProUGUI directions;

    public GameObject enemy1;
    public GameObject enemy2;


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
        if (health <= 0 && !isDead)
{
    Die();
    return;
}
        healthbar.GetComponent<TextMeshProUGUI>().text = "Health: " + health;
        
        if(Keyboard.current.tKey.wasPressedThisFrame)
        {
            if(sequence == 0)
            {
                canSail = true;
                directions.text = "Press R to raise and lower sail (Press T to continue)";
                sequence++;
            }
            else if(sequence == 1)
            {
                canShoot = true;
                directions.text = "Press SPACE to shoot cannonballs (Press T to continue)";
                sequence++;
            }
            else if(sequence == 2)
            {
                directions.text = "OH NO! Two enemies boats approach (Press T to continue)";
                sequence++;
            }
            else if(sequence == 3)
            {
                directions.text = "";
                enemy1.SetActive(true);
                enemy2.SetActive(true);
                sequence++;
            }
        }
        if(sequence == 6)
        {
            directions.text = "You did it! Travel to the dock to go back to the island";
            sequence++;
        }
        
        if (canSail && Keyboard.current.rKey.wasPressedThisFrame && collided == false)
        {
            if (sail == true)
            {
                sail = false;
                rotationSpeed = stoppedRotationSpeed;
            }
            else
            {
                sail = true;
                rotationSpeed = movingRotationSpeed;
            }
        }

        if(canShoot && Keyboard.current.spaceKey.wasPressedThisFrame & Time.time >= nextShot)
        {
            nextShot = Time.time + reloadTime;
            Instantiate(cannonball, boatTransform.position, boatTransform.rotation);
            
            
        }

        index = Mathf.FloorToInt(Mathf.Repeat(boat.rotation, 360f));
        if(index == 360)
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
        boat.angularVelocity = 0;
        if (sail == true && collided == false)
        {
            currentSpeed = maxSpeed;
            boat.linearVelocity = transform.up * currentSpeed;
            boatCamera.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (sail == false && collided == false)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.deltaTime);
            boat.linearVelocity = transform.up * currentSpeed;
            boatCamera.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (collided == true)
        {
            currentSpeed = 0f;
            float shake = UnityEngine.Random.Range(-4f, 4f);
            boatCamera.rotation = Quaternion.Euler(0, 0, shake);
        }



        if(Keyboard.current.dKey.isPressed && collided == false)
        {
            boat.MoveRotation(boat.rotation - rotationSpeed * Time.deltaTime);
        }

        if (Keyboard.current.aKey.isPressed && collided == false)
        {
            boat.MoveRotation(boat.rotation + rotationSpeed * Time.deltaTime);
        }


    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Enemy"))
        {
            collided = true;
            sail = false;
            StartCoroutine(ChangeAfterDelay());
            boat.angularVelocity = 0f;
            boat.linearVelocity = Vector2.zero;
            boat.AddForce(collision.GetContact(0).normal * knockback, ForceMode2D.Impulse);
            health -= 10;

        }
    }

    IEnumerator ChangeAfterDelay()
    {
        yield return new WaitForSeconds(0.25f);

        collided = false; 

    }
    public void SetLoadedHealth(float savedHealth)
{
    health = Mathf.Clamp(savedHealth, 0f, startingHealth);
    healthLoaded = true;
}
public void RestoreTutorialProgress(int savedSequence)
{
    sequence = savedSequence;

    // Restore the controls unlocked by the tutorial
    canSail = sequence >= 1;
    canShoot = sequence >= 2;

    // Restore the correct tutorial message
    if (sequence == 1)
    {
        directions.text =
            "Press R to raise and lower sail (Press T to continue)";
    }
    else if (sequence == 2)
    {
        directions.text =
            "Press SPACE to shoot cannonballs (Press T to continue)";
    }
    else if (sequence == 3)
    {
        directions.text =
            "OH NO! Two enemies boats approach (Press T to continue)";
    }
    else if (sequence >= 4 && sequence < 7)
    {
        directions.text = "";
    }
    else if (sequence >= 7)
    {
        directions.text =
            "You did it! Travel to the dock to go back to the island";
    }

    // Only activate the enemy boats if the tutorial has reached that stage
    if (sequence >= 4)
    {
        if (enemy1 != null)
            enemy1.SetActive(true);

        if (enemy2 != null)
            enemy2.SetActive(true);
    }
}
private void Die()
{
    if (isDead)
        return;

    isDead = true;
    SaveController.Instance.showDeathScreen = true;

    // Find the save controller
    SaveController saveController = SaveController.Instance;

    // Delete the current save slot
    if (saveController != null)
    {
        int slotToDelete = saveController.currentSlot;
        saveController.DeleteSlot(slotToDelete);
    }

    // Return to the Main Menu
    SceneManager.LoadScene("Main Menu");
}
}
