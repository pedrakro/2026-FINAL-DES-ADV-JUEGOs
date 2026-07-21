using UnityEngine;

public class proyectilEnemigo : MonoBehaviour
{
    public float velocidad = 5f;
    public float tiempoVida = 3f;

    void Start()
    {
        // Destruye el proyectil después de cierto tiempo
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        // Se mueve siempre hacia la izquierda
        transform.Translate(Vector2.left * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si toca al Player, se destruye
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}