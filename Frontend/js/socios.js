var viendoVencidos = false;

async function cargarSocios()
{
    var cuerpoTabla = document.getElementById("tabla-socios");
    var estadoTabla = document.getElementById("estado-tabla");
    var botonActualizar = document.getElementById("boton-actualizar");
    var botonVencidos = document.getElementById("boton-vencidos");
    var botonTodos = document.getElementById("boton-todos");

    try
    {
        botonActualizar.disabled = true;
        botonVencidos.disabled = true;
        mostrarMensaje("", false);
        cuerpoTabla.textContent = "";
        estadoTabla.textContent = "Cargando socios...";
        estadoTabla.hidden = false;

        var url = API_URL + "/Socio";

        if (viendoVencidos)
        {
            url = API_URL + "/Socio/vencidos";
        }

        var respuesta = await fetch(url);

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            estadoTabla.textContent = "No se pudieron cargar los socios.";
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var socios = await respuesta.json();

        botonVencidos.hidden = viendoVencidos;
        botonTodos.hidden = viendoVencidos === false;

        if (socios.length === 0)
        {
            if (viendoVencidos)
            {
                estadoTabla.textContent = "No hay socios vencidos.";
            }
            else
            {
                estadoTabla.textContent = "Todavía no hay socios registrados. Creá el primero con el formulario.";
            }

            return true;
        }

        for (var socio of socios)
        {
            var fila = document.createElement("tr");
            var celdaNumero = crearCelda(socio.numeroSocio);
            var celdaNombre = crearCelda(socio.nombreCompleto);
            var celdaEmail = crearCelda(socio.email);
            var celdaTelefono = crearCelda(socio.telefono);
            var celdaVencimiento = crearCelda(formatearFecha(socio.fechaVencimiento));
            var celdaSituacion = document.createElement("td");
            var celdaAcciones = document.createElement("td");
            var acciones = document.createElement("div");
            var botonEditar = crearBoton("Editar", "boton-secundario");
            var botonRenovar = crearBoton("Renovar", "boton-advertencia");
            var botonEliminar = crearBoton("Eliminar", "boton-eliminar");
            var nombreCompleto = nombreCompletoSocio(socio);

            if (socio.alDia)
            {
                celdaSituacion.appendChild(crearEstado("Al día", true));
            }
            else
            {
                var estadoVencido = crearEstado("Vencido", false);
                estadoVencido.className = "estado estado-alerta";
                celdaSituacion.appendChild(estadoVencido);
            }

            acciones.className = "acciones-tabla";
            botonEditar.setAttribute("aria-label", "Editar " + nombreCompleto);
            botonEditar.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                editarSocio(id);
            });
            botonEditar.dataset.id = socio.id;

            botonRenovar.setAttribute("aria-label", "Renovar " + nombreCompleto);
            botonRenovar.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                var nombre = evento.currentTarget.dataset.nombre;
                iniciarRenovacion(id, nombre);
            });
            botonRenovar.dataset.id = socio.id;
            botonRenovar.dataset.nombre = nombreCompleto;

            botonEliminar.setAttribute("aria-label", "Eliminar " + nombreCompleto);
            botonEliminar.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                eliminarSocio(id);
            });
            botonEliminar.dataset.id = socio.id;

            acciones.appendChild(botonEditar);
            acciones.appendChild(botonRenovar);
            acciones.appendChild(botonEliminar);
            celdaAcciones.appendChild(acciones);

            fila.appendChild(celdaNumero);
            fila.appendChild(celdaNombre);
            fila.appendChild(celdaEmail);
            fila.appendChild(celdaTelefono);
            fila.appendChild(celdaVencimiento);
            fila.appendChild(celdaSituacion);
            fila.appendChild(celdaAcciones);
            cuerpoTabla.appendChild(fila);
        }

        estadoTabla.hidden = true;
        return true;
    }
    catch (error)
    {
        estadoTabla.textContent = "No se pudieron cargar los socios.";
        estadoTabla.hidden = false;
        mostrarMensaje("No se pudo conectar con la API. Verificá que esté iniciada y que permita el acceso desde este frontend.", true);
        return false;
    }
    finally
    {
        botonActualizar.disabled = false;
        botonVencidos.disabled = false;
    }
}

