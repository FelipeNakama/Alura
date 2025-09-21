/*

// Atividade 01 
    
    // 01 - Mostre um alerta com a mensagem "Boas vindas ao nosso site!".
    alert('Boas vindas ao nosso site!')

    // 02 - Declare uma variável chamada nome e atribua a ela o valor "Lua".
    let nome = "Lua"

    // 03 - Crie uma variável chamada idade e atribua a ela o valor 25.
    let idade = 25

    // 04 - Defina uma variável numeroDeVendas e atribua a ela o valor 50.
    let numeroDeVendas = 50

    // 05 - Defina uma variável saldoDisponivel e atribua a ela o valor 1000.
    let saldoDisponível = 1000

    // 06 - Exiba um alerta com o texto "Erro! Preencha todos os campos"
    alert('Erro! Preencha todos os campos')

    // 07 - Declare uma variável chamada mensagemDeErro e atribua a ela o valor "Erro! Preencha todos os campos" Agora exiba um alerta com o valor da variável mensagemDeErro.
    let mensagemDeErro = 'Erro! Preencha todos os campos'
    alert(mensagemDeErro)

    // 08 - Para o próximo código, use um novo prompt para perguntar o nome do usuário e armazená-lo em uma variável, pode chamá-la de nome ou adicionar o que desejar .
    let perguntaNome = prompt('Digite o seu Nome:')

    // 09 - Peça ao usuário para digitar sua idade usando um prompt e armazene-a na variável idade.
    let perguntaIdade = prompt('Digite a sua idade:')

    // 10 - Agora, para validar a idade que capturamos no desafio 09, caso a idade seja maior ou igual que 18, exiba um alerta com a mensagem "Pode tirar a habilitação!".
    if (idade >= 18){
        alert('Já pode tirar a carteira de motorista!')
    }
    
// Atividade 02

    // 01 - Pergunte ao usuário qual é o dia da semana. Se a resposta for "Sábado" ou "Domingo", mostre "Bom fim de semana!". Caso contrário, mostre "Boa semana!".
    let perguntaDia = prompt('Digite o dia da semana em que se encontra: ');
    if (perguntaDia == 'Sábado' || 'Domingo'){
        alert('Bom fim de semana!');
    }
    else{
        alert('Boa semana!');
    }

    // 02 - Verifique se um número digitado pelo usuário é positivo ou negativo. Mostre um alerta informando.
    let perguntaNumero = prompt('Digite um número qualquer: ');
    if (perguntaNumero >= 0){
        alert('O número ' + perguntaNumero + ' é positivo');
    }
    else{
        alert('O número ' + perguntaNumero + ' é negativo');
    }

    // 03 - Crie um sistema de pontuação para um jogo. Se a pontuação for maior ou igual a 100, mostre "Parabéns, você venceu!". Caso contrário, mostre "Tente novamente para ganhar.".
    let perguntaPonto = prompt('Digite a sua pontuação do jogo: ');
    if (perguntaPonto >= 100){
        alert('Parabéns, voce venceu!');
    }
    else{
        alert('Tente novamente para ganhar');
    }

    // 04 - Crie uma mensagem que informa o usuário sobre o saldo da conta, usando uma template string para incluir o valor do saldo.
    let saldoConta = 500; 
    alert(`Seu saldo é de R$${saldoConta}.`);

    // 05 - Peça ao usuário para inserir seu nome usando prompt. Em seguida, mostre um alerta de boas-vindas usando esse nome.
    let perguntaNomeOla = prompt('Digite o seu nome:');
    alert(`Olá ${perguntaNomeOla} e bem vindo!`)
    

// Atividade 03

    // 01 - Crie um contador que comece em 1 e vá até 10 usando um loop while. Mostre cada número.
    let numeroSoma = 1
    while (numeroSoma <= 10){
        console.log(numeroSoma);
        numeroSoma++;
    }

    // 02 - Crie um contador que começa em 10 e vá até 0 usando um loop while. Mostre cada número.
    let numeroSub = 10;
    while (numeroSub >= 0){
        console.log(numeroSub);
        numeroSub--;
    }

    // 03 - Crie um programa de contagem regressiva. Peça um número e conte deste número até 0, usando um loop while no console do navegador.
    let numeroSubPergunta = prompt('Digite um número positivo:');
    while (numeroSubPergunta >= 0){
        console.log(numeroSubPergunta);
        numeroSubPergunta--;
    }

    // 04 - Crie um programa de contagem progressiva. Peça um número e conte de 0 até esse número, usando um loop while no console do navegador.
    let numeroSomaPergunta = prompt('Digite um numero positivo:');
    let numeroTemporario = 0;
    while (numeroTemporario <= numeroSomaPergunta){
        console.log(numeroTemporario);
        numeroTemporario++;
    }


// Atividade 04

    // 01 - Crie um programa que utilize o console.log para exibir uma mensagem de boas-vindas.
    console.log('Boas vindas');

    // 02 - Crie uma variável chamada "nome" e atribua a ela o seu nome. Em seguida, utilize o console.log para exibir a mensagem "Olá, [seu nome]!" no console do navegador.
    let nome = 'Felipe';
    console.log(`Olá ${nome}!`);

    // 03 - Crie uma variável chamada "nome" e atribua a ela o seu nome. Em seguida, utilize o alert para exibir a mensagem "Olá, [seu nome]!" .
    alert(`Olá ${nome}!`);

    // 04 - Utilize o prompt e faça a seguinte pergunta: Qual a linguagem de programação que você mais gosta?. 
    // Em seguida, armazene a resposta em uma variável e mostre no console do navegador.
    let linguagemPreferida = prompt('Qual a linguagem de programação mais gosta?');
    console.log(linguagemPreferida);

    // 05 - Crie uma variável chamada "valor1" e outra chamada "valor2", atribuindo a elas valores numéricos de sua escolha. 
    // Em seguida, realize a soma desses dois valores e armazene o resultado em uma terceira variável chamada "resultado". 
    // Utilize o console.log para mostrar a mensagem "A soma de [valor1] e [valor2] é igual a [resultado]." no console.
    let valor1 = 10;
    let valor2 = 5;
    let resultadoSoma = valor1 + valor2;
    console.log(`A soma de ${valor1} e ${valor2} é igual a ${resultadoSoma}`);

    // 06 - Crie uma variável chamada "valor1" e outra chamada "valor2", atribuindo a elas valores numéricos de sua escolha. 
    // Em seguida, realize a subtração desses dois valores e armazene o resultado em uma terceira variável chamada "resultado". 
    // Utilize o console.log para mostrar a mensagem "A diferença entre [valor1] e [valor2] é igual a [resultado]." no console.
    let resultadoSub = valor1 - valor2;
    console.log(`A diferença entre ${valor1} e ${valor2} é igual a ${resultadoSub}`);

    // 07 - Peça ao usuário para inserir sua idade com prompt. Com base na idade inserida, utilize um if para verificar se a pessoa é maior ou menor de idade, exibindo uma mensagem apropriada no console.
    let idadeDigitada = prompt('Digite a sua idade');
    if (idadeDigitada <=18){
        alert('Voce ainda nao pode comprar alcool no Brasil');
    } else {
        alert('Voce já pode comprar bebidas alcóolicas no Brasil');
    }

    // 08 - Crie uma variável "numero" e peça um valor com prompt verifique se é positivo, negativo ou zero. Use if-else para imprimir a respectiva mensagem.
    let numeroTipo = prompt('Digite um valor positivo ou negativo');
    if (numeroTipo == 0){
        alert(`Você digitou o numero ${numeroTipo}`);
    } else if(numeroTipo > 0){
        alert(`O número ${numeroTipo} é positivo`);
        } else {
        alert(`O número ${numeroTipo} é negativo`); 
    }

    // 09 - Use um loop while para imprimir os números de 1 a 10 no console.
    let numeroBase = 1;
    while (numeroBase <= 10){
        console.log(numeroBase);
        numeroBase++;
    }

    // 10 - Crie uma variável "nota" e atribua um valor numérico a ela. Use if-else para determinar se a nota é maior ou igual a 7 e exiba "Aprovado" ou "Reprovado" no console.
    let notaAprovacao = 8;
    if (notaAprovacao >= 7){
        console.log('Aprovado');
    } else {
        console.log('Reprovado');
    }

    // 11 - Use o Math.random para gerar qualquer número aleatório e exiba esse número no console.
    let numeroAleatorio = Math.random();
    console.log(numeroAleatorio);

    // 12 - Use o Math.random para gerar um número inteiro entre 1 e 10 e exiba esse número no console.
    let numeroAleatorioInteiro = parseInt(Math.random() * 10) + 1;
    console.log(numeroAleatorioInteiro);

    // 13 - Use o Math.random para gerar um número inteiro entre 1 e 1000 e exiba esse número no console.
    let numeroAleatorioInteiroMaior = parseInt(Math.random() * 100) + 1;
    console.log(numeroAleatorioInteiroMaior);
*/

