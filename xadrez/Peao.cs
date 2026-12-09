using ChessProject.tabuleiro;
using tabuleiro;
using xadrez;

namespace ChessProject.xadrez
{
    public class Peao : Peca
    {
        private PartidaDeXadrez _partida;
        public Peao(Tabuleiro tabuleiro, CorEnum cor, PartidaDeXadrez partida) : base(tabuleiro, cor)
        {
            _partida = partida;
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

            int direcao = Cor == CorEnum.Branca ? -1 : 1;
            int linhaInicialEnPassant = Cor == CorEnum.Branca ? 3 : 4;

            // Movimento para frente
            posicao.DefinirValores(Posicao.Linha + direcao, Posicao.Coluna);

            if (Tabuleiro.PosicaoValida(posicao) && Livre(posicao))
            {
                mat[posicao.Linha, posicao.Coluna] = true;

                // Movimento inicial de duas casas
                Posicao duasCasas = new Posicao(
                    Posicao.Linha + (2 * direcao),
                    Posicao.Coluna
                );

                if (QtdMovimentos == 0 &&
                    Tabuleiro.PosicaoValida(duasCasas) &&
                    Livre(duasCasas))
                {
                    mat[duasCasas.Linha, duasCasas.Coluna] = true;
                }
            }

            // Captura diagonal
            for (int deslocamento = -1; deslocamento <= 1; deslocamento += 2)
            {
                Posicao diagonal = new Posicao(
                    Posicao.Linha + direcao,
                    Posicao.Coluna + deslocamento
                );

                if (Tabuleiro.PosicaoValida(diagonal) && ExisteInimigo(diagonal))
                {
                    mat[diagonal.Linha, diagonal.Coluna] = true;
                }
            }

            // Jogada especial En Passant
            if (Posicao.Linha == linhaInicialEnPassant)
            {
                for (int deslocamento = -1; deslocamento <= 1; deslocamento += 2)
                {
                    Posicao lateral = new Posicao(
                        Posicao.Linha,
                        Posicao.Coluna + deslocamento
                    );

                    if (Tabuleiro.PosicaoValida(lateral) &&
                        Tabuleiro.PegarPeca(lateral) == _partida.VuneravelEnPassant)
                    {
                        Posicao destino = new Posicao(
                            Posicao.Linha + direcao,
                            Posicao.Coluna + deslocamento
                        );

                        if (Tabuleiro.PosicaoValida(destino) && Livre(destino))
                        {
                            mat[destino.Linha, destino.Coluna] = true;
                        }
                    }
                }
            }

            return mat;
        }

        public override string ToString() => "P";

        private bool ExisteInimigo(Posicao posicao)
        {
            Peca peca = Tabuleiro.PegarPeca(posicao);
            return peca != null && peca.Cor != Cor;
        }

        private bool Livre(Posicao posicao) => Tabuleiro.PegarPeca(posicao) == null;

        }
}
