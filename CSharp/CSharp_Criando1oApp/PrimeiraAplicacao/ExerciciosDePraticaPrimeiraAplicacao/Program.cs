// Prática 01:

String nome = "Felipe";
String sobrenome = "Nakama";
String state = "SP";
int idade = 27;
char sexo = 'M';
double altura = 1.69;
bool organDonor = true;

Console.WriteLine($"Nome: {nome} {sobrenome}");
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"Sexo: {sexo}");
Console.WriteLine($"Altura: {altura}");
Console.WriteLine($"Estado: {state}");
Console.WriteLine($"Doador de órgãos: {organDonor}");


//Prática 02:

// 01 - Criar uma variável chamada notaMedia e atribua um valor inteiro a ela. Caso seu valor seja maior ou igual a 5, escreva na tela "Nota suficiente para aprovação".
int notaMedia = 10;
if (notaMedia >= 5)
{
    Console.WriteLine("Aprovado");
}
else
{
    Console.WriteLine("Reprovado");
}

// 02 - Criar uma lista de linguagens de programação, com as linguagens C#, Java e JavaScript. Exibir o valor "C#" no console, utilizando a lista criada no exercício anterior.
List<string> linguagens = new List<string>() { "C#", "Java", "JavaScript" }; // List é uma coleção genérica, ou seja, pode ser de qualquer tipo. Nesse caso, é uma lista de strings
Console.WriteLine(linguagens[0]); // Acessando o primeiro elemento da lista, que é o C#

// 03 - Criar um programa que, dado a entrada de dados de um número n inteiro, a partir do teclado, exibir a n-ésima posição de uma lista.
List<string> listaDeNomes = new List<string>() { "Felipe", "Ana", "João", "Maria", "Pedro" };
Console.Write("Digite um número inteiro de 0 a 4: ");
int n = int.Parse(Console.ReadLine()!); // Estabelece a variável n como o valor inputado pelo usuário. Também converte o valor inputado, que é uma string, para um inteiro com o int.Parse. O ! no final impede o retorno com um valor nulo
Console.WriteLine(listaDeNomes[n]); // Acessa o elemento na posição n da lista


// Pratica 03:

// 01 - Escrever uma função que a partir de dois números de ponto flutuante a e b exiba no console o resultado de suas quatro operações básicas (adição, subtração, divisão e multiplicação), utilizando interpolação de strings.
double a = 10.5;
double b = 2.5;

Console.WriteLine($"Adição de {a} e {b} seria: {a+b}");
Console.WriteLine($"Subtração de {a} e {b} seria: {a-b}");
Console.WriteLine($"Divisão de {a} e {b} seria: {a / b}");
Console.WriteLine($"Multiplicação de {a} e {b} seria: {a*b}");

// 02 - Criar uma lista de bandas vazia e adicionar suas bandas prediletas em seguida.
List<String> bandas = new List<String>();
bandas.Add("Apink");
bandas.Add("Red Velvet");
bandas.Add("Blackpink");
bandas.Add("Twice");

// 03 - Utilizar a estrutura 'for' para mostrar todas as suas bandas preferidas, listadas na lista do exercício anterior, no console.
for (int i = 0; i < bandas.Count; i++)
{
    Console.WriteLine(bandas[i]);
}

// 04 - Criar um programa que calcula a soma de todos os elementos inteiros em uma lista.
List<int> numeros = new List<int>() { 1, 2, 3, 4, 5 };
int soma = 0;
for (int i = 0; i < numeros.Count; i++)
{
    soma += numeros[i]; // O operador += é usado para somar o valor do i atual ao valor da variável soma. A cada loop, um novo i é somado a soma, até que i < numeros.Count seja falso
}
Console.WriteLine(soma);


// Faça como eu fiz:
// Crie uma lista de inteiros utilizando o List<int> e utilize o for e o foreach para iterar sobre essa lista e exibir apenas os números pares.
// No for, comece o índice em 0 e incremente a cada iteração. Defina a condição de continuação do loop como i < numeros.Count, ou seja, o loop continuará enquanto o valor de i for menor do que o número de elementos na lista. 
// Acesse o valor de cada elemento utilizando a sintaxe numeros[i].
// Já no foreach, ao invés de utilizar um loop for com um contador i e acessar os elementos da lista através do índice i, é utilizado o foreach para percorrer a lista e acessar diretamente cada elemento com a variável número. 
// Em seguida, é verificado se o número é par utilizando o operador de módulo (%) e, caso seja, o número é impresso no console.

List<int> numeross = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

for (int i = 0; i < numeross.Count; i++) 
{
    if (numeross[i] % 2 == 0) // O operador % se chama operador de módulo e retorna o resto da divisão. Portanto, essa expressao está igualando o resto a zero
    {
        Console.WriteLine(numeross[i]); // Se o resto for zero ele printa o numero
    }
    
}
foreach (int numero in numeross)
{
    if (numero % 2 == 0)
    {
        Console.WriteLine(numero);
    }
}
// Qual usar? for ou foreach?
// Geralmente, é recomendado utilizar o foreach quando se deseja apenas iterar sobre os elementos de uma coleção, sem a necessidade de acessar um índice numérico específico. 
// Isso torna o código mais legível e menos propenso a erros, além de ser mais simples de implementar.
// Já o for é recomendado quando é necessário acessar elementos em posições específicas da coleção ou quando se deseja iterar utilizando um índice numérico específico.



// Prática 04:

// Criar um dicionário que represente um aluno, com uma lista de notas, e mostre a média de suas notas na tela.
Dictionary<String, List<double>> notasAluno = new Dictionary<string, List<double>>();
notasAluno.Add("Felipe", new List<double> {10.0, 9.8, 7.5 });
notasAluno.Add("Ana", new List<double> { 8.0, 6.5, 7.0 });

