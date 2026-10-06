using System;
using CG_Biblioteca;
namespace gcgcg
{
    internal class EstadoPalito
    {
        public double Angulo { get; private set; } = 45;
        public double Raio { get; private set; } = 0.5;
        public Ponto4D Pe { get; } = new Ponto4D();
        public Ponto4D Cabeca
        {
            get
            {
                Ponto4D deslocamento = Matematica.GerarPtosCirculo(Angulo, Raio);
                return new Ponto4D(Pe.X + deslocamento.X, Pe.Y + deslocamento.Y);
            }
        }
        public void Mover(double incremento) => Pe.X += incremento;
        public void AlterarRaio(double incremento) => Raio = Math.Clamp(Raio + incremento, 0.05, 1.5);
        public void AlterarAngulo(double incremento) => Angulo = ((Angulo + incremento) % 360 + 360) % 360;
    }
}
