using ChessProject.tabuleiro;
using tabuleiro;
using xadrez;

namespace ChessProject.xadrez
{
    public class Rei : Peca
    {
        private PartidaDeXadrez _partida;
        public Rei(Tabuleiro tabuleiro, CorEnum cor, PartidaDeXadrez partida) : base(tabuleiro, cor)
        {
            _partida = partida;
        }

        public bool PodeMover(Posicao posicao)
        {
            Peca peca = Tabuleiro.PegarPeca(posicao);
            return peca == null || peca.Cor != Cor;
        }

        private bool TorreRoque(Posicao posicao)
        {
            Peca peca = Tabuleiro.PegarPeca(posicao);
            return peca != null && peca is Torre && peca.Cor == Cor && peca.QtdMovimentos == 0;
        }

        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = new bool[Tabuleiro.Linhas, Tabuleiro.Colunas];
            Posicao posicao = new Posicao(0, 0);

            //norte
            posicao.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //nordeste
            posicao.DefinirValores(Posicao.Linha - 1, Posicao.Coluna + 1);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //leste
            posicao.DefinirValores(Posicao.Linha, Posicao.Coluna + 1);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //suldeste
            posicao.DefinirValores(Posicao.Linha + 1, Posicao.Coluna + 1);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //sul
            posicao.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //suldoeste
            posicao.DefinirValores(Posicao.Linha + 1, Posicao.Coluna -1);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //oeste
            posicao.DefinirValores(Posicao.Linha, Posicao.Coluna -1);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //noroeste
            posicao.DefinirValores(Posicao.Linha - 1, Posicao.Coluna -1);
            if(Tabuleiro.PosicaoValida(posicao) && PodeMover(posicao))
              mat[posicao.Linha, posicao.Coluna] = true;

            //jogada especial roque
            if(QtdMovimentos == 0 && !_partida.Xeque)
            {
                //roque pequeno
                Posicao posicaoTorre1 = new Posicao(Posicao.Linha, Posicao.Coluna + 3);
                if(TorreRoque(posicaoTorre1))
                {
                    Posicao p1 = new Posicao(Posicao.Linha, Posicao.Coluna + 1);
                    Posicao p2 = new Posicao(Posicao.Linha, Posicao.Coluna + 2);
                    if(Tabuleiro.PegarPeca(p1) == null && Tabuleiro.PegarPeca(p2) == null)
                        mat[Posicao.Linha, Posicao.Coluna + 2] = true;
                }
                //roque grande
                Posicao posicaoTorre2 = new Posicao(Posicao.Linha, Posicao.Coluna - 4);
                if(TorreRoque(posicaoTorre2))
                {
                    Posicao p1 = new Posicao(Posicao.Linha, Posicao.Coluna - 1);
                    Posicao p2 = new Posicao(Posicao.Linha, Posicao.Coluna - 2);
                    Posicao p3 = new Posicao(Posicao.Linha, Posicao.Coluna - 3);
                    if(Tabuleiro.PegarPeca(p1) == null && Tabuleiro.PegarPeca(p2) == null && Tabuleiro.PegarPeca(p3) == null)
                        mat[Posicao.Linha, Posicao.Coluna - 2] = true;
                }
            }

            return mat;
        }

        public override string ToString() => "R";
    
    }
}
