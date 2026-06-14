

// === Reopen modal if server-side validation failed
const ModalReopenManager = {
    init() {
        const hasValidationError = document.querySelector(".validation-summary-errors, .is-invalid");
        if (hasValidationError) {
            const modal = new bootstrap.Modal(document.getElementById("addProjectModal"));
            modal.show();
        }
    }
};

// === Live validation of project name
const ProjectNameValidator = {
    init() {
        const nameInput = document.querySelector('#addProjectModal input[name="Name"]');
        const createBtn = document.getElementById('create-project-btn');
        const warning = document.getElementById('name-exists-warning');

        if (nameInput && createBtn && warning) {
            nameInput.addEventListener('input', async function () {
                const name = nameInput.value.trim();

                if (name.length === 0) {
                    createBtn.disabled = true;
                    warning.classList.add('d-none');
                    return;
                }

                try {
                    const response = await fetch(`/Admin/CheckProjectName?name=${encodeURIComponent(name)}`);
                    const data = await response.json();

                    if (data.exists) {
                        createBtn.disabled = true;
                        warning.classList.remove('d-none');
                    } else {
                        createBtn.disabled = false;
                        warning.classList.add('d-none');
                    }
                } catch (error) {
                    console.error("Error checking project name:", error);
                    createBtn.disabled = true;
                    warning.classList.add('d-none');
                }
            });
        }
    }
};

