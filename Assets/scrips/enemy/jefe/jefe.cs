using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class jefe : MonoBehaviour
{
    public float velocidad = 2f;
    public float distanciaVertical = 3f;

    public float tiempoIdle = 2f;
    public float tiempoMelee = 1f;
    public float tiempoEntreAtaques = 2f;

    public GameObject proyectil;
    public Transform puntoDisparo;

    private Vector3 posicionInicial;
    private bool subiendo = true;

    private Animator anim;

    private bool muerto = false;

    void Start()
    {
        posicionInicial = transform.position;

        anim = GetComponent<Animator>();

        // Mirar hacia la izquierda
        transform.localScale = new Vector3(-1, 1, 1);

        StartCoroutine(PatronAtaques());
    }

    void Update()
    {
        // Si está muerto, no se mueve
        if (muerto)
        {
            return;
        }

        // Movimiento vertical
        if (subiendo)
        {
            transform.Translate(Vector2.up * velocidad * Time.deltaTime);

            if (transform.position.y >= posicionInicial.y + distanciaVertical)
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

    IEnumerator PatronAtaques()
    {
        while (!muerto)
        {
            // IDLE
            anim.Play("Idle");
            yield return new WaitForSeconds(tiempoIdle);

            if (muerto)
                yield break;

            // MELEE
            anim.Play("Melee");
            yield return new WaitForSeconds(tiempoMelee);

            if (muerto)
                yield break;

            // IDLE
            anim.Play("Idle");
            yield return new WaitForSeconds(tiempoEntreAtaques);

            if (muerto)
                yield break;

            // DISPARAR
            anim.Play("Disparar");

            // Crear proyectil
            if (proyectil != null && puntoDisparo != null)
            {
                Instantiate(
                    proyectil,
                    puntoDisparo.position,
                    puntoDisparo.rotation
                );
            }

            yield return new WaitForSeconds(tiempoEntreAtaques);
        }
    }

    public void Morir()
    {
        if (muerto)
            return;

        muerto = true;

        // Reproducir animación de muerte
        anim.Play("Muerte");

        // Esperar a que termine la animación
        StartCoroutine(EsperarMuerte());
    }

    IEnumerator EsperarMuerte()
    {
        // Esperar la duración de la animación
        yield return new WaitForSeconds(
            anim.GetCurrentAnimatorStateInfo(0).length
        );

        // Ir al menú
        SceneManager.LoadScene("menu");
    }
}