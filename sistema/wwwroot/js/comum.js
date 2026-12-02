// Funções compartilhadas pelas telas internas (Principal, Tutor, Pet e Agendamento).

// Redireciona para o login quando a sessão está vazia ou expirada (resposta 401).
async function requisitar(url, opcoes) {
    const resposta = await fetch(url, opcoes);
    if (resposta.status === 401) {
        window.location.href = "login.html";
        // A página está saindo: interrompe quem chamou sem gerar erro no console.
        return new Promise(() => {});
    }
    return resposta;
}

// Confere a sessão e mostra o nome do usuário logado na barra superior.
async function verificarSessao() {
    const resposta = await requisitar("/api/autenticacao/sessao");
    const dados = await resposta.json();
    document.getElementById("nomeUsuario").textContent = dados.nome;
}

// Botão Sair: limpa a sessão no servidor e volta para o login.
document.getElementById("botaoSair").addEventListener("click", async () => {
    await fetch("/api/autenticacao/logout", { method: "POST" });
    window.location.href = "login.html";
});

// Exibe uma mensagem de sucesso ("success") ou erro ("danger") no elemento #mensagem.
function mostrarMensagem(texto, tipo) {
    const caixa = document.getElementById("mensagem");
    caixa.className = "alert alert-" + tipo;
    caixa.textContent = texto;
}

function ocultarMensagem() {
    document.getElementById("mensagem").className = "alert d-none";
}

// "2026-03-15" -> "15/03/2026"
function formatarData(dataIso) {
    const [ano, mes, dia] = dataIso.split("-");
    return dia + "/" + mes + "/" + ano;
}

// "09:00:00" -> "09:00"
function formatarHora(hora) {
    return hora.substring(0, 5);
}

// Cria uma célula de tabela com texto seguro (textContent evita injeção de HTML).
function criarCelula(texto, classe) {
    const celula = document.createElement("td");
    celula.textContent = texto;
    if (classe) {
        celula.className = classe;
        celula.title = texto;
    }
    return celula;
}
