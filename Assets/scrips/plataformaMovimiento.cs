using UnityEngine;

public class plataformaMovimiento : MonoBehaviour
{
    public float velocidad = 2f;
    public float altura = 3f;

    public bool empezarArriba = false;

    private Vector3 posicionInicial;
    private bool subiendo;

    void Start()
    {
        posicionInicial = transform.position;

        if (empezarArriba)
        {
            transform.position = new Vector3(
                posicionInicial.x,
                posicionInicial.y + altura,
                posicionInicial.z
            );

            subiendo = false; // Empieza bajando
        }
        else
        {
            subiendo = true; // Empieza subiendo
        }
    }

    void Update()
    {
        if (subiendo)
        {
            transform.Translate(Vector2.up * velocidad * Time.deltaTime);

            if (transform.position.y >= posicionInicial.y + altura)
            {
                subiendo = false;
            }
        }
        else
        {
            transform.Translate(Vector2.down * velocidad * Time.deltaTime);

            if (transform.position.y <= posicionInicial.y)
            {
                subiendo = true;
            }
        }
    }
}