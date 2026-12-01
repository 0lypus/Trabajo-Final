Prompts utilizados (desarrollo con Inteligencia Artificial)

Los prompts están ordenados según el avance del trabajo. Las correcciones breves sobre la
estructura se agruparon en el Prompt 5 para que se entienda el resultado final.


Prompt 1:

Te paso la consigna del Trabajo Práctico Integrador de Programación II. Quiero que la solución se
ajuste exactamente a estos requisitos y que cada decisión pueda explicarse en la defensa:

- Sistema web individual, temática libre, alcance reducido.
- Mínimo tres entidades con propiedades y relaciones, tres CRUD completos y una funcionalidad
  de lógica de negocio adicional.
- Backend: Web API .NET 8, arquitectura por capas vista en clase, endpoints REST con los códigos
  de estado correctos.
- POO aplicada de verdad: herencia, al menos una clase abstracta, una interfaz propia,
  encapsulamiento y polimorfismo con alguna utilidad concreta.
- Persistencia: SQL Server con Entity Framework Core y LINQ para las consultas.
- Frontend: HTML5, CSS3 y JavaScript vainilla, sin frameworks; debe comunicarse con la API.
- Validaciones, manejo de errores y código claro.
- Toda instrucción y corrección que te dé tiene que quedar documentada en archivos .md.

Priorizá una solución simple, correcta y que yo pueda comprender y explicar. No agregues
funcionalidades que no pidamos.


Prompt 2:

La temática elegida es un gimnasio. Trabajá con Socios, Clases e Inscripciones como entidades
principales y un catálogo de Profesores de sólo lectura que se use para completar el formulario
de clases. La funcionalidad de lógica de negocio tiene que cubrir tres casos: socio con membresía
vencida, cupo completo e inscripción duplicada.

La cadena de conexión no la fijes: dejalá en Backend/appsettings.json bajo ConnectionStrings:GimnasioDb,
para que yo pueda cambiar la instancia de SQL Server sin tocar código. La migración inicial debe
incluir datos sembrados para poder probar apenas arranca el sistema.


Prompt 3:

Implementá el backend completo manteniendo un solo proyecto: Backend/Gimnasio.csproj. Las capas
son las carpetas que ya existen, no las conviertas en proyectos separados:

- Entities/: Persona como clase abstracta con Socio y Profesor (herencia TPH), más Clase e
  Inscripcion. Estado privado, validaciones en la entidad y polimorfismo en ObtenerIdentificacion().
- Data/: AppDbContext, IRepositorio<T> y su implementación con EF Core, repositorios con Include
  para las relaciones y DbInitializer con los datos de prueba.
- Business/: DTOs con DataAnnotations y servicios con el CRUD de socios, clases e inscripciones.
  Las tres validaciones de inscripción van en un método del servicio de inscripciones.
- Controllers/: endpoints REST para los tres CRUD y el catálogo de profesores, además de las
  consultas de vencidos, renovación y filtro de inscripciones por socio.

Registrá todo con AddScoped en Program.cs, configurá CORS y Swagger, aplicá migraciones al
iniciar si así está configurado, y centralizá el manejo de errores para devolver 400 en
validación, 404 si no existe, 409 para reglas de negocio o concurrencia y 500 para lo demás.


Prompt 4:

Ahora construí el frontend en Frontend/ con HTML5, CSS3 y JavaScript vainilla, sin frameworks ni
librerías externas. La interfaz va en español, con pestañas para socios, clases, inscripciones y
profesores, y debe permitir:

- Crear, listar, editar y eliminar socios, clases e inscripciones mediante fetch a la API.
- Cargar los selects de socios y profesores desde la API.
- Filtrar inscripciones por socio y mostrar los socios vencidos.
- Renovar membresías, cancelar o confirmar inscripciones y ver los cupos disponibles por clase.
- Mostrar mensajes de éxito y error, y escapar los datos devueltos antes de insertarlos en el DOM.

La URL base se edita en un único lugar (js/api.js) y no se depende de configuración global ni de
módulos ES, para que también funcione abriendo el HTML directamente.


Prompt 5:

Revisá el proyecto completo y simplificalo. Es un TP de un estudiante: no quiero abstracciones ni
estructuras que no usamos en clase. Ajustá lo siguiente:

- Confirmá que siga siendo un solo proyecto con las capas como carpetas planas. Nada de
  Domain/Application/Infrastructure como proyectos separados.
- En Business/ tienen que estar directamente los DTOs y los servicios: sin subcarpetas DTOs,
  Mapping, Reglas ni Servicios. Tampoco Mapeador.cs ni clases de reglas; cada servicio mapea sus
  entidades a DTO con foreach y new, y las validaciones de inscripción quedan en InscripcionService.
