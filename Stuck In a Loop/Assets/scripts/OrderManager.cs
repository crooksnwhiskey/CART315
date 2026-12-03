using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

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
    public TMP_Text timerText;
    public BagelType wantedBagel;
    public bool bagelDone;
    public bool toastDone;
    public int toastLevel;
    public int toastClicks;
    public List<toppingType> wantedToppings = new List<toppingType>();
    public List<toppingType> addedToppings = new List<toppingType>();
    public int wrapClicks;
    public int wrapNeeded = 15;
    public bool wrapDone;

    public float score = 100f;
    public float maxScore = 100f;
    public float minScore = 0f;
    public float drainRate = 1f; 
    public int pointsCorrect = 30;
    public int pointsWrong = 5;    // lost for a wrong delivery
    public int pointsTrash = 2;    // lost for throwing the order out
    public GameObject[] bagelsOnCounter;
    public GameObject bagelsHeld;
    public Slider scoreBar;
public static int totalSecondsEmployed;
    float elapsedTime = 0f;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        NewOrder();
        score = maxScore;
    }

    public void NewOrder()
    {
        if (bagelsHeld != null) Destroy(bagelsHeld);
        foreach (GameObject b in bagelsOnCounter) b.SetActive(true);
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

        ticketText.text = " "
         +  "\nTICKET: " 
            + "\nBagel: " + wantedBagel + " bun"
            + "\nOven: " + toastLevel + " (" + toastClicks + ")"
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

    public bool OrderIsCorrect()
    {
        return bagelDone && toastClicks == toastLevel && wrapDone && toppingMatch();
    }

    public void Deliver()
    {
        if (OrderIsCorrect())
        {
             score += pointsCorrect;
        }
        else
        {
            score -= pointsWrong;
        }
        NewOrder();
    }

    public void Trash()
    {
        score -= pointsTrash;
        NewOrder();
    }
    public void Update()
    {
        score -= drainRate * Time.deltaTime;
        score = Mathf.Clamp(score, minScore, maxScore);
        if (scoreBar != null) scoreBar.value = score;
        if (score <= minScore)
        {
            totalSecondsEmployed = Mathf.FloorToInt(elapsedTime);
            Time.timeScale = 1f; // Pause the game
            SceneManager.LoadScene("GameOver");
        }
        elapsedTime += Time.deltaTime;
        if (timerText != null)
        {
            timerText.text = "Seconds Employed: " + Mathf.FloorToInt(elapsedTime);
        }
    }
}