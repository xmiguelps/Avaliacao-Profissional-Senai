const corpoTabela = document.getElementById("corpoTabela");
const formularioPet = document.getElementById("formularioPet");
const campoTutor = document.getElementById("tutor");

// Preenche o <select> com os tutores (value = id do tutor, texto = nome do tutor).
async function carregarTutores() {
    const resposta = await requisitar("/api/tutor");
    const tutores = await resposta.json();

    for (const tutor of tutores) {
        const opcao = document.createElement("option");
        opcao.value = tutor.id;
        opcao.textContent = tutor.nome;
        campoTutor.appendChild(opcao);
    }
}

// Lista os pets já cadastrados com o nome do tutor.
async function carregarPets() {
    const resposta = await requisitar("/api/pet");
    const pets = await resposta.json();

    corpoTabela.innerHTML = "";

    for (const pet of pets) {
        const linha = document.createElement("tr");
        linha.appendChild(criarCelula(pet.nome));
        linha.appendChild(criarCelula(pet.especie));
        linha.appendChild(criarCelula(pet.raca));
        linha.appendChild(criarCelula(formatarData(pet.dataNascimento)));
        linha.appendChild(criarCelula(pet.nomeTutor));
        corpoTabela.appendChild(linha);
    }
}

// Cadastrar: o pet só é salvo se for associado a um tutor.
formularioPet.addEventListener("submit", async (evento) => {
    evento.preventDefault();
    ocultarMensagem();

    const dados = {
        nome: document.getElementById("nome").value,
        especie: document.getElementById("especie").value,
        raca: document.getElementById("raca").value,
        dataNascimento: document.getElementById("nascimento").value,
        idTutor: Number(campoTutor.value)
    };

    if (!dados.nome.trim() || !dados.especie.trim() || !dados.raca.trim() || !dados.dataNascimento) {
        mostrarMensagem("Preencha nome, espécie, raça e data de nascimento.", "danger");
        return;
    }

    if (!campoTutor.value) {
        mostrarMensagem("Selecione o tutor do pet.", "danger");
        return;
    }

    const resposta = await requisitar("/api/pet", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dados)
    });
    const resultado = await resposta.json();

    if (resposta.ok) {
        formularioPet.reset();
        mostrarMensagem(resultado.mensagem, "success");
        carregarPets();
    } else {
        mostrarMensagem(resultado.mensagem || "Não foi possível cadastrar o pet.", "danger");
    }
});

verificarSessao();
carregarTutores();
carregarPets();
