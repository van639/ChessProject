using ChessProject.tabuleiro;
using ChessProject.xadrez;
using System.Runtime.ConstrainedExecution;
using tabuleiro;

namespace xadrez
{
    public class PartidaDeXadrez
    {
        public Tabuleiro Tabuleiro { get; private set; }
        public int Turno { get; private set; }
        public CorEnum JogadorAtual { get; private set; }
        public bool Terminada { get; private set; }
        public bool Xeque { get; private set; }
        public Peca VuneravelEnPassant { get; private set; }
        private HashSet<Peca> Pecas = new();
        private HashSet<Peca> PecasCapturadas = new();

        public PartidaDeXadrez()
        {
            Tabuleiro = new Tabuleiro(8, 8);
            Turno = 1;
            JogadorAtual = CorEnum.Branca;
            Terminada = false;
            Xeque = false;
            VuneravelEnPassant = null;
            ColocarPecas();
        }

        public Peca ExecutarMovimento(Posicao origem, Posicao destino)
        {
            Peca peca = Tabuleiro.RetirarPeca(origem);
            peca.IncrementarQtdMovimentos();
            Peca pecaCapturada = Tabuleiro.RetirarPeca(destino);
            Tabuleiro.ColocarPeca(peca, destino);
            if (pecaCapturada != null)
            {
                PecasCapturadas.Add(pecaCapturada);
            }

            // jogada especial roque pequeno
            if (peca is Rei && destino.Coluna == origem.Coluna + 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna + 3);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna + 1);
                Peca T = Tabuleiro.RetirarPeca(origemT);
                T.IncrementarQtdMovimentos();
                Tabuleiro.ColocarPeca(T, destinoT);
            }

