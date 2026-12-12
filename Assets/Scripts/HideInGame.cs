using UnityEngine;

public class HideInGame : MonoBehaviour
{
    /// <summary>
    /// Hide on Start()
    /// </summary>
    void Start()
    {
        Hide();
    }

    /// <summary>
    /// Disable the renderer
    /// </summary>
    private void Hide()
    {
        GetComponent<Renderer>().enabled = false;
    }
}
