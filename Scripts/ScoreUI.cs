using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI tmp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmp.text = "Score: 0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeScore(int score)
    {
        tmp.text = "Score: " + score.ToString();
    }
}
