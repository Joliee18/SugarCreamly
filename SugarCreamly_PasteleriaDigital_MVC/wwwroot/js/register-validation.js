(function(){
    var form = document.getElementById('registerForm');
    if(!form) return;
    var username = document.getElementById('username');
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

    username.addEventListener('blur', function(){
        var v = this.value.trim();
        if(!v){ showError(this,'El nombre es obligatorio.'); return; }
        if(v.length < 2){ showError(this,'Minimo 2 caracteres.'); return; }
        if(!/^[a-zA-Z\u00e1\u00e9\u00ed\u00f3\u00fa\u00c1\u00c9\u00cd\u00d3\u00da\u00f1\u00d1\s.\-]+$/.test(v)){ showError(this,'Solo letras, espacios, guiones y puntos.'); return; }
        clearError(this);
    });

    email.addEventListener('blur', function(){
        var v = this.value.trim();
        if(!v){ showError(this,'El correo es obligatorio.'); return; }
        if(!/^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$/.test(v)){ showError(this,'Formato invalido. Debe contener @ y un dominio valido.'); return; }
        clearError(this);
    });

    password.addEventListener('input', function(){
        var v = this.value;
        var u = document.getElementById('pw-upper');
        var l = document.getElementById('pw-lower');
        var d = document.getElementById('pw-digit');
        var s = document.getElementById('pw-special');
        if(u){ u.className = /[A-Z]/.test(v) ? 'text-green-500' : 'text-red-500'; u.textContent = (/[A-Z]/.test(v) ? '\u2713' : '\u2717') + ' Mayuscula'; }
        if(l){ l.className = /[a-z]/.test(v) ? 'text-green-500' : 'text-red-500'; l.textContent = (/[a-z]/.test(v) ? '\u2713' : '\u2717') + ' Minuscula'; }
        if(d){ d.className = /\d/.test(v) ? 'text-green-500' : 'text-red-500'; d.textContent = (/\d/.test(v) ? '\u2713' : '\u2717') + ' Numero'; }
        if(s){ s.className = /[^\da-zA-Z]/.test(v) ? 'text-green-500' : 'text-red-500'; s.textContent = (/[^\da-zA-Z]/.test(v) ? '\u2713' : '\u2717') + ' Caracter especial (!@#$...)'; }
    });

    password.addEventListener('blur', function(){
        var v = this.value;
        if(!v){ showError(this,'La contrasena es obligatoria.'); return; }
        if(v.length < 8){ showError(this,'Minimo 8 caracteres.'); return; }
        if(!/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/.test(v)){
            showError(this,'Debe contener mayuscula, minuscula, numero y caracter especial.'); return;
        }
        clearError(this);
    });

    form.addEventListener('submit', function(e){
        var valid = true;
        username.dispatchEvent(new Event('blur'));
        email.dispatchEvent(new Event('blur'));
        password.dispatchEvent(new Event('blur'));
        if(document.getElementById('usernameError').textContent) valid = false;
        if(document.getElementById('emailError').textContent) valid = false;
        if(document.getElementById('passwordError').textContent) valid = false;
        if(!valid) e.preventDefault();
    });
})();
