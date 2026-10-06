using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
namespace gcgcg
{
    public partial class Mundo
    {
        private void CriarCena()
        {
            GL.ClearColor(0.5f, 0.5f, 0.7f, 1f);
            objetoSelecionado = new Circulo(mundo, ref rotuloAtual, 0.5) { ShaderObjeto = Cor("Amarela") };
            Title = "CG_N2_1 | Circulo: raio 0.5, 72 pontos, tamanho 5 | Esc: sair";
        }
        private void AtualizarCena(FrameEventArgs e) { }
    }
}
