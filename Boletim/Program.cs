
// ==========================================================
// 1. DECLARAÇÃO DAS VARIÁVEIS
// ==========================================================

// Turma do aluno
char turma = 'A';
const int LimiteDeFalta = 10;

// Número de faltas
int numeroFaltas = 3;

// Situação da matrícula
bool estaMatriculado = true;

// Média necessária para aprovação
const double MediaParaAprovar = 7.0;
const double MediaParaRecuperacao = 5;


// ==========================================================
// 2. ENTRADA DE DADOS
// ==========================================================

// Nome do aluno
Console.Write("Nome do Aluno: ");
string nome = Console.ReadLine();

// Primeira nota
Console.Write("Primeira Nota: ");
double nota1 = double.Parse(Console.ReadLine());

// Segunda nota
Console.Write("Segunda Nota: ");
double nota2 = double.Parse(Console.ReadLine());

// Terceira nota
Console.Write("Terceira Nota: ");
double nota3 = double.Parse(Console.ReadLine());

// Número de faltas
Console.Write("Faltas: ");
numeroFaltas = int.Parse(Console.ReadLine());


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

Console.WriteLine($"Total: {total:F1}");
Console.WriteLine($"Média: {mediaAluno:F1}");
Console.WriteLine($"Média para aprovar: {MediaParaAprovar:F1}");
Console.WriteLine($"Diferença: {diferenca:F1}");

bool aprovadoPorNotas = mediaAluno >= MediaParaAprovar;

Console.WriteLine($"Aprovado por nota: {aprovadoPorNotas}");

bool reprovadoPorFalta = numeroFaltas > LimiteDeFalta;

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

bool destaque = mediaAluno >= 9 && numeroFaltas <= 2;
string textoDoDestaque = destaque ? "Sim" : "Nao";

Console.WriteLine($"Destaque: {textoDoDestaque}");

// 1. Guardar numa variável de verdadeiro ou falso se o aluno precisa de reforço:
// a média é menor que 5 OU ele tem faltas demais
bool precisaDeReforco = mediaAluno < 5 || reprovadoPorFalta;

// 2. Guardar num texto "Sim" se ele precisa de reforço e "Não" se não precisa,
// usando o operador ternário
string textoReforco = precisaDeReforco ? "Sim" : "Não";

// 3. Mostrar "Precisa de reforço: " com o texto
Console.WriteLine($"Precisa de reforço: {textoReforco}");

Console.WriteLine($"Reprovado por falta: {reprovadoPorFalta}");
Console.WriteLine($"Situação: {situacao}");

Console.WriteLine("=========================================================");
