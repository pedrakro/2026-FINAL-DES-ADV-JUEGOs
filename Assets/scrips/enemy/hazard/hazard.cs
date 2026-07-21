using UnityEngine;

public class hazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerMovimiento player = other.GetComponent<playerMovimiento>();

            if (player != null)
            {
                player.transform.position = player.posicionCheckpoint;
            }
        }
    }
}