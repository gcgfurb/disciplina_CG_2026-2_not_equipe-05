# Computação Gráfica — Unidade 4: Conceitos Básicos 3D

**Alunos:** Enzo Gabriel da Rocha, Guilherme Maba, Nicholas Nigro, João Arthur  
**Disciplina:** Computação Gráfica — FURB, 2026/2, noturno  
**Professor:** Dalton Solano dos Reis

Enunciado: https://github.com/dalton-reis/disciplina_CG_2026-2_not/blob/main/Unidade4/Atividade4.md

| Atividade | Onde está |
|---|---|
| Individual: TCC2 (Vinicius Vanelli) | Uma pasta por aluno: [`Guilherme_Maba/`](Guilherme_Maba/), [`Enzo_Gabriel_da_Rocha/`](Enzo_Gabriel_da_Rocha/), [`Nicholas Morbeck Nigro/`](Nicholas%20Morbeck%20Nigro/), `João Arthur Pereira.zip` |
| Individual: VisEdu | `1.json` a `4.json` zipados com o nome do aluno: Guilherme em [`Guilherme_Maba/VisEdu/`](Guilherme_Maba/VisEdu/); os demais em `<Nome do aluno>.zip` nesta pasta |
| **Em equipe: dois cubos, textura, órbita, câmera e iluminação** | [`CG_N4/`](CG_N4/), descrito abaixo |

---

## Atividade em equipe — `CG_N4`

Projeto único feito a partir do `CG_N4_Exemplo`. Usa a `CG_Biblioteca` da raiz (`Objeto`, `Ponto4D`, `Transformacao4D`, `BBox`, `Camera`, `Shader`, `Texture`, `Grafocena`) e as classes `Cubo` e `Poligono` do exemplo. A diretiva `CG_Privado` continua desabilitada.

### Como executar

É igual às Unidades 2 e 3 (SDK .NET 10). Abra `Unidade4/CG_N4/CG_N4.code-workspace` no VS Code e execute. Pelo terminal, dentro de `Unidade4/CG_N4`, use `dotnet run`. O console mostra a ajuda; a tecla **H** imprime de novo. O título da janela mostra o modo de iluminação e o objeto selecionado.

**Foto da equipe:** fica em `CG_N4/Imagens/foto_equipe.jpg` (ou `.png`). O programa procura `.jpg`, depois `.jpeg`, depois `.png`.

### Itens do gabarito

