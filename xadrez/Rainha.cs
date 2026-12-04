using ChessProject.tabuleiro;
using System.Runtime.ConstrainedExecution;
using tabuleiro;

namespace ChessProject.xadrez
{
    public class Rainha : Peca
    {
        public Rainha(Tabuleiro tabuleiro, 
                      CorEnum cor) : base(tabuleiro, cor)
        {
        }

        public bool PodeMover(Posicao posicao)
        {
            Peca peca = Tabuleiro.PegarPeca(posicao);
            return peca == null || peca.Cor != Cor;
        }

        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = new bool[Tabuleiro.Linhas, Tabuleiro.Colunas];
            Posicao posicao = new Posicao(0, 0);

            //norte
            posicao.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Linha--;
            }

            //nordeste
            posicao.DefinirValores(Posicao.Linha - 1, Posicao.Coluna + 1);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Linha--; posicao.Coluna++;
            }

            //leste
            posicao.DefinirValores(Posicao.Linha, Posicao.Coluna + 1);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Coluna++;
            }

            //sudeste
            posicao.DefinirValores(Posicao.Linha + 1, Posicao.Coluna + 1);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Linha++; posicao.Coluna++;
            }

            //sul
            posicao.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Linha++;
            }

            //sudoeste
            posicao.DefinirValores(Posicao.Linha + 1, Posicao.Coluna - 1);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Linha++; posicao.Coluna--;
            }

            //oeste
            posicao.DefinirValores(Posicao.Linha, Posicao.Coluna - 1);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Coluna--;
            }

            //noroeste
            posicao.DefinirValores(Posicao.Linha - 1, Posicao.Coluna - 1);
            while (Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;
                if (Tabuleiro.PegarPeca(posicao) != null && Tabuleiro.PegarPeca(posicao).Cor != Cor)
                    break;
                posicao.Linha--; posicao.Coluna--;
            }

            return mat;
        }
        public override string ToString() => "D";
    }
}