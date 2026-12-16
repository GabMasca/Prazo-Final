using UnityEngine;

public class Bug : MonoBehaviour
{
    public float distancia = 2f;
    public float velocidade = 1.6f;

    private Rigidbody2D corpo;
    private Vector2 inicio;
    private float percurso;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        inicio = corpo.position;
    }

    void FixedUpdate()
    {
        percurso += velocidade * Time.fixedDeltaTime;
        float deslocamento = Mathf.PingPong(percurso, distancia);
        corpo.MovePosition(inicio + Vector2.right * deslocamento);
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (outro.TryGetComponent(out VidaPlayer jogador))
            jogador.ReceberDano();
    }
}
