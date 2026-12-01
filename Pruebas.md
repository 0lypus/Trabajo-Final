# Pruebas de la API

**Fecha de ejecución:** 30/11/2026
**Base URL:** `http://localhost:5064`
**Base de datos:** `GimnasioDb` en `localhost\SQLEXPRESS`, recreada desde cero con la migración `20261130182626_InitialCreate` y los datos de `DbInitializer`.
**Resultado general:** 68 pruebas ejecutadas, 68 con el código de estado esperado.

> Las pruebas se ejecutaron en orden. Los identificadores creados durante la corrida fueron: socio Elena `Id 8`, socio Baja `Id 9`, clase Spinning `Id 4`, clase temporal `Id 5`, inscripción de Martina en Musculación `Id 3`, inscripción de Baja en la clase temporal `Id 6`.
>
> **Actualización por reorganización (30/11/2026):** las rutas se cambiaron a la convención `/Recurso` (`/Socio`, `/Clase`, `/Inscripcion`, `/Profesor`). La tabla conserva los resultados de la corrida original porque la lógica no cambió. Después del cambio se ejecutó una verificación de humo de 36 casos sobre las rutas nuevas —listados, consultas por id, altas, ediciones, renovación, cambios de estado, bajas y errores 400/404— con **36 de 36 códigos de estado esperados**.
>
> La verificación de humo se repitió después de la limpieza de sintaxis del Prompt 11 (namespaces con llaves, sin `sealed`, `nameof` ni tipos anulables) y volvió a dar **36 de 36**.

## Socios

| # | Método y ruta | Cuerpo enviado | Esperado | Obtenido | Resultado |
|---|---|---|---|---|---|
| S01 | `GET /Socio` | — | 200 | 200 — array con 4 socios (Ids 4 a 7) | OK |
| S02 | `GET /Socio/vencidos` | — | 200 | 200 — array con el socio Id 6 (S-003) | OK |
| S03 | `GET /Socio/4` | — | 200 | 200 — S-001 Martina Gómez | OK |
| S04 | `GET /Socio/999` | — | 404 | 404 — `No se encontró Socio con Id 999.` | OK |
| S05 | `GET /Socio/0` | — | 400 | 400 — `El id debe ser mayor a cero.` | OK |
| S06 | `POST /Socio` | `{"nombre":"Elena","apellido":"Vidal","email":"elena.vidal@mail.com","telefono":"555-2050","numeroSocio":"S-010","fechaVencimiento":"2027-12-31"}` | 201 | 201 — socio creado con Id 8 | OK |
| S07 | `POST /Socio` | mismo cuerpo que S06 | 409 | 409 — `Ya existe un socio con el número S-010.` | OK |
| S08 | `POST /Socio` | `{"nombre":"Elena","apellido":"Vidal","email":"correo-invalido","telefono":"555-2050","numeroSocio":"S-012","fechaVencimiento":"2027-12-31"}` | 400 | 400 — `The Email field is not a valid e-mail address.` | OK |
| S09 | `PUT /Socio/4` | `{"nombre":"Martina","apellido":"Gómez","email":"martina.gomez@mail.com","telefono":"555-9999"}` | 204 | 204 — sin cuerpo | OK |
| S10 | `PUT /Socio/999` | mismo cuerpo que S09 | 404 | 404 — `No se encontró Socio con Id 999.` | OK |
| S11 | `PUT /Socio/4` | `{"nombre":"Martina","apellido":"Gómez","email":"correo-invalido","telefono":"555-9999"}` | 400 | 400 — `The Email field is not a valid e-mail address.` | OK |
| S12 | `DELETE /Socio/999` | — | 404 | 404 — `No se encontró Socio con Id 999.` | OK |
| S13 | `DELETE /Socio/0` | — | 400 | 400 — `El id debe ser mayor a cero.` | OK |
| S14 | `DELETE /Socio/4` | — | 409 | 409 — `No se puede eliminar el socio S-001 porque tiene 1 inscripción(es) registrada(s).` | OK |
| S15 | `POST /Inscripcion` | `{"socioId":6,"claseId":1}` | 409 | 409 — `El socio S-003 - Valeria Sosa no puede inscribirse: su membresía venció el 2026-11-25.` | OK |
| S16 | `POST /Socio/6/renovar` | `{"nuevaFechaVencimiento":"2020-01-01"}` | 409 | 409 — `La nueva fecha debe ser posterior al vencimiento actual.` | OK |
| S17 | `POST /Socio/6/renovar` | `{"nuevaFechaVencimiento":"2027-12-31"}` | 204 | 204 — sin cuerpo | OK |

## Clases

