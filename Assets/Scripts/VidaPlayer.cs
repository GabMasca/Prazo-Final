using UnityEngine;
using UnityEngine.InputSystem;

public class VidaPlayer : MonoBehaviour
{
    public AudioClip somDano;
    public AudioClip somColeta;
    public float limiteQueda = -6f;

    private Vector2 inicio;
    private Rigidbody2D corpo;
    private MovimentoPlayer movimento;
    private SpriteRenderer visual;
    private AudioSource sons;
    private float protegidoAte;


    void Start()
    {
        corpo = GetComponent<Rigidbody2D>();
        movimento = GetComponent<MovimentoPlayer>();
        visual = transform.Find("Visual").GetComponent<SpriteRenderer>();
        sons = GetComponent<AudioSource>();
        inicio = corpo.position;

    }

    void Update()
    {
        if (HUD.vidas == 0)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.isPressed)
                Reiniciar();
            return;
        }

        if (corpo.position.y < limiteQueda)
            ReceberDano();

        bool piscando = Time.time < protegidoAte && Mathf.Sin(Time.time * 24f) > 0;
        visual.color = piscando ? Color.red : Color.white;
    }

    public void ReceberDano()
    {
        if (HUD.vidas <= 0 || Time.time < protegidoAte) return;

        HUD.vidas--;
        sons.PlayOneShot(somDano);
        VoltarAoInicio();

        if (HUD.vidas == 0)
        {
            movimento.enabled = false;
            corpo.simulated = false;
            visual.color = Color.red;
        }
    }

    void VoltarAoInicio()
    {
        movimento.CancelarEscalada();
        corpo.position = inicio;
        corpo.linearVelocity = Vector2.zero;
        protegidoAte = Time.time + 1f;
    }

    public void TocarColeta()
    {
        sons.PlayOneShot(somColeta);
    }

    public void Reiniciar()
    {
        HUD.vidas = 3;
        PenDrive.pontos = 0;
        PenDrive.quantidade = 0;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Quarto");
    }
}
