using System;
using CG_Biblioteca;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
namespace gcgcg
{
    public partial class Mundo
    {
        private Spline spline;
        private void CriarCena()
        {
            spline = new Spline(mundo, ref rotuloAtual, Cor("Amarela"), Cor("Ciano"), Cor("Vermelha"), Cor("Branca"));
            objetoSelecionado = spline;
            AtualizarTitulo();
        }
        private void AtualizarTitulo() => Title = $"CG_N2_4 | Bezier: {spline.QuantidadePontos} pontos | P{spline.Selecionado} | Espaco, C/B/E/D, +/,";
        private void AtualizarCena(FrameEventArgs e)
        {
            bool alterou = false;
            if (KeyboardState.IsKeyPressed(Keys.Space)) { spline.AtualizarSpline(new Ponto4D(), true); alterou = true; }
            if (KeyboardState.IsKeyPressed(Keys.KeyPadAdd) || KeyboardState.IsKeyPressed(Keys.Equal)) { spline.SplineQtdPto(1); alterou = true; }
            if (KeyboardState.IsKeyPressed(Keys.Comma)) { spline.SplineQtdPto(-1); alterou = true; }
            int x = (KeyboardState.IsKeyDown(Keys.D) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.E) ? 1 : 0);
            int y = (KeyboardState.IsKeyDown(Keys.C) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.B) ? 1 : 0);
            if (x != 0 || y != 0)
            {
                double passo = 0.4 * Math.Min(e.Time, 0.05);
                spline.AtualizarSpline(new Ponto4D(x*passo,y*passo), false);
                alterou = true;
            }
            if (alterou) AtualizarTitulo();
        }
    }
}
