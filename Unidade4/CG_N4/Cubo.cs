//https://github.com/mono/opentk/blob/main/Source/Examples/Shapes/Old/Cube.cs
//
// Ajustes feitos sobre o Cubo.cs do CG_N4_Exemplo (ver README da Unidade 4):
//  1. O exemplo desenhava as 6 faces (24 vértices) com UM único PrimitiveType.TriangleFan. Um leque único
//     parte sempre do vértice 0, então só a 1a face saía certa e o resto virava triângulos cruzando o cubo.
//     Agora cada face (quad) vira 2 triângulos (0,1,2) e (0,2,3): PrimitiveType.Triangles com 36 vértices.
//  2. Orientação das faces: cada face é listada a partir do canto inferior esquerdo, no sentido anti-horário
//     (CCW) visto de FORA do cubo. O enrolamento CCW é o que o GL.CullFace(Back) + GL.FrontFace(Ccw) espera;
//     começar sempre do canto inferior esquerdo faz a textura ficar "em pé" em todas as faces. No exemplo,
//     as faces de trás, da esquerda e de baixo começavam em outro canto (textura girada).
//  3. O comentário "Face direita" aparecia duas vezes (uma era a esquerda).
//  4. O ToString estava em "#if CG_Debug", mas a constante definida no .csproj é CG_DEBUG (maiúsculas),
//     por isso a tecla P só imprimia "gcgcg.Cubo".
//  5. Normais e coordenadas de textura por face, para a textura e a iluminação (VAO próprio, ver abaixo).

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace gcgcg
{
  internal class Cubo : Objeto
  {
    private static readonly Ponto4D[] vertices =
    [
      new Ponto4D(-1.0, -1.0,  1.0), // 0
      new Ponto4D( 1.0, -1.0,  1.0), // 1
      new Ponto4D( 1.0,  1.0,  1.0), // 2
      new Ponto4D(-1.0,  1.0,  1.0), // 3
      new Ponto4D(-1.0, -1.0, -1.0), // 4
      new Ponto4D( 1.0, -1.0, -1.0), // 5
      new Ponto4D( 1.0,  1.0, -1.0), // 6
      new Ponto4D(-1.0,  1.0, -1.0)  // 7
    ];

    // Cada face: índices na ordem inferior-esquerdo, inferior-direito, superior-direito, superior-esquerdo,
    // vistos de fora do cubo (CCW), e a normal da face.
    private static readonly (int[] indices, Vector3 normal)[] faces =
    [
      ([0, 1, 2, 3], new Vector3( 0,  0,  1)), // Face da frente (+Z)
      ([3, 2, 6, 7], new Vector3( 0,  1,  0)), // Face de cima   (+Y)
      ([5, 4, 7, 6], new Vector3( 0,  0, -1)), // Face do fundo  (-Z)  (exemplo: 4, 7, 6, 5)
      ([4, 0, 3, 7], new Vector3(-1,  0,  0)), // Face esquerda  (-X)  (exemplo: 0, 3, 7, 4 e rotulada "direita")
      ([4, 5, 1, 0], new Vector3( 0, -1,  0)), // Face de baixo  (-Y)  (exemplo: 0, 4, 5, 1)
      ([1, 5, 6, 2], new Vector3( 1,  0,  0))  // Face direita   (+X)
    ];

    // Coordenadas de textura dos 4 cantos de uma face (mesma ordem dos índices acima).
    private static readonly Vector2[] uvCantos = [new(0, 0), new(1, 0), new(1, 1), new(0, 1)];

    // Cada quad vira dois triângulos: cantos (0,1,2) e (0,2,3).
    private static readonly int[] cantosTriangulos = [0, 1, 2, 0, 2, 3];

    public const int QuantidadeVertices = 36;

    // VAO/VBO próprios com posição (3) + normal (3) + coordenada de textura (2) por vértice.
    // O VAO da classe Objeto só tem a posição (location 0) e é recriado a cada transformação.
    private int _vertexBufferObjectTextura;
    private int _vertexArrayObjectTextura;

    /// Textura de cor (difusa). Sem textura o cubo é desenhado como um Objeto comum (cor sólida do ShaderObjeto).
    public Texture TexturaDifusa { get; set; }
    /// Mapa especular (LearnOpenTK 4-LightingMaps em diante). Se for nulo usa a textura difusa.
    public Texture TexturaEspecular { get; set; }
    /// Estado de iluminação da cena (modo atual, shaders e luzes).
    public Iluminacao Iluminacao { get; set; }

    public Cubo(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Triangles;
      PrimitivaTamanho = 1;

      float[] dados = new float[QuantidadeVertices * 8];
      int d = 0;
      foreach (var (indices, normal) in faces)
      {
        foreach (int canto in cantosTriangulos)
        {
          Ponto4D v = vertices[indices[canto]];
          // A lista de pontos do Objeto continua sendo usada pela BBox, pelo ToString (tecla P) e pelo desenho padrão.
          // Não usar o construtor de cópia Ponto4D(Ponto4D): ele não copia o W (fica 0), e com W = 0 a
          // translação da matriz não é aplicada ao ponto (a BBox do cubo menor ficava presa na origem).
          base.pontosLista.Add(new Ponto4D(v.X, v.Y, v.Z));

          dados[d++] = (float)v.X; dados[d++] = (float)v.Y; dados[d++] = (float)v.Z;
          dados[d++] = normal.X; dados[d++] = normal.Y; dados[d++] = normal.Z;
          dados[d++] = uvCantos[canto].X; dados[d++] = uvCantos[canto].Y;
        }
      }

      CriarBufferTextura(dados);
      Atualizar();
    }

    private void CriarBufferTextura(float[] dados)
    {
      _vertexBufferObjectTextura = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObjectTextura);
      GL.BufferData(BufferTarget.ArrayBuffer, dados.Length * sizeof(float), dados, BufferUsageHint.StaticDraw);

      _vertexArrayObjectTextura = GL.GenVertexArray();
      GL.BindVertexArray(_vertexArrayObjectTextura);
      const int passo = 8 * sizeof(float);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, passo, 0);                  // aPos
      GL.EnableVertexAttribArray(0);
      GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, passo, 3 * sizeof(float));  // aNormal
      GL.EnableVertexAttribArray(1);
      GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, passo, 6 * sizeof(float));  // aTexCoords
      GL.EnableVertexAttribArray(2);
    }

    private void Atualizar()
    {
      base.ObjetoAtualizar();
    }

    /// Chamado pelo percurso do grafo de cena (Objeto.Desenhar) com a matriz global já acumulada.
    protected override void DesenharGeometria(Matrix4 matrizModelo, Camera camera)
    {
      if (TexturaDifusa == null || Iluminacao == null || camera == null)
      {
        base.DesenharGeometria(matrizModelo, camera);   // cubo de cor sólida (ex.: as lâmpadas)
        return;
      }

      Shader shader = Iluminacao.ShaderAtual;
      Iluminacao.AplicarUniforms(shader, camera);
      shader.SetMatrix4("model", matrizModelo);

      TexturaDifusa.Use(TextureUnit.Texture0);
      (TexturaEspecular ?? TexturaDifusa).Use(TextureUnit.Texture1);

      shader.Use();
      GL.BindVertexArray(_vertexArrayObjectTextura);
      GL.DrawArrays(PrimitiveType.Triangles, 0, QuantidadeVertices);
    }

    #region Transformações em torno do próprio centro
    // MatrizEscalaXYZBBox/MatrizRotacaoZBBox da biblioteca fazem "matriz x (T(c) S T(-c))", com o centro c da
    // BBox no SRU. Isso só dá certo enquanto a matriz do objeto é a identidade (caso do cubo maior). O cubo
    // menor já está escalado e transladado para a órbita, então o pivô ficava errado e ele "fugia" do lugar
    // (o "Home/End não amplia o cubo pequeno" do ___Arrumar.md). Aqui a composição é T(c)·S·T(-c) PRÉ-multiplicada,
    // com c no espaço do pai (os cubos são filhos diretos do mundo, então é o próprio SRU).

    public void EscalaNoCentro(double s)
    {
      Ponto4D c = new(Bbox().ObterCentro);
      MatrizTranslacaoXYZ(-c.X, -c.Y, -c.Z);
      MatrizEscalaXYZ(s, s, s);
      MatrizTranslacaoXYZ(c.X, c.Y, c.Z);
    }

    public void RotacaoNoCentro(double anguloGraus)
    {
      Ponto4D c = new(Bbox().ObterCentro);
      MatrizTranslacaoXYZ(-c.X, -c.Y, -c.Z);
      MatrizRotacao(anguloGraus);
      MatrizTranslacaoXYZ(c.X, c.Y, c.Z);
    }

    #endregion

    public void LiberarRecursosTextura()
    {
      GL.DeleteBuffer(_vertexBufferObjectTextura);
      GL.DeleteVertexArray(_vertexArrayObjectTextura);
    }

#if CG_DEBUG
    public override string ToString()
    {
      string retorno;
      retorno = "__ Objeto Cubo _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return (retorno);
    }
#endif

  }
}
