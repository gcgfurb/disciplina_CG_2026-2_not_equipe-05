using System;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
namespace gcgcg
{
    public partial class Mundo
    {
        private SrPalito palito;
        private void CriarCena()
        {
            palito = new SrPalito(mundo, ref rotuloAtual, Cor("Branca"));
            objetoSelecionado = palito.Corpo;
            AtualizarTitulo();
        }
        private void AtualizarTitulo() => Title = $"CG_N2_3 | {palito} | Q/W: mover, A/S: raio, Z/X: girar";
        private void AtualizarCena(FrameEventArgs e)
        {
            double dt = Math.Min(e.Time, 0.05);
            int mover = (KeyboardState.IsKeyDown(Keys.W) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.Q) ? 1 : 0);
            int raio = (KeyboardState.IsKeyDown(Keys.S) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.A) ? 1 : 0);
            int angulo = (KeyboardState.IsKeyDown(Keys.X) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.Z) ? 1 : 0);
            if (mover != 0) palito.AtualizarPe(mover * 0.4 * dt);
            if (raio != 0) palito.AtualizarRaio(raio * 0.3 * dt);
            if (angulo != 0) palito.AtualizarAngulo(angulo * 60 * dt);
            if (mover != 0 || raio != 0 || angulo != 0) AtualizarTitulo();
        }
    }
}
