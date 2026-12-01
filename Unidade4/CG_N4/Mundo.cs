/*
 As constantes dos pré-processors estão nos arquivos ".csproj"
 desse projeto e da CG_Biblioteca.

 Unidade 4 - atividade em equipe: dois cubos, textura, órbita, câmera sintética com o mouse e iluminação.
*/

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

//FIXME: padrão Singleton

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo = null;

    private char rotuloAtual = '?';
    private Dictionary<char, Objeto> grafoLista = [];
    private Objeto objetoSelecionado = null;

#if CG_Gizmo
    // Eixos do SRU com 3 unidades: o cubo maior vai de -1 a 1, então eixos de 0,5 (do exemplo) ficavam escondidos.
    private readonly float[] _sruEixos =
    [
       0.0f,  0.0f,  0.0f, /* X- */      3.0f,  0.0f,  0.0f, /* X+ */
       0.0f,  0.0f,  0.0f, /* Y- */      0.0f,  3.0f,  0.0f, /* Y+ */
       0.0f,  0.0f,  0.0f, /* Z- */      0.0f,  0.0f,  3.0f  /* Z+ */
    ];
    private int _vertexBufferObject_sruEixos;
    private int _vertexArrayObject_sruEixos;

    // FPS
    private int frames = 0;
    private Stopwatch stopwatch = new();
#endif

    private Shader _shaderBranca;
    private Shader _shaderVermelha;
    private Shader _shaderVerde;
    private Shader _shaderAzul;
    private Shader _shaderCiano;
    private Shader _shaderMagenta;
    private Shader _shaderAmarela;

    private Camera _camera;
    private CameraOrbital _cameraOrbital;
    private const float SensibilidadeMouse = 0.3f;   // graus por pixel arrastado

    // Cena
    private Cubo _cuboMaior;
    private Cubo _cuboMenor;
    private Poligono _trajetoriaOrbita;
    private const double RaioOrbita = 2.2;           // centro do cubo menor até a origem
    private const double EscalaCuboMenor = 0.3;      // lado 0,6 (o cubo maior tem lado 2)
    private const double VelocidadeOrbita = 45.0;    // graus por segundo; positivo = anti-horário em Z
    private bool _orbitaPausada = false;

    // Texturas
    private Texture _texturaFotoEquipe;
    private Texture _texturaEspecular;
    private Texture _texturaCuboMenor;

    // Iluminação
    private Iluminacao _iluminacao;
    // As "lâmpadas" ficam em raízes separadas do grafo do mundo: só são desenhadas nos modos com luz
    // posicional e não entram na seleção com a tecla Espaço.
    private Objeto _raizLampadaUnica;
    private Objeto _raizLampadasMultiplas;
    private readonly List<Cubo> _lampadas = [];

    private string _tituloAtual = "";

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual); //padrão Singleton
    }

    protected override void OnLoad()
    {
      base.OnLoad();

#if CG_DEBUG
      ImprimirVersoesOpenGLShader();
#endif
      Utilitario.Diretivas();
#if CG_DEBUG
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif

      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);

      // Teste de profundidade: o fragmento mais próximo da câmera fica na frente (precisa do DepthBits do
      // Program.cs e de limpar o DepthBufferBit a cada quadro).
      GL.Enable(EnableCap.DepthTest);
      GL.DepthFunc(DepthFunction.Less);
      // Descarta as faces de trás (as que, projetadas, ficam em sentido horário). O Cubo lista as faces em
      // sentido anti-horário vistas de fora. (O comentário do exemplo, "desenha os dois lados da face", estava
      // trocado: CullFace ligado desenha UM lado só.)
      GL.Enable(EnableCap.CullFace);
      GL.CullFace(TriangleFace.Back);
      GL.FrontFace(FrontFaceDirection.Ccw);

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

      stopwatch.Start();
      #endregion
