using UnityEngine;

public class MoneyPopUpAnimationManager : MonoBehaviour
{
    [SerializeField] private PopUpManager manager;

    public void Fade()
    {
        Destroy(manager.gameObject);
    }
}
