using UnityEngine;

public class jefeDerrota : MonoBehaviour
{
    public jefe jefe;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jefe.Morir();

            // Desactivar la hitbox
            gameObject.SetActive(false);
        }
    }
}