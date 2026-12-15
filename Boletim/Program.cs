// Boletim da turma — ponto de partida de 14/12 (o programa organizado em métodos, como ficou no fim da aula 4)

// As constantes ficam no topo do arquivo: valem daqui até o fim, dentro dos métodos também
const double MediaParaAprovar = 7.0;
const double MediaParaRecuperacao = 5.0;
const int LimiteDeFaltas = 10;
const int QuantidadeDeNotas = 3;
const string ArquivoDaTurma = "turma.txt";

bool matriculado = true;

// As coleções ficam antes do "do" para não serem criadas de novo a cada volta do menu.
List<string> nomes = new List<string>();
List<double> medias = new List<double>();

// ---------- Etapa 2: dicionário ----------
// A chave é o nome do aluno e o valor é a média dele
Dictionary<string, double> mediaPorAluno = new Dictionary<string, double>();

string opcao;

// Carregar os alunos salvos antes de mostrar o menu
CarregarTurma(nomes, medias, mediaPorAluno);

do
{
    // 1. Mostrar as opções e ler a escolha
    MostrarMenu();
    opcao = Console.ReadLine();
    
    // 2. Fazer o que a opção pede
    try
    {
        switch (opcao)
        {
            case "1":
                {
                    Console.Write("Nome do aluno: ");
                    string nome = Console.ReadLine();

                    while (nomes.Contains(nome))
                    {
                        Console.Write($"{nome} já está na turma. Digite outro nome: ");
                        nome = Console.ReadLine();
                    }

                    Console.Write("Turma (A, B ou C): ");
                    char turma = char.Parse(Console.ReadLine().ToUpper());

                    double[] notas = new double[QuantidadeDeNotas];
                    double total = 0;
                    int notasAbaixo = 0;

                    for (int i = 0; i < notas.Length; i++)
                    {
                        // Etapa 4: a leitura com validação virou um método que devolve a nota
                        double nota = LerNota($"Nota {i + 1}: ");

                        notas[i] = nota;
                        total += nota;

                        if (nota < MediaParaAprovar)
                        {
                            notasAbaixo++;
                        }
                    }

                    int faltas = LerFaltas("Faltas: ");

                    double media = total / QuantidadeDeNotas;
                    double diferenca = media - MediaParaAprovar;

                    double maiorNota = notas[0];
                    double menorNota = notas[0];

                    foreach (double nota in notas)
                    {
                        if (nota > maiorNota)
                        {
                            maiorNota = nota;
                        }

                        if (nota < menorNota)
                        {
                            menorNota = nota;
                        }
                    }

                    bool temFaltasDemais = faltas > LimiteDeFaltas;

                    // Exercício 4: a situação e o conceito vêm de métodos
                    string situacao = DizerSituacao(media, faltas);
                    string conceito = DizerConceito(media);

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
                    Console.WriteLine($"Conceito: {conceito}");
                    Console.WriteLine($"Situação: {situacao}");
                    Console.WriteLine($"Destaque: {textoDoDestaque}");
                    Console.WriteLine($"Precisa de reforço: {textoDoReforco}");

                    // Guardar o aluno nas três coleções, sempre juntas
                    nomes.Add(nome);
                    medias.Add(media);
                    mediaPorAluno.Add(nome, media);

                    // Salvar a turma depois de cadastrar o aluno
                    SalvarTurma(nomes, medias);
                    break;
                }

            // Etapa 3: cada opção que virou método ficou com uma linha só
            case "2":
                MostrarRegras();
                break;

            case "3":
                ListarTurma(nomes);
                break;

            case "4":
                MostrarResumo(medias);
                break;

            // ---------- Etapas 1 e 2: buscar um aluno ----------
            case "5":
                {
                    Console.Write("Nome para buscar: ");
                    string nomeBuscado = Console.ReadLine();

                    // Etapa 1: a busca feita à mão, guardada como referência.
                    // A Etapa 2 trocou este trecho pela busca no dicionário, logo abaixo.
                    //
                    // // 1. Começar com a posição -1, que quer dizer "ainda não achei"
                    // int posicao = -1;
                    //
                    // // 2. Para cada posição da lista: se o nome é o buscado, guardar a posição e parar
                    // for (int i = 0; i < nomes.Count; i++)
                    // {
                    //     if (nomes[i] == nomeBuscado)
                    //     {
                    //         posicao = i;
                    //         break;
                    //     }
                    // }
                    //
                    // // 3. Se a posição continua -1, não achou. Senão, mostrar o nome e a média da posição
                    // if (posicao == -1)
                    // {
                    //     Console.WriteLine("Aluno não encontrado.");
                    // }
                    // else
                    // {
                    //     Console.WriteLine($"{nomes[posicao]} - média {medias[posicao]:F1}");
                    // }

                    // Etapa 2: o dicionário responde direto se a chave existe, sem percorrer nada
                    if (mediaPorAluno.ContainsKey(nomeBuscado))
                    {
                        // Com a chave na mão, o colchete devolve o valor
                        double media = mediaPorAluno[nomeBuscado];
                        Console.WriteLine($"{nomeBuscado} - média {media:F1}");
                    }
                    else
                    {
                        Console.WriteLine("Aluno não encontrado.");
                    }

                    break;
                }

            // ---------- Exercício 1: filtrar com continue ----------
            case "6":
                {
                    int abaixoDaMedia = 0;

                    // Para cada posição da lista:
                    for (int i = 0; i < nomes.Count; i++)
                    {
                        // 1. Quem tem média para aprovar é pulado
                        if (medias[i] >= MediaParaAprovar)
                        {
                            continue;
                        }

                        // 2. Mostrar o nome e a média, e contar mais um
                        Console.WriteLine($"{nomes[i]} - média {medias[i]:F1}");
                        abaixoDaMedia++;
                    }

                    Console.WriteLine($"Abaixo da média: {abaixoDaMedia}");
                    break;
                }

            // ---------- Exercício 2: percorrer o dicionário ----------
            case "7":
                {
                    // Para cada nome (chave) do dicionário:
                    foreach (string nome in mediaPorAluno.Keys)
                    {
                        // Se a média desse nome (valor) for 9 ou mais, mostrar
                        if (mediaPorAluno[nome] >= 9)
                        {
                            Console.WriteLine($"{nome} - média {mediaPorAluno[nome]:F1}");
                        }
                    }

                    break;
                }

            case "8":
                GerarRelatorio(nomes, medias);
                break;

            case "0":
                Console.WriteLine($"Boletins lançados: {nomes.Count}");
                Console.WriteLine("Até logo!");
                break;

            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }
    catch (Exception erro)
    {
        Console.WriteLine($"Algo deu errado: {erro.Message}");
        Console.WriteLine("Voltando ao menu.");
    }
    finally
    {
        Console.WriteLine("------------------------");
    }

    // 3. Repetir enquanto a opção não for "0"
} while (opcao != "0");

// ---------- Etapa 3: métodos sem retorno ----------
// Os métodos ficam no fim do arquivo, depois da última linha do programa

// Sem parâmetro e sem retorno: só mostra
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
    Console.WriteLine("7 - Quem tem média 9 ou mais");
    Console.WriteLine("8 - Gerar o relatório da turma");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");
}