async function guardarSocio(evento)
{
    evento.preventDefault();
    var botonGuardar = document.getElementById("boton-guardar");

    try
    {
        var id = document.getElementById("id-socio").value;
        var numeroSocio = document.getElementById("numero-socio").value.trim();
        var nombre = document.getElementById("nombre").value.trim();
        var apellido = document.getElementById("apellido").value.trim();
        var email = document.getElementById("email").value.trim();
        var telefono = document.getElementById("telefono").value.trim();
        var fechaVencimiento = document.getElementById("fecha-vencimiento").value;

        if (id === "")
        {
            if (numeroSocio === "")
            {
                mostrarMensaje("El número de socio es obligatorio.", true);
                document.getElementById("numero-socio").focus();
                return;
            }

            if (numeroSocio.length > 30)
            {
                mostrarMensaje("El número de socio no puede superar los 30 caracteres.", true);
                document.getElementById("numero-socio").focus();
                return;
            }
        }

        if (nombre === "")
        {
            mostrarMensaje("El nombre del socio es obligatorio.", true);
            document.getElementById("nombre").focus();
            return;
        }

        if (nombre.length > 80)
        {
            mostrarMensaje("El nombre del socio no puede superar los 80 caracteres.", true);
            document.getElementById("nombre").focus();
            return;
        }

        if (apellido === "")
        {
            mostrarMensaje("El apellido del socio es obligatorio.", true);
            document.getElementById("apellido").focus();
            return;
        }

        if (apellido.length > 80)
        {
            mostrarMensaje("El apellido del socio no puede superar los 80 caracteres.", true);
            document.getElementById("apellido").focus();
            return;
        }

        if (email === "")
        {
            mostrarMensaje("El email del socio es obligatorio.", true);
            document.getElementById("email").focus();
            return;
        }

        if (emailValido(email) === false)
        {
            mostrarMensaje("El email debe tener el formato nombre@dominio.com.", true);
            document.getElementById("email").focus();
            return;
        }

        if (telefono === "")
        {
            mostrarMensaje("El teléfono del socio es obligatorio.", true);
            document.getElementById("telefono").focus();
            return;
        }

        var socio =
        {
            nombre: nombre,
            apellido: apellido,
            email: email,
            telefono: telefono
        };

        var url = API_URL + "/Socio";
        var metodo = "POST";

        if (id !== "")
        {
            url = url + "/" + id;
            metodo = "PUT";
        }
        else
        {
            if (fechaVencimiento === "")
            {
                mostrarMensaje("La fecha de vencimiento es obligatoria.", true);
                document.getElementById("fecha-vencimiento").focus();
                return;
            }

            if (fechaEsValida(fechaVencimiento) === false)
            {
                mostrarMensaje("La fecha de vencimiento no es válida.", true);
                document.getElementById("fecha-vencimiento").focus();
                return;
            }

            socio.numeroSocio = numeroSocio;
            socio.fechaVencimiento = fechaVencimiento;
        }

        botonGuardar.disabled = true;
        var respuesta = await fetch(url,
        {
            method: metodo,
            headers:
            {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(socio)
        });

        var textoRespuesta = await leerRespuestaTexto(respuesta);

        if (respuesta.ok === false)
        {
            mostrarMensaje(textoRespuesta, true);
            return;
        }

        limpiarFormulario();
        var listadoActualizado = await cargarSocios();
        mostrarMensaje("Socio guardado correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("El socio se guardó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo guardar el socio. Verificá la conexión con la API antes de volver a intentar.", true);
    }
    finally
    {
        botonGuardar.disabled = false;
    }
}

async function editarSocio(id)
{
    try
    {
        var url = API_URL + "/Socio/" + id;
        var respuesta = await fetch(url);

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return;
        }

        var socio = await respuesta.json();
        document.getElementById("id-socio").value = socio.id;
        document.getElementById("numero-socio").value = socio.numeroSocio;
        document.getElementById("numero-socio").disabled = true;
        document.getElementById("nombre").value = socio.nombre;
        document.getElementById("apellido").value = socio.apellido;
        document.getElementById("email").value = socio.email;
        document.getElementById("telefono").value = socio.telefono;
        document.getElementById("fecha-vencimiento").value = aInputFecha(socio.fechaVencimiento);
        document.getElementById("grupo-vencimiento").hidden = true;
        document.getElementById("titulo-formulario").textContent = "Editar socio";
        document.getElementById("boton-guardar").textContent = "Guardar cambios";
        document.getElementById("boton-cancelar").hidden = false;
        mostrarMensaje("", false);
        document.getElementById("nombre").focus();
    }
    catch (error)
    {
        mostrarMensaje("No se pudo cargar el socio para editar. Verificá la conexión con la API.", true);
    }
}

function iniciarRenovacion(id, nombre)
{
    document.getElementById("id-renovacion").value = id;
    document.getElementById("titulo-renovacion").textContent = "Renovar membresía de " + nombre;
    document.getElementById("nueva-fecha").value = fechaSugerida();
    document.getElementById("panel-renovacion").hidden = false;
    mostrarMensaje("", false);
    document.getElementById("nueva-fecha").focus();
    document.getElementById("panel-renovacion").scrollIntoView(
    {
        behavior: "smooth",
        block: "start"
    });
}

async function guardarRenovacion(evento)
{
    evento.preventDefault();
    var botonRenovar = document.getElementById("boton-renovar");

    try
    {
        var id = document.getElementById("id-renovacion").value;
        var nuevaFecha = document.getElementById("nueva-fecha").value;

        if (nuevaFecha === "")
        {
            mostrarMensaje("La nueva fecha de vencimiento es obligatoria.", true);
            document.getElementById("nueva-fecha").focus();
            return;
        }

        if (fechaEsValida(nuevaFecha) === false)
        {
            mostrarMensaje("La nueva fecha de vencimiento no es válida.", true);
            document.getElementById("nueva-fecha").focus();
            return;
        }

        botonRenovar.disabled = true;
        var url = API_URL + "/Socio/" + id + "/renovar";
        var respuesta = await fetch(url,
        {
            method: "POST",
            headers:
            {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(
            {
                nuevaFechaVencimiento: nuevaFecha
            })
        });

        var textoRespuesta = await leerRespuestaTexto(respuesta);

        if (respuesta.ok === false)
        {
            mostrarMensaje(textoRespuesta, true);
            return;
        }

        cancelarRenovacion();
        var listadoActualizado = await cargarSocios();
        mostrarMensaje("Membresía renovada correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("La membresía se renovó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo renovar la membresía. Verificá la conexión con la API antes de volver a intentar.", true);
    }
    finally
    {
        botonRenovar.disabled = false;
    }
}

function cancelarRenovacion()
{
    document.getElementById("formulario-renovacion").reset();
    document.getElementById("id-renovacion").value = "";
    document.getElementById("panel-renovacion").hidden = true;
}

async function eliminarSocio(id)
{
    try
    {
        var confirmado = confirm("¿Querés eliminar este socio?");

        if (confirmado === false)
        {
            return;
        }

        var url = API_URL + "/Socio/" + id;
        var respuesta = await fetch(url,
        {
            method: "DELETE"
        });

        var textoRespuesta = await leerRespuestaTexto(respuesta);

        if (respuesta.ok === false)
        {
            mostrarMensaje(textoRespuesta, true);
            return;
        }

        var idEdicion = document.getElementById("id-socio").value;

        if (idEdicion === String(id))
        {
            limpiarFormulario();
        }

        var listadoActualizado = await cargarSocios();
        mostrarMensaje("Socio eliminado correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("El socio se eliminó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo eliminar el socio. Verificá la conexión con la API antes de volver a intentar.", true);
    }
}

function limpiarFormulario()
{
    document.getElementById("formulario-socio").reset();
    document.getElementById("id-socio").value = "";
    document.getElementById("numero-socio").disabled = false;
    document.getElementById("grupo-vencimiento").hidden = false;
    document.getElementById("titulo-formulario").textContent = "Nuevo socio";
    document.getElementById("boton-guardar").textContent = "Crear socio";
    document.getElementById("boton-cancelar").hidden = true;
    mostrarMensaje("", false);
}

function nombreCompletoSocio(socio)
{
    var completo = socio.nombreCompleto;

    if (!completo)
    {
        completo = nombreCompleto(socio);
    }

    return completo;
}

function emailValido(email)
{
    var posicionArroba = email.indexOf("@");

    if (posicionArroba <= 0)
    {
        return false;
    }

    if (email.indexOf("@", posicionArroba + 1) !== -1)
    {
        return false;
    }

    var posicionPunto = email.indexOf(".", posicionArroba + 1);
    return posicionPunto > posicionArroba + 1 && posicionPunto < email.length - 1;
}

function fechaSugerida()
{
    var fecha = new Date();
    fecha.setDate(fecha.getDate() + 365);
    var texto = fecha.getFullYear() + "-" + dosDigitos(fecha.getMonth() + 1) + "-" + dosDigitos(fecha.getDate());
    return texto;
}

document.getElementById("formulario-socio").addEventListener("submit", guardarSocio);
document.getElementById("boton-cancelar").addEventListener("click", limpiarFormulario);
document.getElementById("boton-actualizar").addEventListener("click", cargarSocios);
document.getElementById("formulario-renovacion").addEventListener("submit", guardarRenovacion);
document.getElementById("boton-cancelar-renovacion").addEventListener("click", cancelarRenovacion);

document.getElementById("boton-vencidos").addEventListener("click", function ()
{
    viendoVencidos = true;
    cargarSocios();
});

document.getElementById("boton-todos").addEventListener("click", function ()
{
    viendoVencidos = false;
    cargarSocios();
});

cargarSocios();
