using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance { get; private set;}
    public int money = 0;
    public Dictionary<string, int> resources = new();

    private void Awake() 
    {
        instance = this;
        resources.Add("stone", 0);
        resources.Add("iron", 0);
    }

    public void AddMoney(int m)
    {
        money += m;
    }

    public void Mine(int amount, ResourceType type)
    {
        switch (type)
        {
            case ResourceType.stone:
                resources["stone"] += amount;
                break;
            case ResourceType.iron:
                resources["iron"] += amount;
                break;
        }
    }
}
