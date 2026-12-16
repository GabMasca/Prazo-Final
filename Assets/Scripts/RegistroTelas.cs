using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RegistroTelas : MonoBehaviour
{
    // A opção de linha de comando gera as imagens do README na versão Windows.
    IEnumerator Start()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-registrarTelas") < 0)
            yield break;

        Application.runInBackground = true;
        string pasta = Path.Combine(Application.persistentDataPath, "Prints");
        Directory.CreateDirectory(pasta);
        var cena = SceneManager.GetActiveScene();
        yield return new WaitForSecondsRealtime(1.5f);
        string arquivo = Path.Combine(pasta, cena.name + ".png");
        ScreenCapture.CaptureScreenshot(arquivo);
        Debug.Log("PRINT " + arquivo);
        yield return new WaitForSecondsRealtime(1);
        if (cena.buildIndex == 3) Application.Quit();
        else
        {
            PenDrive.pontos = cena.buildIndex * 300;
            SceneManager.LoadScene(cena.buildIndex + 1);
        }
    }
}
