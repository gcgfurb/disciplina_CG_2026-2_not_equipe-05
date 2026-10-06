using System;
using System.Collections.Generic;
using CG_Biblioteca;
namespace gcgcg
{
    // Curva cubica de Bezier, uma das formas apresentadas nos slides da Unidade 2.
    internal class CurvaBezier
    {
        public Ponto4D[] Controles { get; } =
        {
            new(-0.5,-0.5), new(-0.5,0.5), new(0.5,0.5), new(0.5,-0.5)
        };
        public int Selecionado { get; private set; }
        public int QuantidadePontos { get; private set; } = 10;
        public void Proximo() => Selecionado = (Selecionado + 1) % Controles.Length;
        public void MoverSelecionado(Ponto4D incremento)
        {
            Controles[Selecionado].X += incremento.X;
            Controles[Selecionado].Y += incremento.Y;
        }
        public void AlterarQuantidade(int incremento) => QuantidadePontos = Math.Clamp(QuantidadePontos + incremento, 2, 200);
        public Ponto4D Avaliar(double t)
        {
            double u = 1 - t;
            double[] pesos = { u*u*u, 3*u*u*t, 3*u*t*t, t*t*t };
            double x = 0, y = 0;
            for (int i = 0; i < 4; i++) { x += pesos[i]*Controles[i].X; y += pesos[i]*Controles[i].Y; }
            return new Ponto4D(x,y);
        }
        public List<Ponto4D> Amostrar()
        {
            var pontos = new List<Ponto4D>(QuantidadePontos);
            for (int i = 0; i < QuantidadePontos; i++) pontos.Add(Avaliar((double)i/(QuantidadePontos-1)));
            return pontos;
        }
    }
}
