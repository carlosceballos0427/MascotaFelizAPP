# Mascota Feliz

Aplicación .NET (C#) para la gestión de una veterinaria: propietarios, mascotas,
veterinarios y consultas. Arquitectura por capas en una solución (`MascotaFeliz.App.sln`).

## Estructura (capas de la solución)

- `MascotaFeliz.App.Dominio/` — entidades del dominio (modelos)
- `MascotaFeliz.App.Persistencia/` — acceso a datos (repositorios / EF Core)
- `MascotaFeliz.App.Servicios/` — lógica de negocio
- `MascotaFeliz.App.Frontend/` — aplicación web Razor Pages (Startup.cs → .NET Core 3.x/5)
- `MascotaFeliz.App.Consola/` — cliente de consola para pruebas
- `FrontEnd/` — maquetas HTML/CSS estáticas (prototipo, no es la app real)

## Comandos

```bash
dotnet build MascotaFeliz.App.sln                    # compilar la solución
dotnet run --project MascotaFeliz.App.Frontend       # ejecutar la web (puerto 5000)
```

**OJO**: el SDK de .NET NO está instalado en WSL (verificado 2026-07-07). Para trabajar
en este proyecto hay que instalarlo primero (`sudo apt install dotnet-sdk-8.0` puede
requerir ajustar el TargetFramework del proyecto, que es antiguo) o compilar desde Windows.
Por eso no hay `.claude/launch.json`.

## Reglas de estilo de código (OBLIGATORIAS)

Todo el código debe quedar documentado en español:

- **Cada clase y método** → comentario XML (`/// <summary>`) con qué hace, parámetros y retorno.
- **Cada bucle** → comentario de una línea: qué recorre y para qué.
- **Cada línea/expresión compleja** (LINQ, queries) → comentario explicativo.
- **Bloques de HTML/CSS** → comentario de sección describiendo su propósito.

## Contexto adicional

- Proyecto académico/antiguo: confirmar el alcance antes de refactorizar.
- Idioma del proyecto: español (respuestas, comentarios y documentación en español).
