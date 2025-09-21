// Screen Sound
String mensagemBoasVindas = "Boas vindas ao Screen Sound!";
// List<String> listaDasBandas = new List<String> {"Apink", "Twice", "HUNTR/X"}; // Essa lista foi comentada para iniciarmos um Dicionario
Dictionary<String, List<int>> bandasRegistradas = new Dictionary<String, List<int>>(); // Dicionario onde a chave é o nome da banda (string) e o valor é uma lista de inteiros (as notas)
bandasRegistradas.Add("HUNTR/X", new List<int> { 10, 9, 8 }); // Adicionando uma banda com algumas notas iniciais para teste
bandasRegistradas.Add("Apink", new List<int> { 10, 10, 9, 8 });

/* Primeira versao da função de boas vindas
void ExibirMensagemBoasVindas() //void é usado para estabelecer uma função que não retorna nada
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░"); // Para simbolos diferentes, utilizei fsymbols
    
    Console.WriteLine(mensagemBoasVindas);
}
*/

void ExibirLogo() // Segunda Versão, Refatorada
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░"); // Para simbolos diferentes, utilizei fsymbols

    Console.WriteLine(mensagemBoasVindas);
}

void ExibirOpcoesMenu()
{   
    ExibirLogo();
    Console.WriteLine("\nDigite 1 para registrar uma banda"); //\n é usado para pular uma linha
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para mostrar a média de avaliações de uma banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite a sua opção: ");
    String opcaoEscolhida = Console.ReadLine()!; // o ! no final do método ReadLine faz com que um valor nulo nunca seja retornado nesse ReadLine
    int opcaoEscolhidaConvertida = int.Parse(opcaoEscolhida); // Convertendo o valor inputado que vem como string para int

    //Com várias condições, fazer multiplos ifs é ruim. Portanto, vamos utilizar o switch case
    /*
    if (opcaoEscolhidaConvertida == 1)
    {
        Console.WriteLine("Você digitou a opção "  + opcaoEscolhida);
    }
    else if (opcaoEscolhidaConvertida == 2) // else if é um senão, igual ao elif do Python
    {
      Console.WriteLine("Você digitou a opção "  + opcaoEscolhida);
    } */

// Esse é o switch case básico, feito só para entender a estrutura e substituir o if-else acima
/*
switch (opcaoEscolhidaConvertida)
{
    case 1:
        Console.WriteLine("Você digitou a opção " + opcaoEscolhida); // um outro jeito de printar a mesma coisa é com Interpolação de Sting: Console.WriteLine($"Você digitou a opção {opcaoEscolhida}"); 
        break; // O break é necessário para sair do switch case
    case 2:
        Console.WriteLine("Você digitou a opção " + opcaoEscolhida); // Ainda, outro jeito é com {0}. Nesse caso o 0 é o primeiro argumento depois da vírgula -> Console.WriteLine("Você digitou a opção {0}", opcaoEscolhida);
        break;
    case 3:
        Console.WriteLine("Você digitou a opção " + opcaoEscolhida);
        break;
    case 4:
        Console.WriteLine("Você digitou a opção " + opcaoEscolhida);
        break;
    case -1:
        Console.WriteLine("Você digitou a opção " + opcaoEscolhida + ". Até mais! :) ");
        break;
    default: // O default é usado quando nenhuma dos cases é chamado
        Console.WriteLine("Opção inválida.");
        break;
}
*/

// Agora, vamos fazer o switch case com as funções que serão chamadas em cada opção
switch (opcaoEscolhidaConvertida)
    {
        case 1: RegistrarBanda();
            break; 
        case 2: MostrarBandasRegistradas();
            break;
        case 3: AvaliarUmaBanda();
           break;
        case 4: ExibirMediaDasAvaliacoes();
            break;
        case -1:
            break;
        default: 
            break;
    }
}

void RegistrarBanda()
{
    Console.Clear(); // Limpa o console
    Console.WriteLine("*******************");
    Console.WriteLine("Registro de Bandas");
    Console.WriteLine("*******************\n");

    Console.Write("Digite o nome da banda que deseja registrar: ");
    String nomeBanda = Console.ReadLine()!; // Novamente, o ! serve para indicar que nao queremos trabalhar com valores nulos

    // listaDasBandas.Add(nomeBanda); -> Adiciona o nome da banda na lista. Essa parte foi feita no inicio, agora ela foi comentado pois iniciamos um dicionario, que é mais complexo
    bandasRegistradas.Add(nomeBanda, new List<int> { 1 }); 
    // O .Add do dicionario precisa de dois parâmetros: a chave (nome da banda) e o valor (uma lista de inteiros, que são as notas).
    // Aqui, estamos iniciando a lista de notas com uma nota 1 só para não dar erro. Depois, vamos implementar a função de avaliar a banda, que vai adicionar notas nessa lista

    Console.WriteLine($"A banda {nomeBanda} foi registrada com sucesso!");
    Thread.Sleep(2000); // Pausa o programa por 2 segundos (2000 milissegundos)
    Console.Clear();
    ExibirOpcoesMenu(); // Após registrar a banda, voltamos para o menu
}

