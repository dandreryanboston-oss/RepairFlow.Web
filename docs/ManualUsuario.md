# Manual de usuario de RepairFlow.Web

## 1. Acceso

Abra la URL HTTPS o HTTP configurada en `Properties/launchSettings.json` e ingrese con una cuenta existente asignada a los roles `Administrador`, `Recepcionista` o `Tecnico`.

La página de inicio de sesión utiliza correo electrónico y contraseña, permite recordarme y muestra resultados de validación en español.

## 2. Navegación

El menú lateral agrupa:

- Dashboard
- Órdenes de trabajo y Seguimientos
- Clientes, Equipos y Marcas
- Técnicos, Servicios y Materiales
- Facturas, Pagos y Garantías
- Reportes

Los enlaces se muestran según el rol autenticado.

## 3. Dashboard

El dashboard presenta órdenes totales, abiertas, en proceso, completadas, facturación, pagos pendientes, garantías activas y materiales con stock bajo cuando el rol lo autoriza.

Un Técnico verá únicamente órdenes asignadas a su usuario Identity. Administrador y Recepcionista pueden usar las acciones rápidas disponibles.

## 4. Clientes

1. Abra **Clientes**.
2. Use búsqueda por nombre, apellido, documento o correo.
3. Seleccione **Nuevo cliente**.
4. Complete los campos obligatorios.
5. Use Detalles o Editar para consultar o modificar.

No se permite duplicar tipo y número de documento.

## 5. Marcas, equipos y técnicos

- **Marcas**: mantenga fabricantes y descripciones.
- **Equipos**: seleccione cliente y marca, tipo, modelo y serie.
- **Técnicos**: vincule el perfil con un usuario Identity existente y asigne especialidad y contacto.

Los registros referenciados históricamente se desactivan o se protegen antes que eliminarse.

## 6. Servicios y materiales

- Los servicios contienen nombre, descripción, precio y costo.
- Los materiales contienen código, stock, stock mínimo, costo unitario y precio de venta.
- El filtro de stock bajo permite identificar reposiciones.

Los detalles históricos conservan precio y costo del momento en que fueron registrados.

## 7. Órdenes de trabajo

### Crear una orden

Administrador y Recepcionista pueden crear una orden seleccionando equipo, técnico opcional, prioridad, fecha estimada y problema reportado.

El número se genera automáticamente con prefijo y año según la lógica de `OrdenesController`.

### Cambiar estado

Seleccione la orden y use **Actualizar estado** con un estado permitido por la transición actual y un comentario opcional.

Cada cambio crea automáticamente un Seguimiento asociado al usuario autenticado.

### Agregar servicios

Seleccione un servicio activo y cantidad. Se captura el precio y costo actual del catálogo como datos históricos.

### Agregar materiales

Seleccione el material y cantidad. El sistema verifica disponibilidad y descuenta el stock de forma transaccional.

Eliminar un detalle material revierte la cantidad al inventario cuando la orden aún no está facturada o cerrada.

No se pueden modificar detalles después de facturar ni cuando la orden está cerrada, entregada o cancelada.

## 8. Facturación y pagos

Administrador y Recepcionista pueden generar una factura solo para órdenes reparadas, entregadas o cerradas.

La factura calcula:

- Subtotal desde detalles históricos.
- Descuento solicitado.
- Impuesto configurable; el valor predeterminado es 19%.
- Total = subtotal - descuento + impuesto.

Una orden no puede tener facturas duplicadas.

Los pagos deben ser positivos y no superar el saldo. El estado cambia a PagadaParcialmente o Pagada según el importe acumulado.

## 9. Garantías

Solo una reparación completada puede recibir garantía.

Complete fecha de inicio, vencimiento y condiciones. La duración debe ser positiva y la garantía se marca activa o vencida según la fecha actual.

## 10. Seguimientos

La página muestra cambios de estado cronológicos. Técnicos tienen alcance limitado según su asignación y usuario.

## 11. Reportes

Entre a **Reportes** y elija una tarjeta. Los informes tienen filtros de fecha cuando corresponde, resumen, tabla responsiva, impresión y exportación CSV.

Los informes 7, 9, 10 y 15 están reservados para Administrador. El Recepcionista puede consultar los demás reportes operativos habilitados.

## 12. Roles

### Administrador

Acceso completo a módulos, finanzas y reportes.

### Recepcionista

Gestión de clientes, equipos, asignación operativa, facturación, pagos, garantías y reportes operativos.

### Técnico

Consulta y actualización únicamente de órdenes asignadas al usuario autenticado.
