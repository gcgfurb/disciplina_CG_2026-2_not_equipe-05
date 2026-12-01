// Modos de iluminação da cena, portados do LearnOpenTK Chapter2:
// https://github.com/opentk/LearnOpenTK/tree/master/Chapter2
//
// Todos os modos usam o mesmo vertex shader (iluminacao.vert: posição + normal + coordenada de textura);
// muda só o fragment shader e os uniforms. Os fragment shaders são os do LearnOpenTK, com duas adaptações:
//  - 2-BasicLighting usa uma cor fixa (objectColor); aqui a cor do objeto vem da textura (a foto da equipe),
//    senão a foto sumiria nesse modo.
//  - A cena tem a escala do CG_N4 (cubo maior com lado 2, câmera a ~6 unidades), um pouco maior que a do
//    tutorial. Nas luzes com atenuação (pontual, spot e múltiplas) foram usados os coeficientes da tabela do
//    LearnOpenGL para alcance de 100 unidades (linear 0,045 e quadrático 0,0075), em vez de 0,09/0,032, para
//    a cena não ficar escura.

using System;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace gcgcg
{
  internal class Iluminacao
  {
    public const int SemIluminacao = 0;
    public const int BasicLighting = 1;
    public const int LightingMaps = 2;
    public const int Direcional = 3;
    public const int Pontual = 4;
    public const int Spotlight = 5;
    public const int MultiplasLuzes = 6;

    public static readonly string[] Nomes =
    [
      "0 - sem iluminação",
      "1 - 2-BasicLighting",
      "2 - 4-LightingMaps",
      "3 - 5-LightCasters-DirectionalLights",
      "4 - 5-LightCasters-PointLights",
      "5 - 5-LightCasters-Spotlight",
      "6 - 6-MultipleLights"
    ];

    private static readonly string[] fragmentShaders =
    [
      "Shaders/textura.frag",
      "Shaders/basic_lighting.frag",
      "Shaders/lighting_maps.frag",
      "Shaders/luz_direcional.frag",
      "Shaders/luz_pontual.frag",
      "Shaders/luz_spot.frag",
      "Shaders/multiplas_luzes.frag"
    ];

    private readonly Shader[] shaders = new Shader[fragmentShaders.Length];

    private int modo = SemIluminacao;
    public int Modo
    {
      get => modo;
      set => modo = Math.Clamp(value, SemIluminacao, MultiplasLuzes);
    }
    public string NomeModo => Nomes[modo];
    public Shader ShaderAtual => shaders[modo];

    /// Luz única (modos 1, 2 e 4). Fora dos cubos e fora do plano da órbita.
    public Vector3 PosicaoLuz { get; } = new(2.0f, 2.5f, 3.0f);
    /// Direção da luz direcional (modos 3 e 6), igual ao tutorial.
    public Vector3 DirecaoLuz { get; } = new(-0.2f, -1.0f, -0.3f);
    /// As quatro luzes pontuais do 6-MultipleLights, reposicionadas em volta dos cubos.
    public Vector3[] PosicoesLuzesPontuais { get; } =
    [
      new(2.4f, 1.2f, 2.4f),
      new(-2.6f, -1.6f, 1.8f),
      new(-1.6f, 2.6f, -2.4f),
      new(1.8f, -2.2f, -2.6f)
    ];

    // Atenuação (ver comentário no topo do arquivo).
    private const float AtenuacaoConstante = 1.0f;
    private const float AtenuacaoLinear = 0.045f;
    private const float AtenuacaoQuadratica = 0.0075f;
    private const float Brilho = 32.0f;

    /// Modos que mostram uma "lâmpada" (cubinho branco) na posição da luz.
    public bool UsaLampadaUnica => modo is BasicLighting or LightingMaps or Pontual;
    public bool UsaLampadasMultiplas => modo == MultiplasLuzes;

    public Iluminacao()
    {
      for (int i = 0; i < fragmentShaders.Length; i++)
        shaders[i] = new Shader("Shaders/iluminacao.vert", fragmentShaders[i]);
    }

    /// Uniforms comuns (câmera e materiais) e os da luz do modo atual. O "model" é setado pelo Cubo.
    public void AplicarUniforms(Shader shader, Camera camera)
    {
      shader.SetMatrix4("view", camera.GetViewMatrix());
      shader.SetMatrix4("projection", camera.GetProjectionMatrix());
      shader.SetVector3("viewPos", camera.Position);

      // Unidades de textura: 0 = difusa (foto), 1 = especular. Uniforms que o shader não tem são ignorados.
      shader.SetInt("texture0", 0);
      shader.SetInt("material.diffuse", 0);
      shader.SetInt("material.specular", 1);
      shader.SetFloat("material.shininess", Brilho);

      switch (modo)
      {
        case BasicLighting:
          shader.SetVector3("lightColor", new Vector3(1.0f));
          shader.SetVector3("lightPos", PosicaoLuz);
          break;

        case LightingMaps:
          shader.SetVector3("light.position", PosicaoLuz);
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case Direcional:
          shader.SetVector3("light.direction", DirecaoLuz);
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case Pontual:
          shader.SetVector3("light.position", PosicaoLuz);
          SetAtenuacao(shader, "light");
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case Spotlight:
          // Lanterna presa à câmera: como a câmera sempre olha para o centro do cubo maior, o foco cai nele.
          shader.SetVector3("light.position", camera.Position);
          shader.SetVector3("light.direction", camera.Front);
          shader.SetFloat("light.cutOff", MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
          shader.SetFloat("light.outerCutOff", MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
          SetAtenuacao(shader, "light");
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case MultiplasLuzes:
          shader.SetVector3("dirLight.direction", DirecaoLuz);
          shader.SetVector3("dirLight.ambient", new Vector3(0.05f));
          shader.SetVector3("dirLight.diffuse", new Vector3(0.4f));
          shader.SetVector3("dirLight.specular", new Vector3(0.5f));
          for (int i = 0; i < PosicoesLuzesPontuais.Length; i++)
          {
            string luz = $"pointLights[{i}]";
            shader.SetVector3(luz + ".position", PosicoesLuzesPontuais[i]);
            shader.SetVector3(luz + ".ambient", new Vector3(0.05f));
            shader.SetVector3(luz + ".diffuse", new Vector3(0.8f));
            shader.SetVector3(luz + ".specular", new Vector3(1.0f));
            SetAtenuacao(shader, luz);
          }
          shader.SetVector3("spotLight.position", camera.Position);
          shader.SetVector3("spotLight.direction", camera.Front);
          shader.SetVector3("spotLight.ambient", new Vector3(0.0f));
          shader.SetVector3("spotLight.diffuse", new Vector3(1.0f));
          shader.SetVector3("spotLight.specular", new Vector3(1.0f));
          SetAtenuacao(shader, "spotLight");
          shader.SetFloat("spotLight.cutOff", MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
          shader.SetFloat("spotLight.outerCutOff", MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
          break;
      }
    }

    private static void SetAtenuacao(Shader shader, string luz)
    {
      shader.SetFloat(luz + ".constant", AtenuacaoConstante);
      shader.SetFloat(luz + ".linear", AtenuacaoLinear);
      shader.SetFloat(luz + ".quadratic", AtenuacaoQuadratica);
    }

    public void OnUnload()
    {
      foreach (Shader shader in shaders)
        GL.DeleteProgram(shader.Handle);
    }
  }
}
