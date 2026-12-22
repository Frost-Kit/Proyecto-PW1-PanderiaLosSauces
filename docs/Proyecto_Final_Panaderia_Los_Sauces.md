# Proyecto final: Sistema de gestión para Panadería Los Sauces

**Asignatura:** Proyecto final de la materia

**Fecha de elaboración:** 22 de diciembre de 2026

**Repositorio analizado:** `Proyecto-PW1-PanderiaLosSauces`

**Estado de la evidencia:** análisis estático del código; las pruebas de ejecución y sus capturas quedan pendientes.

## 2. Introducción

Panadería Los Sauces necesita coordinar sus operaciones diarias: catálogo, clientes y personal; compras de insumos; recetas y lotes de producción; y ventas. El repositorio implementa una aplicación web para centralizar esos registros sobre PostgreSQL y consultar indicadores operativos.

El **MVP** comprende:

- Mantenimiento de categorías, productos, insumos, proveedores, personas, clientes, personal, cargos y cuentas.
- Gestión de recetas y lotes de productos o insumos.
- Registro y consulta de compras con sus detalles, y de ventas con sus detalles.
- Inicio de sesión, roles y control de acceso en algunos módulos.
- Panel de indicadores de ventas y compras, más descargas de informes en PDF y Excel.

La **Fase 2** propuesta comprende completar y probar la autorización por rol en todos los módulos, reforzar la gestión de secretos y el despliegue, automatizar pruebas, ampliar los filtros de análisis, y consolidar controles de integridad para recetas y trazabilidad de lotes. Se presenta como evolución recomendada, no como funcionalidad ya entregada.

## 3. Planteamiento del problema

El sistema aborda el riesgo operativo de mantener dispersa la información de productos, existencias, compras, producción y ventas: esa fragmentación dificulta consultar datos consistentes, reconstruir movimientos y obtener rápidamente un resumen del negocio. El repositorio demuestra que esas áreas se contemplaron en la solución, pero no contiene entrevistas, mediciones de tiempos ni una línea base de la organización; por ello, no se atribuyen al proyecto ahorros o mejoras cuantificadas que no hayan sido medidos.

**Vínculo con los Objetivos de Desarrollo Sostenible:**

- **ODS 8 — Trabajo decente y crecimiento económico:** digitalizar procesos administrativos y disponer de información de ventas y compras puede apoyar una operación más organizada y decisiones de negocio mejor informadas. El sistema es una herramienta habilitadora; no demuestra por sí mismo creación de empleo ni crecimiento económico.
- **ODS 9 — Industria, innovación e infraestructura:** la aplicación adopta una solución digital basada en tecnologías web y una base de datos relacional para apoyar la modernización de procesos de una pequeña organización.

## 4. Objetivos

### Objetivo general (SMART)

Al cierre de la entrega académica, entregar una aplicación web MVC conectada a PostgreSQL que cubra cinco flujos operativos —catálogo, compras, ventas, recetas y lotes—, muestre un dashboard con indicadores y gráficos, y genere cuatro informes descargables: ventas en PDF y Excel, y compras en PDF y Excel. El cumplimiento se mide con una lista de aceptación de esos flujos, el dashboard y las cuatro descargas, verificando pantallas, rutas, servicios, repositorios, migraciones y archivos generados; no se afirma un nivel de rendimiento o impacto que no haya sido medido.

### Objetivos específicos

1. Organizar el código en controladores, modelos de dominio, ViewModels, servicios y repositorios para separar presentación, reglas de aplicación y acceso a datos.
2. Modelar las entidades operativas y sus relaciones en Entity Framework Core, y administrar la evolución del esquema mediante migraciones.
3. Implementar formularios con validación de datos para reducir entradas incompletas o fuera de rango.
4. Proveer registro y consulta de operaciones de compra y venta, así como datos de apoyo para el control de producción y existencias.
5. Incorporar autenticación con ASP.NET Core Identity y controles de autorización, identificando y cerrando las áreas que todavía no están protegidas uniformemente.
6. Presentar un dashboard y permitir la exportación de informes de ventas y compras en PDF y Excel.

