using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int amount = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ScoreController scoreController = collision.GetComponent<ScoreController>();
        if (scoreController != null)
        {
            scoreController.ChangeScore(amount);
            Destroy(this.gameObject);
        }
    }
}
