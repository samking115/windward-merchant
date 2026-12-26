using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        float x = 0f;
        float y = 0f;

        // Check if keyboard is connected to prevent errors
        if (Keyboard.current != null)
        {
            // Horizontal movement: D is positive (right), A is negative (left)
            x = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
            
            // Vertical movement: W is positive (up), S is negative (down)
            y = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
        }

        // Combine inputs into a 2D movement vector
        Vector2 movementDirection = new Vector2(x, y);

        // Normalize the vector so diagonal movement isn't faster
        if (movementDirection.magnitude > 1f)
        {
            movementDirection.Normalize();
        }

        // Translate the player position over time
        transform.Translate(movementDirection * speed * Time.deltaTime);

        animator.SetFloat("Speed", movementDirection.sqrMagnitude);
    }
}
