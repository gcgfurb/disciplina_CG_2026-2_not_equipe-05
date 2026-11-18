# Unidade 4 — TCC2

**Nicholas Morbeck Nigro**

## 1. Montagem da cena

A cena `01_Cena.tcc2` tem um cubo achatado como chão, uma esfera azul e um cubo laranja como filho da esfera. Usei uma câmera em perspectiva, uma luz direcional branca fria e uma luz pontual quente. Ao girar ou escalar a esfera no editor, o cubo acompanha a transformação porque sua posição, rotação e escala são locais à esfera.

A pasta `Evidencias` contém a captura do modo Camera POV e os PNGs produzidos pelo rasterizador e pelo ray tracer. Na cena padrão, o ray tracer produz sombras no chão que não aparecem na saída do rasterizador.

## 2. Parâmetros da cena

| Experimento | Resultado |
| --- | --- |
| Desligar Backface Cull | Triângulos descartados: 546 → 0. Os testes registrados pelo rasterizador passaram de 822.829 a 1.398.879. Com os objetos fechados, vistos de fora, e o teste de profundidade ativo, o PNG de cor ficou idêntico. |
| Desligar Depth Test | O chão, desenhado depois dos objetos, cobre partes da esfera e do cubo que deveriam estar à frente dele. |
| Trocar Acceleration | A imagem de ray tracing ficou idêntica nos três modos. O número de testes de primitivas diminuiu com a BVH. |

| Aceleração (ray tracer) | Testes de primitivas | Nós BVH visitados | Tempo de construção BVH nesta execução |
| --- | ---: | ---: | ---: |
| Brute force | 2.739.255 | 0 | — |
| BVH median | 1.075.160 | 1.540.776 | 7,531 µs |
| BVH SAH | 545.492 | 1.540.776 | 7,061 µs |

O tempo é uma medição pontual da construção da BVH. As contagens e os demais dados do render estão em `Evidencias/Estatisticas.txt`. O seletor **Acceleration** afeta o ray tracer, por isso a comparação acima foi executada nesse modo.

## 3. Materiais

Cada variante parte da cena original. Os testes de material foram feitos na esfera.

- **Roughness 0 e 1.** A reflexão especular fica concentrada com rugosidade baixa e mais espalhada com rugosidade alta.
- **Metallic 0 e 1.** Com metalicidade 1, a componente difusa some e o reflexo especular recebe a cor azul do albedo.
- **Emissive.** A esfera ganha uma contribuição rosa própria, com força 2,6.
- **Albedo Map.** A cor constante foi trocada por uma textura quadriculada incorporada ao arquivo.
- **Transparency / Refractive Index.** Comparei índices 1,0, 1,5 e 2,4 com transparência de 0,91. O ray tracer deixa ver o chão através da esfera com distorções diferentes. O rasterizador mostra essencialmente o mesmo resultado nos três índices.

## 4. Visualizações do editor

- **Pick Triangle.** A captura mostra um triângulo do cubo e os contornos que representam as etapas de projeção e recorte.
- **Trace Ray.** A captura usa a cena com índice 1,5 para mostrar raios primários, de sombra, de reflexão e de refração no pixel selecionado.
- **BVH.** A captura mostra os volumes que agrupam os objetos até a profundidade 2. As teclas `+` e `-` mudam o nível mostrado no editor.

## Como abrir e reproduzir

Baixe o `editor.zip` e o `exemplos.zip` do [release v0.1.0](https://github.com/mais-um-vini-vanelli/tcc2/releases/tag/v0.1.0). No editor, use **Open** para abrir `01_Cena.tcc2` ou uma cena de `Variacoes`. Extraia `exemplos.zip` na raiz do [repositório do TCC2](https://github.com/mais-um-vini-vanelli/tcc2) e, nessa raiz, execute os comandos no PowerShell, trocando o caminho da cena pelo caminho no seu PC.

```powershell
.\target\release\examples\viewer.exe "C:\caminho\01_Cena.tcc2" --renderer rasterizer
.\target\release\examples\viewer.exe "C:\caminho\01_Cena.tcc2" --renderer raytracer
```

Os PNGs novos aparecem em `examples/renders`. Use o mesmo comando com as cenas de `Variacoes` para repetir os testes.
