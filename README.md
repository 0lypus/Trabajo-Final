# Sistema de gestión de gimnasio — Programación II

Trabajo práctico integrador individual. Web API .NET 8 + SQL Server/EF Core + frontend HTML/CSS/JS vainilla.
**Un solo proyecto de backend** (`Backend/Gimnasio.csproj`): las capas son carpetas, no proyectos separados.

## 1. Problemática y solución

Un gimnasio necesita llevar el registro de socios, clases e inscripciones sin depender de planillas:
controlar quién está al día, cuántos cupos quedan por clase y evitar inscripciones duplicadas.
Se desarrolla una API REST con reglas de negocio centralizadas y una interfaz web simple para operar.

## 2. Estructura (arquitectura por capas)

```
Trabajo-Final/
├── Backend/                            ← UN solo proyecto: Gimnasio.csproj
│   ├── Program.cs                       Composición (DI, CORS, Swagger, migraciones)
│   ├── Controllers/                     Capa Controllers: un controller singular por entidad
│   ├── Entities/                        Capa Entities: entidades, interfaces de repositorio y excepciones
│   ├── Business/                        Capa Business: servicios y DTOs en DTO<Entidad>/
│   ├── Data/                            Capa Data: AppDbContext, repositorios, migraciones, seed
│   ├── appsettings.json                 Cadena de conexión y configuración
│   ├── Gimnasio.http                    Requests listas para probar
│   ├── ScriptBaseDatos.sql              Script de esquema generado con dotnet ef
│   └── DatosIniciales.sql               INSERT de los datos sembrados
├── Frontend/                            index.html, socios.html, clases.html,
│                                        inscripciones.html, profesores.html, css/, js/
├── Pruebas.md                           Pruebas ejecutadas contra la API
└── PROMPTS.md                           Historial de prompts
```

Esquema respetando las carpetas originales (`Data`, `Entities`, `Business`, `Controllers`):

```
Controllers  ──► Business ──► Entities
     │             ▲             ▲
     └──────────► Data ──────────┘
```

| Capa (carpeta) | Responsabilidad |
|---|---|
| `Entities` | `Persona`, `Socio`, `Profesor`, `Clase`, `Inscripcion`; interfaces `ISocioRepositorio`, `IClaseRepositorio`, `IInscripcionRepositorio` e `IProfesorRepositorio`; excepciones de dominio |
| `Business` | DTOs con DataAnnotations en `DTOs/DTO<Entidad>/` (`GetResponse...`, `PostRequest...`, `PutRequest...`) y servicios de caso de uso. Cada servicio recibe sus repositorios por constructor, implementa su CRUD, convierte sus entidades a DTO y valida su propia lógica |
| `Data` | `AppDbContext` (EF Core), repositorios concretos con `Include`, migraciones y datos iniciales |
| `Controllers` / `Program.cs` | Endpoints REST, códigos de estado, CORS y Swagger. Cada controller maneja sus errores con `try/catch` y `ILogger` |

## 3. Entidades y relaciones

- **Persona** (abstracta, tabla `Personas` con discriminador TPH): `Id`, `Nombre`, `Apellido`, `Email`, `Telefono`.
  - **Socio**: `NumeroSocio`, `FechaVencimiento`.
  - **Profesor**: `Especialidad`.
- **Clase**: `Id`, `Nombre`, `Descripcion`, `FechaHora`, `DuracionMinutos`, `CupoMaximo`, `ProfesorId`.
- **Inscripcion**: `Id`, `SocioId`, `ClaseId`, `FechaInscripcion`, `Estado` (Confirmada/Cancelada).

Relaciones: un Profesor dicta muchas Clases; una Clase tiene muchas Inscripciones; un Socio tiene muchas
Inscripciones. Las bajas se restringen con `DeleteBehavior.Restrict`. Los duplicados de número de socio y de
inscripción se controlan en los servicios, sin índices únicos en la base.

## 4. Conceptos de POO aplicados

| Concepto | Dónde | Utilidad concreta |
|---|---|---|
| Herencia | `Socio : Persona`, `Profesor : Persona` | Datos comunes de personas en una sola tabla (TPH) y comportamiento compartido |
| Clase abstracta | `Persona` (con `ObtenerIdentificacion()` abstracto) | No se instancia; define el contrato que cumplen `Socio` y `Profesor` |
| Interfaces propias | `ISocioRepositorio`, `IClaseRepositorio`, `IInscripcionRepositorio`, `IProfesorRepositorio` | Desacoplan Business de EF Core: los servicios reciben la interfaz y no conocen `DbContext` |
| Encapsulamiento | Campos privados con propiedades `get/set` explícitas, validaciones dentro de las entidades | El estado sólo cambia mediante métodos (`Renovar`, `Cancelar`, `ActualizarDatos`) |
| Polimorfismo | `Persona.ObtenerIdentificacion()` y repositorios concretos detrás de cada interfaz | Socio devuelve `S-001 - Martina Gómez`; Profesor devuelve `Prof. Ana López (Yoga y pilates)` |

## 5. Lógica de negocio (más allá del CRUD)

`InscripcionService.ValidarInscripcion` (método privado) aplica tres validaciones antes de confirmar:

1. El socio debe tener vencimiento mayor o igual a hoy.
2. Las inscripciones confirmadas deben ser menos que `CupoMaximo`.
3. El socio no puede repetirse en la misma clase.

