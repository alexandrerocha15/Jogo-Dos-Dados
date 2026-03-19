using System.Security.Cryptography;

namespace JogoDosDados.ConsoleApp;
/*

*/
class Program
{
    static void Main(string[] args)
    {
        const int limiteLinhaChegada = 30;
        const int bonusAvancoExtra = 3;
        const int penalidadeRecuo = 2;


        while(true)
        {
            int posicaoJogador = 0;
            int posicaoComputador = 0;
            bool jogoEstaEmAndamento = true;

            while (jogoEstaEmAndamento)
            {
                Console.Clear();
                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine("Jogo dos dados");
                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine("Rodada do jogador");
                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine();

                // Lógica do Jogo
                Console.Write("Precione ENTER para lançar um dado...");
                Console.ReadLine();

                int resultadoJogador = RandomNumberGenerator.GetInt32(1, 7);

                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine($"O número sorteado foi: {resultadoJogador}");
                Console.WriteLine("- = - = - = - = - = - = -");

                posicaoJogador += resultadoJogador;
                Console.WriteLine($"Você esta na posição {posicaoJogador} de {limiteLinhaChegada}");

                if (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 ||posicaoJogador == 20 ||  posicaoJogador == 25)
                {
                    Console.WriteLine($"EVENTO: Avanço de {bonusAvancoExtra} casas!");
                    posicaoJogador += bonusAvancoExtra;
                }

                else if (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 20)
                {
                    Console.WriteLine($"EVENTO: Recuo de {bonusAvancoExtra} casas!");
                    posicaoJogador -= penalidadeRecuo;
                }

                if (posicaoJogador >= limiteLinhaChegada)
                {
                    Console.WriteLine("Parabéns! Você chegou na linha de chegada.");
                    jogoEstaEmAndamento = false;
                    Console.Write("Precione ENTER para continuar...");
                    Console.ReadLine();
                    continue;
                }

                

                // Implemetnação do turno
                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine("Rodada do Computador");
                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine();

                int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine($"O número sorteado foi: {resultadoComputador}");
                Console.WriteLine("- = - = - = - = - = - = -");

                posicaoComputador += resultadoComputador;
                Console.WriteLine($"O computador esta na posição {posicaoComputador} de {limiteLinhaChegada}");

                if (posicaoComputador == 5 || posicaoComputador == 10 || posicaoComputador == 15 || posicaoJogador == 25)
                {
                    Console.WriteLine($"EVENTO: Avanço de {bonusAvancoExtra} casas!");
                    posicaoComputador += bonusAvancoExtra;
                }

                else if (posicaoComputador == 7 || posicaoComputador == 13 || posicaoComputador == 20)
                {
                    Console.WriteLine($"EVENTO: Recuo de {bonusAvancoExtra} casas!");
                    posicaoComputador -= penalidadeRecuo;
                }

                if (posicaoComputador >= limiteLinhaChegada)
                {
                    Console.WriteLine("Que pena! O computador alcançou a linha de chegada.");
                    jogoEstaEmAndamento = false;
                }

            }
            
            Console.WriteLine();
            Console.Write("Deseja continuar? (s/N)");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if(opcaoContinuar != "S")
                break;





        }
    }
}
