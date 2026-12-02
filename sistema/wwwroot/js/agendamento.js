const corpoTabela = document.getElementById("corpoTabela");

// Mostra os agendamentos exatamente na ordem devolvida pelo servidor (por ano de agendamento).
async function carregarAgendamentos() {
    const resposta = await requisitar("/api/agendamento");
    const agendamentos = await resposta.json();

    corpoTabela.innerHTML = "";

    for (const item of agendamentos) {
        const linha = document.createElement("tr");
        linha.appendChild(criarCelula(formatarData(item.data)));
        linha.appendChild(criarCelula(formatarHora(item.hora)));
        linha.appendChild(criarCelula(item.motivo));
        linha.appendChild(criarCelula(item.nomePet));
        linha.appendChild(criarCelula(item.especie));
        linha.appendChild(criarCelula(item.raca));
        linha.appendChild(criarCelula(formatarData(item.dataNascimentoPet)));
        linha.appendChild(criarCelula(item.nomeTutor));
        linha.appendChild(criarCelula(item.cpfTutor, "coluna-cpf"));
        linha.appendChild(criarCelula(item.telefoneTutor));
        linha.appendChild(criarCelula(item.emailTutor));

        // Ação: campo de data com a data atual do agendamento + botão para salvar a nova data
        const campoData = document.createElement("input");
        campoData.type = "date";
        campoData.className = "form-control form-control-sm";
        campoData.value = item.data;

        const botaoSalvar = document.createElement("button");
        botaoSalvar.type = "button";
        botaoSalvar.className = "btn btn-primary btn-sm";
        botaoSalvar.textContent = "Salvar";
        botaoSalvar.addEventListener("click", () => salvarData(item.idAgendamento, campoData.value));

        const divAcao = document.createElement("div");
        divAcao.className = "celula-data";
        divAcao.appendChild(campoData);
        divAcao.appendChild(botaoSalvar);

        const celulaAcao = document.createElement("td");
        celulaAcao.appendChild(divAcao);
        linha.appendChild(celulaAcao);

        corpoTabela.appendChild(linha);
    }
}

// Envia a nova data (PUT) e recarrega a tabela para confirmar a gravação e a nova ordenação.
async function salvarData(id, novaData) {
    ocultarMensagem();

    if (!novaData) {
        mostrarMensagem("Informe a nova data do agendamento.", "danger");
        return;
    }

    const resposta = await requisitar("/api/agendamento/" + id, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ data: novaData })
    });
    const resultado = await resposta.json();

    if (resposta.ok) {
        mostrarMensagem(resultado.mensagem, "success");
        carregarAgendamentos();
    } else {
        mostrarMensagem(resultado.mensagem || "Não foi possível atualizar a data.", "danger");
    }
}

verificarSessao();
carregarAgendamentos();
