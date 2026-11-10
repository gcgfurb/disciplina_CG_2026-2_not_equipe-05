# Computação Gráfica — Atividade 3: Editor Vetorial 2D

**Alunos:** Enzo Gabriel da Rocha, Guilherme Maba, Nicholas Nigro, João Arthur  
**Disciplina:** Computação Gráfica — FURB, 2026/2, noturno  
**Professor:** Dalton Solano dos Reis

O projeto único `CG_N3` resolve os 14 itens de `Unidade3/Atividade3`. Ele foi feito a partir do `CG_N3_Exemplo` e usa a `CG_Biblioteca` da raiz sem alterações. A diretiva `CG_Privado` continua desabilitada.

Enunciado: https://github.com/dalton-reis/disciplina_CG_2026-2_not/blob/main/Unidade3/Atividade3/README.md  
Versão consultada: commit `6742e9d17c348987449fa7fb9def3192c98d5ea4`.

## Como executar

É igual à Atividade 2 (SDK .NET 10). Abra `Unidade3/CG_N3/CG_N3.code-workspace` no VS Code e execute. Pelo terminal, dentro de `Unidade3/CG_N3`, use `dotnet run`. O console mostra a ajuda; a tecla **H** imprime de novo. O título da janela mostra o estado: o polígono selecionado, o pai dele, a cor, se está aberto ou fechado e quantos vértices tem.

## Itens e controles

| Item | Tecla / mouse | Como foi feito |
|---|---|---|
| 1. Especificação | — | Diagrama de classes em [`CG_N3/plantuml`](CG_N3/plantuml). Abra `include.puml` e gere o SVG com a extensão PlantUML |
| 2. Polígono: adicionar | Botão direito; Enter | O primeiro clique cria o polígono. Cada clique seguinte fixa um vértice. Enter finaliza; um clique com o botão esquerdo também finaliza e já faz a seleção. Se o polígono ficar com menos de 2 vértices, é descartado |
| 3. Polígono: remover | D | `ObjetoRemover` também remove os filhos |
| 4. Vértice: mover | V (segurar) | O vértice mais próximo do mouse segue o mouse. Só as coordenadas mudam; a matriz não |
| 5. Vértice: remover | E | Remove o vértice mais próximo do mouse. Com menos de 2 vértices, o polígono é removido |
| 6. Rastro | — | Durante o desenho, o último vértice acompanha o mouse |
| 7. Aberto/fechado | P | Alterna `LineLoop` / `LineStrip` |
| 8. Cores | R, G, B | Troca o shader do polígono selecionado |
| 9. Seleção | Botão esquerdo | Primeiro testa a BBox e depois a Scan Line. Uma linha (2 vértices) não tem área, então é selecionada clicando a até ~8 px dela. Clicar fora de tudo deixa `objetoSelecionado = null` (sem BBox) |
| 10. Translação | Setas | Apenas a matriz |
| 11. Escala | Home / End | Em relação ao centro da BBox (ponto amarelo), apenas a matriz |
| 12. Rotação | 3 / 4 | Em relação ao centro da BBox, apenas a matriz |
| 13. Grafo: selecionar | Botão direito com um polígono selecionado | O novo polígono é filho do selecionado |
| 14. Grafo: transformação | — | Transformar o pai leva os filhos junto (matriz global acumulada no desenho, na seleção e na edição) |

Ao segurar uma seta, Home/End ou 3/4, a transformação se repete. O ponto magenta indica o vértice que V e E vão afetar.

Teclas extras, que vieram do exemplo e não são exigidas: PageUp/PageDown e 1/2 aplicam escala e rotação na origem do pai; Espaço passa ao próximo objeto do grafo; N desseleciona; F imprime o grafo; T imprime o objeto; M imprime a matriz; I volta à identidade; Esc fecha.

**Para criar um polígono no mundo, e não como filho:** clique com o botão esquerdo numa área vazia (ou tecle N) antes do botão direito. Depois do Enter, o polígono novo fica selecionado. Por isso, o próximo botão direito cria um filho dele.

## Decisões de implementação

- **Espaços de coordenadas.** O clique passa da tela para o SRU com `Utilitario.NDC_TelaSRU`, sem alterar o Ortho. Depois vai do SRU ao espaço do objeto pela inversa da matriz global (`MatrizGlobalInversa`), que acumula as matrizes do grafo de cena. Os vértices são sempre guardados no espaço local.
- **Seleção (item 9).** A BBox é testada no SRU, pois é a BBox desenhada; ela é recalculada com a matriz global atual. A Scan Line roda no espaço local, sobre os vértices originais. Cada segmento conta numa faixa semiaberta em y, então um vértice exatamente na altura do clique não é contado duas vezes. Os objetos são testados do último desenhado para o primeiro, com filhos antes dos pais: assim, um filho desenhado em cima do pai pode ser selecionado. O `Objeto.ScanLine` da biblioteca testa o pai primeiro, o que tornaria esse filho inalcançável.
- **Escala e rotação no centro da BBox (itens 11 e 12).** Os métodos `MatrizEscalaXYZBBox` e `MatrizRotacaoZBBox` da biblioteca fazem `matriz × (T·S·T⁻¹)` com o centro da BBox no SRU. Isso só funciona enquanto a matriz é identidade. Depois de uma translação, o pivô muda de lugar: um polígono movido para centro (0,8; 0,5) e escalado 2× vai parar em (0,5; 0,5). Por isso, `Poligono` compõe `T(c)·S·T(−c)` por pré-multiplicação (`MatrizTranslacaoXYZ`, `MatrizEscalaXYZ`, `MatrizRotacao`), com o centro `c` levado ao espaço do pai.
- **Translação de filhos.** A seta é convertida para o espaço do pai como vetor (w = 0). Desse modo, a seta → sempre leva para a direita na tela, mesmo que o pai esteja girado.
- **Classes da Unidade 2.** `Poligono` e `Ponto` vêm dos exemplos. O `Ponto` é usado como marcador do vértice mais próximo e fica fora do grafo do editor, num objeto raiz auxiliar: não pode ser selecionado nem removido.
