
// Boletim da turma — ponto de partida de 10/12 (o programa até o resumo da turma, opção 4)

const double MediaParaAprovar = 7.0;
const double MediaParaRecuperacao = 5.0;
const int LimiteDeFaltas = 10;
const int QuantidadeDeNotas = 3;
bool matriculado = true;

// ---------- A turma numa lista ----------
// As coleções ficam antes do "do" para não serem criadas de novo a cada volta do menu.
List<string> nomes = new List<string>();

// Aula 3, etapa 4: as médias, na mesma ordem dos nomes (listas paralelas)
List<double> medias = new List<double>();

Dictionary<string, double> mediaPorAluno = new Dictionary<string, double>();

string opcao;

do
{
    // 1. Mostrar as opções e ler a escolha
    MostrarMenu();
    opcao = Console.ReadLine();

    // 2. Fazer o que a opção pede
    switch (opcao)
    {
        // Aula 3, etapa 3: o case que cria variáveis ganha chaves, para elas não valerem nos outros cases
        case "1":
            {
                Console.Write("Nome do aluno: ");
                string nome = Console.ReadLine();

                // Aula 3, exercício 3: enquanto o nome já estiver na lista, avisar e ler de novo
                while (nomes.Contains(nome))
                {
                    Console.Write($"{nome} já está na turma. Digite outro nome: ");
                    nome = Console.ReadLine();
                }

                Console.Write("Turma (A, B ou C): ");
                char turma = char.Parse(Console.ReadLine().ToUpper());

                // ---------- Aula 3, etapa 2: as notas num array ----------
                // O array tem tamanho fixo: uma posição para cada nota
                double[] notas = new double[QuantidadeDeNotas];

                // O acumulador e o contador começam em 0, antes do laço
                double total = 0;
                int notasAbaixo = 0;

                // ---------- Aula 3, etapa 1: repetir um número certo de vezes ----------
                // Para cada posição do array, da 0 até a última:
                for (int i = 0; i < notas.Length; i++)
                {
                    double nota = LerNota($"Nota {i + 1}: ");

                    // 3. Guardar a nota na posição e somar ao total
                    notas[i] = nota;
                    total += nota;

                    // Aula 3, exercício 1: se a nota for menor que a média para aprovar, contar mais uma
                    if (nota < MediaParaAprovar)
                    {
                        notasAbaixo++;
                    }
                }

                Console.Write("Faltas: ");
                int faltas = int.Parse(Console.ReadLine());

                while (faltas < 0)
                {
                    Console.Write("Faltas inválidas. Digite zero ou mais: ");
                    faltas = int.Parse(Console.ReadLine());
                }

                double media = total / QuantidadeDeNotas;
                double diferenca = media - MediaParaAprovar;

                // ---------- Aula 3, etapa 2: passar pelas notas guardadas ----------
                // 1. Começar achando que a maior nota é a primeira
                double maiorNota = notas[0];

                // 2. Para cada nota: se ela for maior que a maior até agora, ela passa a ser a maior
                foreach (double nota in notas)
                {
                    if (nota > maiorNota)
                    {
                        maiorNota = nota;
                    }
                }

                // Aula 3, exercício 2: a menor nota, com os mesmos passos e a comparação invertida
                double menorNota = notas[0];

                foreach (double nota in notas)
                {
                    if (nota < menorNota)
                    {
                        menorNota = nota;
                    }
                }

                bool temFaltasDemais = faltas > LimiteDeFaltas;

                

                bool destaque = media >= 9 && faltas <= 2;
                string textoDoDestaque = destaque ? "Sim" : "Não";

                bool precisaDeReforco = media < MediaParaRecuperacao || temFaltasDemais;
                string textoDoReforco = precisaDeReforco ? "Sim" : "Não";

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

            

                Console.WriteLine();
                Console.WriteLine($"Aluno: {nome}");
                Console.WriteLine($"Turma: {turma} ({turno})");
                Console.WriteLine($"Matriculado: {matriculado}");
                Console.WriteLine($"Faltas: {faltas}");
                Console.WriteLine($"Total de pontos: {total:F1}");
                Console.WriteLine($"Notas abaixo de {MediaParaAprovar:F1}: {notasAbaixo}");
                Console.WriteLine($"Maior nota: {maiorNota:F1}");
                Console.WriteLine($"Menor nota: {menorNota:F1}");
                Console.WriteLine($"Média: {media:F1}");
                Console.WriteLine($"Média para aprovar: {MediaParaAprovar:F1}");
                Console.WriteLine($"Diferença para a média: {diferenca:F1}");
                Console.WriteLine($"Conceito: {DizerConceito(media)}");
                Console.WriteLine($"Situação: {DizerSituacao(media, faltas)}");
                Console.WriteLine($"Destaque: {textoDoDestaque}");
                Console.WriteLine($"Precisa de reforço: {textoDoReforco}");

                // Guardar o aluno nas duas listas, na mesma ordem
                nomes.Add(nome);
                medias.Add(media);
                mediaPorAluno.Add(nome, media);
                break;
            }

        case "2":
            MostrarRegras();
            break;

        // ---------- Aula 3, etapa 3: listar a turma ----------
        case "3":
            ListarTurma(nomes);
            break;

        // ---------- Aula 3, etapa 4: resumo da turma ----------
        case "4":
            MostrarResumo(medias);
            break;

        case "5":
            Console.Write("Nome para buscar: ");
            string nomeBuscado = Console.ReadLine();

            //int posicao = -1;

            //for (int i = 0; i < nomes.Count; i++)
            //{
            //    if (nomes[i] == nomeBuscado)
            //    {
            //        posicao = i;
            //        break;
            //    }
            //}

            //if (posicao == -1)
            //{
            //    Console.WriteLine("Aluno não encontrado.");
            //}
            //else
            //{
            //    Console.WriteLine($"{nomes[posicao]} - média {medias[posicao]:F1}");
            //}

            if (mediaPorAluno.ContainsKey(nomeBuscado))
            {
                double media = mediaPorAluno[nomeBuscado];
                Console.WriteLine($"{nomeBuscado} - média {media:F1}");
            }
            else
            {
                Console.WriteLine("Aluno não encontrado.");
            }

            break;

        case "6":

            int abaixoDaMedia = 0;

            for (int i = 0; i < nomes.Count; i++)
            {
                if (medias[i] >= MediaParaAprovar)
                {
                    continue;
                }

                Console.WriteLine($"{nomes[i]} - média {medias[i]:F1}");
                abaixoDaMedia++;
            }

            Console.WriteLine($"Alunos abaixo da média: {abaixoDaMedia}");

            break;
        case "7":

            foreach (string nome in mediaPorAluno.Keys)
            {
                if (mediaPorAluno[nome] >= 9)
                {
                    Console.WriteLine($"{nome} - média {mediaPorAluno[nome]:F1}");
                }
            }

            break;

        case "0":
            // Aula 3, etapa 3: o contador "lancados" saiu, porque a lista já sabe quantos itens tem
            Console.WriteLine($"Boletins lançados: {nomes.Count}");
            Console.WriteLine("Até logo!");
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

    // 3. Repetir enquanto a opção não for "0"
} while (opcao != "0");

void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== Boletim da turma ===");
    Console.WriteLine("1 - Lançar o boletim de um aluno");
    Console.WriteLine("2 - Ver as regras de aprovação");
    Console.WriteLine("3 - Listar a turma");
    Console.WriteLine("4 - Resumo da turma");
    Console.WriteLine("5 - Buscar um aluno");
    Console.WriteLine("6 - Quem está abaixo da média");
    Console.WriteLine("7 - Qeum tem média 9 ou mais");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");
}

