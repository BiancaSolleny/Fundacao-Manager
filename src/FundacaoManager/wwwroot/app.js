
const API_URL = "/api/fundacoes";

const formulario = document.getElementById("formulario-fundacao");
const formularioPesquisa = document.getElementById("formulario-pesquisa");

const tabela = document.getElementById("tabela-fundacoes");
const totalFundacoes = document.getElementById("total-fundacoes");

const mensagemFormulario = document.getElementById("mensagem-formulario");
const mensagemPesquisa = document.getElementById("mensagem-pesquisa");

const campoId = document.getElementById("fundacao-id");
const campoNome = document.getElementById("nome");
const campoCnpj = document.getElementById("cnpj");
const campoEmail = document.getElementById("email");
const campoTelefone = document.getElementById("telefone");
const campoInstituicao = document.getElementById("instituicao");
const campoPesquisa = document.getElementById("pesquisa-cnpj");

const tituloFormulario = document.getElementById("titulo-formulario");

const botaoSalvar = document.getElementById("botao-salvar");
const botaoLimpar = document.getElementById("botao-limpar");
const botaoListar = document.getElementById("botao-listar");


async function requisitar(url, opcoes = {}) {
    const resposta = await fetch(url, opcoes);

    const dados = await resposta.json();

    if (!resposta.ok) {
        throw new Error(
            dados.mensagem || "Não foi possível realizar a operação."
        );
    }

    return dados;
}


function normalizarCnpj(cnpj) {
    return cnpj.replace(/[.\-/\s]/g, "").toUpperCase();
}


function formatarCnpj(cnpj) {
    const valor = normalizarCnpj(cnpj);

    if (valor.length !== 14) {
        return cnpj;
    }

    return valor.replace(
        /^(.{2})(.{3})(.{3})(.{4})(.{2})$/,
        "$1.$2.$3/$4-$5"
    );
}


function exibirMensagem(elemento, mensagem, tipo) {
    elemento.textContent = mensagem;
    elemento.className = `mensagem ${tipo}`;
    elemento.hidden = false;
}


function ocultarMensagem(elemento) {
    elemento.hidden = true;
    elemento.textContent = "";
}


function obterDadosFormulario() {
    return {
        nome: campoNome.value.trim(),
        cnpj: normalizarCnpj(campoCnpj.value),
        email: campoEmail.value.trim(),
        telefone: campoTelefone.value.trim(),
        instituicao: campoInstituicao.value.trim()
    };
}


function limparFormulario() {
    botaoSalvar.classList.remove("edicao");
    formulario.reset();

    campoId.value = "";

    tituloFormulario.textContent = "Cadastrar fundação";
    botaoSalvar.textContent = "Cadastrar fundação";
    botaoLimpar.textContent = "Limpar";

    ocultarMensagem(mensagemFormulario);
}


function preencherFormulario(fundacao) {
    botaoSalvar.classList.add("edicao");
    campoId.value = fundacao.id;
    campoNome.value = fundacao.nome;
    campoCnpj.value = formatarCnpj(fundacao.cnpj);
    campoEmail.value = fundacao.email;
    campoTelefone.value = fundacao.telefone;
    campoInstituicao.value = fundacao.instituicao;

    tituloFormulario.textContent = "Editar fundação";
    botaoSalvar.textContent = "Salvar alterações";
    botaoLimpar.textContent = "Cancelar edição";

    ocultarMensagem(mensagemFormulario);

    formulario.scrollIntoView({
        behavior: "smooth",
        block: "center"
    });

    campoNome.focus({ preventScroll: true });
}


function criarCelula(texto, rotulo) {
    const celula = document.createElement("td");

    celula.textContent = texto;
    celula.dataset.label = rotulo;

    return celula;
}


