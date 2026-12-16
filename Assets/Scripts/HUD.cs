using UnityEngine;
using UnityEngine.UI;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class HUD : MonoBehaviour
{
    public Text textoHUD;
    public static int vidas = 3;
    public Notebook notebook;
    public string fase;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ZerarPartida()
    {
        vidas = 3;
    }

    void Update()
    {
        if (vidas == 0)
        {
            textoHUD.text = "Prazo encerrado!    Pontos: " + PenDrive.pontos + "    R para reiniciar";
            return;
        }
        if (notebook && notebook.concluido)
        {
            textoHUD.text = string.IsNullOrEmpty(notebook.proximaCena)
                ? "Trabalho enviado às 23:58:59!    Pontos: " + PenDrive.pontos + "    R para jogar de novo"
                : "Arquivos recuperados!    Próxima fase: " + notebook.proximaCena;
            return;
        }
        string dica = "";
        if (PenDrive.quantidade >= 3) dica = "    Vá ao notebook!";
        else if (notebook && notebook.perto) dica = "    Faltam pendrives!";
        else if (fase != "Quarto") dica = "    W/S: escada";

        textoHUD.text = fase + "    Vidas: " + vidas + "    Pendrives: " + PenDrive.quantidade +
                        "/3    Pontos: " + PenDrive.pontos + dica;
    }
}
