using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Data;

public static class DomainDataSeeder
{
    public static async Task InitializeAsync(
        ApplicationDbContext context,
        IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        if (await context.OrdenesTrabajo.AnyAsync(o => o.NumeroOrden.StartsWith("RF-DEMO-")))
        {
            return;
        }

        var firstUser = await context.Users
            .OrderBy(user => user.Email)
            .FirstOrDefaultAsync();

        if (firstUser is null)
        {
            throw new InvalidOperationException("No Identity user is available for technician and tracking records.");
        }

        await SeedClientesAsync(context);
        await SeedMarcasAsync(context);
        await SeedServiciosAsync(context);
        await SeedMaterialesAsync(context);
        await SeedTecnicosAsync(context, firstUser);
        await context.SaveChangesAsync();

        await SeedEquiposAsync(context);
        await context.SaveChangesAsync();

        await SeedOrdenesAsync(context, firstUser.Id);
        await context.SaveChangesAsync();
    }

    private static async Task SeedClientesAsync(ApplicationDbContext context)
    {
        var nombres = new[]
        {
            "Andrés", "María", "Carlos", "Laura", "Javier", "Camila", "Sebastián", "Valentina",
            "Daniel", "Ana", "Juan", "Paola", "Felipe", "Natalia", "Santiago", "Alejandra",
            "Ricardo", "Diana", "Fernando", "Tatiana", "Oscar", "Manuela", "Diego", "Catalina",
            "Mauricio", "Liliana", "Gabriel", "Luisa", "Hernán", "Mónica"
        };
        var apellidos = new[]
        {
            "Ramírez", "Gómez", "Rodríguez", "Martínez", "Rojas", "Pérez", "Torres", "Vargas",
            "Castaño", "Morales", "Castillo", "Suárez", "Herrera", "Gutiérrez", "Muñoz", "López"
        };
        var ciudades = new[] { "Bogotá", "Medellín", "Cali", "Barranquilla", "Cartagena", "Bucaramanga", "Manizales", "Pereira" };

        for (var i = 0; i < 30; i++)
        {
            var document = $"{1001000 + i * 731000}";
            var exists = await context.Clientes.AnyAsync(c => c.TipoDocumento == "CC" && c.NumeroDocumento == document);

            if (exists)
            {
                continue;
            }

            var firstName = nombres[i];
            var lastName = apellidos[i % apellidos.Length];
            context.Clientes.Add(new Cliente
            {
                Nombre = firstName,
                Apellido = lastName,
                TipoDocumento = "CC",
                NumeroDocumento = document,
                Telefono = $"+57 300 {1000000 + i * 137:D7}"[0..15],
                Correo = $"{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant().Replace("á", "a").Replace("ó", "o")}{i + 1}@ejemplo.co",
                Direccion = $"Carrera {i % 90 + 1} #{i % 180 + 10}-{i % 60 + 1}, {ciudades[i % ciudades.Length]}",
                FechaRegistro = DateTime.UtcNow.AddMonths(-(12 - i % 12)).AddDays(-(i % 20)),
                Activo = i % 9 != 8
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedMarcasAsync(ApplicationDbContext context)
    {
        var marcas = new[]
        {
            ("Dell", "Portátiles y estaciones de trabajo empresariales"),
            ("HP", "Equipos personales y impresoras"),
            ("Lenovo", "Computadores y servidores"),
            ("Asus", "Equipos de cómputo y componentes"),
            ("Apple", "Mac, iPhone y iPad"),
            ("Samsung", "Celulares, tablets y monitores"),
            ("Xiaomi", "Dispositivos móviles y accesorios"),
            ("Acer", "Portátiles y equipos de escritorio")
        };

        foreach (var (nombre, descripcion) in marcas)
        {
            if (!await context.Marcas.AnyAsync(m => m.Nombre == nombre))
            {
                context.Marcas.Add(new Marca { Nombre = nombre, Descripcion = descripcion });
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedServiciosAsync(ApplicationDbContext context)
    {
        var servicios = new[]
        {
            ("Diagnóstico técnico", "Revisión inicial y prueba funcional", 85000m, 25000m),
            ("Limpieza interna", "Limpieza, desensamble y retiro de polvo", 120000m, 35000m),
            ("Cambio de disco SSD", "Cambio e instalación de unidad SSD", 280000m, 180000m),
            ("Cambio de disco duro", "Cambio e instalación de disco duro", 220000m, 145000m),
            ("Reemplazo de pantalla", "Pantalla nueva y calibración", 450000m, 310000m),
            ("Cambio de batería", "Diagnóstico, reemplazo y prueba de batería", 260000m, 180000m),
            ("Reparación de fuente", "Revisión y reparación del circuito de alimentación", 195000m, 105000m),
            ("Actualización de memoria RAM", "Instalación y prueba de memoria", 175000m, 120000m),
            ("Cambio de teclado", "Desmontaje y reemplazo de teclado", 230000m, 155000m),
            ("Instalación de sistema operativo", "Sistema, controladores y actualizaciones", 150000m, 45000m),
            ("Recuperación de datos", "Recuperación lógica desde unidad dañada", 380000m, 90000m),
            ("Reparación de puerto USB", "Reemplazo o soldadura de puerto", 210000m, 125000m)
        };

        foreach (var item in servicios)
        {
            if (!await context.Servicios.AnyAsync(s => s.Nombre == item.Item1))
            {
                context.Servicios.Add(new Servicio
                {
                    Nombre = item.Item1,
                    Descripcion = item.Item2,
                    Precio = item.Item3,
                    Costo = item.Item4,
                    Activo = true
                });
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedMaterialesAsync(ApplicationDbContext context)
    {
        var materiales = new[]
        {
            ("RF-MAT-001", "SSD SATA 480 GB", 35, 8, 150000m, 220000m),
            ("RF-MAT-002", "SSD NVMe 512 GB", 28, 6, 210000m, 310000m),
            ("RF-MAT-003", "Memoria RAM DDR4 8 GB", 42, 10, 95000m, 145000m),
            ("RF-MAT-004", "Memoria RAM DDR4 16 GB", 24, 6, 170000m, 250000m),
            ("RF-MAT-005", "Batería portátil genérica", 18, 4, 125000m, 190000m),
            ("RF-MAT-006", "Pantalla LCD 15.6 pulgadas", 12, 3, 240000m, 350000m),
            ("RF-MAT-007", "Teclado de portátil", 20, 5, 80000m, 125000m),
            ("RF-MAT-008", "Adaptador USB-C", 30, 8, 45000m, 78000m),
            ("RF-MAT-009", "Fuente de portátil 65 W", 16, 4, 90000m, 145000m),
            ("RF-MAT-010", "Disco duro 1 TB", 25, 6, 135000m, 205000m),
            ("RF-MAT-011", "Pasta térmica", 80, 20, 18000m, 35000m),
            ("RF-MAT-012", "Cable SATA", 50, 12, 12000m, 25000m),
            ("RF-MAT-013", "Bisagra metálica", 22, 6, 30000m, 55000m),
            ("RF-MAT-014", "Ventilador para portátil", 18, 4, 65000m, 105000m),
            ("RF-MAT-015", "Bandeja HDD 2.5 pulgadas", 40, 10, 22000m, 42000m),
            ("RF-MAT-016", "Conector de carga", 35, 8, 35000m, 68000m),
            ("RF-MAT-017", "Cable de flex pantalla", 15, 4, 28000m, 52000m),
            ("RF-MAT-018", "Base superior de teclado", 10, 3, 110000m, 165000m),
            ("RF-MAT-019", "Tornillería surtida", 100, 25, 5000m, 15000m),
            ("RF-MAT-020", "Kit de limpieza", 60, 15, 25000m, 48000m)
        };

        foreach (var item in materiales)
        {
            if (!await context.Materiales.AnyAsync(m => m.Codigo == item.Item1))
            {
                context.Materiales.Add(new Material
                {
                    Codigo = item.Item1,
                    Nombre = item.Item2,
                    Descripcion = $"Repuesto o insumo utilizado en servicio técnico",
                    Stock = item.Item3,
                    StockMinimo = item.Item4,
                    CostoUnitario = item.Item5,
                    PrecioVenta = item.Item6,
                    Activo = true
                });
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedTecnicosAsync(ApplicationDbContext context, IdentityUser identityUser)
    {
        var tecnicos = new[]
        {
            ("Carlos", "Mendoza", "Hardware y diagnóstico"),
            ("Laura", "Quintero", "Microelectrónica"),
            ("Andrés", "Cifuentes", "Sistemas operativos"),
            ("Natalia", "Salazar", "Datos y redes"),
            ("Juan", "Pineda", "Equipos móviles"),
            ("Paola", "Bonilla", "Computadores empresariales")
        };

        for (var i = 0; i < tecnicos.Length; i++)
        {
            var item = tecnicos[i];
            var correo = $"tecnico{i + 1}@ejemplo.co";

            if (await context.Tecnicos.AnyAsync(t => t.Correo == correo))
            {
                continue;
            }

            context.Tecnicos.Add(new Tecnico
            {
                UsuarioId = identityUser.Id,
                Nombre = item.Item1,
                Apellido = item.Item2,
                Especialidad = item.Item3,
                Telefono = $"+57 310 {5000000 + i * 101000:D7}",
                Correo = correo,
                Activo = i != 5
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedEquiposAsync(ApplicationDbContext context)
    {
        var clientes = await context.Clientes.OrderBy(c => c.Id).Take(30).ToListAsync();
        var marcas = await context.Marcas.OrderBy(m => m.Id).Take(8).ToListAsync();

        if (clientes.Count == 0 || marcas.Count == 0)
        {
            throw new InvalidOperationException("Customers or brands could not be loaded for equipment seeding.");
        }

        var tipos = new[] { "Portátil", "Computador de escritorio", "Todo en uno", "Tablet", "Smartphone", "Servidor" };
        var modelos = new[] { "Inspiron 14", "EliteBook 840", "ThinkPad E14", "Vivobook 16", "MacBook Air", "Galaxy A55", "Redmi Note 13", "Aspire 5" };

        for (var i = 0; i < 40; i++)
        {
            var serial = $"RF-SER-{202400 + i:D6}";
            if (await context.Equipos.AnyAsync(e => e.NumeroSerie == serial))
            {
                continue;
            }

            var clienteIndex = i % 30;
            if (i >= 30)
            {
                clienteIndex = (i * 7) % 30;
            }

            context.Equipos.Add(new Equipo
            {
                ClienteId = clientes[clienteIndex].Id,
                MarcaId = marcas[(i * 3) % marcas.Count].Id,
                TipoEquipo = tipos[i % tipos.Length],
                Modelo = modelos[i % modelos.Length],
                NumeroSerie = serial,
                Descripcion = $"Equipo registrado para mantenimiento preventivo y correctivo",
                FechaRegistro = DateTime.UtcNow.AddMonths(-(12 - i % 12)).AddDays(-(i % 15))
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedOrdenesAsync(ApplicationDbContext context, string usuarioId)
    {
        var equipos = await context.Equipos.OrderBy(e => e.Id).Take(40).ToListAsync();
        var tecnicos = await context.Tecnicos.OrderBy(t => t.Id).Take(6).ToListAsync();
        var servicios = await context.Servicios.OrderBy(s => s.Id).Take(12).ToListAsync();
        var materiales = await context.Materiales.OrderBy(m => m.Id).Take(20).ToListAsync();

        if (equipos.Count == 0 || tecnicos.Count == 0 || servicios.Count == 0 || materiales.Count == 0)
        {
            throw new InvalidOperationException("Base domain data is incomplete for work order seeding.");
        }

        var problemas = new[]
        {
            "El equipo no enciende y presenta reinicios inesperados.",
            "La pantalla muestra líneas y parpadea al mover la bisagra.",
            "El sistema operativo demora mucho en iniciar.",
            "La batería se descarga en poco tiempo.",
            "No reconoce el disco o genera errores de lectura.",
            "El teclado presenta teclas que no responden.",
            "El equipo se sobrecalienta durante el uso.",
            "No carga con el adaptador original.",
            "No conecta a redes Wi-Fi confiables.",
            "El puerto USB dejó de reconocer periféricos."
        };

        var now = DateTime.UtcNow.Date;

        for (var i = 0; i < 100; i++)
        {
            var monthOffset = i % 12;
            var recepcion = now.AddMonths(-monthOffset).AddDays(-(i % 18)).AddHours(8 + i % 8);
            if (recepcion > now) recepcion = now.AddDays(-(i % 15)).AddHours(9);

            EstadoOrden estado;
            if (i < 12)
            {
                estado = (EstadoOrden)(i % 6);
            }
            else
            {
                estado = (i % 10) switch
                {
                    0 => EstadoOrden.Recibida,
                    1 => EstadoOrden.Asignada,
                    2 => EstadoOrden.EnDiagnostico,
                    3 => EstadoOrden.EnReparacion,
                    4 => EstadoOrden.EsperandoRepuestos,
                    5 => EstadoOrden.Reparada,
                    6 => EstadoOrden.Entregada,
                    7 => EstadoOrden.Cerrada,
                    8 => EstadoOrden.Cerrada,
                    _ => EstadoOrden.Cancelada
                };
            }

            var prioridad = (PrioridadOrden)((i * 3 + i % 4) % 4);
            DateTime? inicio = estado == EstadoOrden.Recibida
                ? null
                : recepcion.AddHours(4 + i % 18);
            var estimada = recepcion.AddDays(3 + i % 7);

            var completada = estado is EstadoOrden.Reparada or EstadoOrden.Entregada or EstadoOrden.Cerrada;
            var finalizacion = completada
                ? inicio?.AddDays(1 + i % 5)
                : null;
            if (finalizacion > now) finalizacion = now.AddDays(-1);

            var entrega = estado is EstadoOrden.Entregada or EstadoOrden.Cerrada
                ? finalizacion?.AddDays(1 + i % 3)
                : null;
            if (entrega > now) entrega = now;

            var tecnicoIndex = i % tecnicos.Count;
            var order = new OrdenTrabajo
            {
                NumeroOrden = $"RF-DEMO-{i + 1:D3}",
                EquipoId = equipos[(i * 7 + i % 5) % equipos.Count].Id,
                TecnicoId = tecnicos[tecnicoIndex].Id,
                FechaRecepcion = recepcion,
                FechaInicio = inicio,
                FechaEstimadaEntrega = estimada,
                FechaFinalizacion = finalizacion,
                FechaEntrega = entrega,
                ProblemaReportado = problemas[i % problemas.Length],
                Diagnostico = estado == EstadoOrden.Recibida
                    ? null
                    : $"Se realizó prueba técnica; el síntoma corresponde al diagnóstico registrado en la revisión {i + 1}.",
                Solucion = completada
                    ? "Se reemplazaron o ajustaron los componentes afectados y se ejecutaron pruebas funcionales."
                    : null,
                Estado = estado,
                Prioridad = prioridad,
                Observaciones = i % 4 == 0
                    ? "Cliente solicitó información previa antes de autorizar repuestos adicionales."
                    : null
            };

            context.OrdenesTrabajo.Add(order);

            var serviceCount = i % 7 == 0 ? 3 : i % 3 + 1;
            for (var s = 0; s < serviceCount; s++)
            {
                var servicio = servicios[(i * 2 + s) % servicios.Count];
                var factor = 0.92m + ((i + s) % 6) * 0.02m;
                order.DetallesServicio.Add(new DetalleServicio
                {
                    Servicio = servicio,
                    Cantidad = s == 0 && i % 5 == 0 ? 2 : 1,
                    PrecioUnitario = RoundCurrency(servicio.Precio * factor),
                    CostoUnitario = RoundCurrency(servicio.Costo * factor)
                });
            }

            if (i % 4 != 0)
            {
                var materialCount = i % 5 == 0 ? 3 : i % 3 + 1;
                for (var m = 0; m < materialCount; m++)
                {
                    var material = materiales[(i * 3 + m) % materiales.Count];
                    var factor = 0.90m + ((i + m) % 5) * 0.025m;
                    order.DetallesMaterial.Add(new DetalleMaterial
                    {
                        Material = material,
                        Cantidad = 1 + (i + m) % 2,
                        CostoUnitario = RoundCurrency(material.CostoUnitario * factor),
                        PrecioUnitario = RoundCurrency(material.PrecioVenta * factor)
                    });
                }
            }

            await context.SaveChangesAsync();

            var subtotal = order.DetallesServicio.Sum(d => d.PrecioUnitario * d.Cantidad)
                         + order.DetallesMaterial.Sum(d => d.PrecioUnitario * d.Cantidad);
            if (subtotal == 0) subtotal = 85000m;

            var descuento = estado == EstadoOrden.Cerrada && i % 7 == 0
                ? RoundCurrency(subtotal * 0.05m)
                : 0m;
            var impuesto = RoundCurrency((subtotal - descuento) * 0.19m);
            var total = RoundCurrency(subtotal - descuento + impuesto);

            EstadoFactura facturaEstado;
            if (estado == EstadoOrden.Cancelada)
            {
                facturaEstado = EstadoFactura.Anulada;
            }
            else if (completada && i % 5 == 0)
            {
                facturaEstado = EstadoFactura.Pagada;
            }
            else if (completada && i % 3 == 0)
            {
                facturaEstado = EstadoFactura.PagadaParcialmente;
            }
            else if (i % 11 == 0)
            {
                facturaEstado = EstadoFactura.PagadaParcialmente;
            }
            else
            {
                facturaEstado = EstadoFactura.Pendiente;
            }

            var invoiceDate = finalizacion?.AddDays(1) ?? recepcion.AddDays(1);
            if (invoiceDate > now) invoiceDate = now;

            var invoice = new Factura
            {
                NumeroFactura = $"RF-FAC-{i + 1:D4}",
                OrdenTrabajo = order,
                FechaEmision = invoiceDate,
                Subtotal = RoundCurrency(subtotal),
                Descuento = descuento,
                Impuesto = impuesto,
                Total = total,
                Estado = facturaEstado
            };
            context.Facturas.Add(invoice);

            if (facturaEstado == EstadoFactura.Pagada)
            {
                invoice.Pagos.Add(new Pago
                {
                    FechaPago = AddAtMost(invoiceDate.AddDays(1), now),
                    Monto = total,
                    MetodoPago = (MetodoPago)(i % 4),
                    Referencia = $"RF-PAGO-{i + 1:D4}",
                    Observaciones = "Pago completo registrado en caja o canal electrónico."
                });
            }
            else if (facturaEstado == EstadoFactura.PagadaParcialmente)
            {
                var monto = RoundCurrency(total * (0.40m + (i % 3) * 0.10m));
                invoice.Pagos.Add(new Pago
                {
                    FechaPago = AddAtMost(invoiceDate.AddDays(1), now),
                    Monto = monto,
                    MetodoPago = i % 2 == 0 ? MetodoPago.Transferencia : MetodoPago.Efectivo,
                    Referencia = $"ABONO-{i + 1:D4}",
                    Observaciones = "Abono registrado; saldo pendiente por cobrar."
                });
            }

            if (completada && i % 4 != 0)
            {
                var warrantyStart = finalizacion ?? recepcion;
                var warrantyEnd = warrantyStart.AddDays(i % 5 == 0 ? 30 : 90);
                var warrantyStatus = warrantyEnd >= now ? EstadoGarantia.Activa : EstadoGarantia.Vencida;

                order.Garantias.Add(new Garantia
                {
                    FechaInicio = warrantyStart,
                    FechaVencimiento = warrantyEnd,
                    Condiciones = "Cubre exclusivamente la mano de obra y el repuesto intervenido bajo uso normal.",
                    Estado = warrantyStatus
                });
            }

            AddSeguimientos(order, usuarioId, now);
        }
    }

    private static void AddSeguimientos(OrdenTrabajo order, string usuarioId, DateTime now)
    {
        var states = order.Estado switch
        {
            EstadoOrden.Recibida => new[] { EstadoOrden.Recibida },
            EstadoOrden.Asignada => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada },
            EstadoOrden.EnDiagnostico => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico },
            EstadoOrden.EnReparacion => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion },
            EstadoOrden.EsperandoRepuestos => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EsperandoRepuestos },
            EstadoOrden.Reparada => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion, EstadoOrden.Reparada },
            EstadoOrden.Entregada => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion, EstadoOrden.Reparada, EstadoOrden.Entregada },
            EstadoOrden.Cerrada => new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion, EstadoOrden.Reparada, EstadoOrden.Entregada, EstadoOrden.Cerrada },
            EstadoOrden.Cancelada => new[] { EstadoOrden.Recibida, EstadoOrden.Cancelada },
            _ => new[] { EstadoOrden.Recibida }
        };

        EstadoOrden? previous = null;
        for (var i = 0; i < states.Length; i++)
        {
            var date = order.FechaRecepcion.AddHours(2 + i * 6);
            if (date > now) date = now;

            order.Seguimientos.Add(new Seguimiento
            {
                UsuarioId = usuarioId,
                Fecha = date,
                EstadoAnterior = previous,
                EstadoNuevo = states[i],
                Comentario = i == states.Length - 1
                    ? "Estado actualizado durante el seguimiento técnico."
                    : "Avance registrado en el proceso de reparación."
            });
            previous = states[i];
        }
    }

    private static decimal RoundCurrency(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private static DateTime AddAtMost(DateTime value, DateTime maximum) =>
        value <= maximum ? value : maximum;
}
