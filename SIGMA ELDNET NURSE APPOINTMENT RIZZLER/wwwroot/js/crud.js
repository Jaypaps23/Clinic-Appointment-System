document.addEventListener("DOMContentLoaded", function () {

    const tableBody = document.getElementById("crudBody");
    const modal = document.querySelector(".modal");
    const form = document.querySelector(".crud-form");
    const searchBox = document.querySelector(".search-box");

    // Check if the page has the required CRUD elements
    if (!tableBody || !modal || !form) {
        return;
    }

    let editingRow = null;

    const modalTitle = modal.querySelector("h3");
    const fields = form.querySelectorAll("[name]");

    // Open modal
    function openModal(title) {
        modalTitle.textContent = title;
        modal.classList.add("show");
    }

    // Close modal
    function closeModal() {
        modal.classList.remove("show");
        form.reset();
        editingRow = null;
    }

    // Get the values entered in the form
    function getFormData() {
        const data = {};

        fields.forEach(function (field) {
            data[field.name] = field.value;
        });

        return data;
    }

    // Find a table cell using its data-f attribute
    function getCell(row, fieldName) {
        return Array.from(row.querySelectorAll("[data-f]"))
            .find(cell => cell.dataset.f === fieldName);
    }

    // Create a new table row
    function createRow(data) {
        const row = document.createElement("tr");

        fields.forEach(function (field) {
            const cell = document.createElement("td");

            cell.dataset.f = field.name;
            cell.textContent = data[field.name];

            row.appendChild(cell);
        });

        const actions = document.createElement("td");
        actions.className = "row-actions";

        const editButton = document.createElement("button");
        editButton.type = "button";
        editButton.className = "btn-edit";
        editButton.textContent = "Edit";

        const deleteButton = document.createElement("button");
        deleteButton.type = "button";
        deleteButton.className = "btn-delete";
        deleteButton.textContent = "Delete";

        actions.appendChild(editButton);
        actions.appendChild(deleteButton);

        row.appendChild(actions);

        return row;
    }

    // Update an existing table row
    function updateRow(row, data) {
        fields.forEach(function (field) {
            const cell = getCell(row, field.name);

            if (cell) {
                cell.textContent = data[field.name];
            }
        });
    }

    // Add button
    document.querySelectorAll("[data-open]").forEach(function (button) {
        button.addEventListener("click", function () {
            editingRow = null;
            form.reset();
            openModal("Add " + modal.dataset.title);
        });
    });

    // Cancel button
    modal.querySelectorAll("[data-close]").forEach(function (button) {
        button.addEventListener("click", closeModal);
    });

    // Edit and Delete buttons
    tableBody.addEventListener("click", function (event) {

        const row = event.target.closest("tr");

        if (!row) return;

        // Edit
        if (event.target.closest(".btn-edit")) {

            editingRow = row;
            form.reset();

            fields.forEach(function (field) {
                const cell = getCell(row, field.name);

                if (cell) {
                    field.value = cell.textContent.trim();
                }
            });

            openModal("Edit " + modal.dataset.title);
        }

        // Delete
        if (event.target.closest(".btn-delete")) {

            if (confirm("Are you sure you want to delete this record?")) {
                row.remove();
            }

        }

    });

    // Save button
    form.addEventListener("submit", function (event) {

        event.preventDefault();

        const data = getFormData();

        if (editingRow) {
            updateRow(editingRow, data);
        } else {
            const newRow = createRow(data);
            tableBody.appendChild(newRow);
        }

        closeModal();

    });

    // Search
    if (searchBox) {

        searchBox.addEventListener("input", function () {

            const searchValue = searchBox.value.toLowerCase();

            tableBody.querySelectorAll("tr").forEach(function (row) {

                const rowText = row.textContent.toLowerCase();

                row.style.display = rowText.includes(searchValue)
                    ? ""
                    : "none";

            });

        });

    }

});