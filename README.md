# Computação Gráfica — Atividade 2 completa

**Alunos:** Enzo Gabriel da Rocha, Guilherme Maba, Nicholas Nigro, João Arthur  
**Disciplina:** Computação Gráfica — FURB, 2026/2, noturno  
**Professor:** Dalton Solano dos Reis

Implementação dos cinco exercícios de `Unidade2/Atividade2`, em cinco projetos independentes. A base é o projeto `CG_N2_Exemplo` do repositório da disciplina. A pasta `CG_Biblioteca` contém os arquivos C# e o projeto originais usados como dependência. A diretiva `CG_Privado` permanece desabilitada.

Enunciado: https://github.com/dalton-reis/disciplina_CG_2026-2_not/blob/main/Unidade2/Atividade2/README.md  
Versão consultada: commit `ce2d4a3241a6e450a439f927b3280d4f117ae395`.

## Como executar no Windows

1. Instale o **SDK .NET 10**, versão exigida pelo repositório. É necessário o SDK para compilar; somente o runtime não basta: https://dotnet.microsoft.com/download/dotnet/10.0.
2. Extraia o ZIP mantendo `CG_Biblioteca` na raiz e os projetos dentro de `Unidade2`.
3. Abra o terminal nessa pasta e execute `dotnet --version`. O resultado deve começar por `10.`.
4. Para abrir um dos exercícios, execute `executar_windows.bat` e escolha de 1 a 5. Outra opção é usar os comandos abaixo.

```powershell
dotnet run --project Unidade2/CG_N2_1/CG_N2_1.csproj
dotnet run --project Unidade2/CG_N2_2/CG_N2_2.csproj
dotnet run --project Unidade2/CG_N2_3/CG_N2_3.csproj
dotnet run --project Unidade2/CG_N2_4/CG_N2_4.csproj
dotnet run --project Unidade2/CG_N2_5/CG_N2_5.csproj
```

Execute um comando por vez. A tecla **Esc** fecha a janela. O primeiro comando restaura os pacotes NuGet e precisa de acesso à internet. As versões do exemplo foram mantidas: **OpenTK 4.9.4** e **StbImageSharp 2.30.15**.

Para compilar todos os projetos de uma vez:

```powershell
dotnet build Atividade2.slnx
```

## Como abrir no VS Code

Abra o arquivo `CG_N2_1.code-workspace`, por exemplo, na pasta `Unidade2/CG_N2_1`. Cada exercício tem seu próprio workspace e configurações de compilação e depuração. Com a extensão C# instalada, use F5, ou execute o comando `dotnet run` no terminal. Os workspaces incluem a biblioteca na posição correta.

## Exercícios e controles

| Projeto | Implementação | Teclas |
|---|---|---|
| CG_N2_1 | Círculo de raio 0,5, no centro do SRU, com 72 pontos de tamanho 5 | Esc |
| CG_N2_2 | Alternância entre as sete primitivas exigidas | Espaço alterna; Esc fecha |
| CG_N2_3 | Sr. Palito com pés na origem, raio inicial 0,5 e ângulo inicial 45 graus | Q/W movem; A/S diminuem/aumentam o raio; Z/X diminuem/aumentam o ângulo |
| CG_N2_4 | Spline de Bézier cúbica; curva amarela e poliedro ciano | Espaço seleciona; C/B/E/D movem; + aumenta a quantidade de pontos; vírgula diminui |
| CG_N2_5 | Joystick com dois círculos, centro e BBox interna | C/B/E/D movem o centro menor; Esc fecha |

Clique na janela para que ela receba o teclado. Nos projetos 3, 4 e 5, manter a tecla pressionada produz movimento contínuo. O título da janela mostra o estado atual.

## O que explicar ao professor

### 1. Círculo no centro do SRU

`Circulo.cs` herda de `Objeto`, seguindo as classes de exemplo. Para cada um dos 72 pontos, calcula o ângulo `i * 360 / 72`, ou seja, um intervalo de 5 graus. Usa `Matematica.GerarPtosCirculo`, da biblioteca fornecida, para obter as coordenadas com seno e cosseno. Não usa uma primitiva pronta de círculo.

A origem é `(0,0)`, o raio é 0,5 e a primitiva é `Points`, com tamanho 5. Os eixos positivos X e Y têm comprimento 0,5. O fundo é lilás acinzentado; os pontos são amarelos, X é vermelho e Y é verde, seguindo o executável de referência. A biblioteca também exibe a BBox amarela e seu ponto central de depuração.

### 2. Primitivas geométricas

São mantidos os mesmos quatro vértices de `Retangulo.cs`. Ao pressionar Espaço, muda somente `PrimitivaTipo`:

