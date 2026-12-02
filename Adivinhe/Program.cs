namespace Adivinhe;

class Program
{
    static void Main(string[] args)
    {
        // ENTRADA:
        // Palpites digitados pelo usuário.

        // SAÍDA:
        // Avisar se o número secreto é maior ou menor.
        // Avisar quando o palpite estiver fora do intervalo.
        // Mostrar a quantidade de tentativas.
        // Mostrar o desempenho do jogador.

        // PASSOS:
        // 1. Guardar o número secreto em uma constante.

        const int numeroSecreto = 37;

        // 2. Preparar uma variável para armazenar o palpite.

        int palpite = 0;

        // 3. Preparar um contador de tentativas.

        int tentativas = 0;

        // 4. Pedir um palpite ao usuário.
        // 5. Verificar se o palpite está entre 1 e 100.
        // 6. Contar somente os palpites válidos.
        // 7. Comparar o palpite com o número secreto.
        // 8. Repetir até o usuário acertar.

        do
        {
            Console.Write("Digite um número de 1 a 100: ");
            palpite = int.Parse(Console.ReadLine()!);

            if (palpite < 1 || palpite > 100)
            {
                Console.WriteLine("Digite um número de 1 a 100.");
            }
            else
            {
                tentativas++;
            }

            if (palpite < numeroSecreto)
            {
                Console.WriteLine("O numero secreto é maior.");
            }
            else if (palpite > numeroSecreto)
            {
                Console.WriteLine("O numero secreto é menor.");
            }

        } while (palpite != numeroSecreto);

        // Definir se será singular ou plural
        string textoTentativa = tentativas == 1 ? "tentativa" : "tentativas";

        // Mostrar a quantidade de tentativas
        Console.WriteLine($"Acertou em {tentativas} {textoTentativa}!");

        // 10. Mostrar o desempenho do jogador.

        if (tentativas <= 3)
        {
            Console.WriteLine("Desempenho: Excelente");
        }
        else if (tentativas <= 6)
        {
            Console.WriteLine("Desempenho: Bom");
        }
        else
        {
            Console.WriteLine("Desempenho: Continue treinando");
        }
    }

}