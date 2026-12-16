# Prazo Final - 23:59

Um estudante de ADS tem uma última tarefa antes de encerrar o semestre. Os arquivos do trabalho estão espalhados pelo quarto, pela faculdade e pelo laboratório. Para enviar tudo a tempo, ele precisa encontrar os nove pendrives e escapar dos bugs.

Jogo de plataforma 2D feito na Unity 6.7 LTS (6000.7.0f1) com C#, Input System e física 2D. O horário faz parte da história. A partida não tem um cronômetro de derrota.

## Como jogar

No Windows de 64 bits, extraia todo o conteúdo de `PrazoFinal-Windows.zip` antes de abrir `PrazoFinal.exe`. Deixe a pasta de dados, as bibliotecas e os demais arquivos ao lado do executável.

| Tecla | Ação |
| --- | --- |
| Enter | Começar no menu |
| A / D | Andar e sair da escada |
| Shift esquerdo | Correr enquanto anda |
| Espaço | Pular |
| W / S | Subir e descer alinhado à escada, sem segurar A ou D |
| Esc | Pausar ou continuar a partida. No menu, sair do executável |
| M | Voltar ao menu durante a pausa ou na tela final |
| R | Recomeçar no quarto após a vitória ou a derrota |

Cada pendrive vale 100 pontos. O notebook no canto direito só aceita a entrega depois das três coletas da fase. Os pontos acumulados e as vidas restantes passam para a próxima cena.

## Percurso

1. **Quarto.** Aprenda a pular da plataforma para a mesa. Passe por cima do bug e chegue ao notebook.
2. **Faculdade.** Suba a escada com W. Perto do topo, solte W e ande para a direita. Use a corrida para atravessar o vão.
3. **Laboratório.** Combine as duas escadas com os saltos. Pegue o último pendrive no alto e desça até o notebook evitando as patrulhas.

Uma queda para fora da fase ou uma colisão com um bug custa uma vida. O estudante volta ao ponto de partida e mantém os itens já coletados. Ele pisca durante um segundo de proteção. Ao perder as três vidas, a partida termina. A pontuação máxima é de 900 pontos.

## Telas do jogo

| Menu | Quarto |
| --- | --- |
| ![Menu inicial](Prints/Menu.png) | ![Quarto](Prints/Quarto.png) |
| **Faculdade** | **Laboratório** |
| ![Faculdade](Prints/Faculdade.png) | ![Laboratório](Prints/Laboratorio.png) |

As capturas foram feitas no executável para Windows com a opção `-registrarTelas`. Esse modo abre cada cena em sequência e configura os pontos de entrada de cada fase para ilustrar o HUD.

## Trilha sonora

O menu toca *Lonely Night*. A música muda a cada fase, passando por *Pixel Party*, *Level 2* e *Complications*. Os efeitos do Kenney sinalizam pulo, coleta, dano e conclusão. As fontes e licenças estão nos [créditos](CREDITS.md).

## Abrir na Unity

1. Para clonar o repositório, instale o Git LFS e execute `git lfs pull` dentro do projeto para baixar os recursos rastreados pelo LFS.
2. No Unity Hub, adicione a pasta que contém `Assets`, `Packages` e `ProjectSettings` usando a versão 6000.7.0f1.
3. Abra `Assets/Scenes/Menu.unity` e pressione Play. Clique na aba Game para usar o teclado.
4. Para exportar, selecione Windows x86-64 em Build Profiles. A ordem das cenas é Menu, Quarto, Faculdade e Laboratorio. A cena SampleScene pertence ao modelo inicial e fica fora da build. Use Build ou o menu Prazo Final > Exportar para Windows.

## Organização

- `MovimentoPlayer.cs` lê as teclas em Update e aplica a velocidade no FixedUpdate. A área abaixo dos pés detecta a camada Piso.
- `Escada.cs` define os limites da subida. O movimento desliga a gravidade durante a escalada e a restaura na saída.
- `Bug.cs` move o inimigo entre dois pontos. `VidaPlayer.cs` administra o dano e o retorno ao início.
- `PenDrive.cs`, `HUD.cs` e `Notebook.cs` controlam a coleta, os contadores e a troca de fases.
- `TelaJogo.cs` controla o menu e os painéis de pausa, vitória e derrota. A pausa interrompe o tempo da física e o áudio.
- Os desenhos, clipes, sons e modelos reutilizáveis estão em `Assets/Sprites`, `Assets/Animations`, `Assets/Audio` e `Assets/Prefabs`.

Consulte [os créditos](CREDITS.md) para ver a origem dos recursos e a assistência usada no desenvolvimento.