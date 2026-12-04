using ChessProject.tabuleiro;
using ChessProject.xadrez;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tabuleiro;
using xadrez;

namespace ChessProject
{
    public class Tela
    {
        public static void ImprimirPartida(PartidaDeXadrez partidaDeXadrez)
        {
            ImprimirTabuleiro(partidaDeXadrez.Tabuleiro);
            Console.WriteLine();
            ImprimirPecasCapturadas(partidaDeXadrez);
            Console.WriteLine();
            Console.WriteLine($"Turno: {partidaDeXadrez.Turno}");
            if (!partidaDeXadrez.Terminada)
            {
                Console.WriteLine($"Aguardando jogada: {partidaDeXadrez.JogadorAtual}");
                if (partidaDeXadrez.Xeque)
                    Console.WriteLine("XEQUE!");
            }
            else
            {
                Console.WriteLine("XEQUEMATE!");
                Console.WriteLine($"Vencedor: {partidaDeXadrez.JogadorAtual}");
            }
        }

        private static void ImprimirPecasCapturadas(PartidaDeXadrez partidaDeXadrez)
        {
            Console.WriteLine("Peças capturadas:");
            Console.Write("Brancas");
            ImprimirConjunto(partidaDeXadrez.PecasJaCapturadas(CorEnum.Branca));
            var corOriginal = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Pretas");
            ImprimirConjunto(partidaDeXadrez.PecasJaCapturadas(CorEnum.Preta));
            Console.ForegroundColor = corOriginal;
        }

        private static void ImprimirConjunto(HashSet<Peca> pecas)
        {
            Console.WriteLine($"[{string.Join(", ",pecas)}]"); 
        }

        public static void ImprimirTabuleiro(Tabuleiro tabuleiro)
        {
            var letras = new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h' };

            for (int i = 0; i < tabuleiro.Linhas; i++)
            {
                Console.Write($"{8 - i} ");
                for (int j = 0; j < tabuleiro.Colunas; j++)
                {
                    ImprimirPeca(tabuleiro.PegarPeca(i, j));

                }
                Console.WriteLine();
            }
            Console.WriteLine($"  {string.Join(" ", letras)}");
        }
        public static void ImprimirTabuleiro(Tabuleiro tabuleiro, bool[,] posicoesPossiveis)
        {
            var letras = new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h' };
            ConsoleColor fundoOriginal = Console.BackgroundColor;
            ConsoleColor fundoAlterado = ConsoleColor.DarkGray;

            for (int i = 0; i < tabuleiro.Linhas; i++)
            {
                Console.Write($"{8 - i} ");
                for (int j = 0; j < tabuleiro.Colunas; j++)
                {
                    Console.BackgroundColor = posicoesPossiveis[i, j] ? fundoAlterado : fundoOriginal;
                    ImprimirPeca(tabuleiro.PegarPeca(i, j));
                    Console.BackgroundColor = fundoOriginal;
                }
                Console.WriteLine();
            }
            Console.WriteLine($"  {string.Join(" ", letras)}");
            Console.BackgroundColor = fundoOriginal;
        }

        public static PosicaoXadrez LerPosicaoXadrez()
        {
            string s = Console.ReadLine();
            char coluna = s[0];
            int linha = int.Parse(s[1] + "");
            return new PosicaoXadrez(coluna, linha);
        }

        public static void ImprimirPeca(Peca peca)
        {
            if (peca == null)
            {
                Console.Write("- ");
            }
            else
            {
                if (peca.Cor == CorEnum.Branca)
                {
                    Console.Write(peca);
                }
                else
                {
                    var aux = Console.ForegroundColor;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write(peca);
                    Console.ForegroundColor = aux;
                }
                Console.Write(" ");
            }
        }
    }
}
