using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
namespace gcgcg
{
    public partial class Mundo
    {
        private Retangulo retangulo;
        private int indicePrimitiva;
        private readonly PrimitiveType[] primitivas =
        {
            PrimitiveType.Points, PrimitiveType.Lines, PrimitiveType.LineLoop,
            PrimitiveType.LineStrip, PrimitiveType.Triangles,
            PrimitiveType.TriangleStrip, PrimitiveType.TriangleFan
        };
        private void CriarCena()
        {
            retangulo = new Retangulo(mundo, ref rotuloAtual)
            { ShaderObjeto = Cor("Magenta"), PrimitivaTamanho = 10 };
            objetoSelecionado = retangulo;
            AtualizarPrimitiva();
        }
        private void AtualizarPrimitiva()
        {
            retangulo.PrimitivaTipo = primitivas[indicePrimitiva];
            Title = $"CG_N2_2 | {retangulo.PrimitivaTipo} ({indicePrimitiva+1}/7) | Espaco: proxima | Esc: sair";
        }
        private void AtualizarCena(FrameEventArgs e)
        {
            if (KeyboardState.IsKeyPressed(Keys.Space))
            {
                indicePrimitiva = (indicePrimitiva + 1) % primitivas.Length;
                AtualizarPrimitiva();
            }
        }
    }
}
