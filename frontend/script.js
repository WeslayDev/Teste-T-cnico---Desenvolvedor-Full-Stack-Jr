const API = "http://localhost:5209/api";

const listaSalas = document.getElementById("lista-salas");
const listaReservas = document.getElementById("lista-reservas");
const selectSala = document.getElementById("reserva-sala");
const msg = document.getElementById("mensagem");

async function carregarSalas() {
    const resp = await fetch(`${API}/Sala`);
    const salas = await resp.json();
    listaSalas.innerHTML = "";
    selectSala.innerHTML = "<option value=''>Escolha a sala</option>";
    salas.forEach(sala => {
        listaSalas.innerHTML += `<li><b>${sala.nome}</b> (Capacidade: ${sala.capacidade})<br>${sala.descricao || ""}</li>`;
        selectSala.innerHTML += `<option value='${sala.id}'>${sala.nome}</option>`;
    });
}

async function carregarReservas() {
    const resp = await fetch(`${API}/Reserva`);
    try {
        const reservas = await resp.json();
        listaReservas.innerHTML = "";
        reservas.forEach(res => {
            const data = new Date(res.data).toLocaleDateString();
            listaReservas.innerHTML += `<li>
        <b>${res.nomeResponsavel}</b> reservou <b>${res.sala?.nome || res.salaId}</b> em ${data} das ${res.horaInicial.substring(0, 5)} às ${res.horaFinal.substring(0, 5)}
        <button onclick="cancelarReserva(${res.id})">Cancelar</button>
      </li>`;
        });
    } catch (e) {
        listaReservas.innerHTML = "Erro ao carregar!";
    }
}

document.getElementById("form-sala").onsubmit = async (e) => {
    e.preventDefault();
    const nome = document.getElementById("sala-nome").value;
    const capacidade = parseInt(document.getElementById("sala-capacidade").value);
    const descricao = document.getElementById("sala-descricao").value;
    try {
        const resp = await fetch(`${API}/Sala`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nome, capacidade, descricao })
        });
        if (resp.ok) {
            mostrarMensagem("Sala cadastrada com sucesso!", false);
            carregarSalas();
            document.getElementById("form-sala").reset();
        } else {
            mostrarMensagem("Erro ao cadastrar sala!", true);
        }
    } catch (err) {
        mostrarMensagem("Erro de conexão!", true);
    }
};

document.getElementById("form-reserva").onsubmit = async (e) => {
    e.preventDefault();
    const nomeResponsavel = document.getElementById("reserva-nome").value;
    const salaId = parseInt(document.getElementById("reserva-sala").value);
    const data = document.getElementById("reserva-data").value;
    const horaInicial = document.getElementById("reserva-inicio").value + ":00";
    const horaFinal = document.getElementById("reserva-fim").value + ":00";
    try {
        const resp = await fetch(`${API}/Reserva`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nomeResponsavel, salaId, data, horaInicial, horaFinal })
        });
        const resposta = await resp.text();
        if (resp.ok) {
            mostrarMensagem("Reserva cadastrada com sucesso!", false);
            carregarReservas();
            document.getElementById("form-reserva").reset();
        } else {
            mostrarMensagem("Erro: " + resposta, true);
        }
    } catch (err) {
        mostrarMensagem("Erro ao conectar!", true);
    }
};

async function cancelarReserva(id) {
    if (!confirm("Confirma cancelar essa reserva?")) return;
    await fetch(`${API}/Reserva/${id}`, { method: "DELETE" });
    carregarReservas();
    mostrarMensagem("Reserva cancelada!", false);
}

function mostrarMensagem(mensagem, erro = true) {
    msg.style.display = "block";
    msg.style.background = erro ? "#ffe4e1" : "#e0ffde";
    msg.style.color = erro ? "#b1001d" : "#00591d";
    msg.innerText = mensagem;
    setTimeout(() => msg.style.display = "none", 4000);
}

carregarSalas();
carregarReservas();