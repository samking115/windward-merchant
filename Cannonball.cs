using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cannonball : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float speed;
    [SerializeField] private float damage = 10;
    [SerializeField] private bool direction;
    private Rigidbody2D boat;
    public GameObject explosion;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 3f);
        Destroy(transform.parent.gameObject, 3f);
        rb = GetComponent<Rigidbody2D>();
        boat = GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>();
        if(direction)
        {
            //rb.linearVelocityY = boat.linearVelocityY;
            
            rb.linearVelocity = (transform.right * speed) + new Vector3(boat.linearVelocityX, boat.linearVelocityY, 0);
            

            
        }
        else
        {
            //rb.linearVelocityY = boat.linearVelocityY;
            rb.linearVelocity = (transform.right * -speed) + new Vector3(boat.linearVelocityX, boat.linearVelocityY, 0);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D hit = collision.GetContact(0);
        
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<BoatMovement>().health -= damage;
            GameObject explosion_ = Instantiate(explosion, hit.point, Quaternion.identity);
            explosion_.transform.SetParent(collision.transform);

        }
        else if(collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<BoatEnemy>().health -= damage;
            GameObject explosion_ = Instantiate(explosion, hit.point, Quaternion.identity);
            explosion_.transform.SetParent(collision.transform);
        }
        Destroy(gameObject);
        Destroy(transform.parent.gameObject);
    }
}
