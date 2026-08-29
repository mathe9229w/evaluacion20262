# TecnoGas Hogar — Portal de Solicitudes de Servicio Técnico

Prototipo de aplicación web MVC en **.NET 8 / C#** con **Entity Framework Core + SQLite**, control de versiones con **Git/GitHub** (ramas + Pull Requests) y despliegue en **Render** (con **Docker**).

> Ajustado a .NET 8 LTS. Las migraciones de EF Core no vienen incluidas en el repositorio a propósito: se generan localmente con `dotnet ef migrations add InitialCreate` (paso 4 de la guía) para asegurar compatibilidad exacta con la versión de SDK y paquetes instalados en tu máquina.

Repositorio: `evaluacion20262`

---

## 1. Descripción funcional

- **Registrar solicitud (Insert):** formulario con Cliente, Teléfono, Distrito, Tipo de servicio y Descripción → `SolicitudesController.Create()`.
- **Listar solicitudes (Select):** consulta a SQLite con EF Core, ordenada por fecha de registro → `SolicitudesController.Index()`.
- Solo se implementan **Insert** y **Select** (no Update ni Delete), sin autenticación, con validaciones simples vía `DataAnnotations`.

---

## 2. Uso de BD SQLite

- Motor: **SQLite**, archivo `tecnogas.db` generado automáticamente.
- Cadena de conexión (`appsettings.json`):

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=tecnogas.db"
}
```

- Configuración del proveedor en `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

- En Render/Docker, `tecnogas.db` se crea dentro del contenedor la primera vez que arranca la app (ver sección de migraciones). Para un prototipo esto es aceptable; si el servicio se reinicia sin un volumen persistente, la base se recrea vacía — se documenta como limitación conocida del entorno gratuito de Render.

---

## 3. Uso de EF Core — Insert y Select

**Entidad** (`Models/SolicitudServicio.cs`):

```csharp
public class SolicitudServicio
{
    public int Id { get; set; }
    [Required] public string Cliente { get; set; }
    [Required] public string Telefono { get; set; }
    [Required] public string Distrito { get; set; }
    [Required] public string TipoServicio { get; set; }
    public string Descripcion { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
```

**Insert** (`SolicitudesController.Create`, POST):

```csharp
_context.Add(solicitud);
await _context.SaveChangesAsync();
```

**Select** (`SolicitudesController.Index`):

```csharp
var solicitudes = await _context.Solicitudes
    .OrderByDescending(s => s.FechaRegistro)
    .ToListAsync();
```

**Migración inicial** (crea la base de datos y la tabla `Solicitudes`):

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

> Este repositorio ya incluye la migración `InitialCreate` en `Migrations/`. Si el modelo cambia, generar una nueva con `dotnet ef migrations add <Nombre>`.

En `Program.cs` se aplica automáticamente cualquier migración pendiente al iniciar la aplicación (`db.Database.Migrate();`), lo que garantiza que la base y la tabla existan tanto en local como en Render.

---

## 4. Manejo de ramas (Git)

Estructura de ramas usada en el desarrollo:

```
main
 └─ develop
     ├─ feature/modelo-sqlite        (Pregunta 1: entidad + DbContext + migración)
     ├─ feature/registro-solicitud   (Pregunta 2: formulario + Insert)
     └─ feature/listado-solicitudes  (Pregunta 3: vista + Select)
```

Flujo de trabajo seguido:

1. Se crea el proyecto base (`dotnet new mvc`) y se sube a `develop`.
2. Cada funcionalidad se desarrolla en su propia rama `feature/*`, creada desde `develop`:

   ```bash
   git checkout develop
   git checkout -b feature/modelo-sqlite
   # ... commits ...
   git push origin feature/modelo-sqlite
   ```

3. Se abre un **Pull Request** de cada rama `feature/*` hacia `develop` en GitHub.
4. Se revisa y se hace **merge** del PR a `develop`.
5. Se repite para `feature/registro-solicitud` y `feature/listado-solicitudes`.
6. Al finalizar todas las funcionalidades, se hace **merge de `develop` a `main`**.

Commits descriptivos utilizados (convención tipo *Conventional Commits*):

```
feat: crear proyecto base .NET 10 MVC
feat: configurar EF Core con SQLite
feat: implementar registro de solicitudes
feat: implementar listado de solicitudes
docs: agregar README con instrucciones de despliegue
```

No se generan conflictos intencionalmente porque cada rama `feature/*` toca archivos distintos (modelo/DbContext, controlador+vista de registro, controlador+vista de listado).

---

