// Coloque aqui a URL base da sua API
const API_URL = "http://localhost:5000/Musica"; // ou https://localhost:5001, se estiver usando HTTPS

async function carregarMusicas() {
  try {
    const resposta = await fetch(API_URL);

    if (!resposta.ok) {
      throw new Error(`Erro HTTP: ${resposta.status}`);
    }

    const musicas = await resposta.json();

    const container = document.getElementById("musicas");
    container.innerHTML = ""; // Remove o "Carregando músicas..."

    if (musicas.length === 0) {
      container.innerHTML = "<p>Nenhuma música encontrada.</p>";
      return;
    }

    musicas.forEach(musica => {
      const div = document.createElement("div");
      div.className = "musica";

      // Cria a URL completa do arquivo de música
      const caminhoMusica = `http://localhost:5000${musica.link}`;

      div.innerHTML = `
        <h2>${musica.titulo}</h2>
        <p>${musica.artista}</p>
        <audio controls src="${caminhoMusica}"></audio>
      `;

      container.appendChild(div);
    });

  } catch (erro) {
    console.error("Erro ao carregar músicas:", erro);
    const container = document.getElementById("musicas");
    container.innerHTML = "<p>Erro ao carregar músicas. Verifique se a API está funcionando.</p>";
  }
}

carregarMusicas();
