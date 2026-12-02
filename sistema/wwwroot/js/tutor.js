const corpoTabela = document.getElementById("corpoTabela");
const secaoEdicao = document.getElementById("secaoEdicao");
const formularioTutor = document.getElementById("formularioTutor");
const formularioBusca = document.getElementById("formularioBusca");
const campoBusca = document.getElementById("termoBusca");

// Busca os tutores (com o termo digitado, se houver) e reconstrói as linhas da tabela.
async function carregarTutores() {
    const termo = campoBusca.value.trim();
    const resposta = await requisitar("/api/tutor?busca=" + encodeURIComponent(termo));
    const tutores = await resposta.json();

    corpoTabela.innerHTML = "";

    if (tutores.length === 0) {
        const linha = document.createElement("tr");
        const celula = criarCelula("Nenhum tutor encontrado.");
        celula.colSpan = 5;
        linha.appendChild(celula);
        corpoTabela.appendChild(linha);
        return;
    }

    for (const tutor of tutores) {
        const linha = document.createElement("tr");
        linha.appendChild(criarCelula(tutor.nome));
        linha.appendChild(criarCelula(tutor.cpf, "coluna-cpf"));
        linha.appendChild(criarCelula(tutor.telefone));
        linha.appendChild(criarCelula(tutor.email));

        const botaoEditar = document.createElement("button");
        botaoEditar.type = "button";
        botaoEditar.className = "btn btn-outline-primary btn-sm";
        botaoEditar.textContent = "Editar";
        botaoEditar.addEventListener("click", () => iniciarEdicao(tutor));

        const celulaAcao = document.createElement("td");
        celulaAcao.appendChild(botaoEditar);
        linha.appendChild(celulaAcao);

        corpoTabela.appendChild(linha);
    }
}

// Preenche o formulário com os dados do tutor escolhido. O CPF fica em branco
// (no banco ele está criptografado): se não for digitado, o CPF atual é mantido.
function iniciarEdicao(tutor) {
    ocultarMensagem();
    document.getElementById("idTutor").value = tutor.id;
    document.getElementById("nome").value = tutor.nome;
    document.getElementById("cpf").value = "";
    document.getElementById("telefone").value = tutor.telefone;
    document.getElementById("email").value = tutor.email;
    secaoEdicao.classList.remove("d-none");
    secaoEdicao.scrollIntoView({ behavior: "smooth" });
}

function encerrarEdicao() {
    formularioTutor.reset();
    document.getElementById("idTutor").value = "";
    secaoEdicao.classList.add("d-none");
}

// Busca: após o usuário inserir o termo e confirmar, a tabela mostra só os registros correspondentes.
formularioBusca.addEventListener("submit", (evento) => {
    evento.preventDefault();
    ocultarMensagem();
    carregarTutores();
});

// Salvar: envia a edição (PUT) e recarrega a lista.
formularioTutor.addEventListener("submit", async (evento) => {
    evento.preventDefault();
    ocultarMensagem();

    const id = document.getElementById("idTutor").value;
    const dados = {
        nome: document.getElementById("nome").value,
        cpf: document.getElementById("cpf").value,
        telefone: document.getElementById("telefone").value,
        email: document.getElementById("email").value
    };

    const resposta = await requisitar("/api/tutor/" + id, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dados)
    });
    const resultado = await resposta.json();

    if (resposta.ok) {
        encerrarEdicao();
        mostrarMensagem(resultado.mensagem, "success");
        carregarTutores();
    } else {
        mostrarMensagem(resultado.mensagem || "Não foi possível salvar o tutor.", "danger");
    }
});

document.getElementById("botaoCancelar").addEventListener("click", () => {
    ocultarMensagem();
    encerrarEdicao();
});

verificarSessao();
carregarTutores();
