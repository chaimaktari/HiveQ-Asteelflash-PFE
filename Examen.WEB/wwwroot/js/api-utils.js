// wwwroot/js/api-utils.js
async function callApiWithAutoRefresh(url, options = {}) {
    options.credentials = "include";

    let response = await fetch(url, options);

    if (response.status === 401) {
        console.warn("⛔ Token expiré. Tentative de refresh...");

        const refresh = await fetch("/api/auth/refresh", {
            method: "POST",
            credentials: "include"
        });

        if (refresh.ok) {
            console.log("✅ Token rafraîchi. Nouvelle tentative...");
            response = await fetch(url, options);
        } else {
            alert("Session expirée. Veuillez vous reconnecter.");
            window.location.href = "/Auth/Login";
        }
    }

    return response;
}
