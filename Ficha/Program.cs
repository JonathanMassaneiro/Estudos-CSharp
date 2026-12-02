namespace Ficha;

class Program
{
    static void Main(string[] args)
    {
        // ENTRADA:
        // Nome, idade, peso e altura do atleta.

        // SAÍDA:
        // Nome do atleta, ano aproximado de nascimento e IMC.

        // PASSOS:
        // 1. Ler os dados do atleta.

        Console.Write("Digite o nome do Atleta: ");
        string nome = Console.ReadLine()!;

        Console.Write("Digite a idade do Atleta: ");
        int idade = int.Parse(Console.ReadLine()!);

        Console.Write("Digite o peso do Atleta (Kg): ");
        double peso = double.Parse(Console.ReadLine()!);

        Console.Write("Digite a altura do Atleta (m): ");
        double altura = Double.Parse(Console.ReadLine()!);

        // 2. Guardar o ano atual em uma constante.

        const int AnoAtual = 2026;

        // 3. Calcular o ano de nascimento.

        int anoNascimento = AnoAtual - idade;

        // 4. Calcular o IMC.

        double imc = peso / (altura * altura);

        // 5. Exibir os resultados.

        Console.WriteLine($"Atleta: {nome}");
        Console.WriteLine($"Nasceu por volta de: {anoNascimento}");
        Console.WriteLine($"IMC: {imc:F1}");
    }
}