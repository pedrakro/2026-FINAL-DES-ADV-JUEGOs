using UnityEngine;

public class enemigoPatrulla : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 3f;

    private Vector3 posicionInicial;
    private bool moviendoDerecha = true;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (moviendoDerecha)
        {
            transform.Translate(Vector2.right * velocidad * Time.deltaTime);

            if (transform.position.x >= posicionInicial.x + distancia)
            {
                moviendoDerecha = false;
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        else
        {
            transform.Translate(Vector2.left * velocidad * Time.deltaTime);

            if (transform.position.x <= posicionInicial.x - distancia)
            {
                moviendoDerecha = true;
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
    }
}