// Curso 2 - Lógica de Programação: Explore funções e Listas

// Desafio 2
/*
    // 01 - Criar uma função que exibe "Olá, mundo!" no console.
    function helloWorld(){
        console.log('Olá mundo');
    }
    helloWorld();

    // 02 - Criar uma função que recebe um nome como parâmetro e exibe "Olá, [nome]!" no console.
    let nome = 'Felipe';
    function helloDude(name){
        console.log(name);
    }
    helloDude();

    // 03 - Criar uma função que recebe um número como parâmetro e retorna o dobro desse número.
    function doubleThis(numero){
        return numero*2;
    }
    let numeroDobrado = doubleThis(5);
    console.log(numeroDobrado)

    // 04 - Criar uma função que recebe três números como parâmetros e retorna a média deles.
    function meanNumbers(numero1, numero2, numero3){
        return(numero1 + numero2 + numero3) / 3;
    }
    let calcularMedia = meanNumbers(10, 20, 30);
    console.log(calcularMedia);

    // 05 - Criar uma função que recebe dois números como parâmetros e retorna o maior deles.
    function theHighestIs(numeroX, numeroY){
        return numeroX > numeroY ? numeroX : numeroY; 
        // Operador Ternário: O numeroX é maior que o numeroY? Se sim, retorne numeroX, se não, retorne numeroY
    }
    let qualOMaiorNumero = theHighestIs(10, 20);
    console.log(qualOMaiorNumero);

    // 06 - Criar uma função que recebe um número como parâmetro e retorna o resultado da multiplicação desse número por ele mesmo
    function multiplyThis (numeroZ){
        return numeroZ * numeroZ;
    }
    let numeroElevado = multiplyThis(5);
    console.log(numeroElevado);


// Desafio 3

    // 01 - Crie uma função que calcule o índice de massa corporal (IMC) de uma pessoa, a partir de sua altura, em metros, e peso, em quilogramas, que serão recebidos como parâmetro.
    function calculoIMC(altura, peso){
        return peso / (altura**2);
    }
    let pessoaIMC = calculoIMC(1.8, 80);
    console.log(pessoaIMC);

    // 02 - Crie uma função que calcule o valor do fatorial de um número passado como parâmetro.
    function calculoFatorial(x){
        if (x === 0 || x === 1){        // se x for igual a 0 OU se x for igual a 1, retorna 1, pois fatorial de 0 e de 1 é 1
            return 1;
        }
        let fatorial = 1;              // temos fatorial começando com 1 e i começando com 2. 
        for (let i = 2; i <= x; i++){  // A cada loop, checamos se o x é maior/igual a i, se sim, cumpre o dentro das chaves e adiciona 1 em i.
            fatorial *= i;             // *= é a mesma coisa que fatorial = fatorial * i. 
        }
        return fatorial
    }
    //let numero = 4
    let resultadoFatorial = calculoFatorial(4);
    console.log(resultadoFatorial);

    // 03 - Crie uma função que converte um valor em dólar, passado como parâmetro, e retorna o valor equivalente em reais. Para isso, considere a cotação do dólar igual a R$4,80.
    function conversorDeMoeda(dolar){
        let cotacaoDolar = 4.8;
        let valorEmReais = dolar * cotacaoDolar;
        return valorEmReais.toFixed(2); // Limita o retorno de um numero com 2 casas decimais
    }
    let dinheiro = conversorDeMoeda(100);
    console.log(dinheiro)

    // 04 - Crie uma função que mostre na tela a área e o perímetro de uma sala retangular, utilizando altura e largura que serão dadas como parâmetro.
    function calculoAreaEPerimetro(altura, largura){
        let area = altura * largura;
        let perimetro = (altura*2) + (largura*2);
        
        console.log(`A área é de ${area} m²`);
        console.log(`O perímetro é de ${perimetro} metros`)
    }
    calculoAreaEPerimetro(5, 10);

    // 05 - Crie uma função que mostre na tela a área e o perímetro de uma sala circular, utilizando seu raio que será fornecido como parâmetro. Considere Pi = 3,14.
    function calculoAreaEPerimetroCircular(raio){
        let pi = 3.14;
        let areaCirculo = pi * raio**2;
        let perimetroCirculo = 2 * pi * raio;

        console.log(areaCirculo + ' é a área');
        console.log(perimetroCirculo.toFixed(2) + ' é o perimetro');
    }
    calculoAreaEPerimetroCircular(5);

    // 06 - Crie uma função que mostre na tela a tabuada de um número dado como parâmetro.
    function tabuada(x){
        for(let i = 1; i <= 10; i++){
            console.log(`${x} * ${i} = ${x * i}`);
        }
    } 
    tabuada(5);


// Desafio 4

    // 01 - Crie uma lista vazia, com o nome listaGenerica.
    let listaGenerica = [];

    // 02 - Crie uma lista de linguagens de programação chamada linguagensDeProgramacao com os seguintes elementos: 'JavaScript','C','C++', 'Kotlin' e 'Python'.
    let listaLinguagensProgramacao = ['JavaScript', 'C', 'C++', 'Kotlin', 'Python'];

    // 03 - Adicione à lista linguagensDeProgramacao os seguintes elementos: 'Java', 'Ruby' e 'GoLang'.
    listaLinguagensProgramacao.push('Java', 'Ruby', 'GoLang');

    // 03 - Crie uma lista com 3 nomes e exiba no console apenas o primeiro elemento.
    let listaNomes = ['Jihyo', 'Chorong', 'Dayoung'];

    console.log(listaNomes[0]);

    // 05 - Crie uma lista com 3 nomes e exiba no console apenas o segundo elemento.
    console.log(listaNomes[1]);

    // 06 - Crie uma lista com 3 nomes e exiba no console apenas o último elemento.
    console.log(listaNomes[2]);
*/