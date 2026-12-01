// Câmera sintética orbital: a posição da câmera anda numa esfera em volta do centro do cubo maior
// (a origem do SRU) e ela sempre olha para esse centro.
//
// Usa a Camera da CG_Biblioteca (CameraPerspective.cs). Aquela câmera é do tipo "primeira pessoa": a direção
// de visão (Front) vem de Yaw/Pitch, em UpdateVectors:
//     Front = (cos(pitch)·cos(yaw), sin(pitch), cos(pitch)·sin(yaw))
// Para olhar sempre para o alvo, Front tem que ser -(posição - alvo) normalizado. Com a posição em coordenadas
// esféricas (azimute a em torno do eixo Y, elevação e):
//     posição - alvo = raio·(cos(e)·sin(a), sin(e), cos(e)·cos(a))
// basta usar pitch = -e e yaw = atan2(-cos(a), -sin(a)). Com a = e = 0 a câmera fica em +Z olhando para -Z
// (yaw = -90°, o valor inicial da própria Camera), então o giro anti-horário em Z aparece como anti-horário.

using System;
using CG_Biblioteca;
using OpenTK.Mathematics;

namespace gcgcg
{
  internal class CameraOrbital
  {
    private readonly Camera camera;
    private readonly Vector3 alvo = Vector3.Zero;   // centro do cubo maior = origem do SRU

    private const float ElevacaoMaxima = 89.0f;     // a Camera limita o pitch em ±89° (evita o "gimbal" no polo)
    private const float RaioMinimo = 2.5f;          // fora do cubo maior (lado 2) e ainda perto
    private const float RaioMaximo = 30.0f;         // far plane da Camera é 100

    private readonly float raioInicial;

    public float Azimute { get; private set; }      // graus
    public float Elevacao { get; private set; }     // graus
    public float Raio { get; private set; }

    public CameraOrbital(Camera camera, float raio)
    {
      this.camera = camera;
      raioInicial = raio;
      Reiniciar();
    }

    public void Reiniciar()
    {
      Azimute = 0;
      Elevacao = 0;
      Raio = raioInicial;
      Atualizar();
    }

    /// Arrastar o mouse: variação de azimute e de elevação em graus.
    public void Girar(float deltaAzimute, float deltaElevacao)
    {
      Azimute = (Azimute + deltaAzimute) % 360.0f;
      Elevacao = Math.Clamp(Elevacao + deltaElevacao, -ElevacaoMaxima, ElevacaoMaxima);
      Atualizar();
    }

    /// Roda do mouse: cada "passo" aproxima (positivo) ou afasta (negativo) 10%.
    public void Aproximar(float passos)
    {
      Raio = Math.Clamp(Raio * MathF.Pow(0.9f, passos), RaioMinimo, RaioMaximo);
      Atualizar();
    }

    private void Atualizar()
    {
      float a = MathHelper.DegreesToRadians(Azimute);
      float e = MathHelper.DegreesToRadians(Elevacao);

      Vector3 deslocamento = new(
        Raio * MathF.Cos(e) * MathF.Sin(a),
        Raio * MathF.Sin(e),
        Raio * MathF.Cos(e) * MathF.Cos(a));

      camera.Position = alvo + deslocamento;
      camera.Pitch = -Elevacao;
      camera.Yaw = MathHelper.RadiansToDegrees(MathF.Atan2(-MathF.Cos(a), -MathF.Sin(a)));
    }
  }
}
