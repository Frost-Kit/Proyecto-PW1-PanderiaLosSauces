// Comportamiento común de las pantallas CRUD con modales (Productos, Proveedores, Compras...).
//
//   <div class="modal" data-form-url="...">      carga el formulario por AJAX en su .modal-content y lo envía por AJAX
//   [data-fill="campo"] dentro de un modal       se rellena con el data-campo del botón que abrió el modal
//   <form data-filtro> + [data-buscar]           filtro en vivo; [data-listado] y [data-sin-resultados] se alternan
//   [autofocus] dentro de un modal               recibe el foco al abrirse (Bootstrap ignora el atributo)
(() => {
    const normalizar = s => s.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase(); // "Azúcar" == "azucar"

    const spinner = '<div class="modal-body text-center py-5"><div class="spinner-border text-primary" role="status"></div></div>';
    const falloCarga = '<div class="modal-body text-center py-4"><p class="text-danger">No se pudo cargar el formulario.</p>' +
        '<button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cerrar</button></div>';
    const falloGuardar = '<div class="alert alert-danger">No se pudo guardar. Inténtalo nuevamente.</div>';

    const pintar = (contenido, html) => {
        contenido.innerHTML = html;
        const form = contenido.querySelector('form');
        window.jQuery?.validator?.unobtrusive.parse(form);

        const tipoLote = form?.querySelector('[data-lote-tipo]');
        if (tipoLote) {
            const insumo = form.querySelector('[data-lote-insumo]');
            const detalle = form.querySelector('[data-lote-detalle]');
            const filtrarDetallesCompra = limpiar => {
                if (!insumo || !detalle) return;
                const insumoId = insumo.value;
                [...detalle.options].forEach(opcion => {
                    if (!opcion.dataset.insumoId) return;
                    const corresponde = opcion.dataset.insumoId === insumoId;
                    opcion.hidden = !corresponde;
                    opcion.disabled = !corresponde;
                    if (limpiar && !corresponde && opcion.selected) detalle.value = '';
                });
            };
            const actualizarRelacion = limpiar => {
                form.querySelectorAll('[data-lote-relacion]').forEach(grupo => {
                    const activo = grupo.dataset.loteRelacion === tipoLote.value;
                    grupo.hidden = !activo;
                    grupo.querySelectorAll('select').forEach(selector => {
                        selector.disabled = !activo;
                        if (limpiar && !activo) selector.value = '';
                    });
                });
                filtrarDetallesCompra(limpiar);
            };
            tipoLote.addEventListener('change', () => actualizarRelacion(true));
            insumo?.addEventListener('change', () => filtrarDetallesCompra(true));
            actualizarRelacion(false);
        }
    };

    // ----- Abrir modal: rellenar campos y/o cargar el formulario -----
    document.addEventListener('show.bs.modal', async e => {
        const modal = e.target, origen = e.relatedTarget;

        modal.querySelectorAll('[data-fill]').forEach(el => {
            const valor = origen?.dataset[el.dataset.fill] ?? '';
            if ('value' in el) el.value = valor; else el.textContent = valor;
        });

        if (!modal.dataset.formUrl) return;

        const contenido = modal.querySelector('.modal-content');
        const id = origen?.dataset.id;
        contenido.innerHTML = spinner;

        try {
            const r = await fetch(id ? `${modal.dataset.formUrl}?id=${encodeURIComponent(id)}` : modal.dataset.formUrl);
            if (r.redirected) return void (location.href = r.url); // sesión vencida
            if (!r.ok) throw new Error(r.status);
            pintar(contenido, await r.text());
        } catch {
            contenido.innerHTML = falloCarga;
        }
    });

    document.addEventListener('shown.bs.modal', e => e.target.querySelector('[autofocus]')?.focus());

    // ----- Enviar el formulario del modal -----
    // (si hay errores de validación en el cliente, jquery-validate detiene el evento antes de llegar aquí)
    document.addEventListener('submit', async e => {
        const form = e.target, modal = form.closest('[data-form-url]');
        if (!modal) return;

        e.preventDefault();
        const boton = form.querySelector('[type="submit"]');
        boton.disabled = true;

        try {
            const r = await fetch(form.action, { method: 'POST', body: new FormData(form) });
            if (r.redirected) return void (location.href = r.url);
            if (r.ok) return location.reload(); // el mensaje de éxito llega por TempData
            if (r.status === 422) return pintar(modal.querySelector('.modal-content'), await r.text());
            throw new Error(r.status);
        } catch {
            boton.disabled = false;
            form.querySelector('.modal-body').insertAdjacentHTML('afterbegin', falloGuardar);
        }
    });

    // ----- Filtro en vivo -----
    const filtro = document.querySelector('form[data-filtro]');
    if (!filtro) return;

    const input = filtro.querySelector('input');
    const filas = document.querySelectorAll('[data-buscar]');
    const listado = document.querySelector('[data-listado]');
    const sinResultados = document.querySelector('[data-sin-resultados]');

    const filtrar = () => {
        const texto = normalizar(input.value.trim());
        let visibles = 0;
        filas.forEach(fila => {
            fila.hidden = !normalizar(fila.dataset.buscar).includes(texto);
            visibles += !fila.hidden;
        });
        listado?.toggleAttribute('hidden', !visibles);
        sinResultados?.toggleAttribute('hidden', visibles > 0);
    };

    // 'reset' se dispara antes de vaciar el campo, por eso el setTimeout
    ['input', 'reset'].forEach(ev => filtro.addEventListener(ev, () => setTimeout(filtrar)));
    filtro.addEventListener('submit', e => e.preventDefault());
})();