#endif

      #region Texturas e iluminação
      _texturaFotoEquipe = Texture.LoadFromFile(CaminhoFotoEquipe());
      _texturaEspecular = Texture.LoadFromFile("Imagens/especular.png");
      _texturaCuboMenor = Texture.LoadFromFile("Imagens/cubo_pequeno.png");
      _iluminacao = new Iluminacao();
      #endregion

      #region Objeto: cubo maior (fixo na origem do SRU, foto da equipe em todas as faces)
      _cuboMaior = new Cubo(mundo, ref rotuloAtual)
      {
        TexturaDifusa = _texturaFotoEquipe,
        TexturaEspecular = _texturaEspecular,
        Iluminacao = _iluminacao
      };
      #endregion

      #region Objeto: cubo menor (orbita o maior em torno do eixo Z)
      // Filho do mundo, e não do cubo maior: assim ampliar o cubo maior não muda o raio da órbita.
      // Ordem das transformações (todas pré-multiplicam a matriz): escala, depois translação para o raio da
      // órbita; a cada quadro, uma rotação em Z em torno da origem do SRU (ver OnUpdateFrame).
      _cuboMenor = new Cubo(mundo, ref rotuloAtual)
      {
        TexturaDifusa = _texturaCuboMenor,
        TexturaEspecular = _texturaEspecular,
        Iluminacao = _iluminacao
      };
      _cuboMenor.MatrizEscalaXYZ(EscalaCuboMenor, EscalaCuboMenor, EscalaCuboMenor);
      _cuboMenor.MatrizTranslacaoXYZ(RaioOrbita, 0, 0);
      #endregion

      #region Objeto: trajetória da órbita (Poligono, círculo no plano z = 0)
      List<Ponto4D> pontosOrbita = [];
      for (int i = 0; i < 72; i++)
      {
        double angulo = 2 * Math.PI * i / 72;
        pontosOrbita.Add(new Ponto4D(RaioOrbita * Math.Cos(angulo), RaioOrbita * Math.Sin(angulo), 0));
      }
      _trajetoriaOrbita = new Poligono(mundo, ref rotuloAtual, pontosOrbita);
      _trajetoriaOrbita.ShaderObjeto = _shaderCiano;
      #endregion

      #region Lâmpadas (cubinhos brancos nas posições das luzes)
      _raizLampadaUnica = new Objeto(null, ref rotuloAtual);
      CriarLampada(_raizLampadaUnica, _iluminacao.PosicaoLuz);
      _raizLampadasMultiplas = new Objeto(null, ref rotuloAtual);
      foreach (Vector3 posicao in _iluminacao.PosicoesLuzesPontuais)
        CriarLampada(_raizLampadasMultiplas, posicao);
      #endregion

      objetoSelecionado = _cuboMenor;

      _camera = new Camera(Vector3.UnitZ * 6, FramebufferSize.X / (float)FramebufferSize.Y) { Fov = 60 };
      _cameraOrbital = new CameraOrbital(_camera, 6.0f);

      ImprimirAjuda();
    }

    private void CriarLampada(Objeto raiz, Vector3 posicao)
    {
      Cubo lampada = new(raiz, ref rotuloAtual) { ShaderObjeto = _shaderBranca };   // sem textura: cor sólida
      lampada.MatrizEscalaXYZ(0.1, 0.1, 0.1);
      lampada.MatrizTranslacaoXYZ(posicao.X, posicao.Y, posicao.Z);
      _lampadas.Add(lampada);
    }

    /// A foto da equipe pode ser .jpg ou .png (Imagens/foto_equipe.*).
    private static string CaminhoFotoEquipe()
    {
      foreach (string extensao in new[] { ".jpg", ".jpeg", ".png" })
      {
        string caminho = "Imagens/foto_equipe" + extensao;
        if (File.Exists(caminho))
          return caminho;
      }
      throw new FileNotFoundException("Coloque a foto da equipe em Imagens/foto_equipe.jpg (ou .png).");
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

      mundo.Desenhar(new Transformacao4D(), _camera);
      if (_iluminacao.UsaLampadaUnica)
        _raizLampadaUnica.Desenhar(new Transformacao4D(), _camera);
      if (_iluminacao.UsaLampadasMultiplas)
        _raizLampadasMultiplas.Desenhar(new Transformacao4D(), _camera);

#if CG_Gizmo
      Gizmo_Sru3D();

      frames++;
      if (stopwatch.ElapsedMilliseconds >= 1000)
      {
        frames = 0;
        stopwatch.Restart();
      }
#endif
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);

      #region Órbita do cubo menor
      // R(θ) pré-multiplicada (MatrizRotacao faz matriz = R · matriz): gira em torno da origem do pai (o SRU).
      // Ângulo positivo em Z = anti-horário visto de +Z. O passo usa o tempo do quadro, então a velocidade
      // não depende do FPS.
      if (!_orbitaPausada)
        _cuboMenor.MatrizRotacao(VelocidadeOrbita * e.Time);
      #endregion

      #region Teclado
      var estadoTeclado = KeyboardState;
      if (estadoTeclado.IsKeyPressed(Keys.Escape))
        Close();
      if (estadoTeclado.IsKeyPressed(Keys.H))
        ImprimirAjuda();

      // Iluminação: teclas 0 a 6 (linha de números ou teclado numérico).
      for (int modo = Iluminacao.SemIluminacao; modo <= Iluminacao.MultiplasLuzes; modo++)
      {
        if (estadoTeclado.IsKeyPressed(Keys.D0 + modo) || estadoTeclado.IsKeyPressed(Keys.KeyPad0 + modo))
        {
          _iluminacao.Modo = modo;
          Console.WriteLine("Iluminação: " + _iluminacao.NomeModo);
        }
      }

      if (estadoTeclado.IsKeyPressed(Keys.Enter) || estadoTeclado.IsKeyPressed(Keys.KeyPadEnter))
        _orbitaPausada = !_orbitaPausada;
      if (estadoTeclado.IsKeyPressed(Keys.C))
        _cameraOrbital.Reiniciar();

      // Teclas do CG_N4_Exemplo para testar os ajustes (seleção, impressão e transformações).
      if (estadoTeclado.IsKeyPressed(Keys.Space))
        objetoSelecionado = Grafocena.GrafoCenaProximo(mundo, objetoSelecionado, grafoLista);
      if (estadoTeclado.IsKeyPressed(Keys.G))
        mundo.GrafocenaImprimir("");
      if (estadoTeclado.IsKeyPressed(Keys.P) && objetoSelecionado != null)
        Console.WriteLine(objetoSelecionado.ToString());
      if (estadoTeclado.IsKeyPressed(Keys.M) && objetoSelecionado != null)
        objetoSelecionado.MatrizImprimir();
      if (estadoTeclado.IsKeyPressed(Keys.I) && objetoSelecionado != null)
        objetoSelecionado.MatrizAtribuirIdentidade();
      if (estadoTeclado.IsKeyPressed(Keys.Left) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(-0.05, 0, 0);
      if (estadoTeclado.IsKeyPressed(Keys.Right) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0.05, 0, 0);
      if (estadoTeclado.IsKeyPressed(Keys.Up) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0, 0.05, 0);
      if (estadoTeclado.IsKeyPressed(Keys.Down) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0, -0.05, 0);
      if (estadoTeclado.IsKeyPressed(Keys.O) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0, 0, 0.05);
      if (estadoTeclado.IsKeyPressed(Keys.L) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0, 0, -0.05);
      if (estadoTeclado.IsKeyPressed(Keys.PageUp) && objetoSelecionado != null)
        objetoSelecionado.MatrizEscalaXYZ(2, 2, 2);
      if (estadoTeclado.IsKeyPressed(Keys.PageDown) && objetoSelecionado != null)
        objetoSelecionado.MatrizEscalaXYZ(0.5, 0.5, 0.5);
      if (estadoTeclado.IsKeyPressed(Keys.Home) && objetoSelecionado != null)
        EscalarNoCentro(objetoSelecionado, 0.5);
      if (estadoTeclado.IsKeyPressed(Keys.End) && objetoSelecionado != null)
        EscalarNoCentro(objetoSelecionado, 2);
      // No exemplo a rotação era nas teclas 1-4, que o enunciado reservou para a iluminação.
      if (estadoTeclado.IsKeyPressed(Keys.Y) && objetoSelecionado != null)
        objetoSelecionado.MatrizRotacao(10);
      if (estadoTeclado.IsKeyPressed(Keys.U) && objetoSelecionado != null)
        objetoSelecionado.MatrizRotacao(-10);
      if (estadoTeclado.IsKeyPressed(Keys.R) && objetoSelecionado != null)
        RotacionarNoCentro(objetoSelecionado, 10);
      if (estadoTeclado.IsKeyPressed(Keys.T) && objetoSelecionado != null)
        RotacionarNoCentro(objetoSelecionado, -10);
      #endregion

      #region Mouse: câmera sintética
      // Arrastar com o botão esquerdo gira a câmera em volta do cubo maior (azimute/elevação); a roda aproxima.
      if (MouseState.IsButtonDown(MouseButton.Left))
      {
        Vector2 delta = MouseState.Delta;
        if (delta != Vector2.Zero)
          _cameraOrbital.Girar(-delta.X * SensibilidadeMouse, delta.Y * SensibilidadeMouse);
      }
      if (MouseState.ScrollDelta.Y != 0)
        _cameraOrbital.Aproximar(MouseState.ScrollDelta.Y);
      #endregion

      AtualizarTitulo();
    }

    private static void EscalarNoCentro(Objeto objeto, double escala)
    {
      if (objeto is Cubo cubo)
        cubo.EscalaNoCentro(escala);
      else
        objeto.MatrizEscalaXYZBBox(escala, escala, escala);
    }

    private static void RotacionarNoCentro(Objeto objeto, double angulo)
    {
      if (objeto is Cubo cubo)
        cubo.RotacaoNoCentro(angulo);
      else
        objeto.MatrizRotacaoZBBox(angulo);
    }

    private void AtualizarTitulo()
    {
      string selecionado = objetoSelecionado == null ? "-"
        : objetoSelecionado == _cuboMaior ? "cubo maior"
        : objetoSelecionado == _cuboMenor ? "cubo menor"
        : objetoSelecionado == _trajetoriaOrbita ? "trajetória"
        : objetoSelecionado.Rotulo.ToString();
      string titulo = $"CG_N4 | iluminação: {_iluminacao.NomeModo} | selecionado: {selecionado}" +
                      (_orbitaPausada ? " | órbita pausada" : "");
      if (titulo != _tituloAtual)
      {
        Title = titulo;
        _tituloAtual = titulo;
      }
    }

    private static void ImprimirAjuda()
    {
      Console.WriteLine("""
        __ CG_N4 - teclas _______________________________________
        Mouse esquerdo (arrastar)  gira a câmera em volta do cubo maior
        Roda do mouse              aproxima / afasta a câmera
        C                          volta a câmera para a posição inicial
        0 a 6                      iluminação: 0 sem, 1 BasicLighting, 2 LightingMaps,
                                   3 Directional, 4 Point, 5 Spotlight, 6 MultipleLights
        Enter                      pausa / retoma a órbita do cubo menor
        Espaço                     seleciona o próximo objeto do grafo
        P / M / G                  imprime o objeto / a matriz / o grafo
        Setas, O / L               translada o selecionado em X, Y / Z
        PageUp / PageDown          escala x2 / x0,5 em relação à origem
        End / Home                 escala x2 / x0,5 em relação ao próprio centro
        Y / U                      gira 10° em Z em relação à origem
        R / T                      gira 10° em Z em relação ao próprio centro
        I                          matriz identidade no selecionado
        H                          esta ajuda      Esc  fecha
        __________________________________________________________
        """);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);