## 5. Fusiones con `main`

El **único** camino hacia `main` es a través de `develop` (nunca se hace merge directo de una rama `feature/*` a `main`):

```bash
# 1) Cada feature se integra primero a develop vía Pull Request (ver sección anterior)

# 2) Cuando develop está estable y probado, se fusiona a main:
git checkout main
git pull origin main
git merge develop
git push origin main
```

Para visualizar el historial de ramas y merges:

```bash
git log --graph --oneline --all
```

En GitHub, esto se ve reflejado en:
- La lista de **Pull Requests cerrados** (uno por cada `feature/*` → `develop`).
- Un PR final **`develop` → `main`** (o el merge directo documentado arriba).
- La vista **Network/Insights → Network graph** del repositorio, donde se aprecian las ramas convergiendo.

---

## 6. Uso de Docker

`Dockerfile` (multi-stage: build + runtime, imagen liviana):

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY *.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "TecnoGasHogar.dll"]
```

Comandos para probar la imagen localmente:

```bash
docker build -t tecnogas-hogar .
docker run -p 8080:8080 -e PORT=8080 tecnogas-hogar
# abrir http://localhost:8080
```

`Program.cs` lee la variable de entorno `PORT` (la que inyecta Render) para exponer Kestrel en el puerto correcto dentro del contenedor:

```csharp
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");
```

---

## 7. Publicación en GitHub

Pasos para publicar el código (asumiendo el repo local ya inicializado con `git init`):

```bash
git remote add origin https://github.com/<tu-usuario>/evaluacion20262.git
git branch -M main
git push -u origin main
git push -u origin develop
git push -u origin feature/modelo-sqlite
git push -u origin feature/registro-solicitud
git push -u origin feature/listado-solicitudes
```

Luego, desde la pestaña **Pull Requests** de GitHub:
1. `New pull request` → base `develop` ← compare `feature/modelo-sqlite` → **Create pull request** → **Merge pull request**.
2. Repetir para `feature/registro-solicitud` y `feature/listado-solicitudes`.
3. `New pull request` → base `main` ← compare `develop` → **Merge pull request**.

El repositorio final en GitHub debe mostrar: las 5 ramas, los Pull Requests (cerrados/mergeados) y un historial de commits descriptivo.

---

## 8. Publicación en Render

**Opción A — Web Service nativo (sin Docker), usando runtime .NET de Render:**

1. Crear cuenta/ingresar a [render.com](https://render.com) y conectar el repositorio de GitHub `evaluacion20262`.
2. **New → Web Service** → seleccionar el repositorio.
3. Configuración:
   - **Environment:** Docker *(recomendado, ver Opción B)* o .NET si el buildpack de Render lo soporta.
   - **Branch:** `main`.
   - **Build Command:** `dotnet publish -c Release -o out` *(si no se usa Docker)*.
   - **Start Command:** `dotnet out/TecnoGasHogar.dll` *(si no se usa Docker)*.
4. Variable de entorno `PORT` la asigna Render automáticamente; el código ya la lee.
5. **Create Web Service** → Render construye y expone una URL pública tipo `https://evaluacion20262.onrender.com`.

**Opción B — Usando el `Dockerfile` incluido (recomendado, más control del entorno):**

1. En Render: **New → Web Service** → conectar el repo `evaluacion20262`.
2. **Environment:** seleccionar **Docker** (Render detecta automáticamente el `Dockerfile` en la raíz).
3. **Branch:** `main`.
4. No es necesario definir Build/Start Command: los define el `Dockerfile` (`dotnet publish` en el build, `dotnet TecnoGasHogar.dll` en el runtime).
5. Render setea `PORT` automáticamente y lo pasa al contenedor.
6. **Create Web Service** → esperar el build → obtener la URL pública.

Al finalizar, verificar en la URL pública:
- `/Solicitudes/Create` → registra una nueva solicitud (Insert funcionando).
- `/Solicitudes` → lista las solicitudes guardadas (Select funcionando, reflejando lo insertado).

---

## 9. Cómo ejecutar el proyecto en local

```bash
dotnet restore
dotnet ef database update      # crea tecnogas.db aplicando la migración InitialCreate
dotnet run
# abrir la URL que indique la consola (por ejemplo http://localhost:5000)
```

---

## 10. Entregables

- **Repositorio GitHub:** `https://github.com/<tu-usuario>/evaluacion20262` (ramas, Pull Requests y merges visibles).
- **Aplicación publicada en Render:** `https://evaluacion20262.onrender.com` *(reemplazar por la URL real asignada por Render)*.
