using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoPlayer : MonoBehaviour
{
    public float velocidade = 5f;
    public float velocidadeCorrida = 8f;
    public float forcaPulo = 11f;
    public LayerMask piso;

    public AudioClip somPulo;
    public float velocidadeEscada = 4f;
    private Escada escada;
    private bool escalando;
    private float vertical;
    private float gravidade;

    private Rigidbody2D rb;
    private BoxCollider2D caixa;
    private float direcao;
    private bool correndo;
    private bool pediuPulo;
    private Animator animator;
    private SpriteRenderer visual;
    private string animacaoAtual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gravidade = rb.gravityScale;
        caixa = GetComponent<BoxCollider2D>();

        animator = transform.Find("Visual").GetComponent<Animator>();
        visual = transform.Find("Visual").GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        direcao = 0;
        vertical = 0;
        if (Keyboard.current == null || Time.timeScale == 0) return;

        if (Keyboard.current.aKey.isPressed)
            direcao = -1;

        if (Keyboard.current.dKey.isPressed)
            direcao = 1;

        if (Keyboard.current.wKey.isPressed) vertical = 1;
        if (Keyboard.current.sKey.isPressed) vertical = -1;

        correndo = Keyboard.current.leftShiftKey.isPressed;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            pediuPulo = true;

        if (direcao > 0)
            visual.flipX = false;

        if (direcao < 0)
            visual.flipX = true;

        AtualizarAnimacao();
    }

    void FixedUpdate()
    {
        if (escada && vertical != 0 && direcao == 0)
            escalando = true;

        bool pular = pediuPulo && (escalando || EstaNoChao());
        if (escalando && (direcao != 0 || pular || !escada))
            SoltarEscada();

        if (escalando)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;
            float altura = rb.position.y - caixa.bounds.extents.y + vertical * velocidadeEscada * Time.fixedDeltaTime;
            altura = Mathf.Clamp(altura, escada.basePes, escada.topoPes);
            rb.MovePosition(new Vector2(escada.transform.position.x, altura + caixa.bounds.extents.y));
            pediuPulo = false;
            return;
        }

        float velocidadeAtual = correndo ? velocidadeCorrida : velocidade;

        rb.linearVelocity = new Vector2(
            direcao * velocidadeAtual,
            rb.linearVelocity.y
        );

        if (pular)
        {
            if (somPulo) GetComponent<AudioSource>().PlayOneShot(somPulo);
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );
        }

        pediuPulo = false;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.TryGetComponent(out Escada encontrada))
            escada = encontrada;
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (escada && outro.gameObject == escada.gameObject)
        {
            SoltarEscada();
            escada = null;
        }
    }

    void SoltarEscada()
    {
        escalando = false;
        rb.gravityScale = gravidade;
    }

    public void CancelarEscalada()
    {
        SoltarEscada();
        escada = null;
        pediuPulo = false;
    }

    bool EstaNoChao()
    {
        Vector2 pes = new Vector2(
            caixa.bounds.center.x,
            caixa.bounds.min.y
        );

        return Physics2D.OverlapBox(
            pes,
            new Vector2(0.6f, 0.12f),
            0,
            piso
        ) != null;
    }
    void AtualizarAnimacao()
    {
        string novaAnimacao;

        if (escalando)
            novaAnimacao = "Escalar";
        else if (!EstaNoChao() || rb.linearVelocity.y > 0.1f)
        {
            novaAnimacao = "Pular";
        }
        else if (direcao == 0)
        {
            novaAnimacao = "Parado";
        }
        else if (correndo)
        {
            novaAnimacao = "Correr";
        }
        else
        {
            novaAnimacao = "Andar";
        }

        if (animacaoAtual != novaAnimacao)
        {
            animator.Play(novaAnimacao);
            animacaoAtual = novaAnimacao;
        }

    }
}