#if CG_DEBUG
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
      // O exemplo não atualizava a proporção da câmera: a cena deformava ao redimensionar a janela.
      if (_camera != null && FramebufferSize.Y > 0)
        _camera.AspectRatio = FramebufferSize.X / (float)FramebufferSize.Y;
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();
      _raizLampadaUnica.OnUnload();
      _raizLampadasMultiplas.OnUnload();
      _cuboMaior.LiberarRecursosTextura();
      _cuboMenor.LiberarRecursosTextura();
      foreach (Cubo lampada in _lampadas)
        lampada.LiberarRecursosTextura();

      GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
      GL.BindVertexArray(0);
      GL.UseProgram(0);

      GL.DeleteBuffer(_vertexBufferObject_sruEixos);
      GL.DeleteVertexArray(_vertexArrayObject_sruEixos);

      GL.DeleteTexture(_texturaFotoEquipe.Handle);
      GL.DeleteTexture(_texturaEspecular.Handle);
      GL.DeleteTexture(_texturaCuboMenor.Handle);
      _iluminacao.OnUnload();

      GL.DeleteProgram(_shaderBranca.Handle);
      GL.DeleteProgram(_shaderVermelha.Handle);
      GL.DeleteProgram(_shaderVerde.Handle);
      GL.DeleteProgram(_shaderAzul.Handle);
      GL.DeleteProgram(_shaderCiano.Handle);
      GL.DeleteProgram(_shaderMagenta.Handle);
      GL.DeleteProgram(_shaderAmarela.Handle);

      base.OnUnload();
    }

    private static void ImprimirVersoesOpenGLShader()
    {
#if CG_OpenGL && !CG_DirectX
      Console.WriteLine("__ Versões OpenGL/Shader: _______");
      Console.WriteLine("OpenGL: " + GL.GetString(StringName.Version));
      Console.WriteLine("GLSL: " + GL.GetString(StringName.ShadingLanguageVersion));
      Console.WriteLine("Vertex Shader: " + LerVersaoShader("Shaders/shader.vert"));
      Console.WriteLine("Fragment Shader: " + LerVersaoShader("Shaders/shaderBranca.frag"));
      Console.WriteLine("__________________________________ \n");
#endif
    }

    private static string LerVersaoShader(string caminhoShader)
    {
      if (!File.Exists(caminhoShader))
        return "arquivo não encontrado: " + caminhoShader;

      foreach (string linha in File.ReadLines(caminhoShader))
      {
        string linhaTratada = linha.Trim();
        if (linhaTratada.StartsWith("#version", StringComparison.Ordinal))
          return linhaTratada;
      }

      return "sem diretiva #version em " + caminhoShader;
    }