foreach (var nomeAluno in notasAluno) // Já que nomeAluno tem sua chave como string e as notas como double, o var é utilizado, permitindo que o compilador defina o tipo automaticamente
{
    double somando = 0;
    for (int i = 0; i < nomeAluno.Value.Count; i++) // O .Value acessa o valor do dicionario, que nesse caso é a lista de notas. O .Count retorna a quantidade de notas na lista. Quando combinados, eles permitem passar por todas as notas do aluno
    {
        somando += nomeAluno.Value[i]; // Relembrando que += é um operador de incremento, ou seja, soma o valor do i atual ao valor da variável soma a cada loop
    }
    double media = soma / nomeAluno.Value.Count; // A média é a soma das notas dividida pela quantidade de notas
    Console.WriteLine($"A média do aluno {nomeAluno.Key} é: {media}"); // O .Key acessa a chave do dicionario, que nesse caso é o nome do aluno
}


// Criar um programa que gerencie o estoque de uma loja. Utilize um dicionário para armazenar produtos e suas quantidades em estoque e mostre, a partir do nome de um produto, sua quantidade em estoque.
Dictionary<String, List<int>> estoque = new Dictionary<String, List<int>>();
estoque.Add("Calça", new List<int> {20});
estoque.Add("Camiseta", new List<int> {50});
estoque.Add("Tênis", new List<int> {15});

Console.Write($"Digite o nome do produto cuja quantidade deseja checar: ");
String produtoEscolhido = Console.ReadLine()!;
if (estoque.ContainsKey(produtoEscolhido)) // O .ContainsKey verifica se o dicionario estoque contém a chave (produtoEscolhido)
{
    List<int> quantidadeDoProduto = estoque[produtoEscolhido];
    Console.WriteLine($"A quantidade em estoque do produto {produtoEscolhido} é: {quantidadeDoProduto[0]}");
}
else
{
    Console.WriteLine("Produto não encontrado no estoque.");
}

// Crie um programa que implemente um quiz simples de perguntas e respostas. Utilize um dicionário para armazenar as perguntas e as respostas corretas.
Dictionary<string, List<string>> quiz = new Dictionary<string, List<string>>();
quiz.Add("Qual a capital do Brasil?", new List<string> { "Brasília" });
quiz.Add("Qual o maior planeta do sistema solar?", new List<string> { "Júpiter" });
quiz.Add("Quem escreveu 'Dom Casmurro'?", new List<string> { "Machado de Assis" });

foreach (string pergunta in quiz.Keys) // a diferença entre usar o var e o string, é que com o string é necessário especificar o tipo de variavel que é string no dicionario, que no caso são as chaves (perguntas). o Exemplo do var está na linha 142
{
    Console.WriteLine($"Responda: {pergunta} ");
    string respostaEscrita = Console.ReadLine()!;
    if (quiz[pergunta].Contains(respostaEscrita)) // O dicionario quiz tem como suas chaves as perguntas. Cada chave tem uma lista, que neste caso só tem uma resposta. O .Contains verifica se a resposta escrita pelo usuário está contida na lista de respostas corretas armazenadas em cada chave (quiz[pergunta])
    {
        Console.WriteLine("Resposta correta!");
    }
    else
    {
        Console.WriteLine($"Resposta incorreta! A resposta correta é: {quiz[pergunta][0]}"); // Acessa a primeira resposta correta da lista de respostas corretas (quiz[pergunta])
    } // Essa forma nao permite uma resposta case insensitive. Ou a linha 155 viraria if (quiz[pergunta].Any(r => r.ToLower() == respostaEscrita.ToLower()))
      // Ou reformulo todo o código para usar o var, que é mais simples
}

// Criar um programa que simule um sistema de login utilizando um dicionário para armazenar nomes de usuário e senhas.
Dictionary<string, string> usuarios = new Dictionary<string, string>
{
    { "Felipe", "senha123" },
    { "user2", "abc456" },
};

Console.Write("Digite seu nome de usuário: ");
string nomeUsuario = Console.ReadLine()!;
Console.Write("Digite sua senha: ");
string senha = Console.ReadLine()!;

if (usuarios.ContainsKey(nomeUsuario) && usuarios[nomeUsuario] == senha)
    Console.WriteLine("Login bem-sucedido!");
else
    Console.WriteLine("Nome de usuário ou senha incorretos.");


// Faça como eu fiz:
// Com base na lista de super carros fornecida acima, onde a chave é o nome do carro e os valores são quantas vezes esse carro foi vendido por ano, calcule a média de uma chave específica.

Dictionary<string, List<int>> vendasCarros = new Dictionary<string, List<int>> {
    { "Bugatti Veyron", new List<int> { 10, 15, 12, 8, 5 } },
    { "Koenigsegg Agera RS", new List<int> { 2, 3, 5, 6, 7 } },
    { "Lamborghini Aventador", new List<int> { 20, 18, 22, 24, 16 } },
    { "Pagani Huayra", new List<int> { 4, 5, 6, 5, 4 } },
    { "Ferrari LaFerrari", new List<int> { 7, 6, 5, 8, 10 } }
};

Console.Write("Digite o nome do carro para calcular a média de vendas anuais: ");
string nomeCarro = Console.ReadLine()!;

if (vendasCarros.ContainsKey(nomeCarro))
{
    double mediaVendas = vendasCarros[nomeCarro].Average(); // O .Average() calcula a média dos valores dentro da chave digitada
    Console.WriteLine($"A média de vendas anuais do {nomeCarro} é: {mediaVendas}");
}
else
{
    Console.WriteLine("Carro não encontrado na lista.");
}