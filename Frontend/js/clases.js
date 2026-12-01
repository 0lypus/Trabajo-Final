async function cargarProfesores()
{
    var selectProfesor = document.getElementById("profesor");
    var valorActual = selectProfesor.value;

    try
    {
        var respuesta = await fetch(API_URL + "/Profesor");

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var profesores = await respuesta.json();
        var opciones = [];

        for (var profesor of profesores)
        {
            var opcion =
            {
                valor: profesor.id,
                texto: nombreCompleto(profesor) + " — " + profesor.especialidad
            };
            opciones.push(opcion);
        }

        llenarSelect("profesor", opciones, "Seleccioná un profesor", valorActual);
        return true;
    }
    catch (error)
    {
        mostrarMensaje("No se pudieron cargar los profesores. Verificá la conexión con la API.", true);
        return false;
    }
}

async function cargarClases()
{
    var cuerpoTabla = document.getElementById("tabla-clases");
    var estadoTabla = document.getElementById("estado-tabla");
    var botonActualizar = document.getElementById("boton-actualizar");

    try
    {
        botonActualizar.disabled = true;
        mostrarMensaje("", false);
        cuerpoTabla.textContent = "";
        estadoTabla.textContent = "Cargando clases...";
        estadoTabla.hidden = false;

        var respuesta = await fetch(API_URL + "/Clase");

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            estadoTabla.textContent = "No se pudieron cargar las clases.";
            mostrarMensaje(mensajeError, true);
            return false;
        }

        var clases = await respuesta.json();

        if (clases.length === 0)
        {
            estadoTabla.textContent = "Todavía no hay clases programadas. Creá la primera con el formulario.";
            return true;
        }

        for (var clase of clases)
        {
            var fila = document.createElement("tr");
            var celdaNombre = crearCelda(clase.nombre);
            var celdaProfesor = crearCelda(clase.profesorNombre);
            var celdaFecha = crearCelda(formatearFechaHora(clase.fechaHora));
            var celdaDuracion = crearCelda(clase.duracionMinutos + " min");
            var celdaCupo = crearCelda(clase.cupoMaximo);
            var celdaInscritos = crearCelda(clase.inscritos);
            var celdaCuposLibres = crearCelda(clase.cuposDisponibles);
            var celdaAcciones = document.createElement("td");
            var acciones = document.createElement("div");
            var botonEditar = crearBoton("Editar", "boton-secundario");
            var botonEliminar = crearBoton("Eliminar", "boton-eliminar");

            acciones.className = "acciones-tabla";
            botonEditar.setAttribute("aria-label", "Editar " + clase.nombre);
            botonEditar.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                editarClase(id);
            });
            botonEditar.dataset.id = clase.id;

            botonEliminar.setAttribute("aria-label", "Eliminar " + clase.nombre);
            botonEliminar.addEventListener("click", function (evento)
            {
                var id = Number(evento.currentTarget.dataset.id);
                eliminarClase(id);
            });
            botonEliminar.dataset.id = clase.id;

            acciones.appendChild(botonEditar);
            acciones.appendChild(botonEliminar);
            celdaAcciones.appendChild(acciones);

            fila.appendChild(celdaNombre);
            fila.appendChild(celdaProfesor);
            fila.appendChild(celdaFecha);
            fila.appendChild(celdaDuracion);
            fila.appendChild(celdaCupo);
            fila.appendChild(celdaInscritos);
            fila.appendChild(celdaCuposLibres);
            fila.appendChild(celdaAcciones);
            cuerpoTabla.appendChild(fila);
        }

        estadoTabla.hidden = true;
        return true;
    }
    catch (error)
    {
        estadoTabla.textContent = "No se pudieron cargar las clases.";
        estadoTabla.hidden = false;
        mostrarMensaje("No se pudo conectar con la API. Verificá que esté iniciada y que permita el acceso desde este frontend.", true);
        return false;
    }
    finally
    {
        botonActualizar.disabled = false;
    }
}

