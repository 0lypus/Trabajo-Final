var API_URL = "http://localhost:5064";

function mostrarMensaje(texto, esError)
{
    var mensaje = document.getElementById("mensaje");
    if (mensaje === null)
    {
        return;
    }

    mensaje.textContent = texto;
    mensaje.hidden = false;

    if (esError)
    {
        mensaje.className = "mensaje mensaje-error";
        mensaje.setAttribute("role", "alert");
    }
    else
    {
        mensaje.className = "mensaje mensaje-exito";
        mensaje.setAttribute("role", "status");
    }

    if (texto === "")
    {
        mensaje.hidden = true;
    }
}

async function leerRespuestaTexto(respuesta)
{
    try
    {
        var texto = await respuesta.text();

        if (texto === "")
        {
            return "";
        }

        try
        {
            var datos = JSON.parse(texto);

            if (datos === null)
            {
                return texto;
            }

            if (datos.error)
            {
                return String(datos.error);
            }

            if (datos.title)
            {
                return String(datos.title);
            }

            return texto;
        }
        catch (errorJson)
        {
            return texto;
        }
    }
    catch (error)
    {
        throw new Error("No se pudo leer la respuesta de la API.");
    }
}

function dosDigitos(numero)
{
    var texto = String(numero);

    if (texto.length < 2)
    {
        texto = "0" + texto;
    }

    return texto;
}

function partesFecha(valor)
{
    if (!valor)
    {
        return null;
    }

    var texto = String(valor);
    var coincidencia = texto.match(/^(\d{4})-(\d{2})-(\d{2})(?:[T ](\d{2}):(\d{2}))?/);

    if (coincidencia)
    {
        var hora = 0;
        if (coincidencia[4])
        {
            hora = Number(coincidencia[4]);
        }

        var minuto = 0;
        if (coincidencia[5])
        {
            minuto = Number(coincidencia[5]);
        }

        var partes = {
            anio: Number(coincidencia[1]),
            mes: Number(coincidencia[2]),
            dia: Number(coincidencia[3]),
            hora: hora,
            minuto: minuto
        };

        return partes;
    }

    var fecha = new Date(texto);

    if (isNaN(fecha.getTime()))
    {
        return null;
    }

    var partesCalculadas = {
        anio: fecha.getFullYear(),
        mes: fecha.getMonth() + 1,
        dia: fecha.getDate(),
        hora: fecha.getHours(),
        minuto: fecha.getMinutes()
    };

    return partesCalculadas;
}

function formatearFecha(valor)
{
    var partes = partesFecha(valor);

    if (!partes)
    {
        return "—";
    }

    var texto = dosDigitos(partes.dia) + "/" + dosDigitos(partes.mes) + "/" + partes.anio;
    return texto;
}

function formatearFechaHora(valor)
{
    var partes = partesFecha(valor);

    if (!partes)
    {
        return "—";
    }

    var texto = formatearFecha(valor) + " " + dosDigitos(partes.hora) + ":" + dosDigitos(partes.minuto);
    return texto;
}

function aInputFecha(valor)
{
    var partes = partesFecha(valor);

    if (!partes)
    {
        return "";
    }

    var texto = partes.anio + "-" + dosDigitos(partes.mes) + "-" + dosDigitos(partes.dia);
    return texto;
}

function aInputFechaHora(valor)
{
    var partes = partesFecha(valor);

    if (!partes)
    {
        return "";
    }

    var texto = aInputFecha(valor) + "T" + dosDigitos(partes.hora) + ":" + dosDigitos(partes.minuto);
    return texto;
}

function fechaEsValida(texto)
{
    if (!/^\d{4}-\d{2}-\d{2}$/.test(texto))
    {
        return false;
    }

    var partes = texto.split("-");
    var anio = Number(partes[0]);
    var mes = Number(partes[1]);
    var dia = Number(partes[2]);
    var fecha = new Date(anio, mes - 1, dia);

    var esValida = fecha.getFullYear() === anio;

    if (fecha.getMonth() !== mes - 1)
    {
        esValida = false;
    }

    if (fecha.getDate() !== dia)
    {
        esValida = false;
    }

    return esValida;
}

function nombreCompleto(persona)
{
    if (persona.nombreCompleto)
    {
        return persona.nombreCompleto;
    }

    var nombre = persona.nombre;
    if (!nombre)
    {
        nombre = "";
    }

    var apellido = persona.apellido;
    if (!apellido)
    {
        apellido = "";
    }

    var completo = (nombre + " " + apellido).trim();
    return completo;
}

function crearCelda(texto)
{
    var celda = document.createElement("td");

    if (texto === null)
    {
        celda.textContent = "—";
        return celda;
    }

    if (texto === undefined)
    {
        celda.textContent = "—";
        return celda;
    }

    if (String(texto) === "")
    {
        celda.textContent = "—";
        return celda;
    }

    celda.textContent = String(texto);
    return celda;
}

function crearBoton(texto, clase)
{
    var boton = document.createElement("button");
    boton.type = "button";
    boton.className = "boton " + clase;
    boton.textContent = texto;
    return boton;
}

function crearEstado(texto, activo)
{
    var estado = document.createElement("span");
    estado.className = "estado";

    if (activo)
    {
        estado.className = "estado estado-activa";
    }

    estado.textContent = texto;
    return estado;
}

function llenarSelect(idSelect, opciones, textoVacio, valorActual)
{
    var select = document.getElementById(idSelect);

    if (select === null)
    {
        return;
    }

    select.textContent = "";

    var opcionVacia = document.createElement("option");
    opcionVacia.value = "";
    opcionVacia.textContent = textoVacio;
    select.appendChild(opcionVacia);

    for (var opcion of opciones)
    {
        var elemento = document.createElement("option");
        elemento.value = opcion.valor;
        elemento.textContent = opcion.texto;
        select.appendChild(elemento);
    }

    if (valorActual)
    {
        select.value = String(valorActual);
    }
}
