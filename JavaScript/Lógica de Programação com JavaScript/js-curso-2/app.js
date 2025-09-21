let numeroSecreto = gerarNumeroAleatorio();

function exibirTextoNaTela(tag, texto){         // Essa função com parametros permite nós decidirmos o que vamos substituir e com o que vamos substituir
    let campo = document.querySelector(tag);    // Nesse caso, nós queremos substituir qualquer tag do HTML. Ao encontrar a primeira tag, no html, ele armazena ela na variavel campo
    campo.innerHTML = texto;                    // Aqui, nós vamos pegar a tag que foi armazenada no campo e vamos colocar dentro dela um texto, definido na hora da aplicação da função
}

exibirTextoNaTela('h1', 'Jogo do Número Secreto');        // Aqui, chamamos a função para buscar a PRIMEIRA tag h1, e logo sem seguida colocar na tag o seguinte texto
exibirTextoNaTela('p', 'Escolha um número entre 1 e 10'); // Aqui, a mesma coisa, mas estamos buscando a primeira tag p dessa vez

function verificarChute(){
    let chute = document.querySelector('input').value;      // Como queremos apeas o valor que o input coletou, o .value é necessario 
    console.log(chute == numeroSecreto);
}

function gerarNumeroAleatorio(){
    return parseInt(Math.random() * 10 + 1);   // O return é essencial para que o valor gerado pela função seja atribuido, no caso, à variável 


}