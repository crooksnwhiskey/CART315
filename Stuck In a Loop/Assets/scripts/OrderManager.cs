using UnityEngine;
using TMPro;
using System.Collections.Generic;

public enum BagelType
{
    Plain,
    Sesame,
    Everything
}
public enum toppingType
{
    CreamCheese,
    salmon,
    pickles,
    lemon,

}

public class OrderManager : MonoBehaviour
{

    public static OrderManager Instance;
    public TMP_Text ticketText;
    public BagelType wantedBagel;
    public bool bagelDone;
    public bool toastDone;
    public int toastLevel;
    public int toastClicks;
    public int toppingPresses;
    public List<toppingType> wantedToppings = new List<toppingType>();
    public List<toppingType> addedToppings = new List<toppingType>();
    public int score;
    public int wrapClicks;
    public int wrapNeeded = 15;
    public bool wrapDone;

void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NewOrder();
    }

    // Update is called once per frame
   public void NewOrder()
    {
        wantedBagel = (BagelType)Random.Range(0, 3);
        bagelDone = false;
        toastLevel = Random.Range(1, 5);
        toastClicks = 0;
        toastDone = false;
        wantedToppings.Clear();
        addedToppings.Clear();
        List<toppingType> pool = new List<toppingType> { toppingType.CreamCheese, toppingType.salmon, toppingType.pickles, toppingType.lemon };
        int numToppings = Random.Range(1, 5);
        for (int i = 0; i < numToppings; i++)
        {
            int pick = Random.Range(0, pool.Count);
            wantedToppings.Add(pool[pick]);
            pool.RemoveAt(pick);
        }
        wrapClicks = 0;
        wrapDone = false;
        UpdateTicket();
        
    }
    
    public void UpdateTicket()
{
    if (ticketText == null) return;

    string wanted = "";
    foreach (toppingType t in wantedToppings) wanted += t + " ";

    string added = "";
    foreach (toppingType t in addedToppings) added += t + " ";

    ticketText.text = "ORDER: " + wantedBagel + " bun"
        + "\nToast: " + toastLevel + " (" + toastClicks + ")"
        + "\nToppings: " + wanted
        + "\nAdded: " + added
        + "\nWrap: " + wrapClicks + " / " + wrapNeeded;

}

public bool toppingMatch()
{
    if (wantedToppings.Count != addedToppings.Count) return false;
    foreach (toppingType t in wantedToppings)
    {
        if (!addedToppings.Contains(t)) return false;
    }
    return true;
}
public void CheckOrder()
{
    if (!bagelDone || !toastDone || !wrapDone) return;

    if (toppingMatch())
    {
        score++;
        Debug.Log("Order Complete! Score: " + score);
        NewOrder();
    }
    else
    {
        Debug.Log("Order Incorrect. Try Again.");
    }
}
}