using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PermanentBonuses : MonoBehaviour
{
    private Dictionary<string, float> bonuses = new Dictionary<string, float>();

    public Dictionary<string, float> GetBonuses()
    {
        return bonuses;
    }
    public void IncreaseSpeed(float speed)
    {
        if (!bonuses.ContainsKey("speed"))
        {
            bonuses.Add("speed", speed);
        }
        else
        {
            bonuses["speed"] = bonuses["speed"] * speed;
        }
    }

    public void IncreaseIncome(int income)
    {
        if (!bonuses.ContainsKey("income"))
        {
            bonuses.Add("income", income);
        }
        else
        {
            bonuses["income"] = bonuses["income"] * income;
        }
    }

}