| Item (peso) | Como foi feito |
|---|---|
| Ajustes no `Cubo.cs` (1,0) | Ver a lista em [Ajustes no Cubo.cs](#ajustes-no-cubocs-e-no-___arrumarmd) |
| Dois cubos na cena (1,0) | O cubo maior é um `Cubo` filho do mundo, com lado 2 e matriz identidade (fixo na origem do SRU). O cubo menor é outro `Cubo` filho do mundo, com escala 0,3 (lado 0,6) |
| "Órbita" do cubo (1,5) | O cubo menor é escalado e depois transladado para (2,2; 0; 0). A cada quadro recebe `MatrizRotacao(45°/s × Δt)`. A biblioteca **pré-multiplica** (`matriz = R · matriz`), então ele gira em torno da origem do pai (o SRU), no eixo Z. Ângulo positivo dá sentido anti-horário visto de +Z, que é a posição inicial da câmera. O passo usa o tempo do quadro: a velocidade não depende do FPS. A trajetória é um `Poligono` (círculo ciano no plano z = 0) |
| Uso correto da textura (1,5) | O `Cubo` tem coordenadas de textura por face: (0,0), (1,0), (1,1), (0,1) a partir do canto inferior esquerdo de cada face, visto de fora. A foto da equipe aparece "em pé" nas 6 faces do cubo maior. Usa a `Texture` da biblioteca, que inverte a imagem no carregamento para casar com o v para cima do OpenGL, e o `GL.Enable(EnableCap.DepthTest)` / `CullFace` explicados abaixo |
| Uso correto da iluminação (1,5) | Teclas **1 a 6** e **0**, com os shaders do LearnOpenTK Chapter2 (ver [Iluminação](#iluminação)) |
| Mouse posiciona a câmera sintética (1,5) | Arrastar com o botão esquerdo gira a câmera em volta do cubo maior: horizontal muda o azimute, vertical muda a elevação. A roda aproxima e afasta. A câmera **sempre olha para o centro** do cubo maior (ver [Câmera](#câmera-sintética)) |

### Teclas

| Tecla / mouse | Ação |
|---|---|
| Botão esquerdo (arrastar) | Gira a câmera em volta do cubo maior |
| Roda do mouse | Aproxima / afasta (raio de 2,5 a 30) |
| C | Volta a câmera para a posição inicial (0, 0, 6) |
| **0** | Sem iluminação (só a textura) |
| **1** | 2-BasicLighting |
| **2** | 4-LightingMaps |
| **3** | 5-LightCasters-DirectionalLights |
| **4** | 5-LightCasters-PointLights |
| **5** | 5-LightCasters-Spotlight |
| **6** | 6-MultipleLights |
| Enter | Pausa / retoma a órbita |
| Espaço | Seleciona o próximo objeto do grafo (cubo maior → cubo menor → trajetória) |
| P / M / G | Imprime o objeto selecionado / a matriz / o grafo |
| Setas, O / L | Translada o selecionado em X, Y / Z |
| PageUp / PageDown | Escala ×2 / ×0,5 em relação à origem |
| End / Home | Escala ×2 / ×0,5 em relação ao próprio centro |
| Y / U | Gira 10° em Z em relação à origem |
| R / T | Gira 10° em Z em relação ao próprio centro |
| I | Matriz identidade no selecionado |
| H / Esc | Ajuda / fecha |

As teclas de transformação vieram do `CG_N4_Exemplo` e servem para testar os ajustes. No exemplo a rotação ficava em 1 a 4, mas o enunciado reservou os números para a iluminação; por isso ela foi para Y/U e R/T. As teclas W/A/S/D do exemplo (câmera livre, estilo FPS) foram removidas, porque a câmera tem que olhar sempre para o centro do cubo maior.

### Ajustes no `Cubo.cs` (e no `___Arrumar.md`)

1. **Primitiva.** O exemplo desenhava as 6 faces (24 vértices) com **um único** `TriangleFan`. Um leque parte sempre do primeiro vértice, então só a primeira face saía certa e o resto virava triângulos atravessando o cubo. Agora cada face são 2 triângulos (`Triangles`, 36 vértices).
2. **Orientação das faces.** Cada face é listada a partir do canto inferior esquerdo, em sentido anti-horário visto de fora. As faces de trás, da esquerda e de baixo começavam em outro canto, e a textura saía girada nelas. O sentido anti-horário é o que o `GL.FrontFace(Ccw)` + `GL.CullFace(Back)` espera.
3. **Comentário trocado.** "Face direita" aparecia duas vezes; uma delas é a esquerda.
4. **P não imprimia o cubo.** O `ToString` estava em `#if CG_Debug`, mas a constante do `.csproj` é `CG_DEBUG` (o C# diferencia maiúsculas). Por isso só aparecia "gcgcg.Cubo".
5. **Depth test "não funcionava".**
   - A causa principal era o item 1: a geometria errada do leque, somada ao culling, escondia o cubo pequeno.
   - Além disso, a janela agora pede um buffer de profundidade explícito (`DepthBits = 24` no `Program.cs`) e usa `GL.DepthFunc(Less)`.
   - O comentário do exemplo dizia que o `CullFace` "desenha os dois lados da face", mas é o contrário: com `CullFace` ligado, só o lado da frente é desenhado.
   - Teste: selecione o cubo menor e use O / L para levá-lo para a frente ou para trás do maior.
6. **Home/End não ampliava o cubo pequeno.**
   - `MatrizEscalaXYZBBox` faz `matriz × (T(c)·S·T(−c))`, com o centro `c` da BBox no SRU. Isso só funciona enquanto a matriz é a identidade, como no cubo maior.
   - O cubo menor já está escalado e transladado, então o pivô ficava errado e ele "fugia".
   - O `Cubo` agora tem `EscalaNoCentro` e `RotacaoNoCentro`, que **pré-multiplicam** `T(c)·S·T(−c)` (é a mesma correção da Unidade 3 no `Poligono`).
   - Teste: selecione o cubo menor, aperte End e depois R/T. Ele cresce e gira em torno de si mesmo, sem sair da órbita.
7. **Textura e luz.** Cada vértice tem normal e coordenada de textura, num VAO próprio do `Cubo` (posição + normal + UV).
8. **Redimensionar a janela.** O `OnResize` do exemplo não atualizava o `AspectRatio` da câmera, e a cena deformava.
9. **W dos pontos.** O construtor de cópia `Ponto4D(Ponto4D)` da biblioteca não copia o W, que fica 0. Com W = 0 a translação da matriz não é aplicada ao ponto, e a BBox do cubo menor ficava presa na origem, o que também atrapalhava o End/Home. O `Cubo` cria os pontos com `new Ponto4D(x, y, z)` (W = 1). A biblioteca não foi alterada nesse ponto.

### Iluminação

Todos os modos usam o mesmo vertex shader, [`iluminacao.vert`](CG_N4/Shaders/iluminacao.vert), o do LearnOpenTK com posição, normal e UV. Muda só o fragment shader e os uniforms, em [`Iluminacao.cs`](CG_N4/Iluminacao.cs). A foto é o mapa difuso. O mapa especular ([`Imagens/especular.png`](CG_N4/Imagens/especular.png)) tem a moldura brilhante e o centro fosco, como o `container2_specular` do tutorial.

| Tecla | Tela do LearnOpenTK | Shader | O que observar |
|---|---|---|---|
| 0 | — | `textura.frag` | Só a textura, sem sombreamento |
| 1 | 2-BasicLighting | `basic_lighting.frag` | Phong (ambiente 0,1 + difusa + especular 0,5). A lâmpada branca mostra a luz em (2; 2,5; 3). Adaptação: a cor do objeto vem da textura |
| 2 | 4-LightingMaps | `lighting_maps.frag` | O brilho especular aparece só na moldura (mapa especular) |
| 3 | 5-LightCasters-DirectionalLights | `luz_direcional.frag` | Luz sem posição, direção (−0,2; −1; −0,3): o topo fica claro, a face de baixo escura |
| 4 | 5-LightCasters-PointLights | `luz_pontual.frag` | Luz na lâmpada, com atenuação pela distância |
| 5 | 5-LightCasters-Spotlight | `luz_spot.frag` | "Lanterna" presa à câmera (cone de 12,5° a 17,5°). Como a câmera sempre olha para o centro, o foco cai no cubo maior |
| 6 | 6-MultipleLights | `multiplas_luzes.frag` | Direcional + 4 pontuais (4 lâmpadas) + spot da câmera |

Escala da cena: o cubo maior tem lado 2 e a câmera fica a 6 unidades, um pouco maior que no tutorial. Por isso, nas luzes com atenuação foram usados os coeficientes do LearnOpenGL para alcance de 100 (linear 0,045 e quadrático 0,0075); com os do tutorial (0,09 e 0,032) a cena ficava escura. Os demais valores (ambiente, difusa, especular, brilho 32, ângulos do spot) são os do tutorial.

### Câmera sintética

[`CameraOrbital.cs`](CG_N4/CameraOrbital.cs) usa a `Camera` da biblioteca, que é do tipo primeira pessoa: a direção de visão vem de `Yaw` e `Pitch`.

- A posição anda numa esfera em volta da origem: `raio · (cos e · sin a, sin e, cos e · cos a)`, com `a` = azimute e `e` = elevação.
- Para olhar sempre para o centro, a direção de visão tem que ser o oposto da posição. Daí `Pitch = −e` e `Yaw = atan2(−cos a, −sin a)`.
- A elevação fica limitada a ±89°, o mesmo limite do `Pitch` da `Camera`, para não virar de ponta-cabeça no polo.
- Com `a = e = 0`, a câmera fica em (0, 0, 6) olhando para −Z. É o `Yaw = −90°` inicial da própria `Camera`.
- FOV de 60° (a `Camera` usa 90° por padrão).

### Capturas

Ficam em [`Capturas/`](../Capturas/), com o prefixo `CG_N4_`, tiradas do programa em execução.

| Arquivo | O que mostra |
|---|---|
| `CG_N4_inicial.png` | Cena inicial: cubo maior com a foto, cubo menor na trajetória (círculo ciano), eixos do SRU |
| `CG_N4_orbita_1..3.png` | Três quadros com 0,7 s de intervalo: o cubo menor anda no sentido anti-horário |
| `CG_N4_camera_frente.png`, `..._girada.png`, `..._tras.png`, `..._lateral.png`, `..._cima.png`, `..._baixo.png` | Câmera posicionada com o mouse (arrastar): de todos os lados ela continua olhando para o centro do cubo maior, e a foto aparece em pé em todas as faces |
| `CG_N4_iluminacao_0..6.png` | Os 7 modos de iluminação (teclas 0 a 6), com a câmera girada para mostrar três faces |
| `CG_N4_camera_roda_aproxima.png`, `..._afasta.png` | Roda do mouse aproximando e afastando a câmera |
| `CG_N4_profundidade_na_frente.png`, `..._atras.png` | Teste de profundidade: o cubo menor (O/L) na frente cobre o maior; atrás, só aparece a parte que fica para fora |
| `CG_N4_ajuste_end_escala_no_centro.png`, `..._R_rotacao_no_centro.png`, `..._orbita_com_cubo_ampliado.png`, `..._home_volta_ao_tamanho.png` | Cubo menor ampliado e girado em torno do próprio centro, sem sair da órbita |
| `CG_N4_tecla_P.txt` | Saída da tecla P com o cubo menor selecionado: os 36 vértices originais e transformados e a BBox |

A foto da equipe está em `Imagens/foto_equipe.jpg`, recortada em formato quadrado para não deformar nas faces do cubo.

### Decisões de implementação

- **Mudança na `CG_Biblioteca` (única).**
  - Em `Objeto.DesenharInterno`, o trecho "liga o VAO, seta os uniforms e chama `DrawArrays`" virou o método `protected virtual DesenharGeometria(Matrix4 matrizModelo, Camera camera)`. O comportamento padrão é idêntico ao anterior; Unidade2 e Unidade3 compilam e funcionam sem mudança (`dotnet build Atividade2.slnx`).
  - O `Cubo` sobrescreve esse método para desenhar com o próprio VAO e os shaders de iluminação. Assim ele continua dentro do grafo de cena: a matriz global vem do percurso do grafo, e seleção, BBox e `ToString` continuam funcionando.
  - A alternativa sem mexer na biblioteca seria o `Mundo` desenhar o cubo "por fora". Mas o `Objeto` desenharia a geometria-base de novo por baixo, na mesma profundidade (z-fighting).
- **Cubo menor filho do mundo, não do cubo maior:** assim, ampliar o cubo maior (PageUp/End) não muda o raio da órbita.
- **Lâmpadas fora do grafo do mundo.** Os cubinhos brancos ficam em raízes separadas (`Objeto` sem pai): só aparecem nos modos com luz posicional (1, 2, 4 e 6) e não entram na seleção com Espaço. Eles usam o desenho padrão do `Objeto` (cor sólida, `shader.vert` + `shaderBranca.frag`).
- **Eixos do SRU com 3 unidades:** com os 0,5 do exemplo, ficavam escondidos dentro do cubo maior. O eixo Z (azul) é o eixo da órbita.
