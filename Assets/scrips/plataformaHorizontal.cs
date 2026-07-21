using UnityEngine;

public class plataformaHorizontal : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 3f;

    private Vector3 posicionInicial;
    private bool moviendoDerecha = true;

    private Transform player;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float movimiento = 0f;

        if (moviendoDerecha)
        {
            movimiento = velocidad * Time.deltaTime;

            if (transform.position.x >= posicionInicial.x + distancia)
            {
                moviendoDerecha = false;
            }
        }
        else
        {
            movimiento = -velocidad * Time.deltaTime;

            if (transform.position.x <= posicionInicial.x)
            {
                moviendoDerecha = true;
            }
        }

        // Mover la plataforma
        transform.position += new Vector3(movimiento, 0f, 0f);

        // Mover al jugador si está encima
        if (player != null)
        {
            player.position += new Vector3(movimiento, 0f, 0f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.transform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = null;
        }
    }
}