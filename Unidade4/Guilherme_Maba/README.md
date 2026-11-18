# Atividade 4 (individual): TCC2 de Vinicius Vanelli

**Aluno:** Guilherme Maba  
**Disciplina:** Computação Gráfica, FURB 2026/2, noturno. **Professor:** Dalton Solano dos Reis  
**Enunciado:** <https://github.com/mais-um-vini-vanelli/tcc2/tree/main#atividades> (release `v0.1.0`)

Conteúdo desta pasta:

| Pasta | O que tem |
|---|---|
| [`prints/`](prints/) | Prints de tela do editor (`editor.exe`) |
| [`paineis/`](paineis/) | Comparações lado a lado das renderizações de cada atividade |
| [`renders/`](renders/) | Todos os PNGs gravados pelo `viewer.exe`, um por buffer (`color`, `depth`, `normal`, `uv`, `ray_count`, `bvh_heatmap`) |
| [`estatisticas/`](estatisticas/) | Saída do terminal do `viewer.exe` em cada renderização |
| [`cenas/`](cenas/) | As cenas `.tcc2`, que abrem no editor pelo botão `Open` |

As cenas foram escritas no formato `.tcc2` (o mesmo que `editor/io/write.gd` grava) por um script, [`cenas/gerar_cenas.py`](cenas/gerar_cenas.py). Os prints do editor foram tirados por [`cenas/capturador.gd`](cenas/capturador.gd), que roda dentro do `editor.exe`: ele abre as cenas, liga os modos (Camera POV, Pick Triangle, Trace Ray, BVH) e salva a imagem da janela. As renderizações foram feitas com o `viewer.exe` do release, a partir da raiz do repositório do TCC:

```powershell
.\target\release\examples\viewer.exe cenas\a1_cena.tcc2 --renderer rasterizer
.\target\release\examples\viewer.exe cenas\a1_cena.tcc2 --renderer raytracer
```

## 1. Montar e renderizar uma cena

A cena `a1_cena.tcc2` tem:
- uma câmera `Perspective` enquadrando tudo;
- um chão, que é um cubo esticado (escala 14 × 0,2 × 14);
- uma esfera azul;
- um cubo verde;
- um cubo vermelho filho da esfera (girar ou escalar a esfera leva o filho junto);
- uma luz `Directional`, uma luz `Point` laranja e uma luz `Environment`, que dá a cor do fundo.

Hierarquia: `CuboFilho` dentro de `Esfera`. A luz pontual tem cor laranja e intensidade 12, e a esfera tem raio 1 com escala 1,15 e rotação Y de 35°.

![Hierarquia](prints/01_hierarquia_cubo_filho_da_esfera.png)
![Luz pontual](prints/02_luz_pontual_cor_intensidade.png)
![Esfera](prints/03_esfera_raio.png)

Preview com `Camera POV`:

![Camera POV](prints/04_camera_pov.png)

Renderização pelo `viewer.exe`:

![Atividade 1](paineis/atividade1_rasterizer_vs_raytracer.png)

No rasterizador, cada objeto é desenhado sem saber dos outros, então não há sombra. No ray tracer, os raios de sombra mostram as sombras da esfera, do cubo filho e do cubo verde no chão.

## 2. Parâmetros de cena

Os parâmetros do nó `Scene` no editor:

![Parâmetros: rasterization e ray tracing](prints/05_parametros_da_cena_raster_raytracing.png)
![Parâmetros: shading e output](prints/05b_parametros_da_cena_shading_output.png)

![Backface cull e depth test](paineis/atividade2_backface_depth.png)

| Rasterizador | `primitive_tests` | `backfaces_culled` |
|---|---:|---:|
| Padrão | 885.260 | 574 |
| Sem `backface cull` | 1.793.885 | **0** |

- **Sem `backface cull`:** `backfaces_culled` zera, e o rasterizador passa a processar também as faces de trás (o número de testes dobra). A imagem fica igual porque os objetos são fechados e o depth test esconde o interior. O custo, porém, aumenta.
- **Sem `depth test`:** o pixel fica com quem é desenhado por último. Nesta cena o chão é o último da lista, então ele cobre a esfera e os cubos.

