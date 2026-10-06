using System;
using System.Collections.Generic;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
    internal class Circulo : Objeto
    {
        public double Raio { get; }
        public int QuantidadePontos { get; }
        public Ponto4D Centro { get; private set; }

        public Circulo(Objeto pai, ref char rotulo, double raio)
            : this(pai, ref rotulo, raio, new Ponto4D()) { }

        public Circulo(Objeto pai, ref char rotulo, double raio, Ponto4D centro, int quantidadePontos = 72)
            : base(pai, ref rotulo)
        {
            if (raio <= 0) throw new ArgumentOutOfRangeException(nameof(raio));
            if (quantidadePontos < 3) throw new ArgumentOutOfRangeException(nameof(quantidadePontos));
            Raio = raio;
            QuantidadePontos = quantidadePontos;
            PrimitivaTipo = PrimitiveType.Points;
            PrimitivaTamanho = 5;
            Atualizar(centro);
        }

        // Usa obrigatoriamente a função da CG_Biblioteca, com ângulos em graus.
        internal static List<Ponto4D> CalcularPontos(double raio, Ponto4D centro, int quantidade = 72)
        {
            var pontos = new List<Ponto4D>(quantidade);
            for (int i = 0; i < quantidade; i++)
            {
                Ponto4D ponto = Matematica.GerarPtosCirculo(i * 360.0 / quantidade, raio);
                pontos.Add(new Ponto4D(ponto.X + centro.X, ponto.Y + centro.Y, centro.Z));
            }
            return pontos;
        }

        public void Atualizar(Ponto4D centro)
        {
            Centro = new Ponto4D(centro.X, centro.Y, centro.Z);
            pontosLista = CalcularPontos(Raio, Centro, QuantidadePontos);
            ObjetoAtualizar();
        }

        public override string ToString() => $"Circulo: raio={Raio}, pontos={QuantidadePontos}, centro=({Centro.X}, {Centro.Y})";
    }
}
