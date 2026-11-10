/*
 As constantes dos pré-processadores estão nos arquivos ".csproj"
 deste projeto e da CG_Biblioteca. Base: CG_N3_Exemplo, professor Dalton Solano dos Reis.
*/

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo = null;

    private char rotuloAtual = '?';
    private readonly Dictionary<char, Objeto> grafoLista = [];
    private Objeto objetoSelecionado = null;
    private Poligono objetoNovo = null;     // polígono em desenho (entre o 1o clique direito e o Enter/botão esquerdo)
    private readonly Transformacao4D matrizGrafo = new();

    // Elementos de apoio visual, fora do grafo de cena do editor (não são selecionáveis nem removíveis).
    private Objeto auxiliar = null;
    private char rotuloAuxiliar = '#';
    private Ponto marcadorVertice = null;

    // Passos das transformações.
    private const double PassoTranslacao = 0.02;
    private const double FatorEscala = 1.05;
    private const double PassoRotacao = 5.0;   // graus

    // Repetição de tecla segurada: dispara ao pressionar e, após o atraso, a cada intervalo.
    private const double RepeticaoAtraso = 0.35;
    private const double RepeticaoIntervalo = 0.04;
    private readonly Dictionary<Keys, double> teclasSeguradas = [];

    private string tituloAtual = "";

#if CG_Gizmo
    private readonly float[] _sruEixos =
    [
       0.0f,  0.0f,  0.0f, /* X- */      0.5f,  0.0f,  0.0f, /* X+ */
       0.0f,  0.0f,  0.0f, /* Y- */      0.0f,  0.5f,  0.0f, /* Y+ */
       0.0f,  0.0f,  0.0f, /* Z- */      0.0f,  0.0f,  0.5f  /* Z+ */
    ];
    private int _vertexBufferObject_sruEixos;
    private int _vertexArrayObject_sruEixos;
#endif

    private Shader _shaderBranca;
    private Shader _shaderVermelha;
    private Shader _shaderVerde;
    private Shader _shaderAzul;
    private Shader _shaderCiano;
    private Shader _shaderMagenta;
    private Shader _shaderAmarela;

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual); //padrão Singleton
    }

    protected override void OnLoad()
    {
      base.OnLoad();

      Utilitario.Diretivas();
#if CG_DEBUG
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif

      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);

      #region Cores
      _shaderBranca = new Shader("Shaders/shader.vert", "Shaders/shaderBranca.frag");
      _shaderVermelha = new Shader("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
      _shaderVerde = new Shader("Shaders/shader.vert", "Shaders/shaderVerde.frag");
      _shaderAzul = new Shader("Shaders/shader.vert", "Shaders/shaderAzul.frag");
      _shaderCiano = new Shader("Shaders/shader.vert", "Shaders/shaderCiano.frag");
      _shaderMagenta = new Shader("Shaders/shader.vert", "Shaders/shaderMagenta.frag");
      _shaderAmarela = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");
      #endregion

#if CG_Gizmo
      #region Eixos: SRU
      _vertexBufferObject_sruEixos = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject_sruEixos);
      GL.BufferData(BufferTarget.ArrayBuffer, _sruEixos.Length * sizeof(float), _sruEixos, BufferUsageHint.StaticDraw);
      _vertexArrayObject_sruEixos = GL.GenVertexArray();
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);
      #endregion
#endif

      #region Apoio visual: marcador do vértice afetado por V/E
      auxiliar = new Objeto(null, ref rotuloAuxiliar);
      marcadorVertice = new Ponto(auxiliar, ref rotuloAuxiliar) { PrimitivaTamanho = 8 };
      marcadorVertice.ShaderObjeto = _shaderMagenta;
      #endregion

      Ajuda();
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit);

      // ## 14. Grafo de cena: transformação
      // Desenhar acumula a matriz de cada pai em matrizGrafo antes de desenhar os filhos.
      matrizGrafo.AtribuirIdentidade();
      mundo.Desenhar(matrizGrafo, objetoSelecionado);

      if (objetoNovo == null && objetoSelecionado is Poligono)
      {
        matrizGrafo.AtribuirIdentidade();
        auxiliar.Desenhar(matrizGrafo, (Objeto)null);
      }

#if CG_Gizmo
      Gizmo_Sru3D();