// Usa as constantes do topo do arquivo: o método enxerga o que foi criado lá
void MostrarRegras()
{
    Console.WriteLine($"Aprovado: média {MediaParaAprovar:F1} ou mais.");
    Console.WriteLine($"Recuperação: média {MediaParaRecuperacao:F1} ou mais.");
    Console.WriteLine($"Reprovado por falta: mais de {LimiteDeFaltas} faltas, com qualquer média.");
}

// O método diz do que precisa (o parâmetro), e quem chama entrega a lista (o argumento)
void ListarTurma(List<string> nomes)
{
    Console.WriteLine($"Alunos na turma: {nomes.Count}");

    foreach (string nome in nomes)
    {
        Console.WriteLine($"- {nome}");
    }
}

// Exercício 3: o resumo da turma, com a lista de médias como parâmetro
void MostrarResumo(List<double> medias)
{
    // Sem ninguém na turma não existe média nem primeira posição
    if (medias.Count == 0)
    {
        Console.WriteLine("Nenhum aluno lançado.");
    }
    else
    {
        double soma = 0;
        int aprovadosPorNota = 0;
        double maiorMedia = medias[0];
        double menorMedia = medias[0];

        foreach (double media in medias)
        {
            soma += media;

            if (media >= MediaParaAprovar)
            {
                aprovadosPorNota++;
            }

            if (media > maiorMedia)
            {
                maiorMedia = media;
            }

            if (media < menorMedia)
            {
                menorMedia = media;
            }
        }

        double mediaDaTurma = soma / medias.Count;

        Console.WriteLine($"Alunos: {medias.Count}");
        Console.WriteLine($"Média da turma: {mediaDaTurma:F1}");
        Console.WriteLine($"Aprovados por nota: {aprovadosPorNota}");
        Console.WriteLine($"Maior média: {maiorMedia:F1}");
        Console.WriteLine($"Menor média: {menorMedia:F1}");
    }
}

