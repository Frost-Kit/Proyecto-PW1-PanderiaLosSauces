# 🥖 Panadería Los Sauces

Sistema web de gestión para **Panadería Los Sauces**, desarrollado con ASP.NET Core MVC y .NET 10. El proyecto utiliza Entity Framework Core para el acceso a datos y PostgreSQL como sistema gestor de base de datos.

## 🛠️ Tecnologías

- **Backend:** ASP.NET Core MVC (.NET 10).
- **ORM:** Entity Framework Core 10.
- **Base de datos:** PostgreSQL.
- **Control de versiones:** Git y GitHub.

## 📋 Requisitos previos

Antes de ejecutar el proyecto, asegúrate de tener instalado:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- [Git](https://git-scm.com/).
- Docker o Podman (recomendado), o instalar postgres nativamente.
- Un IDE o editor compatible: Visual Studio, Rider o VS Code.

## 🚀 Configuración inicial

1. Clonar el repositorio:

   ```bash
   git clone URL_DEL_REPOSITORIO
   cd PanaderiaLosSauces # opcional si fallan los dos siguientes
   ```

2. Restaurar las dependencias del proyecto:

   ```bash
   dotnet restore
   ```

3. Restaurar las herramientas locales de .NET:

   ```bash
   dotnet tool restore
   ```

   Esto instalará las herramientas declaradas en el manifiesto `dotnet-tools.json`, incluyendo Entity Framework Core CLI (`dotnet-ef`).


## ⚙️ Configuración de la conexión

La aplicación obtiene la cadena de conexión desde:

`PanaderiaLosSauces/appsettings.Development.json`

Ejemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=PanaderiaLosSaucesDb;Username=postgres;Password=TU_CLAVE"
  }
}
```

**Cada integrante debe configurar este archivo con sus propias credenciales.**

Este archivo es de configuración local y no debe subirse al repositorio con contraseñas reales.

## 🗃️ Migraciones de Entity Framework Core (Cuando ya avancemos con los Models)

Con PostgreSQL en funcionamiento y la cadena de conexión configurada, ejecutar las migraciones pendientes:

```bash
dotnet ef database update --project PanaderiaLosSauces/PanaderiaLosSauces.csproj
```
Para crear una nueva migración:

```bash
dotnet ef migrations add NombreDeLaMigracion --project PanaderiaLosSauces/PanaderiaLosSauces.csproj
```


Las migraciones deben compartirse mediante Git. Antes de crear una nueva, verifica que tengas actualizados los últimos cambios del repositorio.

## ▶️ Ejecutar el proyecto

Desde la raíz del repositorio:

```bash
dotnet run --project PanaderiaLosSauces/PanaderiaLosSauces.csproj
```

También puedes abrir el proyecto desde tu IDE y ejecutarlo normalmente.

## 🔐 Autenticación y módulos de Persona 1

El sistema incluye inicio de sesión por cookies con contraseñas almacenadas como hash SHA-256 (`Cuenta.VerificarAcceso()`). La pantalla de acceso está en `/cuentas/login` y el botón **Cerrar sesión** aparece en la barra de navegación cuando hay una sesión activa.

Cuentas de prueba incluidas en el seed:

| Usuario  | Contraseña   | Rol           |
|----------|--------------|---------------|
| `admin`  | `admin123`   | Administrador |
| `pvargas`| `panadero123`| Panadero      |
| `cflores`| `cajero123`  | Cajero        |

Módulos disponibles: **Cargos** (`/cargos`), **Personas** (`/personas`), **Clientes** (`/clientes`), **Personal** (`/personal`) y **Cuentas** (`/cuentas`), cada uno con su listado y formulario de creación.

## 📁 Estructura del proyecto

```text
PanaderiaLosSauces/
├── PanaderiaLosSauces/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Repositories/                    # Patrón Repository (interfaces e implementaciones)
│   ├── sql/                             # Para agregar datos de prueba rapido
│   ├── ViewModels/
│   ├── Views/
│   ├── wwwroot/
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs                              
├── dotnet-tools.json
├── .gitattributes
└── .gitignore
```

## 👥 Consideraciones para el equipo

- Todos debemos trabajar con .NET 10 y versiones compatibles de Entity Framework Core y Npgsql.
- No subir contraseñas, cadenas de conexión privadas ni archivos de configuración personal.
- Utilizar las herramientas locales del repositorio en lugar de instalar versiones globales diferentes.
- Mantener actualizadas las migraciones y compartirlas mediante Git.
- Antes de comenzar a trabajar, realizar `git pull` para obtener los últimos cambios de main, y crear una nueva rama para trabajar, o actualizar en la que ya se encuentran.

---

**Panadería Los Sauces**  
Proyecto de desarrollo de software.