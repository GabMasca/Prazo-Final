# Créditos de Prazo Final - 23:59

## Arte e animação

Os desenhos em pixel art foram gerados para este projeto com assistência do Codex, usando Python e Pillow para desenhar formas em uma grade de pixels. O gerador está no kit de estudo em Aulas/gerar_recursos.py. Os PNGs ficam em Assets/Sprites.

- Na cena Quarto, o fundo, o piso, os pendrives e o estudante usam os desenhos originais.
- Os clipes Parado, Andar, Correr, Pular e Escalar foram montados na Unity a partir de dois quadros por ação. O estado Escalar é usado nas escadas da Faculdade e do Laboratório. Os fundos dessas duas fases e os desenhos Escada e Notebook também fazem parte do jogo.
- O inimigo usa Bug0.png e Bug1.png em um clipe criado no Editor. As três fases usam o prefab Bug com patrulha horizontal.

## Música e efeitos

As oito faixas e efeitos desta versão foram disponibilizados sob [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Os arquivos usados no jogo estão em `Assets/Audio`.

| Uso | Recurso original | Autor e fonte | Arquivo no jogo |
| --- | --- | --- | --- |
| Menu | Lonely Night (night_tune3_0.ogg) | [Centurion_of_war — OpenGameArt](https://opengameart.org/content/lonely-night) | Estudando.wav |
| Quarto | Pixel Party | [Holizna — Chill Chiptunes](https://opengameart.org/content/chill-chiptunes-collection) | PixelParty.ogg |
| Faculdade | Level 2 | [Holizna — Chill Chiptunes](https://opengameart.org/content/chill-chiptunes-collection) | Level2.ogg |
| Laboratório | Complications | [Holizna — Chill Chiptunes](https://opengameart.org/content/chill-chiptunes-collection) | Complications.ogg |
| Pulo | phaseJump2.ogg | [Kenney — Digital Audio](https://kenney.nl/assets/digital-audio) | Salto.wav |
| Coleta | confirmation_001.ogg | [Kenney — Interface Sounds](https://kenney.nl/assets/interface-sounds) | Coleta.wav |
| Dano | error_003.ogg | [Kenney — Interface Sounds](https://kenney.nl/assets/interface-sounds) | Dano.wav |
| Conclusão da fase | jingles_NES12.ogg | [Kenney — Music Jingles](https://kenney.nl/assets/music-jingles) | Conclusao.wav |

Os arquivos foram convertidos para 44,1 kHz com ajuste de volume, filtragem de graves abaixo de 35 Hz e limitação de picos. Os efeitos usam um canal e as músicas usam dois. O nome Estudando.wav foi mantido para preservar a referência do menu. Os sons sintetizados no protótipo foram substituídos.

## Ferramentas e assistência

O jogo usa Unity 6000.7.0f1, C#, Input System e o sistema de animação da Unity. A interface usa a fonte LegacyRuntime da Unity. Os componentes e pacotes da Unity seguem seus próprios termos. O Codex auxiliou na criação dos desenhos, nos testes automatizados e na correção de erros. A licença CC0 acima se aplica ao áudio listado.
