using CG_Biblioteca;
namespace gcgcg
{
    internal static class LimiteJoystick
    {
        public const double Raio = 0.3;
        public static Ponto4D CentroMaior => new Ponto4D(0.3, 0.3);
        public static double SemiLadoBBox => Matematica.GerarPtosCirculoSimetrico(Raio);
        public static bool PodeMover(Ponto4D candidato, bool dentroBBoxInterna)
        {
            // 1) Dentro do quadrado inscrito: já é garantido que está dentro do círculo.
            if (dentroBBoxInterna) return true;
            // 2) Fora desse quadrado: testar a distância ao quadrado, sem raiz.
            return Matematica.DistanciaQuadrado(CentroMaior, candidato) <= Raio*Raio;
        }
    }
}
