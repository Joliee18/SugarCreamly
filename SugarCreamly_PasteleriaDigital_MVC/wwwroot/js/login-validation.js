(function(){
    var form = document.getElementById('loginForm');
    if(!form) return;
    var email = document.getElementById('email');
    var password = document.getElementById('password');

    function showError(el, msg) {
        var err = document.getElementById(el.id + 'Error');
        if(err){ err.textContent = msg; err.classList.remove('hidden'); }
        el.classList.add('border-red-500');
        el.classList.remove('border-card-border-light','border-card-border-dark');
    }
    function clearError(el) {
        var err = document.getElementById(el.id + 'Error');
        if(err){ err.textContent = ''; err.classList.add('hidden'); }
        el.classList.remove('border-red-500');
        el.classList.add('border-card-border-light','border-card-border-dark');
    }

    email.addEventListener('blur', function(){
        var v = this.value.trim();
        if(!v){ showError(this,'El correo es obligatorio.'); return; }
        if(!/^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$/.test(v)){ showError(this,'Formato invalido. Debe contener @ y un dominio valido.'); return; }
        clearError(this);
    });

    password.addEventListener('blur', function(){
        var v = this.value;
        if(!v){ showError(this,'La contrasena es obligatoria.'); return; }
        clearError(this);
    });

    form.addEventListener('submit', function(e){
        var valid = true;
        email.dispatchEvent(new Event('blur'));
        password.dispatchEvent(new Event('blur'));
        if(document.getElementById('emailError').textContent) valid = false;
        if(document.getElementById('passwordError').textContent) valid = false;
        if(!valid) e.preventDefault();
    });
})();
