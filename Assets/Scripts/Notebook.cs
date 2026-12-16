using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Notebook : MonoBehaviour
{
    public string proximaCena;
    public AudioClip conclusao;
    public bool perto;
    public bool concluido;
    private VidaPlayer jogador;
    private SpriteRenderer tela;

    void Start()
    {
        tela = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        tela.color = PenDrive.quantidade >= 3 ? Color.white : new Color(.65f, .65f, .75f);
        if (concluido && string.IsNullOrEmpty(proximaCena) && Keyboard.current != null && Keyboard.current.rKey.isPressed)
            jogador.Reiniciar();
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (concluido || HUD.vidas <= 0 || !outro.CompareTag("Player")) return;
        perto = true;
        if (PenDrive.quantidade >= 3)
        {
            jogador = outro.GetComponent<VidaPlayer>();
            StartCoroutine(Entregar());
        }
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.CompareTag("Player")) perto = false;
    }

    IEnumerator Entregar()
    {
        concluido = true;
        jogador.GetComponent<MovimentoPlayer>().enabled = false;
        jogador.GetComponent<Rigidbody2D>().simulated = false;
        jogador.GetComponent<AudioSource>().PlayOneShot(conclusao);
        if (string.IsNullOrEmpty(proximaCena)) yield break;

        yield return new WaitForSeconds(1f);
        PenDrive.quantidade = 0;
        SceneManager.LoadScene(proximaCena);
    }
}
