using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class PenDrive : MonoBehaviour
{
    public static int pontos;
    public static int quantidade;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ZerarColeta()
    {
        pontos = 0;
        quantidade = 0;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Player") || HUD.vidas <= 0 || !gameObject.activeSelf) return;

        pontos += 100;
        quantidade++;
        if (outro.TryGetComponent(out VidaPlayer jogador))
            jogador.TocarColeta();

        gameObject.SetActive(false);
    }
}
