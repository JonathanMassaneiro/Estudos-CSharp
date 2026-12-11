
namespace Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        // ENTRADA:
        // Ler a placa do veículo.
        // Ler a quantidade de horas estacionado.

        Console.Write("Digite a placa do veículo: ");
        string placa = Console.ReadLine() ?? "";

        int horas = LerHoras("Digite quantas horas ficou estacionado: ");

        // PROCESSAMENTO:
        // Calcular o valor a pagar.
        // A primeira hora custa R$ 8,00.
        // Cada hora seguinte custa R$ 3,00.

        decimal valor = CalcularValor(horas);

        // SAÍDA:
        // Mostrar o recibo com placa, horas e valor.

        MostrarRecibo(placa, horas, valor);
    }

    // MÉTODO: LerHoras
    // ENTRADA: texto da pergunta.
    // SAÍDA: quantidade de horas (inteiro).
    // PROCESSAMENTO:
    // Solicitar as horas e verificar se são válidas.
    // Se forem menores que 1, solicitar novamente.

    static int LerHoras(string pergunta)
    {
        Console.Write(pergunta);

        while (true)
        {
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int horas) && horas >= 1)
            {
                return horas;
            }

            Console.Write("Horas inválidas. Digite 1 ou mais: ");
        }
    }

    // MÉTODO: CalcularValor
    // ENTRADA: quantidade de horas.
    // SAÍDA: valor total a pagar.
    // PROCESSAMENTO:
    // Somar R$ 8,00 da primeira hora.
    // Somar R$ 3,00 por cada hora seguinte.

    static decimal CalcularValor(int horas, decimal valorHoraSeguinte = 3)
    {
        decimal valorPrimeiraHora = 8;

        decimal valorTotal = valorPrimeiraHora + ((horas - 1) * valorHoraSeguinte);

        return valorTotal;
    }

    // MÉTODO: MostrarRecibo
    // ENTRADA: placa, horas e valor.
    // SAÍDA: recibo exibido no console.
    // PROCESSAMENTO:
    // Exibir placa, quantidade de horas e valor com duas casas decimais.

    static void MostrarRecibo(string placa, int horas, decimal valor)
    {
        Console.WriteLine();
        Console.WriteLine($"Placa: {placa}");
        Console.WriteLine($"Horas: {horas}");
        Console.WriteLine($"Valor: R$ {valor:F2}");
    }
}
