using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System.Collections.Generic;

namespace gcgcg
{
  // Polígono do Editor Vetorial 2D. Parte do Poligono do CG_N3_Exemplo.
  // Convenção usada em todos os métodos que recebem "sru": o ponto está no espaço do mundo (SRU),
  // já convertido da tela pelo Utilitario.NDC_TelaSRU. Os vértices (pontosLista) ficam sempre no espaço
  // local do objeto. Mover ou remover vértices altera só os vértices; transformar altera só a matriz.
  internal class Poligono : Objeto
  {
    public string CorNome { get; private set; } = "branca";
    public bool Aberto => PrimitivaTipo == PrimitiveType.LineStrip;
    public char PaiRotulo => paiRef.Rotulo;

    public Poligono(Objeto _paiRef, ref char _rotulo, List<Ponto4D> pontosPoligono) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineLoop;
      PrimitivaTamanho = 1;
      base.pontosLista = pontosPoligono;
      Atualizar();
    }

    private void Atualizar()
    {

      base.ObjetoAtualizar();
    }

    #region 2 e 6. Novo polígono e rastro

    // Começa com dois vértices no clique: o primeiro fica fixo e o último é o "rastro",
    // que acompanha o mouse. Assim o objeto nunca tem menos de dois vértices.
    public static Poligono Iniciar(Objeto pai, ref char rotulo, Ponto4D sru)
    {
      var novo = new Poligono(pai, ref rotulo, [new Ponto4D(sru.X, sru.Y), new Ponto4D(sru.X, sru.Y)])
      {
        PrimitivaTipo = PrimitiveType.LineStrip   // aberto enquanto desenha; Enter fecha
      };
      // O novo objeto ainda tem matriz identidade, então sua matriz global é a do pai.
      Ponto4D local = novo.MatrizGlobalInversa(sru);
      novo.PontosAlterar(new Ponto4D(local.X, local.Y), 0);
      novo.PontosAlterar(new Ponto4D(local.X, local.Y), 1);
      return novo;
    }

    public void RastroMover(Ponto4D sru)
    {
      PontosAlterar(Local(sru), pontosLista.Count - 1);
    }

    // Fixa o vértice do rastro no ponto clicado e cria um novo rastro a partir dele.
    public void RastroFixar(Ponto4D sru)
    {
      PontosAlterar(Local(sru), pontosLista.Count - 1);
      PontosAdicionar(Local(sru));
    }

    // Descarta o rastro. Retorna false se sobrou menos de dois vértices (o polígono é removido).
    public bool Finalizar()
    {
      pontosLista.RemoveAt(pontosLista.Count - 1);
      if (pontosLista.Count < 2)
      {
        ObjetoRemover();
        return false;
      }
      PrimitivaTipo = PrimitiveType.LineLoop;
      ObjetoAtualizar();
      return true;
    }

    #endregion

    #region 4 e 5. Vértices

    // PontoMaisPerto (CG_Biblioteca) recebe o ponto no espaço local e escolhe o vértice mais próximo.
    public void VerticeMover(Ponto4D sru)
    {
      PontoMaisPerto(Local(sru), false);
    }

    // Retorna false quando o polígono ficou com menos de dois vértices e foi removido do grafo.
    public bool VerticeRemover(Ponto4D sru)
    {
      return PontoMaisPerto(Local(sru), true) != -1;
    }

    // Posição (no SRU) do vértice que V/E vão afetar, para o marcador visual.
    public Ponto4D VerticeMaisProximoSRU(Ponto4D sru)
    {
      Ponto4D local = Local(sru);
      int iMaisPerto = 0;
      for (int i = 1; i < pontosLista.Count; i++)
      {
        if (Matematica.DistanciaQuadrado(local, pontosLista[i]) < Matematica.DistanciaQuadrado(local, pontosLista[iMaisPerto]))
          iMaisPerto = i;
      }
      return ObjetoMatrizGlobal().MultiplicarPonto(pontosLista[iMaisPerto]);
    }

    #endregion

    #region 7 e 8. Aberto/fechado e cor

    public void AlternarAbertoFechado()
    {
      PrimitivaTipo = Aberto ? PrimitiveType.LineLoop : PrimitiveType.LineStrip;
    }

    public void DefinirCor(Shader shader, string nome)
    {
      ShaderObjeto = shader;
      CorNome = nome;
    }

    #endregion

    #region 9. Seleção: BBox + Scan Line

    public void AtualizarBBox()
    {
      Bbox().Atualizar(ObjetoMatrizGlobal(), pontosLista);
    }

    // Distância máxima (no SRU) entre o clique e uma linha de 2 vértices para selecioná-la.
    // A janela tem 2 unidades de largura, então 0,02 equivale a cerca de 1% dela (8 px em 800 px).
    private const double ToleranciaLinha = 0.02;