## 5. Descripción técnica

### Stack y organización por capas

| Componente | Tecnología o responsabilidad |
|---|---|
| Aplicación web | ASP.NET Core MVC sobre .NET 10; vistas Razor y rutas MVC |
| Persistencia | Entity Framework Core 10, proveedor Npgsql y PostgreSQL |
| Modelos / POCO | Entidades del dominio como `Venta`, `Compra`, `Producto`, `Lote` y `Persona`; Identity mediante `UsuarioAplicacion` |
| ViewModels / DTOs | Modelos de entrada y presentación con anotaciones de validación; DTOs específicos para dashboard e informes |
| Controllers | Reciben solicitudes, validan modelos y seleccionan vistas o respuestas HTTP |
| Services | Orquestan operaciones de negocio; destacan gestión de cuentas, catálogos y reportes |
| Repositories | Encapsulan consultas y persistencia sobre el `DbContext`, con interfaces e implementaciones |
| Informes | ClosedXML para Excel y QuestPDF para PDF |
| Interfaz | Razor, Bootstrap, CSS propio y JavaScript; Chart.js se carga desde CDN para gráficos |

El flujo esperado es **Vista → Controller → Service (cuando aplica) → Repository → DbContext/PostgreSQL**. No todos los módulos siguen exactamente la misma ruta: algunos controladores consumen repositorios directamente y otros usan servicios. Los ViewModels evitan enlazar directamente varias pantallas a las entidades persistidas; los DTOs de reportes transportan datos agregados.

### Diagrama Entidad–Relación (DER) final

El esquema representa las entidades de negocio y las relaciones reconocidas por el modelo/migraciones. En `Personas`, EF Core usa herencia TPH: `Persona`, `Cliente` y `Personal` comparten una tabla y se distinguen mediante `Discriminator`. Las líneas punteadas indican asociaciones sugeridas por campos identificadores cuyo vínculo no aparece como restricción relacional en el snapshot final de EF Core; se recomienda revisarlas antes de depender de integridad referencial en producción.

```mermaid
erDiagram
    CATEGORIAS ||--o{ PRODUCTOS : clasifica
    CATEGORIAS ||--o{ INSUMOS : clasifica
    CARGOROLES ||--o{ PERSONAS : asigna_a_personal
    PERSONAS ||--o{ USUARIOS : puede_tener
    PERSONAS ||--o{ VENTAS : cliente
    PERSONAS ||--o{ VENTAS : personal
    PERSONAS ||--o{ COMPRAS : personal
    PROVEEDORES ||--o{ COMPRAS : abastece
    COMPRAS ||--o{ DETALLESCOMPRA : contiene
    INSUMOS ||--o{ DETALLESCOMPRA : comprado
    VENTAS ||--o{ DETALLESVENTA : contiene
    PRODUCTOS ||--o{ DETALLESVENTA : vendido
    LOTES ||--o| LOTESINSUMO : clasifica
    LOTES ||--o| LOTESPRODUCTO : clasifica
    PRODUCTOS ||..o{ LOTESPRODUCTO : identifica_producto
    RECETAS ||..o{ DETALLESRECETA : define
    INSUMOS ||..o{ DETALLESRECETA : ingrediente
    LOTESINSUMO }o..|| INSUMOS : identifica_insumo
    LOTESINSUMO }o..|| DETALLESCOMPRA : origen_compra
    LOTESPRODUCTO ||--o{ DETALLESVENTA : lote_vendido

    PERSONAS {
        int Id PK
        string Discriminator
        string Nombre
        string DocumentoIdentidad
        byte Estado
    }
    PRODUCTOS {
        int Id PK
        int CategoriaId FK
        string Nombre
        decimal PrecioVenta
        int StockActual
    }
    INSUMOS {
        int Id PK
        int CategoriaId FK
        string Nombre
        string UnidadMedida
        int StockActual
    }
    COMPRAS {
        int Id PK
        int ProveedorId FK
        int PersonalId FK
        datetime FechaCompra
        decimal Total
    }
    DETALLESCOMPRA {
        int Id PK
        int CompraId FK
        int InsumoId FK
        decimal Cantidad
        decimal CostoUnitario
    }
    VENTAS {
        int Id PK
        int ClienteId FK
        int PersonalId FK
        datetime FechaVenta
        decimal Total
    }
    DETALLESVENTA {
        int Id PK
        int VentaId FK
        int ProductoId FK
        int LoteProductoId FK
        int Cantidad
        decimal Subtotal
    }
    LOTES {
        int Id PK
        string CodigoLote
        string TipoLote
        datetime FechaVencimiento
        decimal CantidadActual
    }
    RECETAS {
        int Id PK
        int ProductoId
        string Indicaciones
    }
    DETALLESRECETA {
        int Id PK
        int RecetaId
        int InsumoId
        decimal CantidadRequerida
    }
```

