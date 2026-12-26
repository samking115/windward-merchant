
using System.Collections;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

   [Header("Movement")]
[SerializeField] private float moveSpeed = 2f;
[SerializeField] private float attackRange = 1.2f;

[Header("Enemy Separation")]
[SerializeField] private float separationDistance = 0.8f;
[SerializeField] private float separationStrength = 1.5f;

    [Header("Combat")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;

    private PlayerHealth playerHealth;
    private bool isAttacking;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
            playerHealth = player.GetComponentInParent<PlayerHealth>();
    }

    private void Update()
    {
        if (player == null || playerHealth == null)
            return;

        Vector2 direction =
            (player.position - transform.position);

        float distance = direction.magnitude;

        if (distance > attackRange)
        {
           Vector2 separation = GetSeparationDirection();

Vector2 movementDirection =
    (direction.normalized + separation).normalized;

MoveTowardPlayer(movementDirection);
        }
        else if (!isAttacking)
        {
            StartCoroutine(AttackPlayer());
        }
    }

    private void MoveTowardPlayer(Vector2 direction)
    {
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

        // Face left or right toward the player
        if (direction.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) *
                      (direction.x > 0 ? 1 : -1);
            transform.localScale = scale;
        }
    }

    private Vector2 GetSeparationDirection()
{
    Vector2 separation = Vector2.zero;

    EnemyAI[] enemies = FindObjectsByType<EnemyAI>(
        FindObjectsInactive.Exclude
    );

    foreach (EnemyAI enemy in enemies)
    {
        if (enemy == this)
            continue;

        Vector2 difference =
            (Vector2)transform.position - (Vector2)enemy.transform.position;

        float distance = difference.magnitude;

        if (distance > 0 && distance < separationDistance)
        {
            separation += difference.normalized *
                          (separationDistance - distance);
        }
    }

    return separation * separationStrength;
}

    private IEnumerator AttackPlayer()
    {
        isAttacking = true;

        Debug.Log("Enemy attacks the player!");

        playerHealth.TakeDamage(attackDamage);

        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }
}

