
using System;

// ==========================================================
// 1. DECLARAÇÃO DAS VARIÁVEIS
// ==========================================================

// Limite de faltas
const int LimiteDeFalta = 10;

// Número de faltas
int numeroFaltas = 3;

// Situação da matrícula
bool estaMatriculado = true;

// Média necessária para aprovação
const double MediaParaAprovar = 7.0;
const double MediaParaRecuperacao = 5.0;

// Variável para guardar a opção do menu
string opcao = "";

// 1. Criar um contador de boletins começando em zero
int boletinsLancados = 0;

do
{
    Console.WriteLine();
    Console.WriteLine("=== BOLETIM DA TURMA ===");
    Console.WriteLine("1 - Lançar o boletim de um aluno");
    Console.WriteLine("2 - Ver regras de aprovação");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            {
                // ==========================================================
                // 2. ENTRADA DE DADOS
                // ==========================================================

                // Nome do aluno
                Console.Write("Nome do Aluno: ");
                string nome = Console.ReadLine()!;

                // Turma do aluno
                Console.Write("Turma (A, B ou C): ");
                char turma = char.Parse(Console.ReadLine()!.ToUpper());

                // Validar a turma
                while (turma != 'A' && turma != 'B' && turma != 'C')
                {
                    Console.Write("Turma inválida. Digite A, B ou C: ");
                    turma = char.Parse(Console.ReadLine()!.ToUpper());
                }

                // Primeira nota
                Console.Write("Primeira Nota: ");
                double nota1 = double.Parse(Console.ReadLine()!);

                while (nota1 < 0 || nota1 > 10)
                {
                    Console.Write("Nota inválida. Digite de 0 a 10: ");
                    nota1 = double.Parse(Console.ReadLine()!);
                }

                // Segunda nota
                Console.Write("Segunda Nota: ");
                double nota2 = double.Parse(Console.ReadLine()!);

                while (nota2 < 0 || nota2 > 10)
                {
                    Console.Write("Nota inválida. Digite de 0 a 10: ");
                    nota2 = double.Parse(Console.ReadLine()!);
                }

                // Terceira nota
                Console.Write("Terceira Nota: ");
                double nota3 = double.Parse(Console.ReadLine()!);

                while (nota3 < 0 || nota3 > 10)
                {
                    Console.Write("Nota inválida. Digite de 0 a 10: ");
                    nota3 = double.Parse(Console.ReadLine()!);
                }

                // Número de faltas
                Console.Write("Faltas: ");
                numeroFaltas = int.Parse(Console.ReadLine()!);

                // Validar as faltas
                while (numeroFaltas < 0)
                {
                    Console.Write("Faltas inválidas. Digite zero ou mais: ");
                    numeroFaltas = int.Parse(Console.ReadLine()!);
                }

                // ==========================================================
                // 3. CÁLCULOS
                // ==========================================================

                // Criar o total começando com a primeira nota
                double total = nota1;

                // Somar a segunda e a terceira nota
                total += nota2;
                total += nota3;

                // Calcular a média
                double mediaAluno = total / 3;

                // Calcular a diferença em relação à média para aprovação
                double diferenca = mediaAluno - MediaParaAprovar;

                // ==========================================================
                // 4. EXIBIÇÃO DOS DADOS DO ALUNO
                // ==========================================================

                Console.WriteLine();
                Console.WriteLine("=========================================================");

                Console.WriteLine($"Aluno: {nome}");
                Console.WriteLine($"Notas: {nota1}, {nota2}, {nota3}");
                Console.WriteLine($"Turma: {turma}");
                Console.WriteLine($"Faltas: {numeroFaltas}");
                Console.WriteLine($"Matriculado: {estaMatriculado}");

                // ==========================================================
                // 5. EXIBIÇÃO DOS RESULTADOS
                // ==========================================================

                Console.WriteLine("=========================================================");

                Console.WriteLine($"Total de pontos: {total:F1}");
                Console.WriteLine($"Média: {mediaAluno:F1}");
                Console.WriteLine($"Média para aprovar: {MediaParaAprovar:F1}");
                Console.WriteLine($"Diferença para a média: {diferenca:F1}");

                // Verificar se o aluno foi aprovado por nota
                bool aprovadoPorNotas = mediaAluno >= MediaParaAprovar;

                Console.WriteLine($"Aprovado por nota: {aprovadoPorNotas}");

                // Verificar se o aluno tem faltas demais
                bool reprovadoPorFalta = numeroFaltas > LimiteDeFalta;

                Console.WriteLine($"Faltas demais: {reprovadoPorFalta}");

                // Definir a situação do aluno
                string situacao;

                if (reprovadoPorFalta)
                {
                    situacao = "Reprovado por Falta";
                }
                else if (aprovadoPorNotas)
                {
                    situacao = "Aprovado";
                }
                else if (mediaAluno >= MediaParaRecuperacao)
                {
                    situacao = "Recuperação";
                }
                else
                {
                    situacao = "Reprovado";
                }

                // Verificar se o aluno é destaque
                bool destaque = mediaAluno >= 9 && numeroFaltas <= 2;

                string textoDoDestaque = destaque ? "Sim" : "Não";

                // Identificar o turno de acordo com a turma
                string turno;

                switch (turma)
                {
                    case 'A':
                        turno = "Manhã";
                        break;

                    case 'B':
                        turno = "Tarde";
                        break;

                    case 'C':
                        turno = "Noite";
                        break;

                    default:
                        turno = "Turma desconhecida";
                        break;
                }

                Console.WriteLine($"Turno: {turno}");

                // Guardar o conceito de acordo com a média
                string conceito = mediaAluno switch
                {
                    >= 9 => "A",
                    >= 7 => "B",
                    >= 5 => "C",
                    _ => "D"
                };

                // Mostrar o conceito e o destaque
                Console.WriteLine($"Conceito: {conceito}");
                Console.WriteLine($"Destaque: {textoDoDestaque}");

                // Verificar se o aluno precisa de reforço
                bool precisaDeReforco = mediaAluno < MediaParaRecuperacao || reprovadoPorFalta;

                // Guardar Sim ou Não usando o operador ternário
                string textoReforco = precisaDeReforco ? "Sim" : "Não";

                Console.WriteLine($"Precisa de reforço: {textoReforco}");

                Console.WriteLine($"Reprovado por falta: {reprovadoPorFalta}");
                Console.WriteLine($"Situação: {situacao}");

                Console.WriteLine("=========================================================");

                // Somar um ao contador de boletins lançados
                boletinsLancados++;

                break;
            }

        case "2":

            // Mostrar as regras de aprovação
            Console.WriteLine($"Aprovado: média {MediaParaAprovar:F1} ou mais.");
            Console.WriteLine($"Recuperação: média {MediaParaRecuperacao:F1} ou mais.");
            Console.WriteLine($"Reprovado por falta: mais de {LimiteDeFalta} faltas, com qualquer média.");

            break;

        case "0":

            // Mostrar a quantidade de boletins lançados
            Console.WriteLine($"Boletins lançados: {boletinsLancados}");

            // Mostrar a mensagem de despedida
            Console.WriteLine("Até logo!");

            break;

        default:

            Console.WriteLine("Opção inválida.");

            break;
    }

} while (opcao != "0");