1. Points: desenha os vértices separadamente.
2. Lines: interpreta os vértices em pares independentes.
3. LineLoop: conecta os vértices e fecha o contorno.
4. LineStrip: conecta vértices consecutivos, sem fechar automaticamente.
5. Triangles: interpreta cada grupo completo de três vértices como um triângulo; com quatro vértices, o último não forma outro triângulo.
6. TriangleStrip: forma triângulos compartilhando vértices consecutivos.
7. TriangleFan: forma triângulos usando o primeiro vértice como referência comum.

A sequência volta para Points depois de TriangleFan. O resultado muda porque a mesma lista de vértices passa a ser interpretada de outra maneira.

### 3. Sr. Palito

`EstadoPalito.cs` guarda o pé, o raio e o ângulo. A posição da cabeça é calculada por:

`cabeca = pe + Matematica.GerarPtosCirculo(angulo, raio)`.

`SrPalito.cs` utiliza um `SegReta` para representar o corpo, como no executável de referência do professor. Os extremos representam o pé e a cabeça. O cálculo polar é o mesmo utilizado em `Circulo.cs`, mantido no projeto como referência da primeira atividade. Q/W deslocam os pés horizontalmente e recalculam a cabeça; A/S alteram o raio, que representa o comprimento do segmento; Z/X alteram o ângulo. O giro ocorre em torno do pé, e não em torno do centro da tela.

O raio é limitado entre 0,05 e 1,5 para evitar comprimento nulo ou negativo. A variação usa o tempo do quadro para manter velocidade consistente.

### 4. Spline de Bézier

A forma escolhida é a Bézier cúbica apresentada nos slides da Unidade 2. `Spline.cs` representa o objeto gráfico; `CurvaBezier.cs` contém o cálculo matemático, com quatro pontos de controle:

`B(t) = (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t)t^2 P2 + t^3 P3`, para `0 <= t <= 1`.

A curva é amostrada inicialmente em 10 pontos, incluindo os extremos, e desenhada com `LineStrip` amarela. O poliedro de controle é composto por três objetos `SegReta` cianos. Cada ponto de controle é um objeto `Ponto`; o selecionado fica vermelho e os demais ficam brancos.

Ao mover o controle selecionado, são atualizados o controle, os segmentos e os pontos da curva. Não é usado um comando pronto de spline do OpenGL. O número de pontos pode variar entre 2 e 200; mais pontos suavizam a aproximação por segmentos.

A tecla + aceita o teclado numérico ou a tecla de igualdade/mais do teclado principal. A vírgula diminui a quantidade de pontos.

### 5. BBox dos círculos

O círculo maior tem raio 0,3 e centro em (0,3; 0,3), seguindo o executável de referência. O menor tem raio 0,1. O retângulo branco representa a BBox interna, isto é, o quadrado inscrito no círculo maior. Seu semilado é calculado com `Matematica.GerarPtosCirculoSimetrico(0.3)`, equivalente a `raio * cos(45 graus)`.

Cada tentativa de movimento segue esta ordem:

1. Testa o candidato contra `bboxInterna.Bbox().Dentro(candidato)`. Estar dentro do quadrado inscrito garante estar dentro do círculo, permitindo aceitar diretamente.
2. Se estiver fora da BBox interna, testa `Matematica.DistanciaQuadrado(centroMaior, candidato) <= raio * raio`. O cálculo não usa raiz quadrada.
3. Se o candidato estiver fora do círculo, rejeita o movimento.

A BBox externa amarela e seu ponto central vêm da depuração da biblioteca; o limite de movimento utiliza a BBox **interna**, branca.

O enunciado restringe o **centro do círculo menor**, portanto sua borda pode ultrapassar a borda do círculo maior quando o centro estiver perto do limite. A implementação segue essa condição.

## Organização e entrega

Copie `CG_Biblioteca` para a raiz do repositório da equipe e copie as pastas `CG_N2_1` a `CG_N2_5` para `Unidade2`, como exigido pelo professor. Mantenha os arquivos `.cs`, `.csproj`, `.code-workspace`, as configurações de execução e os shaders. Não é necessário versionar as pastas geradas `bin` e `obj`.

Cada projeto pode ser compilado e executado separadamente. O arquivo `Atividade2.slnx` apenas reúne os projetos para facilitar a compilação; ele não transforma os exercícios em uma aplicação única.

Os nomes de cores, o raio inicial dos círculos do joystick e os limites adicionais de edição são escolhas da implementação quando o enunciado não fixa um valor. A spline utiliza uma das formas permitidas na disciplina.