async function guardarClase(evento)
{
    evento.preventDefault();
    var botonGuardar = document.getElementById("boton-guardar");

    try
    {
        var id = document.getElementById("id-clase").value;
        var nombre = document.getElementById("nombre").value.trim();
        var profesorId = document.getElementById("profesor").value;
        var fechaHora = document.getElementById("fecha-hora").value;
        var duracion = document.getElementById("duracion").value;
        var cupo = document.getElementById("cupo").value;
        var descripcion = document.getElementById("descripcion").value.trim();

        if (nombre === "")
        {
            mostrarMensaje("El nombre de la clase es obligatorio.", true);
            document.getElementById("nombre").focus();
            return;
        }

        if (nombre.length > 100)
        {
            mostrarMensaje("El nombre de la clase no puede superar los 100 caracteres.", true);
            document.getElementById("nombre").focus();
            return;
        }

        if (profesorId === "")
        {
            mostrarMensaje("Debe seleccionar un profesor.", true);
            document.getElementById("profesor").focus();
            return;
        }

        if (fechaHora === "")
        {
            mostrarMensaje("La fecha y hora de la clase es obligatoria.", true);
            document.getElementById("fecha-hora").focus();
            return;
        }

        var duracionNumero = Number(duracion);

        if (duracionNumero < 1 || duracionNumero > 600)
        {
            mostrarMensaje("La duración debe ser un número entre 1 y 600 minutos.", true);
            document.getElementById("duracion").focus();
            return;
        }

        var cupoNumero = Number(cupo);

        if (cupoNumero < 1 || cupoNumero > 500)
        {
            mostrarMensaje("El cupo máximo debe ser un número entre 1 y 500.", true);
            document.getElementById("cupo").focus();
            return;
        }

        if (descripcion.length > 300)
        {
            mostrarMensaje("La descripción no puede superar los 300 caracteres.", true);
            document.getElementById("descripcion").focus();
            return;
        }

        var clase =
        {
            nombre: nombre,
            descripcion: descripcion,
            fechaHora: fechaHora,
            duracionMinutos: duracionNumero,
            cupoMaximo: cupoNumero,
            profesorId: Number(profesorId)
        };

        var url = API_URL + "/Clase";
        var metodo = "POST";

        if (id !== "")
        {
            url = url + "/" + id;
            metodo = "PUT";
        }

        botonGuardar.disabled = true;
        var respuesta = await fetch(url,
        {
            method: metodo,
            headers:
            {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(clase)
        });

        var textoRespuesta = await leerRespuestaTexto(respuesta);

        if (respuesta.ok === false)
        {
            mostrarMensaje(textoRespuesta, true);
            return;
        }

        limpiarFormulario();
        var listadoActualizado = await cargarClases();
        mostrarMensaje("Clase guardada correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("La clase se guardó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo guardar la clase. Verificá la conexión con la API antes de volver a intentar.", true);
    }
    finally
    {
        botonGuardar.disabled = false;
    }
}

async function editarClase(id)
{
    try
    {
        var url = API_URL + "/Clase/" + id;
        var respuesta = await fetch(url);

        if (respuesta.ok === false)
        {
            var mensajeError = await leerRespuestaTexto(respuesta);
            mostrarMensaje(mensajeError, true);
            return;
        }

        var clase = await respuesta.json();
        document.getElementById("id-clase").value = clase.id;
        document.getElementById("nombre").value = clase.nombre;
        document.getElementById("profesor").value = String(clase.profesorId);
        document.getElementById("fecha-hora").value = aInputFechaHora(clase.fechaHora);
        document.getElementById("duracion").value = clase.duracionMinutos;
        document.getElementById("cupo").value = clase.cupoMaximo;
        document.getElementById("descripcion").value = clase.descripcion;
        document.getElementById("titulo-formulario").textContent = "Editar clase";
        document.getElementById("boton-guardar").textContent = "Guardar cambios";
        document.getElementById("boton-cancelar").hidden = false;
        mostrarMensaje("", false);
        document.getElementById("nombre").focus();
    }
    catch (error)
    {
        mostrarMensaje("No se pudo cargar la clase para editar. Verificá la conexión con la API.", true);
    }
}

async function eliminarClase(id)
{
    try
    {
        var confirmado = confirm("¿Querés eliminar esta clase?");

        if (confirmado === false)
        {
            return;
        }

        var url = API_URL + "/Clase/" + id;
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

        var idEdicion = document.getElementById("id-clase").value;

        if (idEdicion === String(id))
        {
            limpiarFormulario();
        }

        var listadoActualizado = await cargarClases();
        mostrarMensaje("Clase eliminada correctamente.", false);

        if (listadoActualizado === false)
        {
            mostrarMensaje("La clase se eliminó, pero no se pudo actualizar el listado. Presioná Actualizar para reintentar.", true);
        }
    }
    catch (error)
    {
        mostrarMensaje("No se pudo eliminar la clase. Verificá la conexión con la API antes de volver a intentar.", true);
    }
}

function limpiarFormulario()
{
    document.getElementById("formulario-clase").reset();
    document.getElementById("id-clase").value = "";
    document.getElementById("titulo-formulario").textContent = "Nueva clase";
    document.getElementById("boton-guardar").textContent = "Crear clase";
    document.getElementById("boton-cancelar").hidden = true;
    mostrarMensaje("", false);
}

async function iniciar()
{
    var profesoresCargados = await cargarProfesores();
    var clasesCargadas = await cargarClases();

    if (profesoresCargados === false && clasesCargadas === false)
    {
        mostrarMensaje("No se pudo conectar con la API. Verificá que esté iniciada.", true);
    }
}

document.getElementById("formulario-clase").addEventListener("submit", guardarClase);
document.getElementById("boton-cancelar").addEventListener("click", limpiarFormulario);
document.getElementById("boton-actualizar").addEventListener("click", cargarClases);

iniciar();