La base incluye además las tablas estándar de ASP.NET Core Identity para usuarios, roles, claims y sus asociaciones. El DER se enfoca en el modelo operativo; no enumera cada tabla interna de Identity.

### Esquema de seguridad observado

- Autenticación mediante ASP.NET Core Identity y cookies; la cookie expira a las 8 horas y tiene renovación deslizante.
- Bloqueo configurado después de cinco intentos fallidos durante diez minutos. La contraseña exige longitud mínima de seis caracteres, pero no exige mayúsculas ni caracteres especiales.
- Los roles se sincronizan desde cargos activos y se crean algunos usuarios demostrativos solo en entorno de desarrollo. La contraseña inicial del administrador puede obtenerse de configuración; en Development existe un valor alternativo por defecto en el código.
- `CuentaController`, `CargoRolController`, `RecetaController`, `LoteController` y `ReportesController` incluyen controles `[Authorize]` con distintos alcances. El resto de controladores no presenta una política uniforme de autorización en el código inspeccionado.
- Los POST examinados utilizan `[ValidateAntiForgeryToken]`. Se recomienda verificar que todos los formularios mutables queden cubiertos en pruebas de integración.
- El pipeline redirige a HTTPS y usa HSTS fuera de Development.
- **Riesgo de configuración:** `appsettings.json` versionado contiene una cadena de conexión con contraseña en texto plano. No se reproduce aquí. Debe retirarse del historial/configuración compartida, rotarse y reemplazarse por User Secrets o variables/secretos de entorno.

## 6. Pruebas de Software (QA)

No se encontraron proyectos de pruebas automatizadas ni evidencias de ejecución QA almacenadas en el repositorio. La siguiente matriz distingue lo comprobado mediante lectura estática de lo que requiere una ejecución real; por tanto, no constituye una certificación funcional.