            // jogada especial roque grande
            if (peca is Rei && destino.Coluna == origem.Coluna - 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna - 4);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna - 1);
                Peca T = Tabuleiro.RetirarPeca(origemT);
                T.IncrementarQtdMovimentos();
                Tabuleiro.ColocarPeca(T, destinoT);
            }

            // #jogadaespecial en passant
            if (peca is Peao)
            {
                if (origem.Coluna != destino.Coluna && pecaCapturada == null)
                {
                    Posicao posicaoPeao;
                    if (peca.Cor == CorEnum.Branca)
                    {
                        posicaoPeao = new Posicao(destino.Linha + 1, destino.Coluna);
                    }
                    else
                    {
                        posicaoPeao = new Posicao(destino.Linha - 1, destino.Coluna);
                    }
                    pecaCapturada = Tabuleiro.RetirarPeca(posicaoPeao);
                    PecasCapturadas.Add(pecaCapturada);
                }
            }

                return pecaCapturada;
        }

        public void DesfazMovimento(Posicao origem, Posicao destino, Peca pecaCapturada)
        {
            Peca peca = Tabuleiro.RetirarPeca(destino);
            peca.DecrementarQtdMovimentos();

            if (pecaCapturada != null)
            {
                Tabuleiro.ColocarPeca(pecaCapturada, destino);
                PecasCapturadas.Remove(pecaCapturada);
            }

            Tabuleiro.ColocarPeca(peca, origem);

            // jogada especial roque pequeno
            if (peca is Rei && destino.Coluna == origem.Coluna + 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna + 3);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna + 1);
                Peca T = Tabuleiro.RetirarPeca(destinoT);
                T.DecrementarQtdMovimentos();
                Tabuleiro.ColocarPeca(T, origemT);
            }

            // jogada especial roque grande
            if (peca is Rei && destino.Coluna == origem.Coluna - 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna - 4);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna - 1);
                Peca T = Tabuleiro.RetirarPeca(destinoT);
                T.DecrementarQtdMovimentos();
                Tabuleiro.ColocarPeca(T, origemT);
            }

            // jogada especial en passant
            if(peca is Peao )
            {
                if(origem.Coluna != destino.Coluna && pecaCapturada == null)
                {
                    Posicao posicaoPeao;
                    if(peca.Cor == CorEnum.Branca)
                    {
                        posicaoPeao = new Posicao(destino.Linha + 1, destino.Coluna);
                    }
                    else
                    {
                        posicaoPeao = new Posicao(destino.Linha + -1, destino.Coluna);
                    }
                    pecaCapturada = Tabuleiro.RetirarPeca(posicaoPeao);
                    PecasCapturadas.Add(pecaCapturada);
                }
            }
        }

        public HashSet<Peca> PecasJaCapturadas(CorEnum cor)
        {
            HashSet<Peca> aux = new();
            foreach (var x in PecasCapturadas)
            {
                if (cor == x.Cor)
                    aux.Add(x);
            }
            return aux;
        }

        public HashSet<Peca> PecasEmJogo(CorEnum cor)
        {
            HashSet<Peca> aux = new();
            foreach (var x in Pecas)
            {
                if (cor == x.Cor)
                    aux.Add(x);
            }
            aux.ExceptWith(PecasJaCapturadas(cor));
            return aux;
        }

        public void RealizaJogada(Posicao origem, Posicao destino)
        {
            Peca pecaCapturada = ExecutarMovimento(origem, destino);
            if (EstaEmXeque(JogadorAtual))
            {
                DesfazMovimento(origem, destino, pecaCapturada);
                throw new TabuleiroException("Você não pode se colocar em xeque!");
            }

            Peca p = Tabuleiro.PegarPeca(destino);
            // Jogada especial promoção
            if(p is Peao)
            {
                if(p.Cor == CorEnum.Branca && destino.Linha == 0 || p.Cor == CorEnum.Preta && destino.Linha == 7)
                {
                    p = Tabuleiro.RetirarPeca(destino);
                    Pecas.Remove(p);
                    Peca rainha = new Rainha(Tabuleiro, p.Cor);
                    Tabuleiro.ColocarPeca(rainha, destino);
                    Pecas.Add(rainha);
                }
            }

            Xeque = EstaEmXeque(Adversaria(JogadorAtual));

            if (testeXequeMate(Adversaria(JogadorAtual)))
            {
                Terminada = true;
                return;
            }

            Turno++;
            MudaJogador();

            // jogada especial passant 
            VuneravelEnPassant = p is Peao && (destino.Linha == origem.Linha - 2 || destino.Linha == origem.Linha + 2) ? p : null;

        }

        private void MudaJogador() => JogadorAtual = JogadorAtual == CorEnum.Branca ? CorEnum.Preta : CorEnum.Branca;

        public void ValidarPosicaoDeOrigem(Posicao posicao)
        {
            if (Tabuleiro.PegarPeca(posicao) == null)
                throw new TabuleiroException("Não existe peça na posição de origem escolhida!");
            if (JogadorAtual != Tabuleiro.PegarPeca(posicao).Cor)
                throw new TabuleiroException("A peça de origem escolhida não é sua!");
            if (!Tabuleiro.PegarPeca(posicao).ExisteMovimentosPossiveis())
                throw new TabuleiroException("Não existe movimentos possíveis para essa peça!");
        }

        public void ValidarPosicaoDeDestino(Posicao origem, Posicao destino)
        {
            if (!Tabuleiro.PegarPeca(origem).MovimentoPossivel(destino))
                throw new TabuleiroException("Posição de destino inválida!");
        }

        private CorEnum Adversaria(CorEnum cor) => cor == CorEnum.Branca ? CorEnum.Preta : CorEnum.Branca;

        private Peca Rei(CorEnum cor)
        {
            foreach (Peca x in PecasEmJogo(cor))
            {
                if (x is Rei)
                    return x;
            }
            return null;
        }

        public bool EstaEmXeque(CorEnum cor)
        {
            Peca R = Rei(cor);
            if (R == null)
                throw new TabuleiroException("Não tem rei da cor " + cor + " no tabuleiro!");

            foreach (Peca x in PecasEmJogo(Adversaria(cor)))
            {
                bool[,] mat = x.MovimentosPossiveis();
                if (mat[R.Posicao.Linha, R.Posicao.Coluna])
                    return true;
            }
            return false;
        }

        public bool testeXequeMate(CorEnum cor)
        {
            if (!EstaEmXeque(cor))
                return false;

            foreach (Peca x in PecasEmJogo(cor))
            {
                bool[,] mat = x.MovimentosPossiveis();
                for (int i = 0; i < Tabuleiro.Linhas; i++)
                {
                    for (int j = 0; j < Tabuleiro.Colunas; j++)
                    {
                        if (mat[i, j])
                        {
                            Posicao origem = x.Posicao;
                            Posicao destino = new Posicao(i, j);
                            Peca pecaCapturada = ExecutarMovimento(origem, destino);
                            bool testeXeque = EstaEmXeque(cor);
                            DesfazMovimento(origem, destino, pecaCapturada);
                            if (!testeXeque)
                                return false;
                        }
                    }
                }
            }
            return true;
        }

        private void ColocarNovaPeca(char coluna, int linha, Peca peca)
        {
            Tabuleiro.ColocarPeca(peca, new PosicaoXadrez(coluna, linha).ConverterPosicao());
            Pecas.Add(peca);
        }

        private void ColocarPecas()
        {
            ColocarNovaPeca('e', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('d', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('f', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('c', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('g', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('b', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('a', 2, new Peao(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('h', 2, new Peao(Tabuleiro, CorEnum.Branca, this));

            ColocarNovaPeca('e', 1, new Rei(Tabuleiro, CorEnum.Branca, this));
            ColocarNovaPeca('d', 1, new Rainha(Tabuleiro, CorEnum.Branca));
            ColocarNovaPeca('f', 1, new Bispo(Tabuleiro, CorEnum.Branca));
            ColocarNovaPeca('c', 1, new Bispo(Tabuleiro, CorEnum.Branca));
            ColocarNovaPeca('g', 1, new Cavalo(Tabuleiro, CorEnum.Branca));
            ColocarNovaPeca('b', 1, new Cavalo(Tabuleiro, CorEnum.Branca));
            ColocarNovaPeca('a', 1, new Torre(Tabuleiro, CorEnum.Branca));
            ColocarNovaPeca('h', 1, new Torre(Tabuleiro, CorEnum.Branca));

            ColocarNovaPeca('e', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('d', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('f', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('c', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('g', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('b', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('a', 7, new Peao(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('h', 7, new Peao(Tabuleiro, CorEnum.Preta, this));

            ColocarNovaPeca('e', 8, new Rei(Tabuleiro, CorEnum.Preta, this));
            ColocarNovaPeca('d', 8, new Rainha(Tabuleiro, CorEnum.Preta));
            ColocarNovaPeca('f', 8, new Bispo(Tabuleiro, CorEnum.Preta));
            ColocarNovaPeca('c', 8, new Bispo(Tabuleiro, CorEnum.Preta));
            ColocarNovaPeca('g', 8, new Cavalo(Tabuleiro, CorEnum.Preta));
            ColocarNovaPeca('b', 8, new Cavalo(Tabuleiro, CorEnum.Preta));
            ColocarNovaPeca('a', 8, new Torre(Tabuleiro, CorEnum.Preta));
            ColocarNovaPeca('h', 8, new Torre(Tabuleiro, CorEnum.Preta));
        }
    }
}
