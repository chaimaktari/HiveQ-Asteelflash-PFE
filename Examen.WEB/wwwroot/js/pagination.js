function paginateAllTables(rowsPerPage = 5) {
    const tables = document.querySelectorAll("table");

    tables.forEach((table, tableIndex) => {
        const tbody = table.querySelector("tbody");
        if (!tbody) return;

        const rows = Array.from(tbody.querySelectorAll("tr"));
        if (rows.length <= rowsPerPage) return;

        const totalPages = Math.ceil(rows.length / rowsPerPage);
        const paginationDiv = document.createElement("div");
        paginationDiv.className = "pagination-controls";
        paginationDiv.style.marginTop = "10px";
        paginationDiv.style.textAlign = "center";

        for (let i = 1; i <= totalPages; i++) {
            const btn = document.createElement("button");
            btn.textContent = i;
            btn.style.margin = "0 4px";
            btn.style.padding = "6px 10px";
            btn.style.border = "1px solid #ccc";
            btn.style.borderRadius = "4px";
            btn.style.cursor = "pointer";

            btn.addEventListener("click", () => showPage(i));
            paginationDiv.appendChild(btn);
        }

        table.after(paginationDiv); // insérer la pagination sous la table

        function showPage(page) {
            const start = (page - 1) * rowsPerPage;
            const end = start + rowsPerPage;
            rows.forEach((row, index) => {
                row.style.display = index >= start && index < end ? "" : "none";
            });
        }

        showPage(1); // afficher la première page par défaut
    });
}
