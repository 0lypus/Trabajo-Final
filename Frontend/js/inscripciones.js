async function cargarSocios()
{
    var selectSocio = document.getElementById("socio");
    var selectFiltro = document.getElementById("filtro-socio");
    var valorActual = selectSocio.value;
    var filtroActual = selectFiltro.value;

    try
    {
        var respuesta = await fetch(API_URL + "/Socio");

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var socios = await respuesta.json();
        var opciones = [];

        for (var socio of socios)
        {
            var opcion =
            {
                valor: socio.id,
                texto: nombreCompleto(socio) + " (" + socio.numeroSocio + ")"
            };
            opciones.push(opcion);
        }

        llenarSelect("socio", opciones, "Seleccioná un socio", valorActual);

        selectFiltro.textContent = "";
        var opcionTodos = document.createElement("option");
        opcionTodos.value = "";
        opcionTodos.textContent = "Todos los socios";
        selectFiltro.appendChild(opcionTodos);

        for (var opcionSocio of opciones)
        {
            var elemento = document.createElement("option");
            elemento.value = opcionSocio.valor;
            elemento.textContent = opcionSocio.texto;
            selectFiltro.appendChild(elemento);
        }

        if (filtroActual !== "")
        {
            selectFiltro.value = filtroActual;
        }

        return true;
    }
    catch (error)
    {
        mostrarMensaje("No se pudieron cargar los socios. Verificá la conexión con la API.", true);
        return false;
    }
}

async function cargarClases()
{
    var selectClase = document.getElementById("clase");
    var valorActual = selectClase.value;

    try
    {
        var respuesta = await fetch(API_URL + "/Clase");

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var clases = await respuesta.json();
        var opciones = [];

        for (var clase of clases)
        {
            var opcion =
            {
                valor: clase.id,
                texto: clase.nombre + " — " + formatearFechaHora(clase.fechaHora) +
                    " (" + clase.cuposDisponibles + " cupos libres)"
            };
            opciones.push(opcion);
        }

        llenarSelect("clase", opciones, "Seleccioná una clase", valorActual);
        return true;
    }
    catch (error)
    {
        mostrarMensaje("No se pudieron cargar las clases. Verificá la conexión con la API.", true);
        return false;
    }
}

async function cargarInscripciones()
{
    var cuerpoTabla = document.getElementById("tabla-inscripciones");
    var estadoTabla = document.getElementById("estado-tabla");
    var botonActualizar = document.getElementById("boton-actualizar");

    try
    {
        botonActualizar.disabled = true;
        mostrarMensaje("", false);
        cuerpoTabla.textContent = "";
        estadoTabla.textContent = "Cargando inscripciones...";
        estadoTabla.hidden = false;

        var socioId = document.getElementById("filtro-socio").value;
        var url = API_URL + "/Inscripcion";

        if (socioId !== "")
        {
            url = url + "?socioId=" + socioId;
        }

        var respuesta = await fetch(url);

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            estadoTabla.textContent = "No se pudieron cargar las inscripciones.";
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var inscripciones = await respuesta.json();

        if (inscripciones.length === 0)
        {
            estadoTabla.textContent = "No hay inscripciones para el filtro seleccionado. Creá una con el formulario.";
            return true;
        }

        for (var inscripcion of inscripciones)
        {
            var fila = document.createElement("tr");
            var celdaSocio = crearCelda(inscripcion.socioNombre);
            var celdaClase = crearCelda(inscripcion.claseNombre);
            var celdaFecha = crearCelda(formatearFechaHora(inscripcion.fechaInscripcion));
            var celdaEstado = document.createElement("td");
            var celdaAcciones = document.createElement("td");
            var acciones = document.createElement("div");
            var botonEstado = crearBoton("Editar", "boton-secundario");
            var botonEliminar = crearBoton("Eliminar", "boton-eliminar");

            if (inscripcion.estadoId === 0)
            {
                celdaEstado.appendChild(crearEstado(inscripcion.estado, true));
            }
            else
            {
                var estadoCancelado = crearEstado(inscripcion.estado, false);
                estadoCancelado.className = "estado estado-alerta";
                celdaEstado.appendChild(estadoCancelado);
            }

            acciones.className = "acciones-tabla";
            botonEstado.setAttribute("aria-label", "Cambiar estado de la inscripción de " + inscripcion.socioNombre);
            botonEstado.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                editarInscripcion(id);
            });
            botonEstado.dataset.id = inscripcion.id;

            botonEliminar.setAttribute("aria-label", "Eliminar la inscripción de " + inscripcion.socioNombre);
            botonEliminar.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                eliminarInscripcion(id);
            });
            botonEliminar.dataset.id = inscripcion.id;

            acciones.appendChild(botonEstado);
            acciones.appendChild(botonEliminar);
            celdaAcciones.appendChild(acciones);

            fila.appendChild(celdaSocio);
            fila.appendChild(celdaClase);
            fila.appendChild(celdaFecha);
            fila.appendChild(celdaEstado);
            fila.appendChild(celdaAcciones);
            cuerpoTabla.appendChild(fila);
        }

        estadoTabla.hidden = true;
        return true;
    }
    catch (error)
    {
        estadoTabla.textContent = "No se pudieron cargar las inscripciones.";
        estadoTabla.hidden = false;
        mostrarMensaje("No se pudo conectar con la API. Verificá que esté iniciada y que permita el acceso desde este frontend.", true);
        return false;
    }
    finally
    {
        botonActualizar.disabled = false;
    }
}

