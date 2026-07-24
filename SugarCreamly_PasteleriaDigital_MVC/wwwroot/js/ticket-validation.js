(function(){
    var form = document.getElementById('ticketForm');
    if(!form) return;

    var fields = {
        BuyerName: { el: document.getElementById('BuyerName'), validate: function(v){
            if(!v) return 'El nombre es obligatorio.';
            if(v.length < 2) return 'Minimo 2 caracteres.';
            if(!/^[a-zA-Z\u00e1\u00e9\u00ed\u00f3\u00fa\u00c1\u00c9\u00cd\u00d3\u00da\u00f1\u00d1\s.\-]+$/.test(v)) return 'Solo letras, espacios, guiones y puntos.';
            return '';
        }},
        BuyerEmail: { el: document.getElementById('BuyerEmail'), validate: function(v){
            if(!v) return 'El correo es obligatorio.';
            if(!/^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$/.test(v)) return 'Formato invalido. Debe contener @ y un dominio valido.';
            return '';
        }},
        BuyerPhone: { el: document.getElementById('BuyerPhone'), validate: function(v){
            if(!v) return 'El telefono es obligatorio.';
            if(!/^\d{10}$/.test(v)) return 'Debe contener exactamente 10 digitos numericos.';
            return '';
        }},
        BuyerAddress: { el: document.getElementById('BuyerAddress'), validate: function(v){
            if(!v) return 'La direccion es obligatoria.';
            if(v.length < 5) return 'Minimo 5 caracteres.';
            return '';
        }}
    };

    function showError(name, msg) {
        var f = fields[name], err = document.getElementById(name + 'Error');
        if(err){ err.textContent = msg; err.classList.remove('hidden'); }
        f.el.classList.add('border-red-500');
    }
    function clearError(name) {
        var f = fields[name], err = document.getElementById(name + 'Error');
        if(err){ err.textContent = ''; err.classList.add('hidden'); }
        f.el.classList.remove('border-red-500');
    }

    Object.keys(fields).forEach(function(name){
        fields[name].el.addEventListener('blur', function(){
            var msg = fields[name].validate(this.value.trim());
            if(msg) showError(name, msg); else clearError(name);
        });
    });

    form.addEventListener('submit', function(e){
        var valid = true;
        Object.keys(fields).forEach(function(name){
            var msg = fields[name].validate(fields[name].el.value.trim());
            if(msg){ showError(name, msg); valid = false; } else clearError(name);
        });
        if(!valid) e.preventDefault();
    });
})();
