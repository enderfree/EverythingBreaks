using UnityEngine;

public class BreakoutBackWall : MonoBehaviour
{
    private void Start()
    {
        if (MainChar.gamemode != Gamemodes.breakout)
        {
            this.enabled = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<MainChar>(out MainChar mainChar))
        {
            mainChar.Grounded = true;
        }
    }
}
