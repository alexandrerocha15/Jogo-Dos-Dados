using System.Security.Cryptography;

namespace JogoDosDados.ConsoleApp;
/*
    1. Pista:
        ○ A pista é representada por uma linha numérica (ex.: de 0 a 30).
        ○ O jogador e o computador começam na posição 0.
    2. Turnos:
        ○ O jogador e o computador alternam turnos para rolar um dado (gerar um número aleatório
        entre 1 e 6).
        ○ O número gerado é somado à posição atual do competidor.
        ○ O jogo exibe a posição atual do jogador e do computador após cada rodada.
    3. Eventos Especiais:
        ○ Para tornar o jogo mais interessante, algumas posições na pista podem ter eventos especiais:
        ■ Avanço extra: Se o competidor parar em uma posição específica (ex.: 5, 10, 15), ele
        avança +3 casas.
        ■ Recuo: Se o competidor parar em outra posição específica (ex.: 7, 13, 20), ele recua -2
        casas.
        ■ Rodada extra: Se o competidor tirar 6 no dado, ele ganha uma rodada extra.
    
    4. Condição de Vitória:
        ○ O primeiro competidor a alcançar ou ultrapassar a posição final (ex.: 30) vence o jogo.

*/




/*
    IniciarJogo(); mostrando as info de iniar e regras 
    IniciarVariaveis(); iniciando as variaveis com os valores necessarios
    IniciarMotorJogo(); rodar e comparar tudo q for possivel 
    ResultadoFinal(); retornando tudo e quem ganhou
*/

class Program
{
    static void Main(string[] args)
    {   

        //Inicio do jogo
        IniciarJogo();
        EstadoJogo estado = IniciarVariaveis();
        IniciarMotorJogo(estado);
        FinalizarJogo();
    }
    static void IniciarJogo()
    {
        Console.Clear();
        Console.WriteLine("- = - = - = - = - = - = -");
        Console.WriteLine("Jogo dos dados");
        Console.WriteLine("- = - = - = - = - = - = -");
        Console.WriteLine();
        Console.WriteLine("Regras");
        Console.WriteLine("1. O tabuleiro contem 30 casas o primeiro a chagar ganha");
        Console.WriteLine("2. Cair nas casas 5, 10, 15, 25 irá ganhar um bônus");
        Console.WriteLine("3. Cair nas casas 7, 13, 20 terá pelanidade");
        Console.WriteLine();
        Console.Write("Digite Enter para Iniciar...");
        Console.ReadLine();
    }

    static EstadoJogo IniciarVariaveis()
    {
        return new EstadoJogo();
    }

    static void IniciarMotorJogo(EstadoJogo estado)
    {
        
        while(true)
        {
            bool jogoEstaEmAndamento = true;

            while (jogoEstaEmAndamento)
            {
                Console.Clear();
                Console.WriteLine("- = - = - = - = - = - = -");
                Console.WriteLine("Rodada do jogador");
                Console.WriteLine();
                
                // Lógica do Jogo
                Console.Write("Precione ENTER para lançar um dado...");
                Console.ReadLine();

                int resultadoDado = RandomNumberGenerator.GetInt32(1, 7);
                Console.WriteLine($"O número sorteado foi: {resultadoDado}");
                estado.posicaoJogador += resultadoDado;

                if (estado.posicaoJogador == 5 || estado.posicaoJogador == 10 || estado.posicaoJogador == 15 ||  estado.posicaoJogador == 25)
                {
                    Console.WriteLine($"EVENTO: Avanço de {estado.bonusAvancoExtra} casas!");
                    estado.posicaoJogador += estado.bonusAvancoExtra;
                }

                if (estado.posicaoJogador == 7 || estado.posicaoJogador == 13 || estado.posicaoJogador == 20)
                {
                    Console.WriteLine($"EVENTO: Recuo de {estado.bonusAvancoExtra} casas!");
                    estado.posicaoJogador -= estado.penalidadeRecuo;
                }

                if (estado.posicaoJogador >= estado.limiteLinhaChegada)
                {
                    Console.WriteLine("Parabéns! Você chegou na linha de chegada.");
                    jogoEstaEmAndamento = false;
                    Console.Write("Precione ENTER para continuar...");
                    Console.ReadLine();
                    continue;
                }

                Console.WriteLine($"O jogador esta na posição {estado.posicaoJogador} de {estado.limiteLinhaChegada}");
                Console.WriteLine("- = - = - = - = - = - = - = - = - = -");
                Console.WriteLine();
                Console.Write("Precione Enter para Passar a vez");
                Console.ReadLine();

                // Implemetnação do turno
                Console.Clear();
                Console.WriteLine("- = - = - = - = - = -");
                Console.WriteLine("Rodada do Computador");
                Console.ReadLine();

                int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

                Console.WriteLine($"O número sorteado foi: {resultadoComputador}");

                estado.posicaoComputador += resultadoComputador;

                if (estado.posicaoComputador == 5 || estado.posicaoComputador == 10 || estado.posicaoComputador == 15 || estado.posicaoJogador == 25)
                {
                    Console.WriteLine($"EVENTO: Avanço de {estado.bonusAvancoExtra} casas!");
                    estado.posicaoComputador += estado.bonusAvancoExtra;
                    Console.WriteLine($"O computador esta na posição {estado.posicaoComputador} de {estado.limiteLinhaChegada}");
                }

                if (estado.posicaoComputador == 7 || estado.posicaoComputador == 13 || estado.posicaoComputador == 20)
                {
                    Console.WriteLine($"EVENTO: Recuo de {estado.bonusAvancoExtra} casas!");
                    estado.posicaoComputador -= estado.penalidadeRecuo;
                    Console.WriteLine($"O computador esta na posição {estado.posicaoComputador} de {estado.limiteLinhaChegada}");
                }

                if (estado.posicaoComputador >= estado.limiteLinhaChegada)
                {
                    Console.WriteLine("Que pena! O computador alcançou a linha de chegada.");
                    jogoEstaEmAndamento = false;
                }
                Console.WriteLine($"O computador esta na posição {estado.posicaoComputador} de {estado.limiteLinhaChegada}");
                Console.WriteLine("- = - = - = - = - = - = - = - = - = -");
                Console.WriteLine();
                Console.Write("Precione Enter para Passar a vez");
                Console.ReadLine();

            }
            
        }
    
    }

    static void FinalizarJogo()
        {
            
            Console.WriteLine();
            Console.Write("Deseja continuar? (s/N)");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if(opcaoContinuar != "S")
                break;
        }

}
class EstadoJogo

{
    public int posicaoJogador = 0;
    public int posicaoComputador = 0;
    public int limiteLinhaChegada = 30;
    public int bonusAvancoExtra = 3;
    public int penalidadeRecuo = 2;
}