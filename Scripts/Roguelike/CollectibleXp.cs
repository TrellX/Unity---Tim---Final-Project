using UnityEngine;
using UnityEngine.Events;

public class CollectibleXp : MonoBehaviour
{
    public int xpAmount = 10;

    public UnityEvent<int> XpEvent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Got xp");
            XpEvent.Invoke(xpAmount);
            Destroy(gameObject);
        }
    }
}
