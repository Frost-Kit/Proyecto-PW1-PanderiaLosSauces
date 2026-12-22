// Lógica dinámica de filas de DetalleCompra dentro del modal AJAX (#modalFormulario).
// Se apoya en delegación de eventos + MutationObserver para convivir con wwwroot/js/crud.js sin modificarlo.
(() => {
    const modal = document.getElementById('modalFormulario');
    if (!modal) return;

    const recalcularTotales = () => {
        const tbody = modal.querySelector('#tablaDetalles tbody');
        const totalEl = modal.querySelector('#totalGeneral');
        if (!tbody || !totalEl) return;

        let total = 0;
        tbody.querySelectorAll('.fila-detalle').forEach(fila => {
            const cantidad = parseFloat(fila.querySelector('.cantidad-input')?.value) || 0;
            const costo = parseFloat(fila.querySelector('.costo-input')?.value) || 0;
            const subtotal = cantidad * costo;
            const celda = fila.querySelector('.subtotal-celda');
            if (celda) celda.textContent = subtotal.toFixed(2);
            total += subtotal;
        });

        totalEl.textContent = total.toFixed(2);
    };

    const refrescarValidacion = () => {
        const form = modal.querySelector('#formCompra');
        if (!form || !window.jQuery?.validator?.unobtrusive) return;

        const $form = window.jQuery(form);
        $form.removeData('validator').removeData('unobtrusiveValidation');
        window.jQuery.validator.unobtrusive.parse($form);
    };

    const reindexarFilas = () => {
        const tbody = modal.querySelector('#tablaDetalles tbody');
        if (!tbody) return;

        tbody.querySelectorAll('.fila-detalle').forEach((fila, index) => {
            const idInput = fila.querySelector('.detalle-id-input');
            const select = fila.querySelector('.insumo-select');
            const cantidad = fila.querySelector('.cantidad-input');
            const costo = fila.querySelector('.costo-input');
            const spans = fila.querySelectorAll('span[data-valmsg-for]');

            if (idInput) {
                idInput.name = `Detalles[${index}].Id`;
                idInput.id = `Detalles_${index}__Id`;
            }

            if (select) {
                select.name = `Detalles[${index}].InsumoId`;
                select.id = `Detalles_${index}__InsumoId`;
            }

            if (cantidad) {
                cantidad.name = `Detalles[${index}].Cantidad`;
                cantidad.id = `Detalles_${index}__Cantidad`;
            }

            if (costo) {
                costo.name = `Detalles[${index}].CostoUnitario`;
                costo.id = `Detalles_${index}__CostoUnitario`;
            }

            if (spans.length === 3) {
                spans[0].setAttribute('data-valmsg-for', `Detalles[${index}].InsumoId`);
                spans[1].setAttribute('data-valmsg-for', `Detalles[${index}].Cantidad`);
                spans[2].setAttribute('data-valmsg-for', `Detalles[${index}].CostoUnitario`);
            }
        });

        refrescarValidacion();
    };

    modal.addEventListener('click', e => {
        const btnAgregar = e.target.closest('[data-compra-agregar]');
        if (btnAgregar) {
            const tbody = modal.querySelector('#tablaDetalles tbody');
            const plantilla = modal.querySelector('#plantillaOpcionesInsumos');
            if (!tbody || !plantilla) return;

            const index = tbody.querySelectorAll('.fila-detalle').length;
            const tr = document.createElement('tr');
            tr.className = 'fila-detalle';
            tr.innerHTML = `
                <td>
                    <input type="hidden" name="Detalles[${index}].Id" id="Detalles_${index}__Id" value="0" class="detalle-id-input" />
                    <select name="Detalles[${index}].InsumoId" id="Detalles_${index}__InsumoId" class="form-select insumo-select"
                            data-val="true" data-val-required="Selecciona un insumo."
                            data-val-range="Selecciona un insumo válido." data-val-range-min="1" data-val-range-max="2147483647">
                        ${plantilla.innerHTML}
                    </select>
                    <span class="d-block field-validation-valid" data-valmsg-for="Detalles[${index}].InsumoId" data-valmsg-replace="true"></span>
                </td>
                <td>
                    <input name="Detalles[${index}].Cantidad" id="Detalles_${index}__Cantidad" type="number" step="0.01" min="0.01" value="1"
                           inputmode="decimal" class="form-control cantidad-input"
                           data-val="true" data-val-required="Ingresa la cantidad."
                           data-val-range="La cantidad debe ser mayor a 0." data-val-range-min="0.01" data-val-range-max="999999.99" />
                    <span class="d-block field-validation-valid" data-valmsg-for="Detalles[${index}].Cantidad" data-valmsg-replace="true"></span>
                </td>
                <td>
                    <input name="Detalles[${index}].CostoUnitario" id="Detalles_${index}__CostoUnitario" type="number" step="0.01" min="0.01"
                           inputmode="decimal" class="form-control costo-input" placeholder="0.00"
                           data-val="true" data-val-required="Ingresa el costo unitario."
                           data-val-range="El costo debe ser mayor a 0." data-val-range-min="0.01" data-val-range-max="99999999.99" />
                    <span class="d-block field-validation-valid" data-valmsg-for="Detalles[${index}].CostoUnitario" data-valmsg-replace="true"></span>
                </td>
                <td class="text-end fw-semibold subtotal-celda">0.00</td>
                <td class="text-center">
                    <button type="button" class="btn btn-sm btn-soft-danger btn-icon" data-compra-eliminar
                            aria-label="Eliminar fila" title="Eliminar fila">
                        <i class="bi bi-trash3" aria-hidden="true"></i>
                    </button>
                </td>
            `;
            tbody.appendChild(tr);
            reindexarFilas();
            recalcularTotales();
            tr.querySelector('.insumo-select')?.focus();
            return;
        }

        const btnEliminar = e.target.closest('[data-compra-eliminar]');
        if (btnEliminar) {
            const tbody = modal.querySelector('#tablaDetalles tbody');
            if (tbody && tbody.querySelectorAll('.fila-detalle').length > 1) {
                btnEliminar.closest('tr')?.remove();
                reindexarFilas();
                recalcularTotales();
            }
        }
    });

    modal.addEventListener('input', e => {
        if (e.target.closest('#tablaDetalles')) {
            recalcularTotales();
        }
    });

    const contenido = modal.querySelector('.modal-content');
    if (contenido) {
        new MutationObserver(() => {
            if (modal.querySelector('#formCompra')) {
                recalcularTotales();
            }
        }).observe(contenido, { childList: true });
    }
})();
