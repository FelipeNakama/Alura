// Meu primeiro jogo em C#

// Gerar um numero aleatorio de 1 a 100
Random random = new Random(); // Random é uma classe que gera números aleatórios.
int numeroAleatorio = random.Next(1, 101); // O Next(1, 101) gera um número aleatório entre 1 e 100. O 101 é exclusivo, ou seja, o número gerado nunca será 101.
Console.WriteLine(numeroAleatorio); // Apenas para teste, para ver o número gerado

Console.WriteLine("Bem vindo ao jogo de adivinhação!");
Console.WriteLine("Tente adivinhar o número que estou pensando, entre 1 e 100.");

//Minha versão, sem do-while e sem break (utilizando boolean)
bool fimDoJogo = false;
while (fimDoJogo == false)
{
    int chute = int.Parse(Console.ReadLine()!);

    if (chute == numeroAleatorio)
    {
        Console.WriteLine("Parabéns! Você acertou o número!");
        fimDoJogo = true;
    }
    else if (chute < numeroAleatorio)
    {
        Console.WriteLine("O número que estou pensando é maior que " + chute + ". Tente novamente!");
    }
    else if (chute > numeroAleatorio)
    {
        Console.WriteLine("O número que estou pensando é menor que " + chute + ". Tente novamente!");
    }
}

//Versão com do-while e break
/*
do
{
    Console.Write("Digite um número entre 1 e 100: ");
    int chute = int.Parse(Console.ReadLine()!);

    if (chute == numeroAleatorio)
    {
        Console.WriteLine("Parabéns! Você acertou o número.");
        break;
    }
    else if (chute < numeroAleatorio)
    {
        Console.WriteLine("O número é maior.");
    }
    else
    {
        Console.WriteLine("O número é menor.");
    }

} while (true);

*/

//Versão com do-while e sem break (utilizando boolean)
/*
bool jogoTerminou = false; // Variável para controlar o loop
do {
    Console.Write("Digite um número entre 1 e 100: ");
    int chute = int.Parse(Console.ReadLine()!);

    if (chute == numeroAleatorio) {
        Console.WriteLine("Parabéns! Você acertou o número.");
        jogoTerminou = true; // Define a variável como true para encerrar o loop
    } else if (chute < numeroAleatorio) {
        Console.WriteLine("O número é maior.");
    } else {
        Console.WriteLine("O número é menor.");
    }

} while (!jogoTerminou); // O loop continua enquanto jogoTerminou for false

Console.WriteLine("O jogo acabou. Você acertou o número secreto!");
*/