void MostrarBandasRegistradas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Exibindo todas as bandas registradas");
    /*
    for (int i = 0; i < listaDasBandas.Count; i++) // i começa no 0, no primeiro loop ele compara i com a quantidade de itens na lista com o .Count, enquanto i for menor que a quantidade de itens, ele entra no loop. i++ é o incremento, ou seja, a cada loop ele adiciona 1 ao valor de i
    {
        Console.WriteLine($"Banda: {listaDasBandas[i]}"); // Mostra o nome da banda na posição i da lista

    }
    */

    // Agora, vamos fazer o mesmo com o foreach, que é mais simples
    // foreach (string banda in listaDasBandas) -> Essa linha se lê: Para cada string banda na listaDasBandas. Essa parte foi feita no inicio, agora ela foi comentado pois iniciamos um dicionario, que é mais complexo
    foreach (string banda in bandasRegistradas.Keys) // O .Keys retorna todas as chaves do dicionario, que são os nomes das bandas, e são as informações que utilizamos aqui no foreach
    {
        Console.WriteLine($"Banda: {banda}"); // Mostra o nome da banda na posição i da listaDasBandas
    }

    Console.WriteLine("\nDigite uma tecla para voltar ao menu principal");
    Console.ReadKey(); // Espera o usuário digitar uma tecla
    Console.Clear();
    ExibirOpcoesMenu();
}

void ExibirTituloDaOpcao(string titulo) // titulo é um parâmetro da função. Um parametro é uma variável que só existe dentro da função. E esse parametro é do tipo string
{
    int quantidadeDeLetras = titulo.Length; // Length é uma propriedade que retorna a quantidade de caracteres na string

    // string.Empty é uma string vazia.
    // Porque nao utilizar new String("")?
    // Porque o new String("") cria uma nova string na memória, enquanto o string.Empty é uma constante que representa uma string vazia, economizando memória.
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*'); // PadLeft é um método que preenche a string com o caractere especificado (por padrão, espaço) até atingir o tamanho especificado. 
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");

    // Agora vamos pegar essa função e substituir nas outras funções. Vou deixar a RegistrarBanda do jeito antigo para comparação, mas a MostrarBandasRegistradas já está com a nova função (linha 93).
}

void AvaliarUmaBanda()
{
    // Primeiro, vamos digitar qual banda desejamos avaliar
    // Se a banda existir, vamos atribuir uma nota a ela
    // Se a banda não existir, vamos informar que a banda não foi encontrada e volta ao menu inicial

    Console.Clear();
    ExibirTituloDaOpcao("Avaliar banda");
    Console.Write("Digite o nome da banda que deseja avaliar: "); // Relembrando que o Write não pula linha, entao dá pra escrever na mesma linha da frase
    string nomeDaBandaAvaliacao = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBandaAvaliacao)) // O .ContainsKey verifica se o nomeDaBandaAvaliacao é uma das Keys que existem no dicionario
    {
        Console.Write($"Digite a nota que a banda {nomeDaBandaAvaliacao} merece: ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBandaAvaliacao].Add(nota); // Aqui, estamos acessando a lista de notas da banda (bandasRegistradas[nomeDaBandaAvaliacao]) e adicionando a nova nota com o .Add(nota)
        Console.WriteLine($"\nA nota {nota} foi registrada com sucesso para a banda {nomeDaBandaAvaliacao}!");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirOpcoesMenu();
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBandaAvaliacao} não está presente no dicionário");
        Console.WriteLine($"Aperte qualquer tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesMenu();
    }
}

void ExibirMediaDasAvaliacoes()
{
    Console.Clear();
    ExibirTituloDaOpcao("Média das avaliações de uma banda");
    Console.Write($"\nDigite o nome da banda cuja média das avaliações quer saber ");
    string nomeDaBandaMedia = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBandaMedia))
    {
        List<int> notasDaBanda = bandasRegistradas[nomeDaBandaMedia]; // Aqui, estamos acessando a lista de notas da banda (bandasRegistradas[nomeDaBandaMedia]) e atribuindo essa lista a uma nova variável chamada notasDaBanda
        double media = notasDaBanda.Average(); // O .Average() calcula a média dos valores na lista
        Console.WriteLine($"\nA média de avaliações da banda {nomeDaBandaMedia} é {media}");
        Thread.Sleep(2000);
        Console.WriteLine($"\nAperte qualquer tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesMenu();
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBandaMedia} não está presente no dicionário");
        Console.WriteLine($"Aperte qualquer tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesMenu();
    }
}

ExibirOpcoesMenu();