![Aceleração](paineis/atividade2_aceleracao.png)

| Ray tracer, `acceleration` | `primitive_tests` | `bvh_nodes_visited` | `tlas_depth` | `bvh_build_time` |
|---|---:|---:|---:|---:|
| `brute_force` | 4.151.844 | 0 | 0 | 0 ns |
| `bvh_median` | 2.018.102 | 2.728.158 | 2 | 15,9 µs |
| `bvh_sah` | 458.953 | 3.543.500 | 4 | 19,7 µs |

Os três modos geram a mesma imagem e disparam o mesmo número de raios (1.037.961). Comparado com a força bruta, o `bvh_sah` faz cerca de 9 vezes menos testes de interseção com primitivas. Em troca, ele visita mais nós da árvore e leva um pouco mais para construí-la. A *Surface Area Heuristic* corta onde o custo esperado é menor, e não no meio, então gera uma árvore mais funda (4 níveis contra 2) e que descarta mais objetos por raio. O `bvh_heatmap` mostra onde a travessia custou mais. Na força bruta ele fica preto, porque não existe BVH.

## 3. Parâmetros de material

Os materiais foram alterados na esfera e renderizados nos dois modos ([`renders/`](renders/), arquivos `a3_*`). A seção `Material` no editor, com o `Albedo` em `Map` e com transparência 0,9 / IOR 1,5:

![Material: albedo map](prints/06_material_albedo_map.png)
![Material: transparência](prints/07_material_transparencia_ior.png)

![Roughness e metallic](paineis/atividade3_roughness_metallic.png)

- **Roughness 0 → 1:** o brilho especular começa pequeno e concentrado, depois abre e perde intensidade.
- **Metallic 1:** o difuso some, o objeto escurece e só reflete, e o especular fica com a cor do `Albedo` (azul).

![Emissive e albedo map](paineis/atividade3_emissive_albedo.png)

- **Emissive** amarelo com `Strength` 3: a esfera brilha sem depender das luzes.
- **Albedo** com `Kind = Map` e a textura `BrickWall_Albedo`: a textura é amostrada pelas coordenadas UV da esfera.

![Transparência e índice de refração](paineis/atividade3_transparencia.png)

- **Transparency** 0,9: o rasterizador não tem reflexo nem refração, então a esfera continua opaca.
- No ray tracer:
  - com IOR 1,0 o raio atravessa sem desviar;
  - com 1,5 (vidro) a imagem atrás aparece invertida e distorcida;
  - com 2,4 (diamante) o desvio é ainda maior.
- Os raios secundários sobem de 1,04 milhão para 1,38 milhão.

## 4. Previews do editor

**Pick Triangle.** Com o mouse sobre o cubo verde, o triângulo sob o cursor acende. Depois do clique, o resto da cena some e o triângulo (instância 3, face 0) aparece em cada etapa: local (vermelho tracejado), recorte (verde), linhas de projeção (roxo) e frustum da câmera (amarelo).

![Pick Triangle: hover](prints/08_pick_triangle_hover.png)
![Pick Triangle: etapas](prints/09_pick_triangle_etapas.png)

**Trace Ray**, na esfera de vidro (`a3_transparencia_ior_1.5`). A lupa mostra os pixels ampliados. Depois do clique aparecem:
- o raio primário (branco);
- os raios de sombra até as luzes (amarelo);
- a reflexão (azul);
- a refração atravessando a esfera (lilás);
- as normais nos pontos de acerto (verde).

![Trace Ray: lupa](prints/10_trace_ray_lupa.png)
![Trace Ray: raios](prints/11_trace_ray_raios.png)

**BVH.** As caixas da árvore, uma cor por nível. Com `bvh_median`, a árvore tem 2 níveis. Com `bvh_sah`, tem 4 níveis e as caixas ficam mais justas em volta de cada objeto, o que bate com a tabela da Atividade 2: menos testes de primitiva por raio.

![BVH median](prints/12_bvh_bvh_median.png)
![BVH SAH](prints/13_bvh_bvh_sah.png)
