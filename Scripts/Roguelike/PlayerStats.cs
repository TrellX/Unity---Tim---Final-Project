using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    public int level = 1;
    public int xpMax = 0;
    public int xpCurrent = 0;

    public UnityEvent<int> XpEvent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (XpEvent == null)
            XpEvent = new UnityEvent<int>();

        //XpEvent.AddListener(AddXp);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private int CalculateXpRequiredForNextLevel()
    {
        return (int)(Mathf.Round(Mathf.Pow(4*(level + 1), 2.1f)) - Mathf.Round(Mathf.Pow(4*level, 2.1f)));
    }

    public void AddXp(int amount)
    {
        xpCurrent += amount;
        if (xpCurrent >= xpMax)
        {
            xpCurrent = xpCurrent - xpMax;
            xpMax = CalculateXpRequiredForNextLevel();
            level++;
        }
    }
}
