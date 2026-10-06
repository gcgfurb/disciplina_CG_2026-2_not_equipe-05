using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
namespace gcgcg
{
    internal class Spline : Objeto
    {
        private readonly CurvaBezier curva = new();
        private readonly Ponto[] pontosControle = new Ponto[4];
        private readonly SegReta[] poliedroControle = new SegReta[3];
        private readonly Shader vermelha, branca;
        public int Selecionado => curva.Selecionado;
        public int QuantidadePontos => curva.QuantidadePontos;

        public Spline(Objeto pai, ref char rotulo, Shader amarela, Shader ciano, Shader vermelha, Shader branca)
            : base(pai, ref rotulo)
        {
            this.vermelha = vermelha; this.branca = branca;
            PrimitivaTipo = PrimitiveType.LineStrip;
            ShaderObjeto = amarela;
            for (int i = 0; i < 3; i++)
                poliedroControle[i] = new SegReta(this, ref rotulo, curva.Controles[i], curva.Controles[i+1]) { ShaderObjeto = ciano };
            for (int i = 0; i < 4; i++)
                pontosControle[i] = new Ponto(this, ref rotulo, curva.Controles[i]) { PrimitivaTamanho = 20 };
            Atualizar();
        }
        public void Atualizar()
        {
            pontosLista = curva.Amostrar();
            ObjetoAtualizar();
            for (int i = 0; i < 4; i++)
            {
                pontosControle[i].PontosAlterar(curva.Controles[i], 0);
                pontosControle[i].ShaderObjeto = i == curva.Selecionado ? vermelha : branca;
            }
            for (int i = 0; i < 3; i++)
            {
                poliedroControle[i].PontosAlterar(curva.Controles[i], 0);
                poliedroControle[i].PontosAlterar(curva.Controles[i+1], 1);
            }
        }
        public void AtualizarSpline(Ponto4D incremento, bool proximo)
        {
            if (proximo) curva.Proximo();
            else curva.MoverSelecionado(incremento);
            Atualizar();
        }
        public void SplineQtdPto(int incremento) { curva.AlterarQuantidade(incremento); Atualizar(); }
    }
}
