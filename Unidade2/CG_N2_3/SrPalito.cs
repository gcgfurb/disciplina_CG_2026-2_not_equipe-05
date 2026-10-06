using CG_Biblioteca;
namespace gcgcg
{
    // Como no executável do professor, o Sr. Palito é representado por um segmento.
    // O cálculo polar é o mesmo usado na classe Circulo da primeira atividade.
    internal class SrPalito : Objeto
    {
        private readonly EstadoPalito estado = new();
        private readonly SegReta corpo;
        public Objeto Corpo => corpo;
        public SrPalito(Objeto pai, ref char rotulo)
            : this(pai, ref rotulo, new Shader("Shaders/shader.vert", "Shaders/shaderBranca.frag")) { }
        public SrPalito(Objeto pai, ref char rotulo, Shader cor) : base(pai, ref rotulo)
        {
            corpo = new SegReta(this, ref rotulo, estado.Pe, estado.Cabeca) { ShaderObjeto = cor };
        }
        public void Atualizar()
        {
            corpo.PontosAlterar(new Ponto4D(estado.Pe.X, estado.Pe.Y), 0);
            corpo.PontosAlterar(estado.Cabeca, 1);
        }
        public void AtualizarPe(double incremento) { estado.Mover(incremento); Atualizar(); }
        public void AtualizarRaio(double incremento) { estado.AlterarRaio(incremento); Atualizar(); }
        public void AtualizarAngulo(double incremento) { estado.AlterarAngulo(incremento); Atualizar(); }
        public override string ToString() => $"raio={estado.Raio:F2}, angulo={estado.Angulo:F1}, pe X={estado.Pe.X:F2}";
    }
}
