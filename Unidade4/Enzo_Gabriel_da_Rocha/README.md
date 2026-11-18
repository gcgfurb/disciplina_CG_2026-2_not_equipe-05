# Atividade 4 individual · TCC2 de Vinicius Vanelli

**Enzo Gabriel da Rocha** · Computação Gráfica · FURB · 2026/2 · Noturno

**Professor** Dalton Solano dos Reis

Os experimentos usam a cena **Âmbar e azul** e os executáveis do TCC2 `v0.1.0`. [Enunciado da Unidade 4](https://github.com/dalton-reis/disciplina_CG_2026-2_not/blob/main/Unidade4/Atividade4.md) · [Exercícios do TCC2](https://github.com/mais-um-vini-vanelli/tcc2#atividades)

## 1. Montagem e renderização

A cena tem uma câmera em perspectiva, um chão feito de um cubo achatado, a `Esfera_Ambar`, o `Cubo_Azul` e o `Cubo_Satelite`, que é filho da esfera. A luz direcional é quente e a luz pontual é azul-clara, com intensidade 24. Uma luz de ambiente define a cor de fundo.

A esfera tem raio `0,94` e escala uniforme `1,1` na cena base. Ao girar a esfera em Z e aumentar sua escala, o cubo satélite mudou de posição junto com ela. O teste foi feito na prévia e a cena principal foi mantida na configuração da comparação. [Hierarquia](prints/01_hierarquia.png) · [Transformação da esfera e do filho](prints/01b_transformacao_do_pai.png) · [Luz pontual](prints/02_luz_pontual.png) · [Raio da esfera](prints/03_raio_esfera.png) · [Camera POV](prints/04_camera_pov.png)

![Cena Âmbar e azul renderizada com rasterização e ray tracing](paineis/01_rasterizador_e_ray_tracer.png)

O ray tracer mostra as sombras projetadas no chão. Na saída do rasterizador, os objetos exibem a iluminação das próprias superfícies e o chão fica sem essas sombras.

## 2. Parâmetros da cena

Cada variante altera um parâmetro por vez. As câmeras, os materiais, a ordem dos objetos e a resolução de 960 × 640 são os mesmos. [Rasterization e Ray Tracing](prints/05_parametros_cena.png) · [Shading e Output](prints/05b_shading_e_output.png)

![Comparação com backface cull e depth test desativados separadamente](paineis/02_culling_e_profundidade.png)

| Rasterizador | `primitive_tests` | `backfaces_culled` |
| --- | ---: | ---: |
| Padrão | 1.202.588 | 560 |
| Sem `backface_cull` | 2.429.077 | 0 |
| Sem `depth_test` | 1.202.588 | 560 |

- Com `backface_cull` desligado, o número de testes passou de 1,20 para 2,43 milhões. A imagem final continuou idêntica porque as malhas são fechadas e o teste de profundidade continuou selecionando a superfície mais próxima.
- Sem `depth_test`, a plataforma, que é desenhada por último, sobrescreveu pixels dos objetos onde as projeções se sobrepõem.

| Aceleração no ray tracer | `primitive_tests` | `bvh_nodes_visited` | Profundidade da TLAS | `bvh_build_time` |
| --- | ---: | ---: | ---: | ---: |
| `brute_force` | 5.063.516 | 0 | 0 | 0 ns |
| `bvh_median` | 2.433.646 | 3.345.636 | 2 | 1,2044 ms |
| `bvh_sah` | 594.542 | 4.445.666 | 4 | 88,8 µs |

Os três modos geraram arquivos `color` idênticos e lançaram 1.265.879 raios. O `bvh_sah` fez cerca de 8,5 vezes menos testes de primitivas que a força bruta. Em relação à mediana, a SAH visitou mais nós e testou menos primitivas. Os tempos na tabela são de uma execução e medem a construção da árvore. [Saídas do visualizador](estatisticas/)

![Mapas de visitas aos nós da BVH nos três modos de aceleração](paineis/03_mapas_bvh.png)

## 3. Parâmetros de material

Os testes alteram o material da `Esfera_Ambar`. Cada variante tem imagens dos dois renderizadores. [Cenas de teste](cenas/) · [Renderizações](renders/)

![Variações de roughness e metallic na esfera](paineis/04_roughness_e_metallic.png)

- **Roughness.** Com `0,0`, o brilho especular é concentrado. Em `0,5` e `1,0`, o realce se espalha e perde intensidade no centro.
- **Metallic.** Ao passar de `0` para `1`, com `Roughness` fixo em `0,22`, a esfera escurece e o brilho especular assume o tom do albedo.

![Emissão rosa e textura de mosaico na esfera](paineis/05_emissive_e_albedo.png)

- **Emissive.** A emissão rosa com `Strength = 2,7` acrescenta luz à superfície da esfera mesmo onde a iluminação direta é fraca.
- **Albedo.** Em `Map`, a esfera usa uma textura de mosaico embutida na cena e amostrada pelas coordenadas UV. [Albedo Map no editor](prints/06_albedo_mosaico.png)

![Rasterização e ray tracing com transparência de 0,91 e três índices de refração](paineis/06_transparencia_e_ior.png)

Com `Transparency = 0,91`, a esfera permanece visualmente opaca nos renders do rasterizador. No ray tracer, o fundo aparece através da esfera. Em IOR `1,0`, o raio transmitido segue sem desvio. Em `1,5` e `2,4`, a borda da plataforma aparece em posições e formas diferentes na imagem refratada. Os renders transparentes lançaram cerca de 1,71 milhão de raios, ante 1,27 milhão na cena base. [Transparência e IOR no editor](prints/07_transparencia.png)

## 4. Prévias do editor

- **Pick Triangle.** O cursor destaca um triângulo do `Cubo_Azul`. Após a seleção, a prévia mostra a instância 2, face 1, durante a transformação e projeção, incluindo o frustum, o recorte e as linhas de projeção. [Triângulo destacado](prints/08_pick_triangle_hover.png) · [Etapas da projeção](prints/09_pick_triangle_etapas.png)
- **Trace Ray.** No pixel `(421, 298)` da esfera com IOR `1,5`, a lupa permite escolher o ponto e o editor desenha os raios primário (branco), de sombra (amarelo), de reflexão (azul) e de refração (lilás). As normais aparecem em verde. [Lupa](prints/10_trace_ray_lupa.png) · [Traçado dos raios](prints/11_trace_ray_raios.png)
- **BVH.** A prévia mostra duas camadas de caixas com mediana e quatro com SAH. Na SAH, as caixas dos níveis mais profundos delimitam grupos menores. As teclas `+` e `-` mudam o nível exibido. [BVH median](prints/12_bvh_median.png) · [BVH SAH](prints/13_bvh_sah.png)

## Como abrir e renderizar

1. Baixe e extraia `editor.zip` e `exemplos.zip` da versão usada na atividade. [Release v0.1.0](https://github.com/mais-um-vini-vanelli/tcc2/releases/tag/v0.1.0)
2. Execute `editor.exe`, clique em `Open` e abra [`a1_ambar_e_azul.tcc2`](cenas/a1_ambar_e_azul.tcc2) ou uma variante da pasta [`cenas/`](cenas/).
3. No PowerShell, entre na pasta onde `exemplos.zip` foi extraído. Ajuste `$entrega` para apontar para esta pasta da atividade e execute os comandos abaixo. Feche a janela do visualizador com `Esc` entre as execuções.

```powershell
$entrega = 'C:\caminho\para\Unidade4\Enzo_Gabriel_da_Rocha'
$cena = Join-Path $entrega 'cenas\a1_ambar_e_azul.tcc2'
.\target\release\examples\viewer.exe $cena --renderer rasterizer
.\target\release\examples\viewer.exe $cena --renderer raytracer
```

O programa grava os buffers em `examples/renders/` e imprime as métricas no terminal. A entrega inclui os [prints do editor](prints/), os [painéis comparativos](paineis/), os [buffers do visualizador](renders/) e os [logs](estatisticas/).
