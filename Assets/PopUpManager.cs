using UnityEngine;
using TMPro;

public class PopUpManager : MonoBehaviour
{
    // Fields
    [SerializeField] private Canvas popUpCanvas;
    [SerializeField] private TMP_Text moneyDisplay;
    [SerializeField] private Animator moneyDisplayAnimator;

    // MonoBehavior
    private void Awake()
    {
        popUpCanvas.worldCamera = Camera.main;
        moneyDisplay.enabled = false;
    }

    // my functions
    public void DisplayMoney(int howMuchMoney)
    {
        moneyDisplay.text = howMuchMoney + "$";
        moneyDisplay.enabled = true;
        moneyDisplayAnimator.SetTrigger("MoveMoney");
    }
}
