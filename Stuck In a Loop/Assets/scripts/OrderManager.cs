using UnityEngine;
using TMPro;

public enum BagelType
{
    Plain,
    Sesame,
    Everything
}

public class OrderManager : MonoBehaviour
{

    public static OrderManager Instance;
    public TMP_Text ticketText;
    public BagelType wantedBagel;
    public bool bagelDone;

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
        UpdateTicket();
    }

    public void UpdateTicket()
    {
       if (ticketText != null)
        {
            ticketText.text = "ORDER:" + wantedBagel.ToString() + " bun.";
        }
}
}