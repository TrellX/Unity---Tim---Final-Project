using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 30f;
    public float moveSpeed = 3f;
    public Transform playerTransform;
    public GameObject droppedItemPrefab;
    void Start()
    {
        playerTransform = GameObject.FindFirstObjectByType<TopdownPlayerMovement>().transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTransform == null) return;

        // move towards player
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, moveSpeed * Time.deltaTime);

    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Instantiate(droppedItemPrefab, transform.position, droppedItemPrefab.transform.rotation);
        Destroy(gameObject);
    }
}
