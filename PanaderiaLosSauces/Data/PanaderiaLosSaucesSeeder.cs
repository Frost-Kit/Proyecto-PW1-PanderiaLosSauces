using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Data;

/// <summary>
/// Datos iniciales realistas para Panadería Los Sauces (Tarija, Bolivia).
/// Preserva los IDs semilla previos (CargoRol 1..5, Personal 1..5, Cliente 6..8,
/// LoteProducto 1..2, LoteInsumo 3, Compras/Ventas/Detalles 1..3) para garantizar
/// migraciones limpias sobre bases existentes sin conflictos de llaves foráneas.
/// </summary>
public static class PanaderiaLosSaucesSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedCargoRoles(modelBuilder);
        SeedCategorias(modelBuilder);
        SeedProveedores(modelBuilder);
        SeedPersonal(modelBuilder);
        SeedClientes(modelBuilder);
        SeedInsumos(modelBuilder);
        SeedProductos(modelBuilder);
        SeedRecetas(modelBuilder);
        SeedDetallesReceta(modelBuilder);
        SeedComprasYDetalles(modelBuilder);
        SeedLotesYRelaciones(modelBuilder);
        SeedVentasYDetalles(modelBuilder);
    }

    // 1. CargoRoles (20 registros; IDs 1..5 preservados para SeedingInicial / Identity)
    private static void SeedCargoRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CargoRol>().HasData(
            new CargoRol { Id = 1, Nombre = "Administrador", Descripcion = "Control total del sistema, finanzas y gestión general", Estado = 1 },
            new CargoRol { Id = 2, Nombre = "Panadero", Descripcion = "Encargado de producción, amasado, recetas y lotes", Estado = 1 },
            new CargoRol { Id = 3, Nombre = "Sistemas", Descripcion = "Soporte técnico, infraestructura y administración de cuentas", Estado = 1 },
            new CargoRol { Id = 4, Nombre = "RRHH", Descripcion = "Gestión del personal, turnos, contratos y asistencias", Estado = 1 },
            new CargoRol { Id = 5, Nombre = "Cajero", Descripcion = "Atención al cliente en mostrador y registro de ventas", Estado = 1 },
            new CargoRol { Id = 6, Nombre = "Maestro Panadero", Descripcion = "Dirección técnica del obrador y control de masa madre", Estado = 1 },
            new CargoRol { Id = 7, Nombre = "Maestro Pastelero", Descripcion = "Elaboración de tortas, pastelería fina y postres fríos", Estado = 1 },
            new CargoRol { Id = 8, Nombre = "Pastelero", Descripcion = "Preparación de masas dulces, rellenos y tartas diarias", Estado = 1 },
            new CargoRol { Id = 9, Nombre = "Hornero", Descripcion = "Control de temperatura, vapor y tiempos de cocción en hornos", Estado = 1 },
            new CargoRol { Id = 10, Nombre = "Amasador", Descripcion = "Pesaje de insumos, mezclado y fermentación de masas base", Estado = 1 },
            new CargoRol { Id = 11, Nombre = "Repostero", Descripcion = "Producción de galletas, alfajores y masitas tradicionales", Estado = 1 },
            new CargoRol { Id = 12, Nombre = "Decorador de Tortas", Descripcion = "Acabado artístico, glaseados y pedidos personalizados", Estado = 1 },
            new CargoRol { Id = 13, Nombre = "Ayudante de Panadería", Descripcion = "Apoyo en boleado, estibado de latas y limpieza de obrador", Estado = 1 },
            new CargoRol { Id = 14, Nombre = "Ayudante de Pastelería", Descripcion = "Preparación de ingredientes, frutas y montaje de postres", Estado = 1 },
            new CargoRol { Id = 15, Nombre = "Encargado de Compras", Descripcion = "Negociación con proveedores y reposición de insumos", Estado = 1 },
            new CargoRol { Id = 16, Nombre = "Almacenero", Descripcion = "Recepción, almacenamiento FEFO y control de stock de insumos", Estado = 1 },
            new CargoRol { Id = 17, Nombre = "Control de Calidad", Descripcion = "Supervisión de inocuidad, fechas de vencimiento y mermas", Estado = 1 },
            new CargoRol { Id = 18, Nombre = "Despachador", Descripcion = "Empaque de productos terminados y preparación de pedidos", Estado = 1 },
            new CargoRol { Id = 19, Nombre = "Repartidor", Descripcion = "Entrega de pedidos a cafeterías, hoteles y clientes mayoristas", Estado = 1 },
            new CargoRol { Id = 20, Nombre = "Supervisor de Turno", Descripcion = "Coordinación operativa del equipo en madrugada y tarde", Estado = 1 }
        );
    }

    // 2. Categorias (20 registros: productos de panadería/pastelería e insumos)
    private static void SeedCategorias(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Panes Artesanales", Descripcion = "Panes de corteza crujiente y miga tradicional horneados al día", Estado = 1 },
            new Categoria { Id = 2, Nombre = "Pastelería y Masas", Descripcion = "Empanadas horneadas, facturas y masas dulces o saladas", Estado = 1 },
            new Categoria { Id = 3, Nombre = "Insumos de Panadería", Descripcion = "Materia prima general y huevos frescos para producción diaria", Estado = 1 },
            new Categoria { Id = 4, Nombre = "Panes Integrales y Especiales", Descripcion = "Panes de grano entero, avena, semillas y fermentación lenta", Estado = 1 },
            new Categoria { Id = 5, Nombre = "Bollería y Hojaldres", Descripcion = "Medialunas, croissants, rollos de canela y masas laminadas", Estado = 1 },
            new Categoria { Id = 6, Nombre = "Tortas y Pasteles", Descripcion = "Tortas enteras, bizcochos y pastelería para celebraciones", Estado = 1 },
            new Categoria { Id = 7, Nombre = "Galletas y Masitas Secas", Descripcion = "Alfajores, galletas caseras y masitas tradicionales de mantequilla", Estado = 1 },
            new Categoria { Id = 8, Nombre = "Masas Típicas Bolivianas", Descripcion = "Cuñapés, salteñas, humintas, rosquetes y empanadas blanqueadas", Estado = 1 },
            new Categoria { Id = 9, Nombre = "Panes de Molde y Sándwich", Descripcion = "Panes lactales, integrales de molde y brioche para hamburguesa", Estado = 1 },
            new Categoria { Id = 10, Nombre = "Postres Fríos y Tartas", Descripcion = "Pies, cheesecakes, tartaletas frutales y postres refrigerados", Estado = 1 },
            new Categoria { Id = 11, Nombre = "Bocaditos para Eventos", Descripcion = "Bandejas de bocaditos salados y dulces para reuniones y catering", Estado = 1 },
            new Categoria { Id = 12, Nombre = "Panadería de Temporada", Descripcion = "Panetones, roscas festivas y especialidades de época", Estado = 1 },
            new Categoria { Id = 13, Nombre = "Harinas y Cereales", Descripcion = "Harinas de trigo 000, 0000, integral, almidón de yuca y avena", Estado = 1 },
            new Categoria { Id = 14, Nombre = "Lácteos y Derivados", Descripcion = "Mantequilla, leche fresca, crema de leche, quesos y dulce de leche", Estado = 1 },
            new Categoria { Id = 15, Nombre = "Endulzantes y Azúcares", Descripcion = "Azúcar blanca, morena, impalpable y miel natural de abeja", Estado = 1 },
            new Categoria { Id = 16, Nombre = "Levaduras y Leudantes", Descripcion = "Levadura fresca prensada, levadura seca y polvo de hornear", Estado = 1 },
            new Categoria { Id = 17, Nombre = "Chocolates y Cacao", Descripcion = "Cacao amargo en polvo y chocolates de cobertura para repostería", Estado = 1 },
            new Categoria { Id = 18, Nombre = "Frutas y Frutos Secos", Descripcion = "Nueces, almendras, pasas y frutas confitadas seleccionadas", Estado = 1 },
            new Categoria { Id = 19, Nombre = "Grasas y Aceites", Descripcion = "Manteca vegetal, margarina de hojaldre y aceites refinados", Estado = 1 },
            new Categoria { Id = 20, Nombre = "Especias y Esencias", Descripcion = "Sal yodada, canela molida, anís y esencias naturales", Estado = 1 }
        );
    }

    // 3. Proveedores (22 registros realistas en Tarija / Bolivia)
    private static void SeedProveedores(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Proveedor>().HasData(
            new Proveedor { Id = 1, Nombre = "Molinos del Sur S.A.", Direccion = "Av. Industrial #120, Zona Parque Industrial", NombreContacto = "Carlos Mendoza", TelefonoContacto = "71234561", Estado = 1 },
            new Proveedor { Id = 2, Nombre = "Lácteos del Valle", Direccion = "Calle Comercio #45, Barrio Central", NombreContacto = "Ana Rojas", TelefonoContacto = "71234562", Estado = 1 },
            new Proveedor { Id = 3, Nombre = "Distribuidora Dulce Hogar", Direccion = "Av. Las Américas #890, Zona Mercado Campesino", NombreContacto = "Luis Paredes", TelefonoContacto = "71234563", Estado = 1 },
            new Proveedor { Id = 4, Nombre = "Ingenio Azucarero Bermejo Distribución", Direccion = "Av. Circunvalación #415, Barrio Fátima", NombreContacto = "Roberto Aramayo", TelefonoContacto = "72941012", Estado = 1 },
            new Proveedor { Id = 5, Nombre = "Avícola San Lorenzo S.R.L.", Direccion = "Carretera a San Lorenzo Km 4", NombreContacto = "María Elena Gutiérrez", TelefonoContacto = "72955820", Estado = 1 },
            new Proveedor { Id = 6, Nombre = "Molino Harinero La Victoria", Direccion = "Av. Víctor Paz Estenssoro #1420", NombreContacto = "Fernando Quiroga", TelefonoContacto = "71863210", Estado = 1 },
            new Proveedor { Id = 7, Nombre = "Quesería Artesanal El Puente", Direccion = "Calle Virginio Lema #618", NombreContacto = "Silvia Torrez", TelefonoContacto = "72980415", Estado = 1 },
            new Proveedor { Id = 8, Nombre = "Importadora El Trigo Dorado S.R.L.", Direccion = "Av. La Banda #305, Zona El Molino", NombreContacto = "Héctor Castellanos", TelefonoContacto = "71890244", Estado = 1 },
            new Proveedor { Id = 9, Nombre = "Cacao y Chocolates Alto Beni Ltda.", Direccion = "Calle General Trigo #740", NombreContacto = "Patricia Zeballos", TelefonoContacto = "72914780", Estado = 1 },
            new Proveedor { Id = 10, Nombre = "Distribuidora de Aceites y Mantecas Sur", Direccion = "Av. Panamericana #1120, Barrio Juan XXIII", NombreContacto = "Gonzalo Morales", TelefonoContacto = "71834590", Estado = 1 },
            new Proveedor { Id = 11, Nombre = "Frutos Secos y Especias Los Andes", Direccion = "Calle Domingo Paz #512", NombreContacto = "Carmen Rosa Claure", TelefonoContacto = "72967123", Estado = 1 },
            new Proveedor { Id = 12, Nombre = "Levaduras y Fermentos del Altiplano", Direccion = "Av. Integración #230, Barrio San Jorge", NombreContacto = "Marcelo Camacho", TelefonoContacto = "71872319", Estado = 1 },
            new Proveedor { Id = 13, Nombre = "Agencia Lácteos Pil Tarija", Direccion = "Av. Belgrano #910, Barrio Las Panosas", NombreContacto = "Verónica Salinas", TelefonoContacto = "72933418", Estado = 1 },
            new Proveedor { Id = 14, Nombre = "Apícola y Mieles del Chaco", Direccion = "Calle 15 de Abril #845", NombreContacto = "Eduardo Baldiviezo", TelefonoContacto = "71849502", Estado = 1 },
            new Proveedor { Id = 15, Nombre = "Harinera San Bernardo S.R.L.", Direccion = "Av. Jaime Paz Zamora #1540", NombreContacto = "Raúl Antezana", TelefonoContacto = "72971204", Estado = 1 },
            new Proveedor { Id = 16, Nombre = "Frutícola del Guadalquivir", Direccion = "Camino a Tolomosa Grande Km 2", NombreContacto = "Beatriz Oña", TelefonoContacto = "71856091", Estado = 1 },
            new Proveedor { Id = 17, Nombre = "Insumos Pasteleros La Receta S.R.L.", Direccion = "Calle Colón #388, Zona Central", NombreContacto = "Daniela Méndez", TelefonoContacto = "72928876", Estado = 1 },
            new Proveedor { Id = 18, Nombre = "Salinas y Condimentos del Sur", Direccion = "Calle Daniel Campos #920", NombreContacto = "Óscar Velásquez", TelefonoContacto = "71819432", Estado = 1 },
            new Proveedor { Id = 19, Nombre = "Empaques y Cajas Tarija S.R.L.", Direccion = "Av. Potosí #670, Barrio Moto Méndez", NombreContacto = "Sandra Vilte", TelefonoContacto = "72946311", Estado = 1 },
            new Proveedor { Id = 20, Nombre = "Cooperativa Lechera San Andrés", Direccion = "Comunidad San Andrés, Av. Principal s/n", NombreContacto = "Javier Portal", TelefonoContacto = "71864728", Estado = 1 },
            new Proveedor { Id = 21, Nombre = "Margarinas y Grasas Oriente Ltda.", Direccion = "Av. Froilán Tejerina #485", NombreContacto = "Claudia Serrano", TelefonoContacto = "72959014", Estado = 1 },
            new Proveedor { Id = 22, Nombre = "Cereales y Semillas Valle Alto", Direccion = "Calle Alejandro del Carpio #715", NombreContacto = "Mauricio Lema", TelefonoContacto = "71883105", Estado = 1 }
        );
    }

    // 4. Personal (20 registros: IDs 1..5 preservados para Identity + IDs 9..23)
    private static void SeedPersonal(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Personal>().HasData(
            new Personal { Id = 1, Nombre = "Pablo", ApellidoPat = "Vargas", ApellidoMat = "Cardozo", DocumentoIdentidad = "71001001", Telefono = "72900001", Direccion = "Calle Bolívar #101", Estado = 1, CargoRolId = 1, Turno = "Completo", FechaInicio = new DateOnly(2025, 1, 10), FechaFin = null },
            new Personal { Id = 2, Nombre = "Cristhian", ApellidoPat = "Flores", ApellidoMat = "Carballo", DocumentoIdentidad = "71001002", Telefono = "72900002", Direccion = "Av. Domingo Paz #202", Estado = 1, CargoRolId = 2, Turno = "Mañana", FechaInicio = new DateOnly(2025, 3, 1), FechaFin = null },
            new Personal { Id = 3, Nombre = "Jael", ApellidoPat = "Pérez", ApellidoMat = "Gaite", DocumentoIdentidad = "71001003", Telefono = "72900003", Direccion = "Calle Sucre #303", Estado = 1, CargoRolId = 3, Turno = "Tarde", FechaInicio = new DateOnly(2025, 6, 15), FechaFin = null },
            new Personal { Id = 4, Nombre = "Emily", ApellidoPat = "Condori", ApellidoMat = "Aguilar", DocumentoIdentidad = "71001013", Telefono = "72912383", Direccion = "Calle 6 de Agosto #313", Estado = 1, CargoRolId = 4, Turno = "Tarde", FechaInicio = new DateOnly(2025, 7, 23), FechaFin = null },
            new Personal { Id = 5, Nombre = "Jonathan", ApellidoPat = "De La Riva", ApellidoMat = "Mier", DocumentoIdentidad = "71001014", Telefono = "72912315", Direccion = "Calle Cochabamba #234", Estado = 1, CargoRolId = 5, Turno = "Tarde", FechaInicio = new DateOnly(2025, 8, 5), FechaFin = null },
            new Personal { Id = 9, Nombre = "Ramiro", ApellidoPat = "Choque", ApellidoMat = "Quispe", DocumentoIdentidad = "71002106", Telefono = "72914006", Direccion = "Barrio La Pampa #118", Estado = 1, CargoRolId = 6, Turno = "Madrugada", FechaInicio = new DateOnly(2024, 2, 12), FechaFin = null },
            new Personal { Id = 10, Nombre = "Paola", ApellidoPat = "Justiniano", ApellidoMat = "Vaca", DocumentoIdentidad = "71002107", Telefono = "72914007", Direccion = "Calle Madrid #420", Estado = 1, CargoRolId = 7, Turno = "Mañana", FechaInicio = new DateOnly(2024, 4, 3), FechaFin = null },
            new Personal { Id = 11, Nombre = "Diego", ApellidoPat = "Guzmán", ApellidoMat = "Peralta", DocumentoIdentidad = "71002108", Telefono = "72914008", Direccion = "Barrio El Molino #87", Estado = 1, CargoRolId = 9, Turno = "Madrugada", FechaInicio = new DateOnly(2024, 6, 18), FechaFin = null },
            new Personal { Id = 12, Nombre = "Mariela", ApellidoPat = "Alarcón", ApellidoMat = "Ríos", DocumentoIdentidad = "71002109", Telefono = "72914009", Direccion = "Av. Las Américas #512", Estado = 1, CargoRolId = 8, Turno = "Mañana", FechaInicio = new DateOnly(2024, 9, 1), FechaFin = null },
            new Personal { Id = 13, Nombre = "Ernesto", ApellidoPat = "Mamani", ApellidoMat = "Cruz", DocumentoIdentidad = "71002110", Telefono = "72914010", Direccion = "Barrio Lourdes #204", Estado = 1, CargoRolId = 10, Turno = "Madrugada", FechaInicio = new DateOnly(2024, 11, 15), FechaFin = null },
            new Personal { Id = 14, Nombre = "Valeria", ApellidoPat = "Soliz", ApellidoMat = "Ortega", DocumentoIdentidad = "71002111", Telefono = "72914011", Direccion = "Calle Corrado #310", Estado = 1, CargoRolId = 5, Turno = "Mañana", FechaInicio = new DateOnly(2025, 2, 1), FechaFin = null },
            new Personal { Id = 15, Nombre = "Andrés", ApellidoPat = "Bejarano", ApellidoMat = "Tapia", DocumentoIdentidad = "71002112", Telefono = "72914012", Direccion = "Barrio Fátima #65", Estado = 1, CargoRolId = 5, Turno = "Tarde", FechaInicio = new DateOnly(2025, 3, 20), FechaFin = null },
            new Personal { Id = 16, Nombre = "Sofía", ApellidoPat = "Romero", ApellidoMat = "Pinto", DocumentoIdentidad = "71002113", Telefono = "72914013", Direccion = "Calle Ingavi #550", Estado = 1, CargoRolId = 11, Turno = "Mañana", FechaInicio = new DateOnly(2025, 4, 10), FechaFin = null },
            new Personal { Id = 17, Nombre = "Camila", ApellidoPat = "Tejerina", ApellidoMat = "Arce", DocumentoIdentidad = "71002114", Telefono = "72914014", Direccion = "Barrio Las Panosas #190", Estado = 1, CargoRolId = 12, Turno = "Tarde", FechaInicio = new DateOnly(2025, 5, 5), FechaFin = null },
            new Personal { Id = 18, Nombre = "Lucas", ApellidoPat = "Herrera", ApellidoMat = "Vidal", DocumentoIdentidad = "71002115", Telefono = "72914015", Direccion = "Barrio San Bernardo #44", Estado = 1, CargoRolId = 13, Turno = "Madrugada", FechaInicio = new DateOnly(2025, 6, 1), FechaFin = null },
            new Personal { Id = 19, Nombre = "Natalia", ApellidoPat = "Céspedes", ApellidoMat = "Lara", DocumentoIdentidad = "71002116", Telefono = "72914016", Direccion = "Av. La Paz #730", Estado = 1, CargoRolId = 14, Turno = "Mañana", FechaInicio = new DateOnly(2025, 7, 14), FechaFin = null },
            new Personal { Id = 20, Nombre = "Gabriel", ApellidoPat = "Montaño", ApellidoMat = "Siles", DocumentoIdentidad = "71002117", Telefono = "72914017", Direccion = "Calle O'Connor #280", Estado = 1, CargoRolId = 15, Turno = "Completo", FechaInicio = new DateOnly(2025, 1, 20), FechaFin = null },
            new Personal { Id = 21, Nombre = "Miguel", ApellidoPat = "Zenteno", ApellidoMat = "Vega", DocumentoIdentidad = "71002118", Telefono = "72914018", Direccion = "Barrio Moto Méndez #91", Estado = 1, CargoRolId = 16, Turno = "Mañana", FechaInicio = new DateOnly(2025, 2, 18), FechaFin = null },
            new Personal { Id = 22, Nombre = "Alejandra", ApellidoPat = "Paz", ApellidoMat = "Navajas", DocumentoIdentidad = "71002119", Telefono = "72914019", Direccion = "Calle Méndez #415", Estado = 1, CargoRolId = 17, Turno = "Completo", FechaInicio = new DateOnly(2025, 5, 12), FechaFin = null },
            new Personal { Id = 23, Nombre = "Sebastián", ApellidoPat = "Rojas", ApellidoMat = "Galván", DocumentoIdentidad = "71002120", Telefono = "72914020", Direccion = "Barrio Senac #308", Estado = 1, CargoRolId = 19, Turno = "Mañana", FechaInicio = new DateOnly(2025, 9, 2), FechaFin = null }
        );
    }

    // 5. Clientes (25 registros: IDs 6..8 preservados del seed original + IDs 24..45)
    private static void SeedClientes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 6, Nombre = "Lucía", ApellidoPat = "Fernández", ApellidoMat = "Díaz", DocumentoIdentidad = "82002001", Telefono = "72900004", Direccion = "Barrio Senac #15", Estado = 1, NotasPedido = "Prefiere pan integral sin semillas", PuntosFidelidad = 140 },
            new Cliente { Id = 7, Nombre = "Jorge", ApellidoPat = "Castillo", ApellidoMat = "Sosa", DocumentoIdentidad = "82002002", Telefono = "72900005", Direccion = "Barrio San Roque #42", Estado = 1, NotasPedido = "Compra al por mayor los fines de semana", PuntosFidelidad = 280 },
            new Cliente { Id = 8, Nombre = "Elena", ApellidoPat = "Morales", ApellidoMat = "Paz", DocumentoIdentidad = "82002003", Telefono = "72900006", Direccion = "Av. Integración #78", Estado = 1, NotasPedido = "Factura a nombre de Café Central", PuntosFidelidad = 195 },
            new Cliente { Id = 24, Nombre = "Ricardo", ApellidoPat = "Arce", ApellidoMat = "Salinas", DocumentoIdentidad = "82002004", Telefono = "71821004", Direccion = "Calle La Madrid #210", Estado = 1, NotasPedido = "Encarga marraquetas calientes a las 7:00", PuntosFidelidad = 160 },
            new Cliente { Id = 25, Nombre = "Mónica", ApellidoPat = "Subieta", ApellidoMat = "Cano", DocumentoIdentidad = "82002005", Telefono = "71821005", Direccion = "Barrio Juan XXIII #134", Estado = 1, NotasPedido = "Tortas con poco azúcar para eventos familiares", PuntosFidelidad = 210 },
            new Cliente { Id = 26, Nombre = "Alberto", ApellidoPat = "Orozco", ApellidoMat = "Méndez", DocumentoIdentidad = "82002006", Telefono = "71821006", Direccion = "Av. Víctor Paz #680", Estado = 1, NotasPedido = "Pedido diario de pan de molde para cafetería", PuntosFidelidad = 420 },
            new Cliente { Id = 27, Nombre = "Cecilia", ApellidoPat = "Lema", ApellidoMat = "Trigo", DocumentoIdentidad = "82002007", Telefono = "71821007", Direccion = "Calle Virginio Lema #305", Estado = 1, NotasPedido = "Cliente frecuente de cuñapés y rosquetes", PuntosFidelidad = 175 },
            new Cliente { Id = 28, Nombre = "Mauricio", ApellidoPat = "Bellido", ApellidoMat = "Durán", DocumentoIdentidad = "82002008", Telefono = "71821008", Direccion = "Barrio Las Panosas #490", Estado = 1, NotasPedido = "Retira pan brioche viernes y sábados", PuntosFidelidad = 310 },
            new Cliente { Id = 29, Nombre = "Fabiola", ApellidoPat = "Miranda", ApellidoMat = "Roca", DocumentoIdentidad = "82002009", Telefono = "71821009", Direccion = "Calle Santa Cruz #119", Estado = 1, NotasPedido = "Empaque individual para bocaditos de oficina", PuntosFidelidad = 125 },
            new Cliente { Id = 30, Nombre = "Gustavo", ApellidoPat = "Peñaranda", ApellidoMat = "Cossío", DocumentoIdentidad = "82002010", Telefono = "71821010", Direccion = "Av. Belgrano #820", Estado = 1, NotasPedido = "Hotel Los Parrales - entrega 6:30 AM", PuntosFidelidad = 540 },
            new Cliente { Id = 31, Nombre = "Adriana", ApellidoPat = "Valdez", ApellidoMat = "Ruiz", DocumentoIdentidad = "82002011", Telefono = "71821011", Direccion = "Barrio El Tejar #27", Estado = 1, NotasPedido = "Prefiere empanadas de queso recién salidas", PuntosFidelidad = 90 },
            new Cliente { Id = 32, Nombre = "Rodrigo", ApellidoPat = "Ibarra", ApellidoMat = "Flores", DocumentoIdentidad = "82002012", Telefono = "71821012", Direccion = "Calle Campero #514", Estado = 1, NotasPedido = "Compra salteñas para reuniones los lunes", PuntosFidelidad = 155 },
            new Cliente { Id = 33, Nombre = "Daniela", ApellidoPat = "Vázquez", ApellidoMat = "Chávez", DocumentoIdentidad = "82002013", Telefono = "71821013", Direccion = "Barrio Tabladita #83", Estado = 1, NotasPedido = "Encarga tortas tres leches con dedicatoria", PuntosFidelidad = 230 },
            new Cliente { Id = 34, Nombre = "Esteban", ApellidoPat = "Cortez", ApellidoMat = "Rivera", DocumentoIdentidad = "82002014", Telefono = "71821014", Direccion = "Av. Circunvalación #940", Estado = 1, NotasPedido = "Pedido semanal de baguettes y ciabattas", PuntosFidelidad = 295 },
            new Cliente { Id = 35, Nombre = "Lorena", ApellidoPat = "Salazar", ApellidoMat = "Núñez", DocumentoIdentidad = "82002015", Telefono = "71821015", Direccion = "Calle Bolívar #765", Estado = 1, NotasPedido = "Prefiere facturas con crema pastelera", PuntosFidelidad = 110 },
            new Cliente { Id = 36, Nombre = "Hugo", ApellidoPat = "Ávila", ApellidoMat = "Pacheco", DocumentoIdentidad = "82002016", Telefono = "71821016", Direccion = "Barrio San Jorge #162", Estado = 1, NotasPedido = "Factura a nombre de Restaurante El Rincón", PuntosFidelidad = 390 },
            new Cliente { Id = 37, Nombre = "Ximena", ApellidoPat = "Tardío", ApellidoMat = "Molina", DocumentoIdentidad = "82002017", Telefono = "71821017", Direccion = "Calle Sucre #812", Estado = 1, NotasPedido = "Sin maní ni almendras por alergia familiar", PuntosFidelidad = 145 },
            new Cliente { Id = 38, Nombre = "Víctor", ApellidoPat = "Sánchez", ApellidoMat = "Gómez", DocumentoIdentidad = "82002018", Telefono = "71821018", Direccion = "Barrio Fátima #301", Estado = 1, NotasPedido = "Compra pan sarnita y coliza todas las tardes", PuntosFidelidad = 130 },
            new Cliente { Id = 39, Nombre = "Carolina", ApellidoPat = "Bautista", ApellidoMat = "Lozano", DocumentoIdentidad = "82002019", Telefono = "71821019", Direccion = "Av. La Banda #140", Estado = 1, NotasPedido = "Colegio La Salle - refrigerios escolares", PuntosFidelidad = 460 },
            new Cliente { Id = 40, Nombre = "Óscar", ApellidoPat = "Jiménez", ApellidoMat = "Cabrera", DocumentoIdentidad = "82002020", Telefono = "71821020", Direccion = "Barrio Guadalquivir #58", Estado = 1, NotasPedido = "Lleva pan integral y avena cada dos días", PuntosFidelidad = 185 },
            new Cliente { Id = 41, Nombre = "Jimena", ApellidoPat = "Poveda", ApellidoMat = "Reyes", DocumentoIdentidad = "82002021", Telefono = "71821021", Direccion = "Calle 15 de Abril #432", Estado = 1, NotasPedido = "Pedidos de cheesecake los fines de semana", PuntosFidelidad = 205 },
            new Cliente { Id = 42, Nombre = "Marco", ApellidoPat = "Delgado", ApellidoMat = "Serrudo", DocumentoIdentidad = "82002022", Telefono = "71821022", Direccion = "Barrio Abaroa #71", Estado = 1, NotasPedido = "Cliente mayorista de pan para hamburguesa", PuntosFidelidad = 350 },
            new Cliente { Id = 43, Nombre = "Tatiana", ApellidoPat = "Camacho", ApellidoMat = "Suárez", DocumentoIdentidad = "82002023", Telefono = "71821023", Direccion = "Calle General Trigo #295", Estado = 1, NotasPedido = "Prefiere alfajores en caja de regalo", PuntosFidelidad = 115 },
            new Cliente { Id = 44, Nombre = "Iván", ApellidoPat = "Quinteros", ApellidoMat = "Mealla", DocumentoIdentidad = "82002024", Telefono = "71821024", Direccion = "Barrio San Martín #220", Estado = 1, NotasPedido = "Encarga humintas y empanadas blanqueadas", PuntosFidelidad = 165 },
            new Cliente { Id = 45, Nombre = "Rosario", ApellidoPat = "Echazú", ApellidoMat = "Navarro", DocumentoIdentidad = "82002025", Telefono = "71821025", Direccion = "Av. Domingo Paz #640", Estado = 1, NotasPedido = "Encargos navideños de panetones artesanales", PuntosFidelidad = 270 }
        );
    }

    // 6. Insumos (28 materias primas reales de panadería y pastelería)
    private static void SeedInsumos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Insumo>().HasData(
            new Insumo { Id = 1, Nombre = "Harina de Trigo 000", UnidadMedida = "kg", StockActual = 320, Estado = 1, CategoriaId = 13 },
            new Insumo { Id = 2, Nombre = "Mantequilla sin sal", UnidadMedida = "kg", StockActual = 48, Estado = 1, CategoriaId = 14 },
            new Insumo { Id = 3, Nombre = "Azúcar Blanca", UnidadMedida = "kg", StockActual = 180, Estado = 1, CategoriaId = 15 },
            new Insumo { Id = 4, Nombre = "Harina de Trigo 0000", UnidadMedida = "kg", StockActual = 160, Estado = 1, CategoriaId = 13 },
            new Insumo { Id = 5, Nombre = "Harina Integral de Trigo", UnidadMedida = "kg", StockActual = 95, Estado = 1, CategoriaId = 13 },
            new Insumo { Id = 6, Nombre = "Almidón de Yuca", UnidadMedida = "kg", StockActual = 65, Estado = 1, CategoriaId = 13 },
            new Insumo { Id = 7, Nombre = "Avena en Hojuelas", UnidadMedida = "kg", StockActual = 40, Estado = 1, CategoriaId = 13 },
            new Insumo { Id = 8, Nombre = "Levadura Fresca Prensada", UnidadMedida = "kg", StockActual = 18, Estado = 1, CategoriaId = 16 },
            new Insumo { Id = 9, Nombre = "Levadura Seca Instantánea", UnidadMedida = "kg", StockActual = 14, Estado = 1, CategoriaId = 16 },
            new Insumo { Id = 10, Nombre = "Polvo de Hornear", UnidadMedida = "kg", StockActual = 12, Estado = 1, CategoriaId = 16 },
            new Insumo { Id = 11, Nombre = "Sal Yodada Fina", UnidadMedida = "kg", StockActual = 50, Estado = 1, CategoriaId = 20 },
            new Insumo { Id = 12, Nombre = "Huevos Frescos de Granja", UnidadMedida = "unidad", StockActual = 900, Estado = 1, CategoriaId = 3 },
            new Insumo { Id = 13, Nombre = "Leche Entera Fresca", UnidadMedida = "l", StockActual = 85, Estado = 1, CategoriaId = 14 },
            new Insumo { Id = 14, Nombre = "Crema de Leche para Batir", UnidadMedida = "l", StockActual = 36, Estado = 1, CategoriaId = 14 },
            new Insumo { Id = 15, Nombre = "Queso Chaqueño Fresco", UnidadMedida = "kg", StockActual = 55, Estado = 1, CategoriaId = 14 },
            new Insumo { Id = 16, Nombre = "Queso Crema", UnidadMedida = "kg", StockActual = 24, Estado = 1, CategoriaId = 14 },
            new Insumo { Id = 17, Nombre = "Dulce de Leche Repostero", UnidadMedida = "kg", StockActual = 45, Estado = 1, CategoriaId = 14 },
            new Insumo { Id = 18, Nombre = "Manteca Vegetal Hidrogenada", UnidadMedida = "kg", StockActual = 70, Estado = 1, CategoriaId = 19 },
            new Insumo { Id = 19, Nombre = "Margarina para Hojaldre", UnidadMedida = "kg", StockActual = 42, Estado = 1, CategoriaId = 19 },
            new Insumo { Id = 20, Nombre = "Aceite Vegetal Refinado", UnidadMedida = "l", StockActual = 60, Estado = 1, CategoriaId = 19 },
            new Insumo { Id = 21, Nombre = "Azúcar Morena", UnidadMedida = "kg", StockActual = 50, Estado = 1, CategoriaId = 15 },
            new Insumo { Id = 22, Nombre = "Azúcar Impalpable", UnidadMedida = "kg", StockActual = 38, Estado = 1, CategoriaId = 15 },
            new Insumo { Id = 23, Nombre = "Miel de Abeja Pura", UnidadMedida = "l", StockActual = 20, Estado = 1, CategoriaId = 15 },
            new Insumo { Id = 24, Nombre = "Cacao Amargo en Polvo", UnidadMedida = "kg", StockActual = 16, Estado = 1, CategoriaId = 17 },
            new Insumo { Id = 25, Nombre = "Chocolate Cobertura Semiamargo", UnidadMedida = "kg", StockActual = 28, Estado = 1, CategoriaId = 17 },
            new Insumo { Id = 26, Nombre = "Canela Molida", UnidadMedida = "kg", StockActual = 8, Estado = 1, CategoriaId = 20 },
            new Insumo { Id = 27, Nombre = "Esencia de Vainilla", UnidadMedida = "l", StockActual = 10, Estado = 1, CategoriaId = 20 },
            new Insumo { Id = 28, Nombre = "Nueces Peladas", UnidadMedida = "kg", StockActual = 15, Estado = 1, CategoriaId = 18 }
        );
    }

    // 7. Productos (32 productos reales de panadería y pastelería boliviana/artesanal)
    private static void SeedProductos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Pan Marraqueta", Descripcion = "Pan crujiente tradicional de corteza dorada y miga aireada", PrecioVenta = 1.00m, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 2, Nombre = "Pan Integral", Descripcion = "Pan saludable de harina integral de trigo y fermentación natural", PrecioVenta = 2.50m, Estado = 1, CategoriaId = 4 },
            new Producto { Id = 3, Nombre = "Empanada de Queso", Descripcion = "Empanada horneada de masa suave rellena con queso chaqueño", PrecioVenta = 5.00m, Estado = 1, CategoriaId = 2 },
            new Producto { Id = 4, Nombre = "Pan Sarnita", Descripcion = "Pan redondo tierno cubierto con queso rallado ligeramente gratinado", PrecioVenta = 1.00m, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 5, Nombre = "Pan Coliza", Descripcion = "Pan cuadrado hojaldrado tradicional de manteca y miga laminada", PrecioVenta = 1.00m, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 6, Nombre = "Pan de Batalla", Descripcion = "Pan clásico de mesa horneado en piso, ideal para el desayuno diario", PrecioVenta = 0.80m, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 7, Nombre = "Pan Baguette Artesanal", Descripcion = "Barra francesa de fermentación lenta, corteza crocante y alveolado abierto", PrecioVenta = 8.00m, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 8, Nombre = "Pan Ciabatta de Masa Madre", Descripcion = "Pan rústico de alta hidratación con aceite vegetal y corteza enharinada", PrecioVenta = 9.50m, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 9, Nombre = "Pan de Avena y Miel", Descripcion = "Bollo suave enriquecido con hojuelas de avena y miel pura de abeja", PrecioVenta = 3.50m, Estado = 1, CategoriaId = 4 },
            new Producto { Id = 10, Nombre = "Pan Multicereal con Nueces", Descripcion = "Pan rústico integral con avena y trozos de nuez tostada", PrecioVenta = 4.50m, Estado = 1, CategoriaId = 4 },
            new Producto { Id = 11, Nombre = "Pan de Molde Blanco", Descripcion = "Pan lactal rebanado de miga esponjosa para sándwiches y tostadas", PrecioVenta = 16.00m, Estado = 1, CategoriaId = 9 },
            new Producto { Id = 12, Nombre = "Pan de Molde Integral", Descripcion = "Pan de molde alto en fibra elaborado con harina integral y miel", PrecioVenta = 18.00m, Estado = 1, CategoriaId = 9 },
            new Producto { Id = 13, Nombre = "Pan Brioche de Hamburguesa", Descripcion = "Pan tierno enriquecido con mantequilla, leche y huevo", PrecioVenta = 2.50m, Estado = 1, CategoriaId = 9 },
            new Producto { Id = 14, Nombre = "Medialuna de Mantequilla", Descripcion = "Factura dulce laminada y pintada con almíbar ligero al salir del horno", PrecioVenta = 4.50m, Estado = 1, CategoriaId = 5 },
            new Producto { Id = 15, Nombre = "Croissant Francés Hojaldrado", Descripcion = "Pieza de masa hojaldrada con 27 capas crujientes y aroma a mantequilla", PrecioVenta = 7.00m, Estado = 1, CategoriaId = 5 },
            new Producto { Id = 16, Nombre = "Rollo de Canela Glaseado", Descripcion = "Espiral de masa brioche con azúcar morena, canela y glaseado de vainilla", PrecioVenta = 8.50m, Estado = 1, CategoriaId = 5 },
            new Producto { Id = 17, Nombre = "Cuñapé Tradicional", Descripcion = "Bollo horneado de almidón de yuca y abundante queso fresco", PrecioVenta = 4.00m, Estado = 1, CategoriaId = 8 },
            new Producto { Id = 18, Nombre = "Salteña de Carne Jugosa", Descripcion = "Empanada boliviana de masa ligeramente dulce con jigote especiado", PrecioVenta = 8.00m, Estado = 1, CategoriaId = 8 },
            new Producto { Id = 19, Nombre = "Empanada Blanqueada Tarijeña", Descripcion = "Empanada típica de Tarija rellena de dulce y cubierta con glaseado blanco", PrecioVenta = 4.50m, Estado = 1, CategoriaId = 8 },
            new Producto { Id = 20, Nombre = "Huminta al Horno", Descripcion = "Masa tierna de maíz con queso fresco y anís horneada hasta dorar", PrecioVenta = 7.50m, Estado = 1, CategoriaId = 8 },
            new Producto { Id = 21, Nombre = "Rosquete Tarijeño Glaseado", Descripcion = "Rosca crujiente tradicional bañada en merengue blanco seco", PrecioVenta = 3.50m, Estado = 1, CategoriaId = 8 },
            new Producto { Id = 22, Nombre = "Alfajor de Dulce de Leche", Descripcion = "Dos tapas suaves unidas con dulce de leche repostero y azúcar impalpable", PrecioVenta = 5.50m, Estado = 1, CategoriaId = 7 },
            new Producto { Id = 23, Nombre = "Galletas de Avena y Nueces", Descripcion = "Paquete de 8 galletas artesanales crocantes de avena, azúcar morena y nuez", PrecioVenta = 12.00m, Estado = 1, CategoriaId = 7 },
            new Producto { Id = 24, Nombre = "Masitas de Mantequilla (250g)", Descripcion = "Surtido de masitas finas de mantequilla con detalles de chocolate", PrecioVenta = 15.00m, Estado = 1, CategoriaId = 7 },
            new Producto { Id = 25, Nombre = "Bizcocho Casero de Vainilla", Descripcion = "Queque esponjoso de vainilla y mantequilla, ideal para la merienda", PrecioVenta = 28.00m, Estado = 1, CategoriaId = 6 },
            new Producto { Id = 26, Nombre = "Torta Tres Leches Entera", Descripcion = "Bizcochuelo embebido en tres leches cubierto con crema batida suave", PrecioVenta = 120.00m, Estado = 1, CategoriaId = 6 },
            new Producto { Id = 27, Nombre = "Torta Selva Negra", Descripcion = "Bizcochuelo de cacao relleno de crema chantilly y virutas de chocolate", PrecioVenta = 145.00m, Estado = 1, CategoriaId = 6 },
            new Producto { Id = 28, Nombre = "Torta Chocolate y Dulce Leche", Descripcion = "Torta húmeda de cacao con doble relleno de dulce de leche y cobertura", PrecioVenta = 135.00m, Estado = 1, CategoriaId = 6 },
            new Producto { Id = 29, Nombre = "Pie de Limón Merengado", Descripcion = "Base crocante de masa quebrada con crema cítrica y merengue dorado", PrecioVenta = 85.00m, Estado = 1, CategoriaId = 10 },
            new Producto { Id = 30, Nombre = "Cheesecake Cremoso al Horno", Descripcion = "Tarta suave de queso crema y vainilla sobre base de galleta", PrecioVenta = 95.00m, Estado = 1, CategoriaId = 10 },
            new Producto { Id = 31, Nombre = "Bandeja Bocaditos Salados 24u", Descripcion = "Surtido de mini empanadas de queso, hojaldres y pancitos rellenos", PrecioVenta = 65.00m, Estado = 1, CategoriaId = 11 },
            new Producto { Id = 32, Nombre = "Panetón Artesanal de Nueces", Descripcion = "Pan dulce navideño de larga fermentación con mantequilla, miel y nueces", PrecioVenta = 55.00m, Estado = 1, CategoriaId = 12 }
        );
    }

    // 8. Recetas (32 registros; todas con Indicaciones <= 70 caracteres)
    private static void SeedRecetas(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Receta>().HasData(
            new Receta { Id = 1, ProductoId = 1, Indicaciones = "Amasar 15 min, fermentar 2h y hornear con vapor a 210C", Estado = 1 },
            new Receta { Id = 2, ProductoId = 2, Indicaciones = "Mezclar harinas, fermentar 90 min y hornear a 190C por 25 min", Estado = 1 },
            new Receta { Id = 3, ProductoId = 3, Indicaciones = "Estirar masa, rellenar con queso chaqueño y hornear a 200C", Estado = 1 },
            new Receta { Id = 4, ProductoId = 4, Indicaciones = "Bolear masa tierna, cubrir con queso rallado y hornear a 195C", Estado = 1 },
            new Receta { Id = 5, ProductoId = 5, Indicaciones = "Dar 3 dobleces con manteca, cortar en cuadros y hornear a 200C", Estado = 1 },
            new Receta { Id = 6, ProductoId = 6, Indicaciones = "Amasar masa firme, reposar 75 min y hornear en piso a 210C", Estado = 1 },
            new Receta { Id = 7, ProductoId = 7, Indicaciones = "Autólisis 40 min, fermentación fría 12h y hornear a 230C", Estado = 1 },
            new Receta { Id = 8, ProductoId = 8, Indicaciones = "Masa hidratada al 78%, pliegues cada 30 min y hornear a 225C", Estado = 1 },
            new Receta { Id = 9, ProductoId = 9, Indicaciones = "Hidratar avena en leche, incorporar miel y hornear a 185C", Estado = 1 },
            new Receta { Id = 10, ProductoId = 10, Indicaciones = "Amasar integral con nueces tostadas, leudar 1h y hornear a 190C", Estado = 1 },
            new Receta { Id = 11, ProductoId = 11, Indicaciones = "Amasar con leche y mantequilla, moldear y hornear 35 min a 180C", Estado = 1 },
            new Receta { Id = 12, ProductoId = 12, Indicaciones = "Amasar integral con miel, fermentar en molde y hornear a 180C", Estado = 1 },
            new Receta { Id = 13, ProductoId = 13, Indicaciones = "Incorporar mantequilla fría en cubos, pintar huevo y hornear 185C", Estado = 1 },
            new Receta { Id = 14, ProductoId = 14, Indicaciones = "Empastar con margarina, dar 3 vueltas, enrollar y hornear a 195C", Estado = 1 },
            new Receta { Id = 15, ProductoId = 15, Indicaciones = "Laminar con mantequilla fría, fermentar 2h y hornear a 200C", Estado = 1 },
            new Receta { Id = 16, ProductoId = 16, Indicaciones = "Extender brioche, untar canela y azúcar morena, hornear y glasear", Estado = 1 },
            new Receta { Id = 17, ProductoId = 17, Indicaciones = "Mezclar almidón de yuca y queso fresco, formar y hornear a 210C", Estado = 1 },
            new Receta { Id = 18, ProductoId = 18, Indicaciones = "Repulgar masa con jigote frío, pintar y hornear 14 min a 220C", Estado = 1 },
            new Receta { Id = 19, ProductoId = 19, Indicaciones = "Hornear empanadas dulces a 190C y bañar en glaseado blanco", Estado = 1 },
            new Receta { Id = 20, ProductoId = 20, Indicaciones = "Batir masa con queso y azúcar, hornear en molde 35 min a 185C", Estado = 1 },
            new Receta { Id = 21, ProductoId = 21, Indicaciones = "Amasar con yemas, hervir brevemente, hornear y glasear al frío", Estado = 1 },
            new Receta { Id = 22, ProductoId = 22, Indicaciones = "Hornear tapas 10 min a 170C, rellenar dulce de leche y espolvorear", Estado = 1 },
            new Receta { Id = 23, ProductoId = 23, Indicaciones = "Cremar mantequilla con azúcar morena, añadir avena y hornear 12m", Estado = 1 },
            new Receta { Id = 24, ProductoId = 24, Indicaciones = "Manguear masa sablee de mantequilla, hornear 11 min y bañar cacao", Estado = 1 },
            new Receta { Id = 25, ProductoId = 25, Indicaciones = "Batir huevos y azúcar a punto letra, añadir harina y hornear 40m", Estado = 1 },
            new Receta { Id = 26, ProductoId = 26, Indicaciones = "Hornear bizcochuelo, embeber con leches y decorar con crema batida", Estado = 1 },
            new Receta { Id = 27, ProductoId = 27, Indicaciones = "Hornear capas de cacao, intercalar chantilly y cubrir chocolate", Estado = 1 },
            new Receta { Id = 28, ProductoId = 28, Indicaciones = "Hornear torta de cacao, rellenar dulce de leche y bañar ganache", Estado = 1 },
            new Receta { Id = 29, ProductoId = 29, Indicaciones = "Hornear base sablee, llenar crema, coronar merengue y gratinar", Estado = 1 },
            new Receta { Id = 30, ProductoId = 30, Indicaciones = "Batir queso crema suave, verter sobre base y hornear baño maría", Estado = 1 },
            new Receta { Id = 31, ProductoId = 31, Indicaciones = "Armar mini hojaldres y empanaditas de queso, hornear a 200C", Estado = 1 },
            new Receta { Id = 32, ProductoId = 32, Indicaciones = "Fermentar masa enriquecida en pirotín 4h y hornear a 170C 45m", Estado = 1 }
        );
    }

    // 9. DetallesReceta (96 registros; IDs 1..3 mantienen FKs existentes 1, 1, 2 para migración limpia)
    private static void SeedDetallesReceta(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetalleReceta>().HasData(
            // IDs 1..3 preservan sus llaves foráneas iniciales (RecetaId 1,2,3 e InsumoId 1,1,2)
            new DetalleReceta { Id = 1, RecetaId = 1, InsumoId = 1, CantidadRequerida = 0.50m },
            new DetalleReceta { Id = 2, RecetaId = 2, InsumoId = 1, CantidadRequerida = 0.15m },
            new DetalleReceta { Id = 3, RecetaId = 3, InsumoId = 2, CantidadRequerida = 0.06m },
            // Complemento Recetas 1..3
            new DetalleReceta { Id = 4, RecetaId = 1, InsumoId = 8, CantidadRequerida = 0.02m },
            new DetalleReceta { Id = 5, RecetaId = 1, InsumoId = 11, CantidadRequerida = 0.01m },
            new DetalleReceta { Id = 6, RecetaId = 2, InsumoId = 5, CantidadRequerida = 0.45m },
            new DetalleReceta { Id = 7, RecetaId = 2, InsumoId = 8, CantidadRequerida = 0.02m },
            new DetalleReceta { Id = 8, RecetaId = 3, InsumoId = 1, CantidadRequerida = 0.25m },
            new DetalleReceta { Id = 9, RecetaId = 3, InsumoId = 15, CantidadRequerida = 0.18m },
            // Receta 4: Pan Sarnita
            new DetalleReceta { Id = 10, RecetaId = 4, InsumoId = 1, CantidadRequerida = 0.45m },
            new DetalleReceta { Id = 11, RecetaId = 4, InsumoId = 15, CantidadRequerida = 0.12m },
            new DetalleReceta { Id = 12, RecetaId = 4, InsumoId = 18, CantidadRequerida = 0.08m },
            // Receta 5: Pan Coliza
            new DetalleReceta { Id = 13, RecetaId = 5, InsumoId = 1, CantidadRequerida = 0.45m },
            new DetalleReceta { Id = 14, RecetaId = 5, InsumoId = 18, CantidadRequerida = 0.12m },
            new DetalleReceta { Id = 15, RecetaId = 5, InsumoId = 11, CantidadRequerida = 0.01m },
            // Receta 6: Pan de Batalla
            new DetalleReceta { Id = 16, RecetaId = 6, InsumoId = 1, CantidadRequerida = 0.48m },
            new DetalleReceta { Id = 17, RecetaId = 6, InsumoId = 9, CantidadRequerida = 0.01m },
            new DetalleReceta { Id = 18, RecetaId = 6, InsumoId = 18, CantidadRequerida = 0.05m },
            // Receta 7: Pan Baguette Artesanal
            new DetalleReceta { Id = 19, RecetaId = 7, InsumoId = 1, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 20, RecetaId = 7, InsumoId = 8, CantidadRequerida = 0.01m },
            new DetalleReceta { Id = 21, RecetaId = 7, InsumoId = 11, CantidadRequerida = 0.01m },
            // Receta 8: Pan Ciabatta
            new DetalleReceta { Id = 22, RecetaId = 8, InsumoId = 1, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 23, RecetaId = 8, InsumoId = 20, CantidadRequerida = 0.04m },
            new DetalleReceta { Id = 24, RecetaId = 8, InsumoId = 8, CantidadRequerida = 0.01m },
            // Receta 9: Pan de Avena y Miel
            new DetalleReceta { Id = 25, RecetaId = 9, InsumoId = 5, CantidadRequerida = 0.30m },
            new DetalleReceta { Id = 26, RecetaId = 9, InsumoId = 7, CantidadRequerida = 0.15m },
            new DetalleReceta { Id = 27, RecetaId = 9, InsumoId = 23, CantidadRequerida = 0.08m },
            // Receta 10: Pan Multicereal con Nueces
            new DetalleReceta { Id = 28, RecetaId = 10, InsumoId = 5, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 29, RecetaId = 10, InsumoId = 7, CantidadRequerida = 0.10m },
            new DetalleReceta { Id = 30, RecetaId = 10, InsumoId = 28, CantidadRequerida = 0.12m },
            // Receta 11: Pan de Molde Blanco
            new DetalleReceta { Id = 31, RecetaId = 11, InsumoId = 4, CantidadRequerida = 0.55m },
            new DetalleReceta { Id = 32, RecetaId = 11, InsumoId = 13, CantidadRequerida = 0.25m },
            new DetalleReceta { Id = 33, RecetaId = 11, InsumoId = 2, CantidadRequerida = 0.08m },
            // Receta 12: Pan de Molde Integral
            new DetalleReceta { Id = 34, RecetaId = 12, InsumoId = 5, CantidadRequerida = 0.50m },
            new DetalleReceta { Id = 35, RecetaId = 12, InsumoId = 23, CantidadRequerida = 0.06m },
            new DetalleReceta { Id = 36, RecetaId = 12, InsumoId = 20, CantidadRequerida = 0.05m },
            // Receta 13: Pan Brioche de Hamburguesa
            new DetalleReceta { Id = 37, RecetaId = 13, InsumoId = 4, CantidadRequerida = 0.40m },
            new DetalleReceta { Id = 38, RecetaId = 13, InsumoId = 2, CantidadRequerida = 0.10m },
            new DetalleReceta { Id = 39, RecetaId = 13, InsumoId = 12, CantidadRequerida = 3.00m },
            // Receta 14: Medialuna de Mantequilla
            new DetalleReceta { Id = 40, RecetaId = 14, InsumoId = 4, CantidadRequerida = 0.45m },
            new DetalleReceta { Id = 41, RecetaId = 14, InsumoId = 19, CantidadRequerida = 0.20m },
            new DetalleReceta { Id = 42, RecetaId = 14, InsumoId = 3, CantidadRequerida = 0.12m },
            // Receta 15: Croissant Francés
            new DetalleReceta { Id = 43, RecetaId = 15, InsumoId = 4, CantidadRequerida = 0.50m },
            new DetalleReceta { Id = 44, RecetaId = 15, InsumoId = 2, CantidadRequerida = 0.25m },
            new DetalleReceta { Id = 45, RecetaId = 15, InsumoId = 13, CantidadRequerida = 0.15m },
            // Receta 16: Rollo de Canela
            new DetalleReceta { Id = 46, RecetaId = 16, InsumoId = 4, CantidadRequerida = 0.40m },
            new DetalleReceta { Id = 47, RecetaId = 16, InsumoId = 21, CantidadRequerida = 0.15m },
            new DetalleReceta { Id = 48, RecetaId = 16, InsumoId = 26, CantidadRequerida = 0.03m },
            // Receta 17: Cuñapé Tradicional
            new DetalleReceta { Id = 49, RecetaId = 17, InsumoId = 6, CantidadRequerida = 0.50m },
            new DetalleReceta { Id = 50, RecetaId = 17, InsumoId = 15, CantidadRequerida = 0.60m },
            new DetalleReceta { Id = 51, RecetaId = 17, InsumoId = 12, CantidadRequerida = 2.00m },
            // Receta 18: Salteña de Carne
            new DetalleReceta { Id = 52, RecetaId = 18, InsumoId = 1, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 53, RecetaId = 18, InsumoId = 18, CantidadRequerida = 0.10m },
            new DetalleReceta { Id = 54, RecetaId = 18, InsumoId = 3, CantidadRequerida = 0.06m },
            // Receta 19: Empanada Blanqueada Tarijeña
            new DetalleReceta { Id = 55, RecetaId = 19, InsumoId = 4, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 56, RecetaId = 19, InsumoId = 22, CantidadRequerida = 0.18m },
            new DetalleReceta { Id = 57, RecetaId = 19, InsumoId = 18, CantidadRequerida = 0.09m },
            // Receta 20: Huminta al Horno
            new DetalleReceta { Id = 58, RecetaId = 20, InsumoId = 15, CantidadRequerida = 0.30m },
            new DetalleReceta { Id = 59, RecetaId = 20, InsumoId = 2, CantidadRequerida = 0.10m },
            new DetalleReceta { Id = 60, RecetaId = 20, InsumoId = 3, CantidadRequerida = 0.12m },
            // Receta 21: Rosquete Tarijeño
            new DetalleReceta { Id = 61, RecetaId = 21, InsumoId = 4, CantidadRequerida = 0.40m },
            new DetalleReceta { Id = 62, RecetaId = 21, InsumoId = 12, CantidadRequerida = 6.00m },
            new DetalleReceta { Id = 63, RecetaId = 21, InsumoId = 22, CantidadRequerida = 0.25m },
            // Receta 22: Alfajor de Dulce de Leche
            new DetalleReceta { Id = 64, RecetaId = 22, InsumoId = 4, CantidadRequerida = 0.30m },
            new DetalleReceta { Id = 65, RecetaId = 22, InsumoId = 17, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 66, RecetaId = 22, InsumoId = 2, CantidadRequerida = 0.15m },
            // Receta 23: Galletas de Avena y Nueces
            new DetalleReceta { Id = 67, RecetaId = 23, InsumoId = 7, CantidadRequerida = 0.30m },
            new DetalleReceta { Id = 68, RecetaId = 23, InsumoId = 28, CantidadRequerida = 0.15m },
            new DetalleReceta { Id = 69, RecetaId = 23, InsumoId = 21, CantidadRequerida = 0.18m },
            // Receta 24: Masitas de Mantequilla
            new DetalleReceta { Id = 70, RecetaId = 24, InsumoId = 4, CantidadRequerida = 0.35m },
            new DetalleReceta { Id = 71, RecetaId = 24, InsumoId = 2, CantidadRequerida = 0.20m },
            new DetalleReceta { Id = 72, RecetaId = 24, InsumoId = 25, CantidadRequerida = 0.10m },
            // Receta 25: Bizcocho Casero de Vainilla
            new DetalleReceta { Id = 73, RecetaId = 25, InsumoId = 4, CantidadRequerida = 0.40m },
            new DetalleReceta { Id = 74, RecetaId = 25, InsumoId = 12, CantidadRequerida = 6.00m },
            new DetalleReceta { Id = 75, RecetaId = 25, InsumoId = 27, CantidadRequerida = 0.03m },
            // Receta 26: Torta Tres Leches
            new DetalleReceta { Id = 76, RecetaId = 26, InsumoId = 4, CantidadRequerida = 0.45m },
            new DetalleReceta { Id = 77, RecetaId = 26, InsumoId = 13, CantidadRequerida = 0.60m },
            new DetalleReceta { Id = 78, RecetaId = 26, InsumoId = 14, CantidadRequerida = 0.50m },
            // Receta 27: Torta Selva Negra
            new DetalleReceta { Id = 79, RecetaId = 27, InsumoId = 24, CantidadRequerida = 0.18m },
            new DetalleReceta { Id = 80, RecetaId = 27, InsumoId = 14, CantidadRequerida = 0.60m },
            new DetalleReceta { Id = 81, RecetaId = 27, InsumoId = 25, CantidadRequerida = 0.25m },
            // Receta 28: Torta Chocolate y Dulce de Leche
            new DetalleReceta { Id = 82, RecetaId = 28, InsumoId = 24, CantidadRequerida = 0.20m },
            new DetalleReceta { Id = 83, RecetaId = 28, InsumoId = 17, CantidadRequerida = 0.65m },
            new DetalleReceta { Id = 84, RecetaId = 28, InsumoId = 25, CantidadRequerida = 0.30m },
            // Receta 29: Pie de Limón
            new DetalleReceta { Id = 85, RecetaId = 29, InsumoId = 4, CantidadRequerida = 0.30m },
            new DetalleReceta { Id = 86, RecetaId = 29, InsumoId = 2, CantidadRequerida = 0.15m },
            new DetalleReceta { Id = 87, RecetaId = 29, InsumoId = 12, CantidadRequerida = 5.00m },
            // Receta 30: Cheesecake Cremoso
            new DetalleReceta { Id = 88, RecetaId = 30, InsumoId = 16, CantidadRequerida = 0.60m },
            new DetalleReceta { Id = 89, RecetaId = 30, InsumoId = 14, CantidadRequerida = 0.30m },
            new DetalleReceta { Id = 90, RecetaId = 30, InsumoId = 3, CantidadRequerida = 0.20m },
            // Receta 31: Bandeja Bocaditos Salados
            new DetalleReceta { Id = 91, RecetaId = 31, InsumoId = 4, CantidadRequerida = 0.55m },
            new DetalleReceta { Id = 92, RecetaId = 31, InsumoId = 19, CantidadRequerida = 0.25m },
            new DetalleReceta { Id = 93, RecetaId = 31, InsumoId = 15, CantidadRequerida = 0.40m },
            // Receta 32: Panetón Artesanal de Nueces
            new DetalleReceta { Id = 94, RecetaId = 32, InsumoId = 4, CantidadRequerida = 0.50m },
            new DetalleReceta { Id = 95, RecetaId = 32, InsumoId = 2, CantidadRequerida = 0.20m },
            new DetalleReceta { Id = 96, RecetaId = 32, InsumoId = 28, CantidadRequerida = 0.18m }
        );
    }

    // 10 y 11. Compras (24 registros) y DetallesCompra (56 registros) con totales exactos.
    // Compras 1..3 preservan PersonalId = 1 y DetallesCompra 1..3 preservan (CompraId, InsumoId) = (1,1), (2,2), (3,3).
    private static void SeedComprasYDetalles(ModelBuilder modelBuilder)
    {
        DetalleCompra[] detalles =
        [
            // IDs 1..3 preservan sus llaves foráneas iniciales
            new() { Id = 1, CompraId = 1, InsumoId = 1, Cantidad = 100.00m, CostoUnitario = 8.50m },
            new() { Id = 2, CompraId = 2, InsumoId = 2, Cantidad = 20.00m, CostoUnitario = 36.00m },
            new() { Id = 3, CompraId = 3, InsumoId = 3, Cantidad = 80.00m, CostoUnitario = 6.80m },
            // Líneas adicionales de Compras 1..3
            new() { Id = 4, CompraId = 1, InsumoId = 4, Cantidad = 50.00m, CostoUnitario = 9.20m },
            new() { Id = 5, CompraId = 2, InsumoId = 13, Cantidad = 40.00m, CostoUnitario = 6.50m },
            new() { Id = 6, CompraId = 3, InsumoId = 22, Cantidad = 20.00m, CostoUnitario = 10.50m },
            // Compra 4: Ingenio Azucarero Bermejo
            new() { Id = 7, CompraId = 4, InsumoId = 3, Cantidad = 100.00m, CostoUnitario = 6.50m },
            new() { Id = 8, CompraId = 4, InsumoId = 21, Cantidad = 40.00m, CostoUnitario = 7.50m },
            // Compra 5: Avícola San Lorenzo (Huevos)
            new() { Id = 9, CompraId = 5, InsumoId = 12, Cantidad = 600.00m, CostoUnitario = 0.90m },
            // Compra 6: Molino Harinero La Victoria (Harina integral y 000)
            new() { Id = 10, CompraId = 6, InsumoId = 5, Cantidad = 60.00m, CostoUnitario = 9.80m },
            new() { Id = 11, CompraId = 6, InsumoId = 1, Cantidad = 80.00m, CostoUnitario = 8.40m },
            // Compra 7: Quesería Artesanal El Puente
            new() { Id = 12, CompraId = 7, InsumoId = 15, Cantidad = 35.00m, CostoUnitario = 28.00m },
            new() { Id = 13, CompraId = 7, InsumoId = 16, Cantidad = 15.00m, CostoUnitario = 42.00m },
            // Compra 8: Importadora El Trigo Dorado (Almidón y Avena)
            new() { Id = 14, CompraId = 8, InsumoId = 6, Cantidad = 45.00m, CostoUnitario = 11.00m },
            new() { Id = 15, CompraId = 8, InsumoId = 7, Cantidad = 30.00m, CostoUnitario = 12.50m },
            // Compra 9: Cacao y Chocolates Alto Beni
            new() { Id = 16, CompraId = 9, InsumoId = 24, Cantidad = 12.00m, CostoUnitario = 48.00m },
            new() { Id = 17, CompraId = 9, InsumoId = 25, Cantidad = 20.00m, CostoUnitario = 52.00m },
            // Compra 10: Aceites y Mantecas Sur
            new() { Id = 18, CompraId = 10, InsumoId = 18, Cantidad = 40.00m, CostoUnitario = 18.50m },
            new() { Id = 19, CompraId = 10, InsumoId = 20, Cantidad = 36.00m, CostoUnitario = 13.00m },
            // Compra 11: Frutos Secos y Especias Los Andes
            new() { Id = 20, CompraId = 11, InsumoId = 28, Cantidad = 12.00m, CostoUnitario = 68.00m },
            new() { Id = 21, CompraId = 11, InsumoId = 26, Cantidad = 6.00m, CostoUnitario = 54.00m },
            // Compra 12: Levaduras y Fermentos del Altiplano
            new() { Id = 22, CompraId = 12, InsumoId = 8, Cantidad = 15.00m, CostoUnitario = 24.00m },
            new() { Id = 23, CompraId = 12, InsumoId = 9, Cantidad = 10.00m, CostoUnitario = 38.00m },
            new() { Id = 24, CompraId = 12, InsumoId = 10, Cantidad = 10.00m, CostoUnitario = 22.00m },
            // Compra 13: Agencia Lácteos Pil Tarija
            new() { Id = 25, CompraId = 13, InsumoId = 14, Cantidad = 24.00m, CostoUnitario = 26.00m },
            new() { Id = 26, CompraId = 13, InsumoId = 17, Cantidad = 30.00m, CostoUnitario = 23.00m },
            new() { Id = 27, CompraId = 13, InsumoId = 13, Cantidad = 36.00m, CostoUnitario = 6.50m },
            // Compra 14: Apícola y Mieles del Chaco
            new() { Id = 28, CompraId = 14, InsumoId = 23, Cantidad = 18.00m, CostoUnitario = 44.00m },
            // Compra 15: Harinera San Bernardo
            new() { Id = 29, CompraId = 15, InsumoId = 1, Cantidad = 120.00m, CostoUnitario = 8.40m },
            new() { Id = 30, CompraId = 15, InsumoId = 4, Cantidad = 80.00m, CostoUnitario = 9.10m },
            // Compra 16: Insumos Pasteleros La Receta
            new() { Id = 31, CompraId = 16, InsumoId = 27, Cantidad = 8.00m, CostoUnitario = 35.00m },
            new() { Id = 32, CompraId = 16, InsumoId = 22, Cantidad = 25.00m, CostoUnitario = 10.20m },
            new() { Id = 33, CompraId = 16, InsumoId = 10, Cantidad = 6.00m, CostoUnitario = 21.50m },
            // Compra 17: Salinas y Condimentos del Sur
            new() { Id = 34, CompraId = 17, InsumoId = 11, Cantidad = 50.00m, CostoUnitario = 2.50m },
            new() { Id = 35, CompraId = 17, InsumoId = 26, Cantidad = 4.00m, CostoUnitario = 52.00m },
            // Compra 18: Cooperativa Lechera San Andrés
            new() { Id = 36, CompraId = 18, InsumoId = 2, Cantidad = 25.00m, CostoUnitario = 35.50m },
            new() { Id = 37, CompraId = 18, InsumoId = 15, Cantidad = 30.00m, CostoUnitario = 27.50m },
            // Compra 19: Margarinas y Grasas Oriente
            new() { Id = 38, CompraId = 19, InsumoId = 19, Cantidad = 35.00m, CostoUnitario = 22.00m },
            new() { Id = 39, CompraId = 19, InsumoId = 18, Cantidad = 30.00m, CostoUnitario = 18.00m },
            // Compra 20: Cereales y Semillas Valle Alto
            new() { Id = 40, CompraId = 20, InsumoId = 5, Cantidad = 50.00m, CostoUnitario = 9.60m },
            new() { Id = 41, CompraId = 20, InsumoId = 7, Cantidad = 25.00m, CostoUnitario = 12.00m },
            new() { Id = 42, CompraId = 20, InsumoId = 6, Cantidad = 30.00m, CostoUnitario = 10.80m },
            // Compra 21: Avícola San Lorenzo (Reposición huevos)
            new() { Id = 43, CompraId = 21, InsumoId = 12, Cantidad = 720.00m, CostoUnitario = 0.88m },
            // Compra 22: Cacao y Chocolates Alto Beni (Campaña navideña)
            new() { Id = 44, CompraId = 22, InsumoId = 25, Cantidad = 16.00m, CostoUnitario = 51.00m },
            new() { Id = 45, CompraId = 22, InsumoId = 24, Cantidad = 8.00m, CostoUnitario = 47.50m },
            new() { Id = 46, CompraId = 22, InsumoId = 28, Cantidad = 8.00m, CostoUnitario = 67.00m },
            // Compra 23: Agencia Lácteos Pil Tarija (Reposición)
            new() { Id = 47, CompraId = 23, InsumoId = 14, Cantidad = 20.00m, CostoUnitario = 26.00m },
            new() { Id = 48, CompraId = 23, InsumoId = 16, Cantidad = 14.00m, CostoUnitario = 41.50m },
            new() { Id = 49, CompraId = 23, InsumoId = 17, Cantidad = 25.00m, CostoUnitario = 22.80m },
            new() { Id = 50, CompraId = 23, InsumoId = 13, Cantidad = 40.00m, CostoUnitario = 6.50m },
            // Compra 24: Molinos del Sur S.A. (Reposición semanal)
            new() { Id = 51, CompraId = 24, InsumoId = 1, Cantidad = 150.00m, CostoUnitario = 8.45m },
            new() { Id = 52, CompraId = 24, InsumoId = 4, Cantidad = 70.00m, CostoUnitario = 9.15m },
            new() { Id = 53, CompraId = 24, InsumoId = 8, Cantidad = 10.00m, CostoUnitario = 23.80m },
            new() { Id = 54, CompraId = 24, InsumoId = 3, Cantidad = 50.00m, CostoUnitario = 6.70m },
            new() { Id = 55, CompraId = 24, InsumoId = 20, Cantidad = 24.00m, CostoUnitario = 12.80m },
            new() { Id = 56, CompraId = 24, InsumoId = 19, Cantidad = 15.00m, CostoUnitario = 21.80m }
        ];

        var totalesPorCompra = detalles
            .GroupBy(d => d.CompraId)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Cantidad * d.CostoUnitario));

        Compra[] compras =
        [
            new() { Id = 1,  FechaCompra = Utc(2026, 11, 25, 9, 15),  ProveedorId = 1,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[1] },
            new() { Id = 2,  FechaCompra = Utc(2026, 11, 26, 10, 30), ProveedorId = 2,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[2] },
            new() { Id = 3,  FechaCompra = Utc(2026, 11, 27, 11, 0),  ProveedorId = 3,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[3] },
            new() { Id = 4,  FechaCompra = Utc(2026, 11, 28, 8, 45),  ProveedorId = 4,  PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[4] },
            new() { Id = 5,  FechaCompra = Utc(2026, 11, 29, 7, 30),  ProveedorId = 5,  PersonalId = 21, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[5] },
            new() { Id = 6,  FechaCompra = Utc(2026, 12, 1,  9, 0),   ProveedorId = 6,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[6] },
            new() { Id = 7,  FechaCompra = Utc(2026, 12, 2,  10, 15), ProveedorId = 7,  PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[7] },
            new() { Id = 8,  FechaCompra = Utc(2026, 12, 3,  9, 30),  ProveedorId = 8,  PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[8] },
            new() { Id = 9,  FechaCompra = Utc(2026, 12, 4,  14, 20), ProveedorId = 9,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[9] },
            new() { Id = 10, FechaCompra = Utc(2026, 12, 5,  11, 10), ProveedorId = 10, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[10] },
            new() { Id = 11, FechaCompra = Utc(2026, 12, 6,  15, 0),  ProveedorId = 11, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[11] },
            new() { Id = 12, FechaCompra = Utc(2026, 12, 7,  8, 20),  ProveedorId = 12, PersonalId = 21, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[12] },
            new() { Id = 13, FechaCompra = Utc(2026, 12, 8,  9, 45),  ProveedorId = 13, PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[13] },
            new() { Id = 14, FechaCompra = Utc(2026, 12, 9,  10, 30), ProveedorId = 14, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[14] },
            new() { Id = 15, FechaCompra = Utc(2026, 12, 10, 8, 50),  ProveedorId = 15, PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[15] },
            new() { Id = 16, FechaCompra = Utc(2026, 12, 11, 14, 10), ProveedorId = 17, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[16] },
            new() { Id = 17, FechaCompra = Utc(2026, 12, 12, 11, 25), ProveedorId = 18, PersonalId = 21, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[17] },
            new() { Id = 18, FechaCompra = Utc(2026, 12, 14, 8, 15),  ProveedorId = 20, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[18] },
            new() { Id = 19, FechaCompra = Utc(2026, 12, 15, 10, 40), ProveedorId = 21, PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[19] },
            new() { Id = 20, FechaCompra = Utc(2026, 12, 16, 9, 30),  ProveedorId = 22, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[20] },
            new() { Id = 21, FechaCompra = Utc(2026, 12, 17, 7, 45),  ProveedorId = 5,  PersonalId = 21, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[21] },
            new() { Id = 22, FechaCompra = Utc(2026, 12, 18, 14, 30), ProveedorId = 9,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[22] },
            new() { Id = 23, FechaCompra = Utc(2026, 12, 19, 9, 20),  ProveedorId = 13, PersonalId = 20, UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[23] },
            new() { Id = 24, FechaCompra = Utc(2026, 12, 21, 8, 30),  ProveedorId = 1,  PersonalId = 1,  UsuarioId = "admin", Estado = 1, Total = totalesPorCompra[24] }
        ];

        modelBuilder.Entity<Compra>().HasData(compras);
        modelBuilder.Entity<DetalleCompra>().HasData(detalles);
    }

    // 12, 13 y 14. Lotes (62 registros):
    //   - LotesProducto (36 registros): IDs 1..2 (preservados) + IDs 4..37
    //   - LotesInsumo (26 registros): ID 3 (preservado) + IDs 38..62
    private static void SeedLotesYRelaciones(ModelBuilder modelBuilder)
    {
        var lotesProductoSpec = new (int Id, int ProductoId, DateTime Prod, DateTime Venc, decimal Inicial, decimal Actual, decimal Costo)[]
        {
            (1,  1,  Utc(2026, 12, 21, 5, 0),   Utc(2026, 12, 26, 20, 0), 220m, 165m, 0.42m),
            (2,  2,  Utc(2026, 12, 21, 5, 30),  Utc(2026, 12, 27, 20, 0), 100m,  72m, 1.10m),
            (4,  3,  Utc(2026, 12, 21, 6, 0),   Utc(2026, 12, 26, 20, 0),  90m,  62m, 2.30m),
            (5,  4,  Utc(2026, 12, 21, 5, 15),  Utc(2026, 12, 26, 20, 0), 200m, 150m, 0.45m),
            (6,  5,  Utc(2026, 12, 21, 5, 20),  Utc(2026, 12, 27, 20, 0), 180m, 140m, 0.44m),
            (7,  6,  Utc(2026, 12, 21, 5, 10),  Utc(2026, 12, 26, 20, 0), 240m, 190m, 0.35m),
            (8,  7,  Utc(2026, 12, 21, 6, 0),   Utc(2026, 12, 26, 20, 0),  45m,  32m, 3.60m),
            (9,  8,  Utc(2026, 12, 21, 6, 15),  Utc(2026, 12, 27, 20, 0),  35m,  26m, 4.30m),
            (10, 9,  Utc(2026, 12, 21, 6, 30),  Utc(2026, 12, 28, 20, 0),  80m,  58m, 1.55m),
            (11, 10, Utc(2026, 12, 21, 6, 40),  Utc(2026, 12, 28, 20, 0),  65m,  48m, 2.10m),
            (12, 11, Utc(2026, 12, 20, 7, 0),   Utc(2026, 12, 29, 20, 0),  40m,  28m, 7.80m),
            (13, 12, Utc(2026, 12, 20, 7, 15),  Utc(2026, 12, 29, 20, 0),  36m,  24m, 8.90m),
            (14, 13, Utc(2026, 12, 21, 7, 0),   Utc(2026, 12, 27, 20, 0), 140m, 105m, 1.15m),
            (15, 14, Utc(2026, 12, 21, 6, 30),  Utc(2026, 12, 26, 20, 0), 110m,  78m, 2.05m),
            (16, 15, Utc(2026, 12, 21, 6, 45),  Utc(2026, 12, 26, 20, 0),  75m,  52m, 3.20m),
            (17, 16, Utc(2026, 12, 21, 7, 30),  Utc(2026, 12, 27, 20, 0),  60m,  42m, 3.80m),
            (18, 17, Utc(2026, 12, 21, 7, 0),   Utc(2026, 12, 26, 20, 0), 130m,  94m, 1.85m),
            (19, 18, Utc(2026, 12, 21, 8, 0),   Utc(2026, 12, 26, 20, 0),  95m,  66m, 3.90m),
            (20, 19, Utc(2026, 12, 20, 9, 0),   Utc(2026, 12, 30, 20, 0),  85m,  64m, 2.00m),
            (21, 20, Utc(2026, 12, 21, 8, 30),  Utc(2026, 12, 27, 20, 0),  55m,  38m, 3.40m),
            (22, 21, Utc(2026, 12, 20, 9, 30),  Utc(2027, 1, 5, 20, 0),   120m,  92m, 1.50m),
            (23, 22, Utc(2026, 12, 20, 10, 0),  Utc(2027, 1, 4, 20, 0),   100m,  76m, 2.40m),
            (24, 23, Utc(2026, 12, 19, 11, 0),  Utc(2027, 1, 12, 20, 0),   50m,  38m, 5.40m),
            (25, 24, Utc(2026, 12, 19, 11, 30), Utc(2027, 1, 15, 20, 0),   45m,  34m, 6.80m),
            (26, 25, Utc(2026, 12, 21, 9, 0),   Utc(2026, 12, 29, 20, 0),  28m,  20m, 13.50m),
            (27, 26, Utc(2026, 12, 21, 10, 0),  Utc(2026, 12, 27, 20, 0),  14m,  10m, 58.00m),
            (28, 27, Utc(2026, 12, 21, 10, 30), Utc(2026, 12, 27, 20, 0),  12m,   9m, 69.00m),
            (29, 28, Utc(2026, 12, 21, 11, 0),  Utc(2026, 12, 28, 20, 0),  15m,  11m, 64.00m),
            (30, 29, Utc(2026, 12, 21, 11, 30), Utc(2026, 12, 27, 20, 0),  16m,  12m, 41.00m),
            (31, 30, Utc(2026, 12, 21, 12, 0),  Utc(2026, 12, 28, 20, 0),  14m,  10m, 46.00m),
            (32, 31, Utc(2026, 12, 21, 13, 0),  Utc(2026, 12, 27, 20, 0),  22m,  16m, 31.00m),
            (33, 32, Utc(2026, 12, 18, 8, 0),   Utc(2027, 1, 20, 20, 0),   40m,  29m, 26.50m),
            // Hornadas adicionales de la tarde (productos de mayor rotación)
            (34, 1,  Utc(2026, 12, 22, 5, 0),   Utc(2026, 12, 28, 20, 0), 180m, 160m, 0.42m),
            (35, 4,  Utc(2026, 12, 22, 5, 15),  Utc(2026, 12, 28, 20, 0), 150m, 135m, 0.45m),
            (36, 3,  Utc(2026, 12, 22, 6, 0),   Utc(2026, 12, 28, 20, 0),  70m,  60m, 2.30m),
            (37, 17, Utc(2026, 12, 22, 6, 30),  Utc(2026, 12, 28, 20, 0),  90m,  82m, 1.85m)
        };

        // ID 3 preservado (InsumoId = 3, DetalleCompraId = 3) + 25 lotes nuevos (IDs 38..62)
        var lotesInsumoSpec = new (int Id, int InsumoId, int DetalleCompraId, DateTime Prod, DateTime Venc, decimal Inicial, decimal Actual, decimal Costo)[]
        {
            (3,  3,  3,  Utc(2026, 11, 27, 11, 0),  Utc(2027, 11, 27, 0, 0),  80m,  58m,  6.80m),
            (38, 1,  1,  Utc(2026, 11, 25, 9, 15),  Utc(2027, 5, 25, 0, 0),  100m,  72m,  8.50m),
            (39, 2,  2,  Utc(2026, 11, 26, 10, 30), Utc(2027, 2, 15, 0, 0),   20m,  12m, 36.00m),
            (40, 4,  4,  Utc(2026, 11, 25, 9, 15),  Utc(2027, 5, 25, 0, 0),   50m,  34m,  9.20m),
            (41, 13, 5,  Utc(2026, 11, 26, 10, 30), Utc(2026, 12, 30, 0, 0),  40m,  18m,  6.50m),
            (42, 22, 6,  Utc(2026, 11, 27, 11, 0),  Utc(2027, 10, 15, 0, 0),  20m,  14m, 10.50m),
            (43, 21, 8,  Utc(2026, 11, 28, 8, 45),  Utc(2027, 11, 28, 0, 0),  40m,  31m,  7.50m),
            (44, 12, 9,  Utc(2026, 11, 29, 7, 30),  Utc(2027, 1, 5, 0, 0),   600m, 380m,  0.90m),
            (45, 5,  10, Utc(2026, 12, 1, 9, 0),    Utc(2027, 6, 1, 0, 0),    60m,  45m,  9.80m),
            (46, 15, 12, Utc(2026, 12, 2, 10, 15),  Utc(2027, 1, 10, 0, 0),   35m,  22m, 28.00m),
            (47, 16, 13, Utc(2026, 12, 2, 10, 15),  Utc(2027, 2, 2, 0, 0),    15m,  10m, 42.00m),
            (48, 6,  14, Utc(2026, 12, 3, 9, 30),   Utc(2027, 9, 3, 0, 0),    45m,  33m, 11.00m),
            (49, 7,  15, Utc(2026, 12, 3, 9, 30),   Utc(2027, 8, 3, 0, 0),    30m,  21m, 12.50m),
            (50, 24, 16, Utc(2026, 12, 4, 14, 20),  Utc(2027, 12, 4, 0, 0),   12m,   9m, 48.00m),
            (51, 25, 17, Utc(2026, 12, 4, 14, 20),  Utc(2027, 12, 4, 0, 0),   20m,  15m, 52.00m),
            (52, 18, 18, Utc(2026, 12, 5, 11, 10),  Utc(2027, 9, 5, 0, 0),    40m,  29m, 18.50m),
            (53, 20, 19, Utc(2026, 12, 5, 11, 10),  Utc(2027, 10, 5, 0, 0),   36m,  27m, 13.00m),
            (54, 28, 20, Utc(2026, 12, 6, 15, 0),   Utc(2027, 7, 6, 0, 0),    12m,   8m, 68.00m),
            (55, 26, 21, Utc(2026, 12, 6, 15, 0),   Utc(2027, 12, 6, 0, 0),    6m,   5m, 54.00m),
            (56, 8,  22, Utc(2026, 12, 7, 8, 20),   Utc(2027, 1, 20, 0, 0),   15m,   9m, 24.00m),
            (57, 9,  23, Utc(2026, 12, 7, 8, 20),   Utc(2027, 11, 7, 0, 0),   10m,   8m, 38.00m),
            (58, 10, 24, Utc(2026, 12, 7, 8, 20),   Utc(2027, 12, 7, 0, 0),   10m,   8m, 22.00m),
            (59, 14, 25, Utc(2026, 12, 8, 9, 45),   Utc(2027, 1, 18, 0, 0),   24m,  16m, 26.00m),
            (60, 17, 26, Utc(2026, 12, 8, 9, 45),   Utc(2027, 6, 8, 0, 0),    30m,  22m, 23.00m),
            (61, 23, 28, Utc(2026, 12, 9, 10, 30),  Utc(2028, 6, 9, 0, 0),    18m,  14m, 44.00m),
            (62, 19, 38, Utc(2026, 12, 15, 10, 40), Utc(2027, 6, 15, 0, 0),   35m,  26m, 22.00m)
        };

        var lotes = new List<Lote>(lotesProductoSpec.Length + lotesInsumoSpec.Length);
        var lotesProducto = new List<LoteProducto>(lotesProductoSpec.Length);
        var lotesInsumo = new List<LoteInsumo>(lotesInsumoSpec.Length);

        var prodSecuencia = 1;
        foreach (var item in lotesProductoSpec)
        {
            lotes.Add(new Lote
            {
                Id = item.Id,
                CodigoLote = $"LOT-PROD-{prodSecuencia:000}",
                TipoLote = "Producto",
                FechaProduccion = item.Prod,
                FechaVencimiento = item.Venc,
                CantidadInicial = item.Inicial,
                CantidadActual = item.Actual,
                CostoUnitario = item.Costo,
                Estado = 1
            });

            lotesProducto.Add(new LoteProducto
            {
                Id = item.Id,
                LoteId = item.Id,
                ProductoId = item.ProductoId
            });

            prodSecuencia++;
        }

        var insumoSecuencia = 1;
        foreach (var item in lotesInsumoSpec)
        {
            lotes.Add(new Lote
            {
                Id = item.Id,
                CodigoLote = $"LOT-INS-{insumoSecuencia:000}",
                TipoLote = "Insumo",
                FechaProduccion = item.Prod,
                FechaVencimiento = item.Venc,
                CantidadInicial = item.Inicial,
                CantidadActual = item.Actual,
                CostoUnitario = item.Costo,
                Estado = 1
            });

            lotesInsumo.Add(new LoteInsumo
            {
                Id = item.Id,
                LoteId = item.Id,
                InsumoId = item.InsumoId,
                DetalleCompraId = item.DetalleCompraId
            });

            insumoSecuencia++;
        }

        modelBuilder.Entity<Lote>().HasData(lotes);
        modelBuilder.Entity<LoteProducto>().HasData(lotesProducto);
        modelBuilder.Entity<LoteInsumo>().HasData(lotesInsumo);
    }

    // 15 y 16. Ventas (28 registros) y DetallesVenta (68 registros) con precios y totales exactos.
    // Ventas 1..3 preservan ClienteId 6,7,8 y PersonalId 1; DetallesVenta 1..3 preservan VentaId/ProductoId 1,2,3.
    private static void SeedVentasYDetalles(ModelBuilder modelBuilder)
    {
        var precios = new Dictionary<int, decimal>
        {
            [1] = 1.00m,  [2] = 2.50m,  [3] = 5.00m,  [4] = 1.00m,  [5] = 1.00m,  [6] = 0.80m,
            [7] = 8.00m,  [8] = 9.50m,  [9] = 3.50m,  [10] = 4.50m, [11] = 16.00m, [12] = 18.00m,
            [13] = 2.50m, [14] = 4.50m, [15] = 7.00m, [16] = 8.50m, [17] = 4.00m,  [18] = 8.00m,
            [19] = 4.50m, [20] = 7.50m, [21] = 3.50m, [22] = 5.50m, [23] = 12.00m, [24] = 15.00m,
            [25] = 28.00m,[26] = 120.00m,[27] = 145.00m,[28] = 135.00m,[29] = 85.00m,[30] = 95.00m,
            [31] = 65.00m,[32] = 55.00m
        };

        // (Id, VentaId, ProductoId, LoteProductoId, Cantidad)
        var detallesSpec = new (int Id, int VentaId, int ProductoId, int? LoteProductoId, int Cantidad)[]
        {
            // IDs 1..3 preservan VentaId y ProductoId originales (1, 2, 3)
            (1,  1,  1,  1,    12),
            (2,  2,  2,  2,     8),
            (3,  3,  3,  null,  6),
            // Complemento Ventas 1..3
            (4,  1,  3,  4,     4), (5,  1,  14, 15,  6),
            (6,  2,  9,  10,    4),
            (7,  3,  11, 12,    3), (8,  3,  17, 18, 10),
            // Venta 4
            (9,  4,  1,  1,    20), (10, 4,  4,  5,  15), (11, 4,  5,  6,  10),
            // Venta 5
            (12, 5,  26, 27,    1), (13, 5,  22, 23,  6),
            // Venta 6
            (14, 6,  11, 12,    5), (15, 6,  12, 13,  4), (16, 6,  7,  8,   5),
            // Venta 7
            (17, 7,  17, 18,   12), (18, 7,  21, 22, 10), (19, 7,  19, 20,  8),
            // Venta 8
            (20, 8,  13, 14,   24), (21, 8,  3,  4,   6),
            // Venta 9
            (22, 9,  31, 32,    2), (23, 9,  24, 25,  2),
            // Venta 10 (Hotel Los Parrales)
            (24, 10, 1,  1,    40), (25, 10, 14, 15, 20), (26, 10, 15, 16, 15),
            // Venta 11
            (27, 11, 3,  4,     8), (28, 11, 16, 17,  4),
            // Venta 12
            (29, 12, 18, 19,   12), (30, 12, 20, 21,  6),
            // Venta 13
            (31, 13, 26, 27,    1), (32, 13, 29, 30,  1),
            // Venta 14
            (33, 14, 7,  8,     4), (34, 14, 8,  9,   4), (35, 14, 10, 11,  6),
            // Venta 15
            (36, 15, 14, 15,    8), (37, 15, 16, 17,  5), (38, 15, 25, 26,  1),
            // Venta 16 (Restaurante El Rincón)
            (39, 16, 6,  7,    50), (40, 16, 7,  8,   6), (41, 16, 13, 14, 20),
            // Venta 17
            (42, 17, 2,  2,     6), (43, 17, 12, 13,  2),
            // Venta 18
            (44, 18, 4,  5,    18), (45, 18, 5,  6,  15), (46, 18, 17, 18,  6),
            // Venta 19 (Colegio La Salle)
            (47, 19, 3,  4,    20), (48, 19, 18, 19, 15), (49, 19, 22, 23, 12),
            // Venta 20
            (50, 20, 2,  2,     6), (51, 20, 9,  10,  6), (52, 20, 23, 24,  2),
            // Venta 21
            (53, 21, 30, 31,    1), (54, 21, 24, 25,  2),
            // Venta 22
            (55, 22, 13, 14,   30), (56, 22, 11, 12,  3),
            // Venta 23
            (57, 23, 22, 23,   10), (58, 23, 27, 28,  1),
            // Venta 24
            (59, 24, 19, 20,   10), (60, 24, 20, 21,  8), (61, 24, 21, 22,  8),
            // Venta 25 (Campaña navideña)
            (62, 25, 32, 33,    4), (63, 25, 28, 29,  1),
            // Venta 26
            (64, 26, 1,  34,   25), (65, 26, 4,  35, 15),
            // Venta 27
            (66, 27, 3,  36,   10), (67, 27, 17, 37, 12),
            // Venta 28
            (68, 28, 32, 33,    3)
        };

        var detalles = detallesSpec.Select(d =>
        {
            var precio = precios[d.ProductoId];
            return new DetalleVenta
            {
                Id = d.Id,
                VentaId = d.VentaId,
                ProductoId = d.ProductoId,
                LoteProductoId = d.LoteProductoId,
                Cantidad = d.Cantidad,
                PrecioUnitario = precio,
                Subtotal = d.Cantidad * precio
            };
        }).ToArray();

        var totalesPorVenta = detalles
            .GroupBy(d => d.VentaId)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Subtotal));

        Venta[] ventas =
        [
            new() { Id = 1,  FechaVenta = Utc(2026, 12, 8,  11, 15), ClienteId = 6,  PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[1] },
            new() { Id = 2,  FechaVenta = Utc(2026, 12, 8,  14, 30), ClienteId = 7,  PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[2] },
            new() { Id = 3,  FechaVenta = Utc(2026, 12, 9,  12, 10), ClienteId = 8,  PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[3] },
            new() { Id = 4,  FechaVenta = Utc(2026, 12, 9,  16, 45), ClienteId = 24, PersonalId = 15, UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[4] },
            new() { Id = 5,  FechaVenta = Utc(2026, 12, 10, 15, 20), ClienteId = 25, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[5] },
            new() { Id = 6,  FechaVenta = Utc(2026, 12, 10, 18, 0),  ClienteId = 26, PersonalId = 14, UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[6] },
            new() { Id = 7,  FechaVenta = Utc(2026, 12, 11, 13, 30), ClienteId = 27, PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[7] },
            new() { Id = 8,  FechaVenta = Utc(2026, 12, 11, 19, 15), ClienteId = 28, PersonalId = 15, UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[8] },
            new() { Id = 9,  FechaVenta = Utc(2026, 12, 12, 14, 50), ClienteId = 29, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[9] },
            new() { Id = 10, FechaVenta = Utc(2026, 12, 12, 10, 30), ClienteId = 30, PersonalId = 14, UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[10] },
            new() { Id = 11, FechaVenta = Utc(2026, 12, 13, 12, 40), ClienteId = 31, PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[11] },
            new() { Id = 12, FechaVenta = Utc(2026, 12, 14, 14, 15), ClienteId = 32, PersonalId = 14, UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[12] },
            new() { Id = 13, FechaVenta = Utc(2026, 12, 14, 19, 30), ClienteId = 33, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[13] },
            new() { Id = 14, FechaVenta = Utc(2026, 12, 15, 13, 0),  ClienteId = 34, PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[14] },
            new() { Id = 15, FechaVenta = Utc(2026, 12, 15, 20, 10), ClienteId = 35, PersonalId = 15, UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[15] },
            new() { Id = 16, FechaVenta = Utc(2026, 12, 16, 11, 45), ClienteId = 36, PersonalId = 14, UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[16] },
            new() { Id = 17, FechaVenta = Utc(2026, 12, 16, 17, 25), ClienteId = 37, PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[17] },
            new() { Id = 18, FechaVenta = Utc(2026, 12, 17, 19, 0),  ClienteId = 38, PersonalId = 15, UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[18] },
            new() { Id = 19, FechaVenta = Utc(2026, 12, 18, 12, 30), ClienteId = 39, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[19] },
            new() { Id = 20, FechaVenta = Utc(2026, 12, 18, 18, 40), ClienteId = 40, PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[20] },
            new() { Id = 21, FechaVenta = Utc(2026, 12, 19, 16, 15), ClienteId = 41, PersonalId = 14, UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[21] },
            new() { Id = 22, FechaVenta = Utc(2026, 12, 19, 20, 0),  ClienteId = 42, PersonalId = 15, UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[22] },
            new() { Id = 23, FechaVenta = Utc(2026, 12, 20, 15, 35), ClienteId = 43, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[23] },
            new() { Id = 24, FechaVenta = Utc(2026, 12, 20, 19, 20), ClienteId = 44, PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[24] },
            new() { Id = 25, FechaVenta = Utc(2026, 12, 21, 14, 10), ClienteId = 45, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[25] },
            new() { Id = 26, FechaVenta = Utc(2026, 12, 21, 18, 50), ClienteId = 7,  PersonalId = 14, UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[26] },
            new() { Id = 27, FechaVenta = Utc(2026, 12, 22, 12, 20), ClienteId = 8,  PersonalId = 5,  UsuarioId = "jdelariva", Estado = 1, Total = totalesPorVenta[27] },
            new() { Id = 28, FechaVenta = Utc(2026, 12, 22, 15, 10), ClienteId = 45, PersonalId = 1,  UsuarioId = "admin",     Estado = 1, Total = totalesPorVenta[28] }
        ];

        modelBuilder.Entity<Venta>().HasData(ventas);
        modelBuilder.Entity<DetalleVenta>().HasData(detalles);
    }

    private static DateTime Utc(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, DateTimeKind.Utc);
}
