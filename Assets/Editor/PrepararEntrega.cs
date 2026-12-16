using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

public static class PrepararEntrega
{
    static Color Cor(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex,out var cor);
        return cor;
    }

    static RectTransform Retangulo(Transform pai,string nome,float x,float y,float w,float h)
    {
        var r = new GameObject(nome,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(pai,false);
        r.sizeDelta = new Vector2(w,h);
        r.anchoredPosition = new Vector2(x,y);
        return r;
    }

    static RectTransform Faixa(Transform pai,string nome,float x,float y,float w,float h,string cor)
    {
        var r = Retangulo(pai,nome,x,y,w,h);
        r.gameObject.AddComponent<Image>().color = Cor(cor);
        return r;
    }

    static Text Letra(Transform pai,string texto,float y,int tamanho,string cor)
    {
        var r = Retangulo(pai,texto,0,y,800,tamanho*1.7f);
        var t = r.gameObject.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = tamanho;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Cor(cor);
        t.text = texto;
        return t;
    }

    static void Montar(Canvas canvas,bool menu)
    {
        var tela = canvas.gameObject.AddComponent<TelaJogo>();
        tela.menu = menu;
        canvas.gameObject.AddComponent<RegistroTelas>();
        var musica = canvas.gameObject.AddComponent<AudioSource>();
        musica.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Estudando.wav");
        musica.loop = true;
        musica.volume = .18f;
        if (menu)
        {
            var fundo = Retangulo(canvas.transform,"Quarto",0,0,1280,720).gameObject.AddComponent<Image>();
            fundo.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Quarto.png");
            fundo.color = Cor("B6ADCB");
            var janela = Faixa(canvas.transform,"Janela",0,0,820,536,"1B172FFB");
            Faixa(janela,"Barra",0,265,820,6,"53E2CD");
            Letra(janela,"2 3  :  5 9",208,32,"59E5D0");
            Letra(janela,"PRAZO FINAL",130,82,"FFF1CE");
            Letra(janela,"Você teve o semestre inteiro para fazer isso.",55,26,"F5C091");
            Letra(janela,"Pegue 3 pendrives por fase e chegue ao notebook.",-12,24,"FFFFFF");
            Letra(janela,"A / D   Andar      Shift   Correr      Espaço   Pular",-66,22,"C4C2DF");
            Letra(janela,"W / S   Escalar       Esc   Pausar ou sair do menu",-102,22,"C4C2DF");
            Faixa(janela,"Botão",0,-196,378,64,"59E5D0");
            Letra(janela,"ENTER     Começar",-196,27,"201932");
        }
        else
        {
            var hud = canvas.GetComponent<HUD>();
            tela.notebook = hud.notebook;
            var topo = Faixa(canvas.transform,"Faixa HUD",0,-26,2400,52,"17132EEB");
            topo.anchorMin = topo.anchorMax = new Vector2(.5f,1);
            topo.SetAsFirstSibling();
            var texto = hud.textoHUD;
            texto.rectTransform.anchorMin = new Vector2(0,1);
            texto.rectTransform.anchorMax = new Vector2(1,1);
            texto.rectTransform.anchoredPosition = new Vector2(0,-26);
            texto.rectTransform.sizeDelta = new Vector2(-16,50);
            texto.alignment = TextAnchor.MiddleCenter;
            texto.resizeTextForBestFit = true;
            texto.resizeTextMinSize = 14;
            texto.resizeTextMaxSize = 25;
            var painel = Faixa(canvas.transform,"Aviso",0,0,820,300,"17132FFA");
            tela.painel = painel.gameObject;
            Faixa(painel,"Barra",0,148,820,4,"59E5D0");
            tela.titulo = Letra(painel,"Título",72,54,"FFF1CE");
            tela.mensagem = Letra(painel,"Mensagem",0,29,"FFFFFF");
            tela.comandos = Letra(painel,"Comandos",-86,25,"59E5D0");
            painel.gameObject.SetActive(false);
        }
    }

    [MenuItem("Prazo Final/Exportar para Windows")]
    public static void Exportar()
    {
        System.IO.Directory.CreateDirectory("Builds/Windows");
        var resultado = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,
            "Builds/Windows/PrazoFinal.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(resultado.summary.result != BuildResult.Succeeded) throw new System.Exception("Erro ao exportar");
    }
}