double LerNumero(string pergunta)
{
    Console.Write(pergunta);

    double numero = 0;
    bool leu = false;

    while (!leu)
    {
        try
        {
            numero = double.Parse(Console.ReadLine());
            leu = true;
        }
        catch
        {
            Console.WriteLine("Número inválido! Tente novamente.");
            Console.Write(pergunta);
        }
    }

    return numero;
}

// Exercício 1 e 2: lê um número inteiro e trata texto inválido e números grandes demais
int LerInteiro(string pergunta)
{
    Console.Write(pergunta);

    int numero = 0;
    bool leu = false;

    while (!leu)
    {
        try
        {
            numero = int.Parse(Console.ReadLine());
            leu = true;
        }
        catch (FormatException)
        {
            Console.Write("Isso não é um número inteiro. Digite de novo: ");
        }
        catch (OverflowException)
        {
            Console.Write("Número grande demais. Digite de novo: ");
        }
    }

    return numero;
}

// ---------- Etapa 4: métodos que devolvem um valor ----------

// Pergunta uma nota e repete a pergunta até vir um valor de 0 a 10.
// Recebe o texto da pergunta e devolve a nota digitada.
double LerNota(string pergunta)
{
    double nota = 0;
    bool leu = false;

    while (!leu)
    {
        try
        {
            nota = LerNumero(pergunta);
            ValidarNota(nota);
            leu = true;
        }
        catch (NotaInvalidaException erro)
        {
            Console.WriteLine(erro.Message);
        }
    }

    return nota;
}

// Valida se a nota está entre zero e dez
void ValidarNota(double nota)
{
    if (nota < 0 || nota > 10)
    {
        throw new NotaInvalidaException($"A nota {nota} está fora de 0 a 10.");
    }
}

// Valida se a quantidade de faltas é zero ou mais
void ValidarFaltas(int faltas)
{
    if (faltas < 0)
    {
        throw new FaltasInvalidasException($"{faltas} não é uma quantidade de faltas. Digite zero ou mais.");
    }
}

// Lê as faltas e repete a pergunta enquanto o valor for inválido
int LerFaltas(string pergunta)
{
    int faltas = 0;
    bool leu = false;

    while (!leu)
    {
        try
        {
            faltas = LerInteiro(pergunta);
            ValidarFaltas(faltas);
            leu = true;
        }
        catch (FaltasInvalidasException erro)
        {
            Console.WriteLine(erro.Message);
        }
    }

    return faltas;
}

// Exercício 4: a cadeia de decisões da aula 2, agora devolvendo o texto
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

// Exercício 4: a switch expression já é um valor, então pode ir direto no return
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


// ---------- Aula 5: arquivos ----------

// Gera um relatório de texto com os alunos e suas médias
void GerarRelatorio(List<string> nomes, List<double> medias)
{
    using StreamWriter escritor = new StreamWriter("relatorio.txt");

    escritor.WriteLine("Relatório da turma");

    for (int i = 0; i < nomes.Count; i++)
    {
        escritor.WriteLine($"{nomes[i]} - média {medias[i]:F1} - conceito {DizerConceito(medias[i])}");
    }

    string caminho = Path.GetFullPath("relatorio.txt");
    Console.WriteLine($"Relatório salvo em {caminho}");
}

// Salva os nomes e as médias da turma no arquivo
void SalvarTurma(List<string> nomes, List<double> medias)
{
    using StreamWriter escritor = new StreamWriter(ArquivoDaTurma);

    for (int i = 0; i < nomes.Count; i++)
    {
        escritor.WriteLine($"{nomes[i]};{medias[i]}");
    }
}

// Carrega os alunos salvos no arquivo quando o programa começa
void CarregarTurma(List<string> nomes, List<double> medias, Dictionary<string, double> mediaPorAluno)
{
    if (File.Exists(ArquivoDaTurma))
    {
        string[] linhas = File.ReadAllLines(ArquivoDaTurma);

        foreach (string linha in linhas)
        {
            try
            {
                string[] partes = linha.Split(';');

                string nome = partes[0];
                double media = double.Parse(partes[1]);

                ValidarNota(media);

                nomes.Add(nome);
                medias.Add(media);
                mediaPorAluno.Add(nome, media);
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Linha ignorada ({linha}): {erro.Message}");
            }
        }

        Console.WriteLine($"Alunos carregados: {nomes.Count}");
    }
}
