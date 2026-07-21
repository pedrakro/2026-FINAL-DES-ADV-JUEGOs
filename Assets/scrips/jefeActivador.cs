using UnityEngine;

public class jefeActivador : MonoBehaviour
{
    public GameObject jefe;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jefe.SetActive(true);

            // Desactiva la hitbox para que solo se active una vez
            gameObject.SetActive(false);
        }
    }
}