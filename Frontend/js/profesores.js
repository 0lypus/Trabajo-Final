async function cargarProfesores()
{
    var cuerpoTabla = document.getElementById("tabla-profesores");
    var estadoTabla = document.getElementById("estado-tabla");
    var botonActualizar = document.getElementById("boton-actualizar");

    try
    {
        botonActualizar.disabled = true;
        mostrarMensaje("", false);
        cuerpoTabla.textContent = "";
        estadoTabla.textContent = "Cargando profesores...";
        estadoTabla.hidden = false;

        var respuesta = await fetch(API_URL + "/Profesor");

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            estadoTabla.textContent = "No se pudieron cargar los profesores.";
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var profesores = await respuesta.json();

        if (profesores.length === 0)
        {
            estadoTabla.textContent = "Todavía no hay profesores registrados.";
            return true;
        }

        for (var profesor of profesores)
        {
            var fila = document.createElement("tr");
            var celdaNombre = crearCelda(nombreCompleto(profesor));
            var celdaEspecialidad = crearCelda(profesor.especialidad);
            var celdaEmail = crearCelda(profesor.email);
            var celdaTelefono = crearCelda(profesor.telefono);
            var celdaIdentificacion = crearCelda(profesor.identificacion);
            var celdaAcciones = document.createElement("td");
            var acciones = document.createElement("div");
            var botonDetalle = crearBoton("Detalle", "boton-secundario");

            acciones.className = "acciones-tabla";
            botonDetalle.setAttribute("aria-label", "Ver detalle de " + nombreCompleto(profesor));
            botonDetalle.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                mostrarDetalle(id);
            });
            botonDetalle.dataset.id = profesor.id;

            acciones.appendChild(botonDetalle);
            celdaAcciones.appendChild(acciones);

            fila.appendChild(celdaNombre);
            fila.appendChild(celdaEspecialidad);
            fila.appendChild(celdaEmail);
            fila.appendChild(celdaTelefono);
            fila.appendChild(celdaIdentificacion);
            fila.appendChild(celdaAcciones);
            cuerpoTabla.appendChild(fila);
        }

        estadoTabla.hidden = true;
        return true;
    }
    catch (error)
    {
        estadoTabla.textContent = "No se pudieron cargar los profesores.";
        estadoTabla.hidden = false;
        mostrarMensaje("No se pudo conectar con la API. Verificá que esté iniciada y que permita el acceso desde este frontend.", true);
        return false;
    }
    finally
    {
        botonActualizar.disabled = false;
    }
}

async function mostrarDetalle(id)
{
    try
    {
        var url = API_URL + "/Profesor/" + id;
        var respuesta = await fetch(url);

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return;
        }

        var profesor = await respuesta.json();
        var lineas =
        {
            id: profesor.id,
            nombre: profesor.nombre,
            apellido: profesor.apellido,
            nombreCompleto: nombreCompleto(profesor),
            especialidad: profesor.especialidad,
            email: profesor.email,
            telefono: profesor.telefono,
            identificacion: profesor.identificacion
        };
        var texto = "";

        for (var clave in lineas)
        {
            texto = texto + clave + ": " + lineas[clave] + "\n";
        }

        document.getElementById("detalle-profesor").textContent = texto;
        document.getElementById("panel-detalle").hidden = false;
        mostrarMensaje("", false);
        document.getElementById("panel-detalle").scrollIntoView(
        {
            behavior: "smooth",
            block: "start"
        });
    }
    catch (error)
    {
        mostrarMensaje("No se pudo cargar el detalle del profesor. Verificá la conexión con la API.", true);
    }
}

function cerrarDetalle()
{
    document.getElementById("panel-detalle").hidden = true;
    document.getElementById("detalle-profesor").textContent = "";
}

document.getElementById("boton-actualizar").addEventListener("click", cargarProfesores);
document.getElementById("boton-cerrar-detalle").addEventListener("click", cerrarDetalle);

cargarProfesores();