#if CG_Gizmo
    private void Gizmo_Sru3D()
    {
#if CG_OpenGL && !CG_DirectX
      var model = Matrix4.Identity;
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      // EixoX
      _shaderVermelha.SetMatrix4("model", model);
      _shaderVermelha.SetMatrix4("view", _camera.GetViewMatrix());
      _shaderVermelha.SetMatrix4("projection", _camera.GetProjectionMatrix());
      _shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);
      // EixoY
      _shaderVerde.SetMatrix4("model", model);
      _shaderVerde.SetMatrix4("view", _camera.GetViewMatrix());
      _shaderVerde.SetMatrix4("projection", _camera.GetProjectionMatrix());
      _shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);
      // EixoZ
      _shaderAzul.SetMatrix4("model", model);
      _shaderAzul.SetMatrix4("view", _camera.GetViewMatrix());
      _shaderAzul.SetMatrix4("projection", _camera.GetProjectionMatrix());
      _shaderAzul.Use();
      GL.DrawArrays(PrimitiveType.Lines, 4, 2);
#elif CG_DirectX && !CG_OpenGL
      Console.WriteLine(" .. Coloque aqui o seu código em DirectX");
#elif (CG_DirectX && CG_OpenGL) || (!CG_DirectX && !CG_OpenGL)
      Console.WriteLine(" .. ERRO de Render - escolha OpenGL ou DirectX !!");
#endif
    }
#endif

  }
}
