let listaDeNumerosSorteados = [];
let numeroLimite = 10;
let numeroSecreto = gerarNumeroAleatorio();
let tentativas = 1;

function exibirTextoNaTela(tag, texto){             // Essa função com parametros permite nós decidirmos o que vamos substituir e com o que vamos substituir
    let campo = document.querySelector(tag);        // Nesse caso, nós queremos substituir qualquer tag do HTML. Ao encontrar a primeira tag, no html, ele armazena ela na variavel campo
    campo.innerHTML = texto;                        // Aqui, nós vamos pegar a tag que foi armazenada no campo e vamos colocar dentro dela um texto, definido na hora da aplicação da função
}

function exibirMensagemInicial(){
    exibirTextoNaTela('h1', 'Jogo do Número Secreto');        // Aqui, chamamos a função para buscar a PRIMEIRA tag h1, e logo sem seguida colocar na tag o seguinte texto
    exibirTextoNaTela('p', 'Escolha um número entre 1 e 10'); // Aqui, a mesma coisa, mas estamos buscando a primeira tag p dessa vez
}
exibirMensagemInicial();

function verificarChute(){
    let chute = document.querySelector('input').value;     // Como queremos apeas o valor que o input coletou, o .value é necessario 
    
    if (chute == numeroSecreto){
        exibirTextoNaTela('h1', 'Acertou!');
        let palavraTentativa = tentativas > 1 ? 'tentativas' : 'tentativa';                                 // Operador ternario: tentativas é maior que 1? se sim, palavraTentativa = tentativas, se nao é igual a tentativa
        let mensagemTentativas = `Você descobriu o número secreto com ${tentativas} ${palavraTentativa}!`;
        exibirTextoNaTela('p', mensagemTentativas);
        document.getElementById('reiniciar').removeAttribute('disabled');
    } else {
        if (chute > numeroSecreto){
            exibirTextoNaTela('p', 'O número secreto é menor');
        } else {
            exibirTextoNaTela('p', 'O número secreto é maior');
        }
        tentativas++;
        limparCampo();
    }
}

function gerarNumeroAleatorio(){
    let numeroEscolhido =  parseInt(Math.random() * numeroLimite + 1);    // O return é essencial para que o valor gerado pela função seja atribuido, no caso, à variável 
    let quantidadeDeElementosNaLista = listaDeNumerosSorteados.length;   // Para termos a quantidade de elementos na lista

    if (quantidadeDeElementosNaLista == numeroLimite){
        listaDeNumerosSorteados = [];
    }
    if (listaDeNumerosSorteados.includes(numeroEscolhido)){              // .includes É o jeito de se checar se um elemento está presente na lista no javascript
        return gerarNumeroAleatorio();                                   // Chamar a propria função dentro dela é chamado de RECURSÃO
    } else {
        listaDeNumerosSorteados.push(numeroEscolhido);                   // .push é para adicionar um elemento na lista em JS
        console.log(listaDeNumerosSorteados); 
        return numeroEscolhido;
    }
}

function limparCampo(){
    chute = document.querySelector('input'); //Aqui falamos que o valor de chute vai ser igual ao input
    chute.value = ''; // Aqui falamos que o input será uma string vazia
}

function reiniciarJogo(){
    numeroSecreto = gerarNumeroAleatorio();
    limparCampo();
    tentativas = 1;
    exibirMensagemInicial();
    document.getElementById('reiniciar').setAttribute('disabled', true)
}