
alert('Boas vindas ao jogo do Número Secreto');

let multiplicador = 10;
// let numeroSecreto = 5; foi como definimos o numero certo para fins de teste e simplicidade. 
// Agora, com Math.random, ele nos dá um número psudo-aleatorio entre 0 e 1
// Multiplicamos por 10 para o numero ser maior que 1 para o nosso jogo de 1 a 10. Para 1 a 100, basta multiplicar por 100
// Aplicamos parseInt, que retorna somente a parte inteira do numero.
// Mas isso também significa que nunca geraremos o numero 10, porque nunca geraria o numero 1. Como queremos um numero de 1 a 10, basta adicionar 1
let numeroSecreto = parseInt(Math.random() * multiplicador + 1);
let chute;
let tentativas = 1;

while (chute != numeroSecreto){
    chute = prompt('Escolha um numero entre 0 a ' + multiplicador);
    if (chute == numeroSecreto) { 
        break;
    } else {
        if(chute > numeroSecreto) {
            alert('O numero secreto é menor que ' + chute);
        } else {
            alert(`O numero secreto é maior que ${chute}`);
        }

        tentativas++; // é a versao enxuta de tentativas = tentativas + 1;
    }   
}

/*Lógica inicial de diferenciar a mensagem do fim:

if (tentativas >1){
    alert(`Voce acertou o número secreto ${numeroSecreto} com ${tentativas} tentativas!`); 
} else {
    alert(`Voce acertou o número secreto ${numeroSecreto} de primeira!`);
}
 Utilizando Operador Ternário, a lógica mantém, mas fica mais simples de se escrever
 Se lê assim: "Tentativas é maior que um? Se sim, faça X. Caso contrário, faça Y" */
let palavraTentativa = tentativas > 1 ? 'tentativas' : 'tentativa';
alert(`Voce acertou o número secreto ${numeroSecreto} com ${tentativas} ${palavraTentativa}!`);