- No queremos middleware propio. El mapeo de excepciones se hace en Program.cs.
- Borrá ServicioBase.cs, IEntidad.cs y cualquier método o archivo que no se use. IRepositorio<T>
  se mantiene porque es la interfaz propia exigida por la consigna.
- Sacá el proyecto de tests y sus paquetes. La verificación se hace con Swagger, el archivo .http
  o el frontend.
- Limpiá Entities/ y Data/ de archivos innecesarios, pero conservá DbSet<Persona> en el contexto:
  su nombre define la tabla TPH que usa la migración.
- No saques los DTOs con DataAnnotations ni las excepciones de dominio: forman parte del contrato
  de la API ya probado. Tampoco cambies endpoints, reglas de negocio ni datos sembrados.


Prompt 6:

Usá como referencia de estilo esta carpeta, que no es el mismo proyecto pero sí muestra la
forma en que se debería escribir el código:

Quiero que adoptes las reglas de estilo, no la arquitectura ni las respuestas en texto plano.
Aplicá esto en Program.cs, controladores, servicios, repositorios, entidades y en los dos archivos
JavaScript, y actualizá la documentación para que quede claro:

1. Arquitectura
- Un solo proyecto: Backend/Gimnasio.csproj, con Entities/, Business/, Data/ y Controllers/
  como carpetas (salvo Data/Migrations/).
- Namespaces: Gimnasio.Entities, Gimnasio.Data, Gimnasio.Business y Gimnasio.Controllers.

2. Formato del código
- Una instrucción por línea y llaves siempre en líneas propias, incluso en ifs de una sola línea.
- Variables intermedias antes del return, sin expresiones compactas.
- Una validación por if, cada una con su mensaje. Nada de condicionales encadenadas con || ni
  ternarios (? :) ni switch expressions.
- LINQ sólo para consultar la base: Where, Any, Count, FirstOrDefault, ToList, Include. Para
  convertir entidades en DTOs usá foreach y new.
- JavaScript vainilla con var, async/await y try/catch, sin módulos ES, una función por acción.

3. Responsabilidades
- Entities: estado privado y comportamiento de las entidades, interfaz y excepciones.
- Data: acceso a datos con EF Core y las relaciones con Include.
- Business: DTOs, servicios y reglas que consultan el estado del sistema.
- Controllers: endpoints y códigos de estado; los errores se traducen en Program.cs.

4. Mantener
- IRepositorio<T>, DataAnnotations, excepciones mapeadas a 400/404/409/500 y respuestas JSON.
- Los endpoints, las reglas de negocio y los datos sembrados.


Prompt 7:

Eliminá todos los comentarios del código. Sacá los /// y los // de los archivos C#, los bloques
/* ... */ y separadores del JavaScript y los separadores HTML, sin tocar ni una línea de lógica.
La explicación ya está en README.md y en este archivo. Dejá únicamente los comentarios
autogenerados por EF Core en Data/Migrations, que se vuelven a escribir en cada migración.


Prompt 8:

Quiero que revises mi proyecto (Backend + Frontend) contra el enunciado del TP Integrador de Programación II. NO modifiques ningún archivo todavía: primero hacé una auditoría y mostrame un informe. Cuando yo te confirme, aplicás los cambios.

## Contexto
- Es un TP individual y lo voy a defender oralmente: tengo que poder explicar TODO el código línea por línea, y el enunciado dice que cualquier funcionalidad adicional también se evalúa.
- Se prioriza una solución simple, bien desarrollada y comprendida, por sobre un sistema complejo con funcionalidades innecesarias.
- Solo hay que cumplir el enunciado, sin agregar cosas de más.

## Requisitos del enunciado que debés verificar
1. Mínimo 3 entidades con propiedades y relaciones, 3 CRUD completos (crear, consultar, modificar y eliminar, funcionando también desde el frontend) y 1 funcionalidad de lógica de negocio más allá del CRUD.
2. Web API en .NET 8, arquitectura por capas (Entities, Data, Business, Controllers), endpoints REST, métodos HTTP y códigos de estado correctos.
3. POO con uso real y coherente: herencia, al menos una clase abstracta, al menos una interfaz propia, encapsulamiento y polimorfismo. Ninguno puede estar solo para cumplir.
4. SQL Server con persistencia, Entity Framework Core, LINQ para consultas y relaciones bien definidas.
5. Frontend en HTML5, CSS3 y JavaScript vainilla, sin frameworks, que permita probar todas las operaciones.
6. Validaciones, manejo de errores y pruebas de las funcionalidades.
7. Entrega: código del backend, código del frontend, archivos para crear la base de datos (migraciones y/o script SQL) y los prompts en archivos .md.