| # | Método y ruta | Cuerpo enviado | Esperado | Obtenido | Resultado |
|---|---|---|---|---|---|
| C01 | `GET /Clase` | — | 200 | 200 — array con 3 clases, con inscriptos y cupos disponibles | OK |
| C02 | `GET /Clase/1` | — | 200 | 200 — Yoga para principiantes, 2 inscriptos, 1 cupo disponible | OK |
| C03 | `GET /Clase/999` | — | 404 | 404 — `No se encontró Clase con Id 999.` | OK |
| C04 | `GET /Clase/0` | — | 400 | 400 — `El id debe ser mayor a cero.` | OK |
| C05 | `POST /Clase` | `{"nombre":"Spinning","descripcion":"Clase de cardio en bicicleta","fechaHora":"2026-12-10T19:00:00","duracionMinutos":45,"cupoMaximo":4,"profesorId":3}` | 201 | 201 — clase creada con Id 4 | OK |
| C06 | `POST /Clase` | `{"nombre":"Inválida","descripcion":"","fechaHora":"2026-12-10T19:00:00","duracionMinutos":0,"cupoMaximo":4,"profesorId":3}` | 400 | 400 — `The field DuracionMinutos must be between 1 and 600.` | OK |
| C07 | `POST /Clase` | `{"nombre":"Sin profesor","descripcion":"","fechaHora":"2026-12-10T19:00:00","duracionMinutos":45,"cupoMaximo":4,"profesorId":999}` | 404 | 404 — `No se encontró Profesor con Id 999.` | OK |
| C08 | `PUT /Clase/1` | `{"nombre":"Yoga para principiantes","descripcion":"Clase de introducción al yoga","fechaHora":"2026-12-10T09:00:00","duracionMinutos":60,"cupoMaximo":3,"profesorId":1}` | 204 | 204 — sin cuerpo | OK |
| C09 | `PUT /Clase/1` | mismo cuerpo que C08 con `"cupoMaximo":1` | 409 | 409 — `El cupo no puede ser menor a las 2 inscripción(es) confirmada(s).` | OK |
| C10 | `PUT /Clase/999` | mismo cuerpo que C08 | 404 | 404 — `No se encontró Clase con Id 999.` | OK |
| C11 | `DELETE /Clase/999` | — | 404 | 404 — `No se encontró Clase con Id 999.` | OK |
| C12 | `DELETE /Clase/0` | — | 400 | 400 — `El id debe ser mayor a cero.` | OK |
| C13 | `DELETE /Clase/1` | — | 409 | 409 — `No se puede eliminar la clase 'Yoga para principiantes' porque tiene 2 inscripción(es) registrada(s).` | OK |
| C14 | `DELETE /Clase/4` | — | 204 | 204 — clase sin inscripciones eliminada | OK |
| C15 | `POST /Clase` | `{"nombre":"Clase temporal","descripcion":"Para probar bajas","fechaHora":"2027-01-15T10:00:00","duracionMinutos":30,"cupoMaximo":2,"profesorId":1}` | 201 | 201 — clase creada con Id 5 | OK |

## Inscripciones