| Área | Comprobación y evidencia de código | Resultado actual | Captura / evidencia de ejecución |
|---|---|---|---|
| Seguridad: autenticación | Configuración de Identity, bloqueo y cookies en `PanaderiaLosSauces/Program.cs`; flujo de inicio de sesión en `PanaderiaLosSauces/Controllers/CuentaController.cs` y `PanaderiaLosSauces/Services/GestionCuentaService.cs` | Configuración inspeccionada. No se ejecutó prueba de inicio de sesión ni de bloqueo. | Pendiente: capturar login correcto, credenciales incorrectas y respuesta tras intentos fallidos. |
| Seguridad: autorización | Atributos `[Authorize]` por controlador y rol; revisión de controladores del proyecto | Protección parcial identificada; no se verificó acceso anónimo/por rol en ejecución. | Pendiente: capturar redirección al login y acceso denegado con cuenta sin rol autorizado. |
| Seguridad: POST/CSRF | Atributos `[ValidateAntiForgeryToken]` presentes en controladores con operaciones mutables | Protección presente en los métodos inspeccionados; cobertura integral no probada. | Pendiente: capturar rechazo de POST sin token y operación válida con token. |
| Validaciones | DataAnnotations en `PanaderiaLosSauces/ViewModels/CompraViewModel.cs`, `InsumoViewModel.cs`, `ProveedorCreateViewModel.cs`, `PersonalViewModel.cs` y otros ViewModels | Reglas estáticas localizadas; casos límite y validación servidor/cliente no ejecutados. | Pendiente: capturar formulario con campos obligatorios vacíos y valores fuera de rango. |
| Reportes | `PanaderiaLosSauces/Controllers/ReportesController.cs`, `PanaderiaLosSauces/Services/ReporteService.cs`, `PanaderiaLosSauces/Repositories/ReporteRepository.cs`; endpoints PDF/XLSX y agregaciones del dashboard | Implementación localizada; archivos generados, contenido y totales no verificados contra una BD ejecutable. | Pendiente: capturar dashboard y descarga/apertura de los cuatro informes. |
| Responsividad | `PanaderiaLosSauces/Views/Shared/_Layout.cshtml` incluye viewport; vistas usan Bootstrap y tablas `.table-responsive` | Uso de clases responsive confirmado en código; no se midió en viewport móvil/tablet. | Pendiente: capturar dashboard y listado a 390 px y escritorio, comprobando navegación y tablas. |
| Integridad del DER | Snapshot de migración, `PanaderiaLosSauces/Data/PanaderiaLosSaucesDbContext.cs` y entidades de `PanaderiaLosSauces/Models/` | Relaciones principales leídas; algunos identificadores de receta/lotes no aparecen como FK en el snapshot. | Evidencia estática: incluir el DER de esta sección; pendiente confirmar esquema desplegado contra migraciones. |

**Limitación de ejecución:** no fue posible compilar ni levantar la aplicación durante esta elaboración. El intento `dotnet build --no-restore` terminó porque no existía `project.assets.json`; la restauración necesaria fue cancelada y no se ejecutó contra una base de datos. En consecuencia, no se adjuntan capturas de una interfaz realmente ejecutada ni se atribuyen resultados aprobados a pruebas no realizadas.

Para cerrar QA, ejecutar la aplicación con PostgreSQL configurado mediante secretos locales, correr cada caso de la tabla y guardar capturas reales (sin credenciales ni datos personales) en `docs/evidencias/`, indicando fecha, ambiente, usuario/rol de prueba y resultado esperado/obtenido.

## 7. Conclusiones y recomendaciones

El MVP materializa una base funcional para organizar procesos centrales de la panadería y consultar reportes operativos: hay módulos de catálogo, compras, ventas, producción, cuentas y exportación. Frente al objetivo SMART, el código contiene los componentes y rutas que permiten verificar el alcance definido; sin una ejecución integral contra PostgreSQL y evidencia QA, no puede afirmarse que todos los flujos estén operativos de extremo a extremo.

Recomendaciones prioritarias:

1. Rotar la credencial de base de datos expuesta en la configuración versionada y gestionar secretos fuera del repositorio.
2. Aplicar autorización por política/rol a todos los módulos y auditar explícitamente los permisos por operación.
3. Completar las restricciones FK faltantes de recetas y asociaciones de lotes, generar migración y validar reglas de borrado y consistencia.
4. Añadir pruebas unitarias y de integración para autenticación, permisos, validaciones, inventario, ventas, compras y exportaciones; registrar resultados y capturas reproducibles.
5. Probar interfaz y accesibilidad en móvil y escritorio; verificar que el dashboard y formularios sigan siendo utilizables cuando fallen la API o la carga de gráficos externos.
6. Para una Fase 2, agregar filtros por fechas/categorías, auditoría de cambios, respaldos y restauración probada, y un flujo de despliegue con configuración segura.
