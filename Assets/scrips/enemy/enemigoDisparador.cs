using UnityEngine;

public class enemigoDisparador : MonoBehaviour
{
    public GameObject proyectil;
    public Transform puntoDisparo;

    public float tiempoEntreDisparos = 2f;
    public float areaDeteccion = 5f;

    private Transform player;
    private float tiempoDisparo;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        tiempoDisparo = 0f;
    }

    void Update()
    {
        // Buscar al Player
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");

        if (jugador != null)
        {
            player = jugador.transform;
        }

        if (player != null)
        {
            float distancia = Vector2.Distance(transform.position, player.position);

            // El jugador está dentro del área
            if (distancia <= areaDeteccion)
            {
                tiempoDisparo -= Time.deltaTime;

                // Es momento de disparar
                if (tiempoDisparo <= 0)
                {
                    Disparar();
                    tiempoDisparo = tiempoEntreDisparos;
                }
            }
            else
            {
                // El jugador está fuera del área
                tiempoDisparo = 0f;
            }
        }
    }

    void Disparar()
    {
        // Crear el proyectil
        Instantiate(
            proyectil,
            puntoDisparo.position,
            puntoDisparo.rotation
        );

        // Activar la animación SOLO cuando dispara
        anim.SetTrigger("disparar");
    }
}