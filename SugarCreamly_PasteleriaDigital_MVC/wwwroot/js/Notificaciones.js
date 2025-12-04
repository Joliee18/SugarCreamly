document.addEventListener('DOMContentLoaded', function () {
    const destinoInput = document.getElementById('destinoInput');
    const tituloTextarea = document.getElementById('tituloTextarea');
    const mensajeTextarea = document.getElementById('mensajeTextarea');
    const templateButtons = document.querySelectorAll('.template-btn');
    const form = document.querySelector('form');

    templateButtons.forEach(button => {
        button.addEventListener('click', function () {
            const titulo = this.getAttribute('data-titulo');
            let mensaje = this.getAttribute('data-mensaje');
            mensaje = mensaje.replace(/&#10;/g, '\n');

            tituloTextarea.value = titulo;
            mensajeTextarea.value = mensaje;

            mensajeTextarea.scrollIntoView({ behavior: 'smooth', block: 'center' });
            mensajeTextarea.focus();
        });
    });

    form.addEventListener('submit', function (e) {
        if (!destinoInput.value.trim()) {
            e.preventDefault();
            alert('Por favor, ingresa un correo electrónico destino.');
            destinoInput.focus();
            return;
        }

        if (!tituloTextarea.value.trim()) {
            e.preventDefault();
            alert('Por favor, escribe un título para la notificación.');
            tituloTextarea.focus();
            return;
        }

        if (!mensajeTextarea.value.trim()) {
            e.preventDefault();
            alert('Por favor, escribe el contenido de la notificación.');
            mensajeTextarea.focus();
            return;
        }

        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailPattern.test(destinoInput.value.trim())) {
            e.preventDefault();
            alert('Por favor, ingresa una dirección de correo electrónico válida.');
            destinoInput.focus();
            return;
        }

        const submitButton = form.querySelector('button[type="submit"]');
        const originalText = submitButton.innerHTML;
        submitButton.innerHTML = '<span class="material-symbols-outlined">schedule</span> Enviando...';
        submitButton.disabled = true;

        setTimeout(() => {
            submitButton.innerHTML = originalText;
            submitButton.disabled = false;
        }, 5000);
    });

    destinoInput.focus();
});
