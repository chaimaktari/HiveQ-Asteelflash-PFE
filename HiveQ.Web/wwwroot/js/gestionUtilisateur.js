
export function initGestionUtilisateur() {
    console.log("✅ JS utilisateur chargé");

    const boutonsModifier = document.querySelectorAll(".btn-edit");
    const boutonsSupprimer = document.querySelectorAll(".btn-delete");

    boutonsModifier.forEach(btn => {
        btn.addEventListener("click", () => {
            const matricule = btn.dataset.matricule;
            const nom = btn.dataset.nom;
            const prenom = btn.dataset.prenom;
            const role = btn.dataset.role;
            ouvrirPopupModification(matricule, nom, prenom, role);
        });
    });

    boutonsSupprimer.forEach(btn => {
        btn.addEventListener("click", () => {
            const matricule = btn.dataset.matricule;
            confirmerSuppression(matricule);
        });
    });
}

function ouvrirPopupModification(matricule, nom, prenom, role) {
    document.getElementById("edit-matricule").value = matricule;
    document.getElementById("edit-nom").value = nom;
    document.getElementById("edit-prenom").value = prenom;
    document.getElementById("edit-role").value = role;
    document.getElementById("modification-form").style.display = "flex";
}

function fermerPopupModification() {
    document.getElementById("modification-form").style.display = "none";
}

window.fermerPopupModification = fermerPopupModification; // pour appel HTML

function enregistrerModification() {
    const matricule = document.getElementById("edit-matricule").value;

    fetch(`/api/user/update/${matricule}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        credentials: 'include',
        body: JSON.stringify({
            nom: document.getElementById("edit-nom").value,
            prenom: document.getElementById("edit-prenom").value,
            role: document.getElementById("edit-role").value
        })
    })
        .then(res => res.ok ? res.json() : Promise.reject("Non autorisé ou erreur serveur"))
        .then(data => {
            if (data.success) {
                toast("Utilisateur mis à jour avec succès ✅", "green");
                fermerPopupModification();
                setTimeout(() => location.reload(), 1500);
            } else {
                toast(data.message, "red");
            }
        })
        .catch(err => toast("Erreur réseau : " + err, "red"));
}

window.enregistrerModification = enregistrerModification; // pour appel HTML

function confirmerSuppression(matricule) {
    if (confirm(`Voulez-vous vraiment supprimer l'utilisateur ${matricule} ?`)) {
        fetch(`/BackOfficeAdmin/Accueil?handler=DeleteUser&matricule=${matricule}`, {
            method: "POST",
            headers: { "X-Requested-With": "XMLHttpRequest" }
        }).then(res => {
            if (res.ok) location.reload();
            else toast("Erreur suppression", "red");
        });
    }
}
