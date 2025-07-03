// 📁 gestionNpi.js

export function initGestionNpi() {
    const input = document.getElementById("search-input");
    const select = document.getElementById("statut-select");

    if (!input || !select) return;

    // Rattache les événements
    input.addEventListener("input", debounce(rechercherProtos, 300));
    select.addEventListener("change", rechercherProtos);
}

function debounce(func, delay) {
    let timeout;
    return function (...args) {
        clearTimeout(timeout);
        timeout = setTimeout(() => func.apply(this, args), delay);
    };
}

function rechercherProtos() {
    const input = document.getElementById("search-input");
    const select = document.getElementById("statut-select");

    const search = input.value;
    const statut = select.value;

    fetch(`/BackOfficeAdmin/Accueil?handler=GestionNpi&SearchTerm=${encodeURIComponent(search)}&SelectedStatut=${encodeURIComponent(statut)}`, {
        headers: { "X-Requested-With": "XMLHttpRequest" }
    })
        .then(r => r.text())
        .then(html => {
            document.getElementById("contenu-dynamique").innerHTML = html;
            initGestionNpi(); // Rebind après mise à jour partielle
        });
}

// Fonction suppression
window.showConfirm = function (refProduit) {
    const modal = document.getElementById("modal-suppression");
    const input = document.getElementById("modal-hidden-input");
    const message = document.getElementById("modal-message");

    input.value = refProduit;
    message.innerHTML = `Tu es sûr de vouloir supprimer le prototype <span class="ref-produit">${refProduit}</span> ?`;

    modal.style.display = "flex";
};

window.fermerModale = function () {
    document.getElementById("modal-suppression").style.display = "none";
};

window.validerSuppression = function () {
    document.getElementById("form-confirm-delete").submit();
};