function renderizarTabela(fundacoes) {
    tabela.replaceChildren();

    if (fundacoes.length === 0) {
        const linha = document.createElement("tr");
        const celula = document.createElement("td");

        celula.colSpan = 6;
        celula.textContent = "Nenhuma fundação cadastrada.";

        linha.appendChild(celula);
        tabela.appendChild(linha);

        return;
    }

    fundacoes.forEach(fundacao => {
        const linha = document.createElement("tr");

        linha.appendChild(criarCelula(fundacao.nome, "Nome"));
        linha.appendChild(criarCelula(formatarCnpj(fundacao.cnpj), "CNPJ"));
        linha.appendChild(criarCelula(fundacao.email, "E-mail"));
        linha.appendChild(criarCelula(fundacao.telefone, "Telefone"));
        linha.appendChild(criarCelula(fundacao.instituicao, "Instituição"));

        const celulaAcoes = document.createElement("td");
        celulaAcoes.className = "celula-acoes";

        const acoes = document.createElement("div");
        acoes.className = "acoes-tabela";

        const botaoEditar = document.createElement("button");

        botaoEditar.type = "button";
        botaoEditar.innerHTML = `
            <svg class="icone" viewBox="0 0 24 24"
                aria-hidden="true">
                <path d="M12 20h9"/>
                <path d="M16.5 3.5a2.12 2.12 0 0 1 3 3
                        L9 17l-4 1 1-4Z"/>
            </svg>
        `;

        botaoEditar.title = "Editar fundação";
        botaoEditar.setAttribute("aria-label", "Editar fundação");
        botaoEditar.className = "botao editar";

        botaoEditar.addEventListener("click", () => {
            preencherFormulario(fundacao);
        });

        const botaoExcluir = document.createElement("button");

        botaoExcluir.type = "button";
        botaoExcluir.innerHTML = `
            <svg class="icone" viewBox="0 0 24 24"
                aria-hidden="true">
                <path d="M3 6h18"/>
                <path d="M8 6V4h8v2"/>
                <path d="m19 6-1 14H6L5 6"/>
                <path d="M10 10v6M14 10v6"/>
            </svg>
        `;

        botaoExcluir.title = "Excluir fundação";
        botaoExcluir.setAttribute("aria-label", "Excluir fundação");
        botaoExcluir.className = "botao excluir";

        botaoExcluir.addEventListener("click", () => {
            excluirFundacao(fundacao);
        });

        acoes.appendChild(botaoEditar);
        acoes.appendChild(botaoExcluir);

        celulaAcoes.appendChild(acoes);
        linha.appendChild(celulaAcoes);

        tabela.appendChild(linha);
    });
}


async function listarFundacoes() {
    ocultarMensagem(mensagemPesquisa);

    try {
        const fundacoes = await requisitar(API_URL);

        renderizarTabela(fundacoes);

        totalFundacoes.textContent = fundacoes.length;
    } catch (erro) {
        exibirMensagem(
            mensagemPesquisa,
            erro.message,
            "erro"
        );
    }
}


async function salvarFundacao(evento) {
    evento.preventDefault();

    ocultarMensagem(mensagemFormulario);

    const fundacao = obterDadosFormulario();
    const id = campoId.value;

    const editando = id !== "";

    const metodo = editando ? "PUT" : "POST";

    const url = editando
        ? `${API_URL}/${id}`
        : API_URL;

    botaoSalvar.disabled = true;
    botaoLimpar.disabled = true;
    botaoSalvar.textContent = "Salvando...";

    try {
        const resposta = await requisitar(url, {
            method: metodo,
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(fundacao)
        });

        limparFormulario();

        exibirMensagem(
            mensagemFormulario,
            resposta.mensagem,
            "sucesso"
        );

        campoPesquisa.value = "";

        await listarFundacoes();

    } catch (erro) {
        exibirMensagem(
            mensagemFormulario,
            erro.message,
            "erro"
        );
    } finally {
        botaoSalvar.disabled = false;
        botaoLimpar.disabled = false;

        botaoSalvar.textContent = campoId.value
            ? "Salvar alterações"
            : "Cadastrar fundação";
    }
}


async function pesquisarFundacao(evento) {
    evento.preventDefault();

    ocultarMensagem(mensagemPesquisa);

    const cnpj = normalizarCnpj(campoPesquisa.value);

    if (!cnpj) {
        exibirMensagem(
            mensagemPesquisa,
            "Informe o CNPJ para realizar a pesquisa.",
            "erro"
        );

        return;
    }

    try {
        const fundacao = await requisitar(
            `${API_URL}/cnpj/${encodeURIComponent(cnpj)}`
        );

        renderizarTabela([fundacao]);

        exibirMensagem(
            mensagemPesquisa,
            "Fundação encontrada com sucesso!",
            "sucesso"
        );

    } catch (erro) {
        tabela.replaceChildren();

        exibirMensagem(
            mensagemPesquisa,
            erro.message,
            "erro"
        );
    }
}


async function excluirFundacao(fundacao) {
    const confirmado = window.confirm(
        `Deseja realmente excluir a fundação "${fundacao.nome}"?`
    );

    if (!confirmado) {
        return;
    }

    try {
        const resposta = await requisitar(
            `${API_URL}/${fundacao.id}`,
            {
                method: "DELETE"
            }
        );

        if (campoId.value === String(fundacao.id)) {
            limparFormulario();
        }

        campoPesquisa.value = "";

        await listarFundacoes();

        exibirMensagem(
            mensagemPesquisa,
            resposta.mensagem,
            "sucesso"
        );

    } catch (erro) {
        exibirMensagem(
            mensagemPesquisa,
            erro.message,
            "erro"
        );
    }
}


formulario.addEventListener("submit", salvarFundacao);

formularioPesquisa.addEventListener("submit", pesquisarFundacao);

botaoLimpar.addEventListener("click", limparFormulario);

botaoListar.addEventListener("click", () => {
    campoPesquisa.value = "";
    listarFundacoes();
});

campoCnpj.addEventListener("blur", () => {
    campoCnpj.value = formatarCnpj(campoCnpj.value);
});

campoPesquisa.addEventListener("blur", () => {
    campoPesquisa.value = formatarCnpj(campoPesquisa.value);
});

listarFundacoes();