async function guardarInscripcion(evento)
{
    evento.preventDefault();
    var botonGuardar = document.getElementById("boton-guardar");

    try
    {
        var id = document.getElementById("id-inscripcion").value;
        var socioId = document.getElementById("socio").value;
        var claseId = document.getElementById("clase").value;
        var estado = document.getElementById("estado").value;
        var inscripcion = null;
        var url = API_URL + "/Inscripcion";
        var metodo = "POST";

        if (id !== "")
        {
            inscripcion =
            {
                estado: Number(estado)
            };
            url = url + "/" + id;
            metodo = "PUT";
        }
        else
        {
            if (socioId === "")
            {
                mostrarMensaje("Debe seleccionar un socio.", true);
                document.getElementById("socio").focus();
                return;
            }

            if (claseId === "")
            {
                mostrarMensaje("Debe seleccionar una clase.", true);
                document.getElementById("clase").focus();
                return;
            }

            inscripcion =
            {
                socioId: Number(socioId),
                claseId: Number(claseId)
            };
        }

        botonGuardar.disabled = true;
        var respuesta = await fetch(url,
        {
            method: metodo,
            headers:
            {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(inscripcion)
        });

        var textoRespuesta = await leerRespuestaTexto(respuesta);

        if (respuesta.ok === false)
        {
            mostrarMensaje(textoRespuesta, true);
            return;
        }

        limpiarFormulario();
        var listadoActualizado = await cargarInscripciones();
        await cargarClases();
        mostrarMensaje("Inscripción guardada correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("La inscripción se guardó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo guardar la inscripción. Verificá la conexión con la API antes de volver a intentar.", true);
    }
    finally
    {
        botonGuardar.disabled = false;
    }
}

async function editarInscripcion(id)
{
    try
    {
        var url = API_URL + "/Inscripcion/" + id;
        var respuesta = await fetch(url);

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return;
        }

        var inscripcion = await respuesta.json();
        document.getElementById("id-inscripcion").value = inscripcion.id;
        document.getElementById("socio").value = String(inscripcion.socioId);
        document.getElementById("socio").disabled = true;
        document.getElementById("clase").value = String(inscripcion.claseId);
        document.getElementById("clase").disabled = true;
        document.getElementById("estado").value = String(inscripcion.estadoId);
        document.getElementById("grupo-estado").hidden = false;
        document.getElementById("titulo-formulario").textContent = "Editar inscripción";
        document.getElementById("boton-guardar").textContent = "Guardar cambios";
        document.getElementById("boton-cancelar").hidden = false;
        mostrarMensaje("", false);
        document.getElementById("estado").focus();
        document.getElementById("titulo-formulario").scrollIntoView(
        {
            behavior: "smooth",
            block: "start"
        });
    }
    catch (error)
    {
        mostrarMensaje("No se pudo cargar la inscripción para editar. Verificá la conexión con la API.", true);
    }
}

async function eliminarInscripcion(id)
{
    try
    {
        var confirmado = confirm("¿Querés eliminar esta inscripción?");

        if (confirmado === false)
        {
            return;
        }

        var url = API_URL + "/Inscripcion/" + id;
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

        var idEdicion = document.getElementById("id-inscripcion").value;

        if (idEdicion === String(id))
        {
            limpiarFormulario();
        }

        var listadoActualizado = await cargarInscripciones();
        await cargarClases();
        mostrarMensaje("Inscripción eliminada correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("La inscripción se eliminó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo eliminar la inscripción. Verificá la conexión con la API antes de volver a intentar.", true);
    }
}

function limpiarFormulario()
{
    document.getElementById("formulario-inscripcion").reset();
    document.getElementById("id-inscripcion").value = "";
    document.getElementById("socio").disabled = false;
    document.getElementById("clase").disabled = false;
    document.getElementById("grupo-estado").hidden = true;
    document.getElementById("titulo-formulario").textContent = "Nueva inscripción";
    document.getElementById("boton-guardar").textContent = "Inscribir socio";
    document.getElementById("boton-cancelar").hidden = true;
    mostrarMensaje("", false);
}

async function iniciar()
{
    await cargarSocios();
    await cargarClases();
    await cargarInscripciones();
}

document.getElementById("formulario-inscripcion").addEventListener("submit", guardarInscripcion);
document.getElementById("boton-cancelar").addEventListener("click", limpiarFormulario);
document.getElementById("boton-actualizar").addEventListener("click", cargarInscripciones);
document.getElementById("filtro-socio").addEventListener("change", cargarInscripciones);

iniciar();
