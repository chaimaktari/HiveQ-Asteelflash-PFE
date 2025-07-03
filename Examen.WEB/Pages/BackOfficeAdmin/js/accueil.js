// 📁 accueil.js - logique principale

function toggleSidebar() {
    const sidebar = document.getElementById("sidebar");
    sidebar.classList.toggle("hidden");
}

function chargerContenu(nomVue) {
    document.querySelectorAll(".menu li").forEach(li => li.classList.remove("active"));

    const item = Array.from(document.querySelectorAll(".menu li")).find(li =>
        li.textContent.toLowerCase().includes(nomVue.toLowerCase().replace("gestion", "").trim())
    );
    if (item) item.classList.add("active");

    fetch(`/BackOfficeAdmin/Accueil?handler=${nomVue}`, {
        headers: { "X-Requested-With": "XMLHttpRequest" }
    })
        .then(r => r.text())
        .then(html => {
            document.getElementById("contenu-dynamique").innerHTML = html;

            if (nomVue === "GestionNpi") {
                import("/js/backoffice/app/gestionNpi.js").then(module => {
                    module.initGestionNpi();
                });
            }
            if (nomVue === "Utilisateurs") {
                import("/js/backoffice/app/gestionUtilisateur.js").then(module => {
                    module.initGestionUtilisateur();
                });
            }
        });
}

// Pour popup de suppression générique
toast = (msg, color = "green") => {
    const div = document.createElement("div");
    div.innerText = msg;
    div.style = `position:fixed;top:20px;left:50%;transform:translateX(-50%);background:${color};color:white;padding:10px 20px;border-radius:8px;z-index:9999`;
    document.body.appendChild(div);
    setTimeout(() => div.remove(), 2500);
} 