## Estilo de código que vimos en clase (debe respetarse)
- Campos privados con propiedades get/set explícitas (por ejemplo `public string Nombre { get { return nombre; } set { nombre = value; } }`).
- Una instrucción por línea, variables intermedias antes de cada return, llaves en línea propia.
- Sin ternarios, sin switch expressions y sin sintaxis avanzada que no se haya visto en clase.
- Services y repositories como clases concretas inyectadas con AddScoped.
- Cada Controller con try/catch, ILogger, una validación por if y los códigos 400, 404, 409 y 500 según corresponda.

## Qué quiero en el informe
**A. Cumplimiento:** una tabla con cada requisito de arriba, si se cumple o no y en qué archivo está.
**B. CRUD:** cuáles son las 3 entidades con CRUD completo, y qué operaciones faltan en cada una (backend y frontend).
**C. POO:** dónde está cada concepto (herencia, clase abstracta, interfaz propia, encapsulamiento, polimorfismo) y si tiene un uso real o es decorativo.
**D. Elementos que no vimos en clase o que sobran.** Listá cuáles hay y proponé la versión más simple. Revisá especialmente:
- genéricos (`Repositorio<T>`, `where T : class`)
- `CancellationToken`, `AsNoTracking`, `IReadOnlyList<T>`
- manejo de `DbUpdateConcurrencyException` e índices únicos filtrados
- `UseExceptionHandler` y excepciones de dominio propias
- clases o carpetas que no aporten (mappers, bases genéricas, middleware)
- cualquier otro elemento avanzado
Por cada uno decime: qué hace, si es necesario para cumplir el enunciado y cuál sería el reemplazo simple.
**E. Lo que falta:** validaciones, manejo de errores, consultas LINQ y cualquier requisito incumplido.
**F. Pruebas:** qué hay hoy (por ejemplo Gimnasio.http) y qué falta para cubrir los 3 CRUD, los casos de error (400, 404, 409) y la lógica de negocio.

## Cuando yo confirme, vas a hacer esto
1. Simplificar lo que te indique en la sección D.
2. Completar lo que falte en CRUD, validaciones y manejo de errores.
3. Dejar el archivo Gimnasio.http con una petición por cada endpoint y por cada caso de error de la lógica de negocio.
4. Crear un archivo Pruebas.md con una tabla de casos de prueba (petición, resultado esperado, resultado obtenido).
5. Generar el script SQL de la base con `dotnet ef migrations script` y dejarlo en la carpeta del backend.
6. No agregar funcionalidades nuevas que el enunciado no pida.


Prompt 9:

Confirmado, con los defaults de tu informe y con estos ajustes:

1. Interfaz propia: en lugar de una sola interfaz para un solo repositorio, creá una interfaz chica NO genérica por repositorio (ISocioRepositorio, IClaseRepositorio, IInscripcionRepositorio, IProfesorRepositorio), implementadas por sus repositorios concretos. Los services reciben la interfaz por constructor y se registran con AddScoped<Interfaz, Implementación>.
2. NO reemplaces el Dictionary de ClaseService: lo vimos en clase.
3. NO toques: el Any sobre la lista en memoria, Math.Max, los namespaces file-scoped, sealed, nameof, <Nullable> ni el JavaScript (globalThis, Object.assign, etc.).
4. Entidades: pasalas a campo privado + propiedad con get/set explícito, inicializando los strings con string.Empty.
5. Mantené GET /socios/vencidos y POST /socios/{id}/renovar. Quitá Socio.Activo y la columna "Estado" del frontend, y actualizá todo lo que lo mencione (DbInitializer, DTOs, README, PROMPTS.md).
6. Mantené las 3 excepciones de dominio, capturadas en cada controller (400, 404 y 409), con mensajes en español.
7. Corregí los 5 bugs de la sección E.1. Para el índice único, como se quitan los índices, no hace falta capturar DbUpdateException; validá la longitud de NumeroSocio en la entidad.
8. Base de datos: si cambia el modelo, regenerá la migración inicial, recreá la base local y verificá que la API arranca con los datos sembrados. Además del script de esquema (dotnet ef migrations script --idempotent), generá Backend/DatosIniciales.sql con los INSERT de los datos sembrados, para poder crear la base completa solo con archivos SQL.
9. Pruebas.md: ejecutá cada prueba de verdad y completá la columna "obtenido" solo con lo que respondió la API. Si algo no coincide con lo esperado, marcalo como fallo y avisame; no ajustes el esperado para que coincida.
10. Agregá a PROMPTS.md, textuales, el prompt de auditoría y este prompt.
11. No agregues funcionalidades nuevas. Al terminar, corré dotnet build y mostrame la lista de archivos que cambiaste.
