# Computação Gráfica — Atividade 2 completa

> **Atividade 3 (Editor Vetorial 2D):** veja [`Unidade3/README.md`](Unidade3/README.md).  
> **Atividade 4 (Conceitos Básicos 3D — cubos, textura, órbita, câmera e iluminação):** veja [`Unidade4/README.md`](Unidade4/README.md).

**Alunos:** Enzo Gabriel da Rocha, Guilherme Maba, Nicholas Nigro, João Arthur  
**Disciplina:** Computação Gráfica — FURB, 2026/2, noturno  
**Professor:** Dalton Solano dos Reis

Implementação dos cinco exercícios de `Unidade2/Atividade2`, em cinco projetos independentes. A base é o projeto `CG_N2_Exemplo` do repositório da disciplina. A pasta `CG_Biblioteca` contém os arquivos C# e o projeto originais usados como dependência (na Unidade 4 houve um único ajuste retrocompatível em `Objeto.cs`, descrito em [`Unidade4/README.md`](Unidade4/README.md#decisões-de-implementação)). A diretiva `CG_Privado` permanece desabilitada.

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
## Exercícios e controles

| Projeto | Implementação | Teclas |
|---|---|---|
| CG_N2_1 | Círculo de raio 0,5, no centro do SRU, com 72 pontos de tamanho 5 | Esc |
| CG_N2_2 | Alternância entre as sete primitivas exigidas | Espaço alterna; Esc fecha |
| CG_N2_3 | Sr. Palito com pés na origem, raio inicial 0,5 e ângulo inicial 45 graus | Q/W movem; A/S diminuem/aumentam o raio; Z/X diminuem/aumentam o ângulo |
| CG_N2_4 | Spline de Bézier cúbica; curva amarela e poliedro ciano | Espaço seleciona; C/B/E/D movem; + aumenta a quantidade de pontos; vírgula diminui |
| CG_N2_5 | Joystick com dois círculos, centro e BBox interna | C/B/E/D movem o centro menor; Esc fecha |

Clique na janela para que ela receba o teclado. Nos projetos 3, 4 e 5, manter a tecla pressionada produz movimento contínuo. O título da janela mostra o estado atual.
Os nomes de cores, o raio inicial dos círculos do joystick e os limites adicionais de edição são escolhas da implementação quando o enunciado não fixa um valor. A spline utiliza uma das formas permitidas na disciplina.