También: `GET /Socio/vencidos` (LINQ), `POST /Socio/{id}/renovar`, prevención de bajas con
inscripciones registradas (confirmadas o canceladas) y cálculo de cupos disponibles recorriendo las
inscripciones confirmadas con un `Dictionary<int, int>`.

## 6. Configuración y ejecución

Requisitos: **.NET SDK 8**, **SQL Server** y **Entity Framework Core 8** (herramienta local declarada en `Backend/dotnet-tools.json`).

1. **Cadena de conexión**: editar `Backend/appsettings.json` → `ConnectionStrings:GimnasioDb`.
   Viene como plantilla funcional para `localhost\SQLEXPRESS` con autenticación de Windows.
   También se puede sobrescribir con la variable de entorno `ConnectionStrings__GimnasioDb`.
2. **Restaurar la herramienta EF y aplicar migraciones**:
   ```powershell
   cd Backend
   dotnet tool restore
   dotnet dotnet-ef database update --project Gimnasio.csproj --startup-project Gimnasio.csproj
   ```
   (La API también aplica migraciones y siembra datos de prueba al iniciar, según `AplicarMigracionesAlIniciar`.)
3. **Alternativa con archivos SQL**: ejecutar `Backend/ScriptBaseDatos.sql` y después
   `Backend/DatosIniciales.sql` sobre una base vacía llamada `GimnasioDb`. El script de esquema se generó con
   `dotnet ef migrations script --idempotent`.
4. **Ejecutar backend**:
   ```powershell
   dotnet run --project Backend/Gimnasio.csproj --launch-profile http
   ```
   Swagger: `http://localhost:5064/swagger`.
5. **Ejecutar frontend** (otra terminal):
   ```powershell
   cd Frontend
   python -m http.server 5500
   ```
   Abrir `http://localhost:5500`. Sirve cualquier servidor estático; incluso se puede abrir
   `Frontend/index.html` directamente porque la API habilita CORS para desarrollo.
   Si el backend está en otra URL, editar `API_URL` en `js/comun.js`.
   La interfaz está dividida en páginas (`index.html`, `socios.html`, `clases.html`,
   `inscripciones.html`, `profesores.html`), cada una con su archivo en `js/` y los helpers compartidos en
   `js/comun.js`. Incluye formularios reutilizables para alta/edición, selects cargados desde la API,
   filtro por socio, renovación, cancelación y confirmación de inscripciones, y botón «Detalle» de profesores.

## 7. Endpoints REST

| Método | Ruta | Respuesta |
|---|---|---|
| GET | `/Socio`, `/Socio/vencidos`, `/Socio/{id}` | 200 |
| POST | `/Socio`, `/Socio/{id}/renovar` | 201 / 204 |
| PUT / DELETE | `/Socio/{id}` | 204 |
| GET | `/Clase`, `/Clase/{id}` | 200 (con cupos) |
| POST / PUT / DELETE | `/Clase[/{id}]` | 201 / 204 |
| GET | `/Inscripcion?socioId=`, `/Inscripcion/{id}` | 200 |
| POST / PUT / DELETE | `/Inscripcion[/{id}]` | 201 / 204 |
| GET | `/Profesor[/{id}]` | 200 (catálogo de sólo lectura) |

Códigos de error: **400** validación, **404** no encontrado, **409** regla de negocio,
**500** error interno. Cada acción de los controllers captura las excepciones, registra con `ILogger` y
devuelve `{ "error": "mensaje" }`. Los errores automáticos de DataAnnotations los devuelve
`[ApiController]` como `ProblemDetails`.

## 8. Pruebas

Las pruebas ejecutadas contra la API están en `Pruebas.md`, con la petición, el resultado esperado y el
resultado obtenido. Cubren los tres CRUD, los códigos 400/404/409/500, las validaciones de negocio,
las bajas con inscripciones confirmadas y canceladas, y el catálogo de profesores.

También está `Backend/Gimnasio.http` con una petición por endpoint y por caso de error para ejecutar desde
VS Code o Visual Studio.

## 9. Convenciones de código

El estilo adoptado sigue la forma de escribir y la organización del repositorio de referencia indicado en
`PROMPTS.md`:

- Una instrucción por línea, llaves siempre en líneas propias y variables intermedias antes del `return`.
- Una validación por `if`, con su propio mensaje; sin ternarios ni `switch` expressions.
- Sintaxis acotada a lo visto en clase: namespaces con llaves, sin `sealed`, `nameof`, tipos anulables
  ni `using var`; los `DbSet` se declaran con `get`.
- Entidades con campos privados, propiedades `get/set` explícitas y strings inicializados con `string.Empty`.
- Repositorios concretos con una interfaz chica no genérica por entidad, registrados con `AddScoped`.
- Servicios y controladores con nombres de acción del repositorio (`GetAll`, `GetById`, `Add...`,
  `UpdateAsync`, `DeleteAsync`) y una clase por archivo en `Business/DTOs/DTO<Entidad>/`.
- LINQ únicamente para consultar la base de datos. El mapeo de entidades a DTOs se hace con `foreach`.
- Cada controller usa `try/catch`, `ILogger` y devuelve 400, 404, 409 o 500 según corresponda.
- JavaScript vainilla, sin módulos ES, con funciones globales por página, `var`, `async`/`await` y
  `try`/`catch`; los datos de la API se insertan con `textContent` y no con `innerHTML`.
- Sin comentarios en el código: la explicación está en este README, en `Pruebas.md` y en `PROMPTS.md`
  (los archivos autogenerados de `Data/Migrations` son la excepción).
