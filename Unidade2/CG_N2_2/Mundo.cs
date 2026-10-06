// Aluno: Enzo Gabriel da Rocha. Base: CG_N2_Exemplo, professor Dalton Solano dos Reis.
using System;
using System.Collections.Generic;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
    // Mantém o ciclo de vida, shaders, grafo de cena e SRU do exemplo da disciplina.
    public partial class Mundo : GameWindow
    {
        private Objeto mundo;
        private Objeto objetoSelecionado;
        private char rotuloAtual = '?';
        private readonly Transformacao4D matrizGrafo = new();
        private readonly Dictionary<string, Shader> cores = new();
        private int vaoEixos, vboEixos;
        private bool exibirEixos = true;

        public Mundo(GameWindowSettings settings, NativeWindowSettings nativeSettings)
            : base(settings, nativeSettings) { }

        private Shader Cor(string nome) => cores[nome];

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.ClearColor(0.5f, 0.5f, 0.5f, 1f);
            foreach (string cor in new[] { "Branca", "Vermelha", "Verde", "Azul", "Amarela", "Ciano", "Magenta" })
                cores[cor] = new Shader("Shaders/shader.vert", $"Shaders/shader{cor}.frag");
            mundo = new Objeto(null, ref rotuloAtual);
            float[] eixos = { 0f,0f,0f, 0.5f,0f,0f, 0f,0f,0f, 0f,0.5f,0f };
            vboEixos = GL.GenBuffer();
            vaoEixos = GL.GenVertexArray();
            GL.BindVertexArray(vaoEixos);
            GL.BindBuffer(BufferTarget.ArrayBuffer, vboEixos);
            GL.BufferData(BufferTarget.ArrayBuffer, eixos.Length * sizeof(float), eixos, BufferUsageHint.StaticDraw);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);
            CriarCena();
            AjustarViewport();
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit);
            matrizGrafo.AtribuirIdentidade();
            // A biblioteca desenha a BBox de depuração do objeto selecionado, como no exemplo.
            mundo.Desenhar(matrizGrafo, objetoSelecionado);
            if (exibirEixos)
            {
                GL.BindVertexArray(vaoEixos);
                Cor("Vermelha").SetMatrix4("transform", Matrix4.Identity);
                Cor("Vermelha").Use();
                GL.DrawArrays(PrimitiveType.Lines, 0, 2);
                Cor("Verde").SetMatrix4("transform", Matrix4.Identity);
                Cor("Verde").Use();
                GL.DrawArrays(PrimitiveType.Lines, 2, 2);
            }
            SwapBuffers();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            if (!IsFocused) return;
            if (KeyboardState.IsKeyPressed(Keys.Escape)) { Close(); return; }
            AtualizarCena(e);
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            AjustarViewport();
        }

        private void AjustarViewport()
        {
            // Viewport quadrado para manter círculos circulares ao redimensionar.
            int lado = Math.Min(FramebufferSize.X, FramebufferSize.Y);
            GL.Viewport((FramebufferSize.X-lado)/2, (FramebufferSize.Y-lado)/2, lado, lado);
        }

        protected override void OnUnload()
        {
            mundo?.OnUnload();
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);
            GL.UseProgram(0);
            GL.DeleteBuffer(vboEixos);
            GL.DeleteVertexArray(vaoEixos);
            foreach (Shader shader in cores.Values) GL.DeleteProgram(shader.Handle);
            base.OnUnload();
        }
    }
}
