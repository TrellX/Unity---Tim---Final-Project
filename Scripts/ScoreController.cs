using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class MyIntEvent : UnityEvent<int> { }

public class ScoreController : MonoBehaviour
{
    public int score;
    public MyIntEvent OnScoreChange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
    }

    public void ChangeScore(int amount)
    {
        score += amount;
        OnScoreChange?.Invoke(score);
    }
}
