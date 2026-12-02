const formulario = document.getElementById("formularioLogin");
const caixaErro = document.getElementById("mensagemErro");

function mostrarErro(texto) {
    caixaErro.textContent = texto;
    caixaErro.classList.remove("d-none");
}

formulario.addEventListener("submit", async (evento) => {
    evento.preventDefault();
    caixaErro.classList.add("d-none");

    const email = document.getElementById("email").value.trim();
    const senha = document.getElementById("senha").value;

    // Validação de campos vazios
    if (!email || !senha) {
        mostrarErro("Preencha o e-mail e a senha.");
        return;
    }

    try {
        const resposta = await fetch("/api/autenticacao/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, senha })
        });

        if (resposta.ok) {
            window.location.href = "principal.html";
            return;
        }

        // Falha na autenticação: mostra a mensagem na tela
        if (resposta.status === 401) {
            const dados = await resposta.json();
            mostrarErro(dados.mensagem);
        } else {
            mostrarErro("Não foi possível entrar. Tente novamente.");
        }
    } catch {
        mostrarErro("Não foi possível conectar ao servidor.");
    }
});
