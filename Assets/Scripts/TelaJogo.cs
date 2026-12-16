using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TelaJogo : MonoBehaviour
{
    public bool menu;
    public Notebook notebook;
    public GameObject painel;
    public Text titulo;
    public Text mensagem;
    public Text comandos;
    private bool pausado;
    private bool escAnterior;
    private bool terminou;

    void Awake()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        if (!menu) painel.SetActive(false);
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;
        bool esc = teclado.escapeKey.isPressed && !escAnterior;
        escAnterior = teclado.escapeKey.isPressed;

        if (menu)
        {
            if (esc) Application.Quit();
            if (teclado.enterKey.isPressed || teclado.numpadEnterKey.isPressed)
            {
                HUD.vidas = 3;
                PenDrive.pontos = 0;
                PenDrive.quantidade = 0;
                SceneManager.LoadScene("Quarto");
            }
            return;
        }

        bool vitoria = notebook.concluido && string.IsNullOrEmpty(notebook.proximaCena);
        if (HUD.vidas <= 0 || vitoria)
        {
            if (!terminou)
            {
                terminou = true;
                Time.timeScale = 0;
                Mostrar(vitoria ? "Trabalho enviado!" : "Prazo encerrado",
                    vitoria ? "23:58:59   /   " + PenDrive.pontos + " pontos" : "Boa sorte na recuperação.",
                    "R   Jogar de novo       M   Menu");
            }
        }
        else if (esc && !notebook.concluido)
        {
            pausado = !pausado;
            Time.timeScale = pausado ? 0 : 1;
            AudioListener.pause = pausado;
            if (pausado)
                Mostrar("Pausa", "Os seus arquivos estão seguros.", "Esc   Continuar       M   Menu");
            else painel.SetActive(false);
        }

        if ((pausado || terminou) && teclado.mKey.isPressed)
            SceneManager.LoadScene("Menu");
    }

    void Mostrar(string texto, string detalhe, string atalhos)
    {
        titulo.text = texto;
        mensagem.text = detalhe;
        comandos.text = atalhos;
        painel.SetActive(true);
    }

    void OnDisable()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
    }
}