    public bool Selecionar(Ponto4D sru)
    {
      // 1o teste: BBox no SRU (é a BBox desenhada em amarelo), recalculada com a matriz global atual,
      // pois um pai pode ter sido transformado depois da última atualização deste objeto.
      AtualizarBBox();

      // Uma linha (2 vértices) não tem área: a Scan Line nunca a acharia "dentro", e a BBox de uma
      // linha horizontal ou vertical tem altura ou largura zero. Por isso ela é selecionada pela
      // proximidade do clique ao segmento, usando a BBox ampliada pela tolerância como 1o teste.
      if (pontosLista.Count == 2)
        return SelecionarLinha(sru);

      if (!Bbox().Dentro(sru))
        return false;

      // 2o teste: Scan Line no espaço do objeto. O clique é levado ao espaço local pela inversa da
      // matriz global (grafo de cena), e é comparado com os vértices originais, sem transformá-los.
      Ponto4D p = Local(sru);
      int cruzamentos = 0;
      for (int i = 0; i < pontosLista.Count; i++)
      {
        Ponto4D a = pontosLista[i];
        Ponto4D b = pontosLista[(i + 1) % pontosLista.Count];   // inclui o segmento último -> primeiro
        // Intervalo semiaberto em y: um vértice exatamente na altura do clique conta uma só vez,
        // e segmentos horizontais são ignorados.
        if ((a.Y > p.Y) != (b.Y > p.Y))
        {
          double ti = Matematica.ScanLineInterseccao(p.Y, a.Y, b.Y);
          double xi = Matematica.InterpolarRetaValor(a.X, b.X, ti);
          if (xi > p.X)
            cruzamentos++;
        }
      }
      return cruzamentos % 2 == 1;
    }

    // A distância é medida no SRU (com os vértices levados pela matriz global), para que a tolerância
    // seja a mesma na tela mesmo que o objeto ou um pai esteja escalado.
    private bool SelecionarLinha(Ponto4D sru)
    {
      BBox bbox = Bbox();
      if (sru.X < bbox.ObterMenorX - ToleranciaLinha || sru.X > bbox.ObterMaiorX + ToleranciaLinha ||
          sru.Y < bbox.ObterMenorY - ToleranciaLinha || sru.Y > bbox.ObterMaiorY + ToleranciaLinha)
        return false;

      Transformacao4D global = ObjetoMatrizGlobal();
      Ponto4D a = global.MultiplicarPonto(pontosLista[0]);
      Ponto4D b = global.MultiplicarPonto(pontosLista[1]);

      // Projeção do clique sobre o segmento AB, limitada às pontas (t entre 0 e 1).
      double abX = b.X - a.X, abY = b.Y - a.Y;
      double comprimento2 = abX * abX + abY * abY;
      double t = comprimento2 > 0 ? ((sru.X - a.X) * abX + (sru.Y - a.Y) * abY) / comprimento2 : 0;
      t = System.Math.Clamp(t, 0, 1);
      double dx = sru.X - (a.X + t * abX), dy = sru.Y - (a.Y + t * abY);
      return dx * dx + dy * dy <= ToleranciaLinha * ToleranciaLinha;
    }

    #endregion

    #region 10, 11 e 12. Transformações (somente na matriz)

    // Desloca na direção da tela. O vetor (w = 0) é levado ao espaço do pai, que é onde a matriz
    // deste objeto atua; para um polígono do mundo isso não muda nada.
    public void TranslacaoSRU(double dx, double dy)
    {
      Ponto4D d = InversaPai().MultiplicarPonto(new Ponto4D(dx, dy, 0, 0));
      MatrizTranslacaoXYZ(d.X, d.Y, 0);
    }

    public void EscalaBBox(double fator)
    {
      Ponto4D c = CentroBBoxNoPai();
      MatrizTranslacaoXYZ(-c.X, -c.Y, 0);
      MatrizEscalaXYZ(fator, fator, 1);
      MatrizTranslacaoXYZ(c.X, c.Y, 0);
    }

    public void RotacaoBBox(double graus)
    {
      Ponto4D c = CentroBBoxNoPai();
      MatrizTranslacaoXYZ(-c.X, -c.Y, 0);
      MatrizRotacao(graus);
      MatrizTranslacaoXYZ(c.X, c.Y, 0);
    }

    // Os métodos Matriz*XYZBBox da CG_Biblioteca pós-multiplicam (matriz * T*S*T^-1) com o centro
    // da BBox no SRU. Isso só acerta enquanto a matriz é identidade: depois de uma translação, o
    // pivô sai do lugar. Aqui as três etapas são pré-multiplicadas (MatrizTranslacaoXYZ, MatrizEscalaXYZ
    // e MatrizRotacao fazem nova = T * matriz), então o pivô precisa estar no espaço do pai.
    private Ponto4D CentroBBoxNoPai()
    {
      AtualizarBBox();
      Ponto4D c = Bbox().ObterCentro;   // centro no SRU (cópia abaixo: a BBox muda a cada passo)
      return InversaPai().MultiplicarPonto(new Ponto4D(c.X, c.Y, c.Z));
    }

    private Transformacao4D InversaPai()
    {
      // Copia antes de inverter: para o mundo, ObjetoMatrizGlobal devolve a própria matriz dele.
      var inversa = new Transformacao4D();
      inversa.AtribuirDados(paiRef.ObjetoMatrizGlobal().ObterDados());
      inversa.Inversa();
      return inversa;
    }

    #endregion

    // SRU -> espaço local, pela inversa da matriz global (CG_Biblioteca). Cria um ponto novo com w = 1.
    private Ponto4D Local(Ponto4D sru)
    {
      Ponto4D p = MatrizGlobalInversa(sru);
      return new Ponto4D(p.X, p.Y);
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto Poligono _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + " _ Cor: " + CorNome + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
