using System;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
namespace gcgcg
{
    public partial class Mundo
    {
        private Circulo circuloMenor;
        private Ponto centroMenor;
        private Retangulo bboxInterna;
        private Ponto4D centro = LimiteJoystick.CentroMaior;
        private void CriarCena()
        {
            GL.ClearColor(0f, 0f, 0f, 1f);
            objetoSelecionado = new Circulo(mundo, ref rotuloAtual, LimiteJoystick.Raio, LimiteJoystick.CentroMaior)
            { PrimitivaTipo = PrimitiveType.LineLoop, PrimitivaTamanho = 1, ShaderObjeto = Cor("Branca") };
            double h = LimiteJoystick.SemiLadoBBox;
            bboxInterna = new Retangulo(mundo, ref rotuloAtual, new Ponto4D(centro.X-h, centro.Y-h), new Ponto4D(centro.X+h, centro.Y+h))
            { PrimitivaTipo = PrimitiveType.LineLoop, PrimitivaTamanho = 1, ShaderObjeto = Cor("Branca") };
            circuloMenor = new Circulo(mundo, ref rotuloAtual, 0.1, centro)
            { PrimitivaTipo = PrimitiveType.LineLoop, PrimitivaTamanho = 1, ShaderObjeto = Cor("Branca") };
            centroMenor = new Ponto(mundo, ref rotuloAtual, centro)
            { PrimitivaTamanho = 10, ShaderObjeto = Cor("Amarela") };
            AtualizarTitulo();
        }
        private void AtualizarTitulo() => Title = $"CG_N2_5 | Centro ({centro.X:F2}, {centro.Y:F2}) | C/B/E/D: mover | Esc: sair";
        private void AtualizarCena(FrameEventArgs e)
        {
            int x = (KeyboardState.IsKeyDown(Keys.D) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.E) ? 1 : 0);
            int y = (KeyboardState.IsKeyDown(Keys.C) ? 1 : 0) - (KeyboardState.IsKeyDown(Keys.B) ? 1 : 0);
            if (x == 0 && y == 0) return;
            double passo = 0.4 * Math.Min(e.Time, 0.05);
            // Restringe o CENTRO, como pede o enunciado. A borda do círculo menor pode ultrapassar a maior.
            Ponto4D candidato = new(centro.X + x*passo, centro.Y + y*passo);
            bool dentroBBox = bboxInterna.Bbox().Dentro(candidato);
            if (LimiteJoystick.PodeMover(candidato, dentroBBox))
            {
                centro = candidato;
                circuloMenor.Atualizar(centro);
                centroMenor.PontosAlterar(centro, 0);
                AtualizarTitulo();
            }
        }
    }
}