| # | Método y ruta | Cuerpo enviado | Esperado | Obtenido | Resultado |
|---|---|---|---|---|---|
| I01 | `GET /Inscripcion` | — | 200 | 200 — array con 2 inscripciones | OK |
| I02 | `GET /Inscripcion?socioId=4` | — | 200 | 200 — array con la inscripción Id 1 | OK |
| I03 | `GET /Inscripcion?socioId=0` | — | 400 | 400 — `El id del socio debe ser mayor a cero.` | OK |
| I04 | `GET /Inscripcion/1` | — | 200 | 200 — inscripción de Martina en Yoga, confirmada | OK |
| I05 | `GET /Inscripcion/999` | — | 404 | 404 — `No se encontró Inscripcion con Id 999.` | OK |
| I06 | `GET /Inscripcion/0` | — | 400 | 400 — `El id debe ser mayor a cero.` | OK |
| I07 | `POST /Inscripcion` | `{"socioId":4,"claseId":3}` | 201 | 201 — inscripción creada con Id 3 | OK |
| I08 | `POST /Inscripcion` | mismo cuerpo que I07 | 409 | 409 — `El socio S-001 - Martina Gómez ya está inscripto en la clase 'Musculación'.` | OK |
| I09 | `POST /Inscripcion` | `{"socioId":999,"claseId":1}` | 404 | 404 — `No se encontró Socio con Id 999.` | OK |
| I10 | `POST /Inscripcion` | `{"socioId":4,"claseId":999}` | 404 | 404 — `No se encontró Clase con Id 999.` | OK |
| I11 | `POST /Inscripcion` | `{"socioId":0,"claseId":1}` | 400 | 400 — `The field SocioId must be between 1 and 2147483647.` | OK |
| I12 | `POST /Inscripcion` | `{"socioId":5,"claseId":2}` | 201 | 201 — inscripción creada con Id 4 | OK |
| I13 | `POST /Inscripcion` | `{"socioId":7,"claseId":2}` | 201 | 201 — inscripción creada con Id 5 | OK |
| I14 | `POST /Inscripcion` | `{"socioId":4,"claseId":2}` | 409 | 409 — `La clase 'Funcional' está completa (2/2 cupos ocupados).` | OK |
| I15 | `PUT /Inscripcion/1` | `{"estado":1}` | 204 | 204 — inscripción cancelada | OK |
| I16 | `PUT /Inscripcion/1` | `{"estado":1}` | 409 | 409 — `La inscripción ya está cancelada.` | OK |
| I17 | `PUT /Inscripcion/1` | `{"estado":0}` | 204 | 204 — inscripción confirmada | OK |
| I18 | `PUT /Inscripcion/1` | `{"estado":0}` | 409 | 409 — `La inscripción ya está confirmada.` | OK |
| I19 | `PUT /Inscripcion/1` | `{"estado":2}` | 400 | 400 — `The field Estado must be between 0 and 1.` | OK |
| I20 | `PUT /Inscripcion/999` | `{"estado":1}` | 404 | 404 — `No se encontró Inscripcion con Id 999.` | OK |
| I21 | `DELETE /Inscripcion/999` | — | 404 | 404 — `No se encontró Inscripcion con Id 999.` | OK |
| I22 | `DELETE /Inscripcion/0` | — | 400 | 400 — `El id debe ser mayor a cero.` | OK |
| I23 | `POST /Socio` | `{"nombre":"Baja","apellido":"Temporal","email":"baja.temporal@mail.com","telefono":"555-2060","numeroSocio":"S-011","fechaVencimiento":"2027-12-31"}` | 201 | 201 — socio creado con Id 9 | OK |
| I24 | `POST /Inscripcion` | `{"socioId":9,"claseId":5}` | 201 | 201 — inscripción creada con Id 6 | OK |
| I25 | `PUT /Inscripcion/6` | `{"estado":1}` | 204 | 204 — inscripción cancelada | OK |
| I26 | `DELETE /Socio/9` | — | 409 | 409 — `No se puede eliminar el socio S-011 porque tiene 1 inscripción(es) registrada(s).` | OK |
| I27 | `DELETE /Clase/5` | — | 409 | 409 — `No se puede eliminar la clase 'Clase temporal' porque tiene 1 inscripción(es) registrada(s).` | OK |
| I28 | `DELETE /Inscripcion/6` | — | 204 | 204 — inscripción eliminada | OK |
| I29 | `DELETE /Socio/9` | — | 204 | 204 — socio eliminado | OK |
| I30 | `DELETE /Clase/5` | — | 204 | 204 — clase eliminada | OK |
| I31 | `DELETE /Socio/8` | — | 204 | 204 — socio sin inscripciones eliminado | OK |

## Profesores

| # | Método y ruta | Esperado | Obtenido | Resultado |
|---|---|---|---|---|
| P01 | `GET /Profesor` | 200 | 200 — array con 3 profesores (Ids 1 a 3) | OK |
| P02 | `GET /Profesor/1` | 200 | 200 — Ana López, Yoga y pilates | OK |
| P03 | `GET /Profesor/999` | 404 | 404 — `No se encontró Profesor con Id 999.` | OK |
| P04 | `GET /Profesor/0` | 400 | 400 — `El id debe ser mayor a cero.` | OK |

## Error interno

| # | Método y ruta | Preparación | Esperado | Obtenido | Resultado |
|---|---|---|---|---|---|
| E01 | `GET /Socio` | `ALTER DATABASE GimnasioDb SET OFFLINE WITH ROLLBACK IMMEDIATE` | 500 | 500 — `{"error":"Error interno del servidor."}` | OK |

Después de E01 se ejecutó `ALTER DATABASE GimnasioDb SET ONLINE` y la API volvió a responder con normalidad.

## Casos cubiertos por la lógica de negocio

| Regla | Pruebas |
|---|---|
| Membresía vencida | S15 |
| Cupo completo | I14 |
| Inscripción duplicada | I08 |
| Renovación con fecha no posterior | S16 |
| Cancelar una inscripción ya cancelada | I16 |
| Confirmar una inscripción ya confirmada | I18 |
| Bajar el cupo por debajo de los inscriptos | C09 |
| Eliminar un socio con inscripciones confirmadas | S14 |
| Eliminar una clase con inscripciones confirmadas | C13 |
| Eliminar un socio con una inscripción cancelada | I26 |
| Eliminar una clase con una inscripción cancelada | I27 |
| Socio o clase sin inscripciones | I29, I30, I31, C14 |

## Observaciones

- Los errores de validación de DataAnnotations los devuelve automáticamente `[ApiController]` como `ProblemDetails`, con mensajes en inglés generados por .NET. El frontend ya sabe leer tanto `ProblemDetails` como el formato `{ "error": "..." }`.
- Los errores de negocio, de entidad no encontrada y los ids inválidos devuelven el formato uniforme `{ "error": "mensaje en español" }`.
- El error 500 devuelve siempre el mensaje genérico y registra la excepción con `ILogger` en el controller.
- No se ejecutaron pruebas automatizadas del frontend en navegador. Las operaciones de la interfaz usan los mismos endpoints verificados en esta tabla.
