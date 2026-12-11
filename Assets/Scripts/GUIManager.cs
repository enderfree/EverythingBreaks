using UnityEngine;
using TMPro;

public class GUIManager : MonoBehaviour
{
    // Fields
    [SerializeField] private TMP_Text scoreTracker;
    [SerializeField] private GameObject localPopUpPrefab;

    private int score = 0;

    // Monobehavior
    private void OnEnable()
    {
        Breakable.OnBreak += OnBreak;
    }

    private void OnDisable()
    {
        Breakable.OnBreak -= OnBreak;
    }

    // my functions
    private void OnBreak(Breakable broken)
    {
        score += broken.Value;
        scoreTracker.text = score + "$";

        GameObject popUpInstance = Instantiate(localPopUpPrefab, broken.transform.position, localPopUpPrefab.transform.rotation);
        popUpInstance.GetComponent<PopUpManager>().DisplayMoney(broken.Value);
    }
}