#endif
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);
      if (!IsFocused) return;

      var estadoTeclado = KeyboardState;
      if (estadoTeclado.IsKeyPressed(Keys.Escape))
      {
        Close();
        return;
      }

      Ponto4D sruPonto = MouseSRU();

      // AtualizarDesenhoNovo devolve true quando o desenho foi finalizado por um clique esquerdo:
      // nesse caso o mesmo clique segue para a edição e faz a seleção normalmente.
      if (objetoNovo == null || AtualizarDesenhoNovo(estadoTeclado, sruPonto))
        AtualizarEdicao(estadoTeclado, sruPonto, e.Time);

      AtualizarMarcador(sruPonto);
      AtualizarTitulo();
    }

    // Enquanto um polígono está sendo desenhado, só o desenho responde (além do Esc).
    // Retorna true quando um clique esquerdo finalizou o desenho, para que esse clique também selecione.
    private bool AtualizarDesenhoNovo(KeyboardState estadoTeclado, Ponto4D sruPonto)
    {
      // ## 2. Estrutura de dados: polígono - adicionar
      // Cada clique com o botão direito fixa o vértice atual e começa um novo segmento.
      if (MouseState.IsButtonPressed(MouseButton.Right))
      {
        objetoNovo.RastroFixar(sruPonto);
      }
      // Enter finaliza o desenho do novo polígono.
      else if (estadoTeclado.IsKeyPressed(Keys.Enter) || estadoTeclado.IsKeyPressed(Keys.KeyPadEnter))
      {
        FinalizarNovo();
      }
      // Botão esquerdo também finaliza e, em seguida, faz a seleção normal (sai do modo de desenho
      // sem precisar do Enter, para poder voltar a selecionar ou apagar os outros polígonos).
      else if (MouseState.IsButtonPressed(MouseButton.Left))
      {
        FinalizarNovo();
        return true;
      }
      // ## 6. Visualização: rastro
      // O último vértice acompanha o mouse e mostra o segmento que será criado.
      else if (MouseState.Position != MouseState.PreviousPosition)
      {
        objetoNovo.RastroMover(sruPonto);
      }
      return false;
    }

    // Descarta o rastro; se sobrar menos de dois vértices, o polígono é removido e nada fica selecionado.
    private void FinalizarNovo()
    {
      objetoSelecionado = objetoNovo.Finalizar() ? objetoNovo : null;
      objetoNovo = null;
    }

    private void AtualizarEdicao(KeyboardState estadoTeclado, Ponto4D sruPonto, double dt)
    {
      #region Mouse

      // ## 2. Estrutura de dados: polígono - adicionar
      // ## 13. Grafo de cena: selecionar
      // Botão direito começa um novo polígono. Se houver um polígono selecionado, o novo é filho dele.
      if (MouseState.IsButtonPressed(MouseButton.Right))
      {
        objetoNovo = Poligono.Iniciar(objetoSelecionado ?? mundo, ref rotuloAtual, sruPonto);
        objetoSelecionado = objetoNovo;
        return;
      }

      // ## 9. Interação: BBox
      // Botão esquerdo seleciona: primeiro a BBox, depois a Scan Line (Poligono.Selecionar).
      // Os objetos são testados do último desenhado para o primeiro, com os filhos antes do pai:
      // assim um filho desenhado sobre o pai pode ser selecionado. Se nenhum contém o clique,
      // objetoSelecionado fica null e nenhuma BBox é desenhada.
      if (MouseState.IsButtonPressed(MouseButton.Left))
      {
        objetoSelecionado = null;
        Grafocena.GrafocenaAtualizar(mundo, grafoLista);
        foreach (Objeto objeto in grafoLista.Values.Reverse())
        {
          if (objeto is Poligono poligono && poligono.Selecionar(sruPonto))
          {
            objetoSelecionado = poligono;
            break;
          }
        }
      }

      #endregion

      #region Funções de apoio para o desenvolvimento (do CG_N3_Exemplo). Não são do enunciado
      if (estadoTeclado.IsKeyPressed(Keys.H))
        Ajuda();
      if (estadoTeclado.IsKeyPressed(Keys.Space))
      {
        objetoSelecionado = Grafocena.GrafoCenaProximo(mundo, objetoSelecionado, grafoLista);
        if (objetoSelecionado == mundo)
          objetoSelecionado = null;   // o mundo não é um polígono: não pode ser editado
        (objetoSelecionado as Poligono)?.AtualizarBBox();
      }
      if (estadoTeclado.IsKeyPressed(Keys.F))
      {
        Console.WriteLine("__ Grafo de cena");
        mundo.GrafocenaImprimir("");
      }
#if CG_DEBUG
      if (estadoTeclado.IsKeyPressed(Keys.T))
        Console.WriteLine(objetoSelecionado != null ? objetoSelecionado.ToString() : "objetoSelecionado: null\n__________________________________\n");
#endif
      if (estadoTeclado.IsKeyPressed(Keys.M) && objetoSelecionado != null)
        objetoSelecionado.MatrizImprimir();
      if (estadoTeclado.IsKeyPressed(Keys.I) && objetoSelecionado != null)
        objetoSelecionado.MatrizAtribuirIdentidade();
      if (estadoTeclado.IsKeyPressed(Keys.N))
        objetoSelecionado = null;
      #endregion

      if (objetoSelecionado is not Poligono selecionado)
        return;

      // ## 3. Estrutura de dados: polígono - remover
      // Remove o polígono selecionado e, junto, os filhos dele.
      if (estadoTeclado.IsKeyPressed(Keys.D))
      {
        selecionado.ObjetoRemover();
        objetoSelecionado = null;
        return;
      }

      // ## 4. Estrutura de dados: vértices mover
      // Com V pressionado, o vértice mais próximo segue o mouse. Muda só o vértice; a matriz fica igual.
      if (estadoTeclado.IsKeyDown(Keys.V) &&
          (estadoTeclado.IsKeyPressed(Keys.V) || MouseState.Position != MouseState.PreviousPosition))
      {
        selecionado.VerticeMover(sruPonto);
      }

      // ## 5. Estrutura de dados: vértices remover
      // Se sobrar menos de dois vértices, a CG_Biblioteca remove o polígono.
      if (estadoTeclado.IsKeyPressed(Keys.E))
      {
        if (!selecionado.VerticeRemover(sruPonto))
        {
          objetoSelecionado = null;
          return;
        }
      }

      // ## 7. Interação: desenho
      if (estadoTeclado.IsKeyPressed(Keys.P))
        selecionado.AlternarAbertoFechado();

      // ## 8. Interação: cores
      if (estadoTeclado.IsKeyPressed(Keys.R))
        selecionado.DefinirCor(_shaderVermelha, "vermelha");
      if (estadoTeclado.IsKeyPressed(Keys.G))
        selecionado.DefinirCor(_shaderVerde, "verde");
      if (estadoTeclado.IsKeyPressed(Keys.B))
        selecionado.DefinirCor(_shaderAzul, "azul");

      // ## 10. Transformações Geométricas: translação
      if (TeclaRepetir(Keys.Left, dt))
        selecionado.TranslacaoSRU(-PassoTranslacao, 0);
      if (TeclaRepetir(Keys.Right, dt))
        selecionado.TranslacaoSRU(PassoTranslacao, 0);
      if (TeclaRepetir(Keys.Up, dt))
        selecionado.TranslacaoSRU(0, PassoTranslacao);
      if (TeclaRepetir(Keys.Down, dt))
        selecionado.TranslacaoSRU(0, -PassoTranslacao);

      // ## 11. Transformações Geométricas: escala (em relação ao centro da BBox)
      if (TeclaRepetir(Keys.Home, dt))
        selecionado.EscalaBBox(FatorEscala);
      if (TeclaRepetir(Keys.End, dt))
        selecionado.EscalaBBox(1.0 / FatorEscala);

      // ## 12. Transformações Geométricas: rotação (em relação ao centro da BBox)
      if (TeclaRepetir(Keys.D3, dt) || TeclaRepetir(Keys.KeyPad3, dt))
        selecionado.RotacaoBBox(PassoRotacao);
      if (TeclaRepetir(Keys.D4, dt) || TeclaRepetir(Keys.KeyPad4, dt))
        selecionado.RotacaoBBox(-PassoRotacao);

      // Extras do CG_N3_Exemplo (não exigidos): escala e rotação em relação à origem do pai.
      if (TeclaRepetir(Keys.PageUp, dt))
        selecionado.MatrizEscalaXYZ(FatorEscala, FatorEscala, 1);
      if (TeclaRepetir(Keys.PageDown, dt))
        selecionado.MatrizEscalaXYZ(1.0 / FatorEscala, 1.0 / FatorEscala, 1);
      if (TeclaRepetir(Keys.D1, dt))
        selecionado.MatrizRotacao(PassoRotacao);
      if (TeclaRepetir(Keys.D2, dt))
        selecionado.MatrizRotacao(-PassoRotacao);
    }

    // Tela (pixels) -> SRU. Usa ClientSize porque MousePosition está em coordenadas da janela;
    // em telas de alta densidade (ex.: macOS), FramebufferSize pode ser o dobro.
    private Ponto4D MouseSRU()
    {
      return Utilitario.NDC_TelaSRU(ClientSize.X, ClientSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
    }

    private bool TeclaRepetir(Keys tecla, double dt)
    {
      if (KeyboardState.IsKeyPressed(tecla))
      {
        teclasSeguradas[tecla] = -RepeticaoAtraso;
        return true;
      }
      if (!KeyboardState.IsKeyDown(tecla) || !teclasSeguradas.TryGetValue(tecla, out double tempo))
      {
        teclasSeguradas.Remove(tecla);
        return false;
      }
      tempo += dt;
      bool disparar = tempo >= RepeticaoIntervalo;
      teclasSeguradas[tecla] = disparar ? 0 : tempo;
      return disparar;
    }

    private void AtualizarMarcador(Ponto4D sruPonto)
    {
      if (objetoNovo == null && objetoSelecionado is Poligono selecionado)
      {
        Ponto4D vertice = selecionado.VerticeMaisProximoSRU(sruPonto);
        Ponto4D atual = marcadorVertice.PontosId(0);
        if (vertice.X != atual.X || vertice.Y != atual.Y)
          marcadorVertice.PontosAlterar(new Ponto4D(vertice.X, vertice.Y), 0);
      }
    }

    private void AtualizarTitulo()
    {
      string titulo;
      if (objetoNovo != null)
      {
        titulo = $"CG_N3 | Desenhando {objetoNovo.Rotulo} ({Pai(objetoNovo)}) | {objetoNovo.PontosListaTamanho - 1} vértice(s) fixo(s) | botão direito: vértice | Enter ou botão esquerdo: finalizar";
      }
      else if (objetoSelecionado is Poligono p)
      {
        titulo = $"CG_N3 | Selecionado {p.Rotulo} ({Pai(p)}, {p.CorNome}, {(p.Aberto ? "aberto" : "fechado")}, {p.PontosListaTamanho} vértices) | botão direito: novo filho de {p.Rotulo} | H: ajuda";
      }
      else
      {
        titulo = "CG_N3 | Nada selecionado | botão direito: novo polígono | botão esquerdo: selecionar | H: ajuda";
      }
      if (titulo != tituloAtual)
      {
        Title = titulo;
        tituloAtual = titulo;
      }
    }

    private static string Pai(Poligono p) => p.PaiRotulo == mundo.Rotulo ? "no mundo" : $"filho de {p.PaiRotulo}";

    private static void Ajuda()
    {
      Console.WriteLine("""
        __ CG_N3 - Editor Vetorial 2D ______________________________________
         Botão direito ........ inicia um polígono / adiciona vértice
                                (com um polígono selecionado, o novo é filho dele)
         Enter ................ finaliza o polígono em desenho
                                (botão esquerdo também finaliza e já seleciona)
         Botão esquerdo ....... seleciona (BBox + Scan Line); fora de todos: desseleciona
         D .................... remove o polígono selecionado (e os filhos)
         V (segurar) .......... move o vértice mais próximo do mouse (marcado em magenta)
         E .................... remove o vértice mais próximo do mouse
         P .................... alterna aberto/fechado
         R / G / B ............ cor vermelha / verde / azul
         Setas ................ translação
         Home / End ........... escala +/- em relação ao centro da BBox
         3 / 4 ................ rotação anti-horária/horária em relação ao centro da BBox
         Extras: PageUp/PageDown e 1/2 (escala e rotação na origem do pai),
                 Espaço (próximo no grafo), N (desselecionar), F (grafo), T (objeto),
                 M (matriz), I (matriz identidade), H (esta ajuda), Esc (sair)
        ____________________________________________________________________
        """);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);

#if CG_DEBUG
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();
      auxiliar.OnUnload();

      GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
      GL.BindVertexArray(0);
      GL.UseProgram(0);

#if CG_Gizmo
      GL.DeleteBuffer(_vertexBufferObject_sruEixos);
      GL.DeleteVertexArray(_vertexArrayObject_sruEixos);
#endif

      GL.DeleteProgram(_shaderBranca.Handle);
      GL.DeleteProgram(_shaderVermelha.Handle);
      GL.DeleteProgram(_shaderVerde.Handle);
      GL.DeleteProgram(_shaderAzul.Handle);
      GL.DeleteProgram(_shaderCiano.Handle);
      GL.DeleteProgram(_shaderMagenta.Handle);
      GL.DeleteProgram(_shaderAmarela.Handle);

      base.OnUnload();
    }

    private void Gizmo_Sru3D()
    {
#if CG_Gizmo
#if CG_OpenGL
      var transform = Matrix4.Identity;
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      // EixoX
      _shaderVermelha.SetMatrix4("transform", transform);
      _shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);
      // EixoY
      _shaderVerde.SetMatrix4("transform", transform);
      _shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);
      // EixoZ
      _shaderAzul.SetMatrix4("transform", transform);
      _shaderAzul.Use();
      GL.DrawArrays(PrimitiveType.Lines, 4, 2);
#endif
#endif
    }

  }
}