void MostrarRegras()
{
    Console.WriteLine($"Aprovado: média {MediaParaAprovar:F1} ou mais.");
    Console.WriteLine($"Recuperação: média {MediaParaRecuperacao:F1} ou mais.");
    Console.WriteLine($"Reprovado por falta: mais de {LimiteDeFaltas} faltas, com qualquer média.");
}

void ListarTurma(List<string> nomes)
{
    // A lista sabe quantos itens tem: Count
    Console.WriteLine($"Alunos na turma: {nomes.Count}");

    // Para cada nome da lista, mostrar o nome
    foreach (string nome in nomes)
    {
        Console.WriteLine($"- {nome}");
    }
}

void MostrarResumo(List<double> medias)
{
    // Sem ninguém na turma não existe média nem primeira posição
    if (medias.Count == 0)
    {
        Console.WriteLine("Nenhum aluno lançado.");
    }
    else
    {
        // 1. Somar todas as médias num acumulador
        double soma = 0;

        foreach (double media in medias)
        {
            soma += media;
        }

        // 2. Dividir a soma pela quantidade de alunos
        double mediaDaTurma = soma / medias.Count;

        // Aula 3, exercício 4: contar quem tem média para aprovar
        int aprovadosPorNota = 0;

        foreach (double media in medias)
        {
            if (media >= MediaParaAprovar)
            {
                aprovadosPorNota++;
            }
        }

        // Aula 3, exercício 4: a maior e a menor média, como na Aula 3, etapa 2
        double maiorMedia = medias[0];
        double menorMedia = medias[0];

        foreach (double media in medias)
        {
            if (media > maiorMedia)
            {
                maiorMedia = media;
            }

            if (media < menorMedia)
            {
                menorMedia = media;
            }
        }

        Console.WriteLine($"Alunos: {medias.Count}");
        Console.WriteLine($"Média da turma: {mediaDaTurma:F1}");
        Console.WriteLine($"Aprovados por nota: {aprovadosPorNota}");
        Console.WriteLine($"Maior média: {maiorMedia:F1}");
        Console.WriteLine($"Menor média: {menorMedia:F1}");
    }
}
// perguntaa uma nota e repete a pergunta ate vir um valor de 0 a 10.
// recebe o texto da pergunta e devolve a nota digitada.
double LerNota(string pergunta)
{
    // 1. Perguntar e ler a nota (a posição 0 é a "Nota 1")
    Console.Write(pergunta);
    double nota = double.Parse(Console.ReadLine());

    // 2. Enquanto a nota estiver fora de 0 a 10, avisar e perguntar de novo
    while (nota < 0 || nota > 10)
    {
        Console.Write("Nota inválida. Digite de 0 a 10: ");
        nota = double.Parse(Console.ReadLine());
    }

    return nota;

}

string DizerSituacao(double media, int faltas)
{
    string situacao;

    if (faltas > LimiteDeFaltas)
    {
        situacao = "Reprovado por falta";
    }
    else if (media >= MediaParaAprovar)
    {
        situacao = "Aprovado";
    }
    else if (media >= MediaParaRecuperacao)
    {
        situacao = "Recuperação";
    }
    else
    {
        situacao = "Reprovado";
    }

    return situacao;
}

string DizerConceito(double media)

{ 
        return media switch
        {
            >= 9 => "A",
            >= 7 => "B",
            >= 5 => "C",
            _ => "D",
        };
}