# Prueba funcional de RepairFlow.Web

Este documento define una lista de verificación manual. No afirma resultados automáticos ni pruebas ya ejecutadas salvo los casos que el usuario confirme posteriormente.

## 1. Preparación

- [ ] SQL Server LocalDB iniciado.
- [ ] Migraciones aplicadas.
- [ ] Secretos de las tres cuentas configurados.
- [ ] Entorno Development activo.
- [ ] Aplicación cargada sin errores.

## 2. Autenticación

- [ ] La página de login usa el diseño dividido RepairFlow.
- [ ] El campo correo valida formato y obligatoriedad.
- [ ] El campo contraseña valida obligatoriedad.
- [ ] El botón muestra u oculta la contraseña.
- [ ] Recordarme conserva la sesión según Identity.
- [ ] Credenciales inválidas muestran mensaje español.
- [ ] Cuenta bloqueada muestra el mensaje correspondiente.
- [ ] El logout funciona y devuelve el usuario al login.
- [ ] Usuarios anónimos no acceden a módulos protegidos.

## 3. Dashboard

- [ ] Administrador visualiza KPIs operativos y financieros.
- [ ] Recepcionista visualiza indicadores autorizados.
- [ ] Técnico visualiza solamente órdenes asignadas.
- [ ] Actividad mensual proviene de la base de datos.
- [ ] Ranking técnico, servicios y alertas son consistentes con los registros.
- [ ] No hay cifras hardcoded.

## 4. CRUD de clientes y activos

- [ ] Crear cliente con documento único.
- [ ] Rechazar documento duplicado.
- [ ] Crear, editar y consultar marcas.
- [ ] Impedir eliminación de marca con equipos.
- [ ] Crear equipo con cliente y marca válidos.
- [ ] Impedir número de serie duplicado.
- [ ] Crear técnico asociado a usuario Identity.
- [ ] Desactivar registros con historial.

## 5. Catálogo e inventario

- [ ] Crear y editar servicios.
- [ ] Crear y editar materiales.
- [ ] Validar stock negativo.
- [ ] Mostrar alerta de stock mínimo.
- [ ] Impedir desactivación o eliminación incorrecta de catálogo usado históricamente.

## 6. Órdenes de trabajo

- [ ] Crear orden genera número único.
- [ ] Seleccionar equipo, técnico y prioridad.
- [ ] Guardar problema, diagnóstico y observaciones.
- [ ] Validar transición de estados permitida.
- [ ] Rechazar transición inválida.
- [ ] Confirmar creación de Seguimiento por cambio.
- [ ] Impedir acceso directo de Técnico a orden no asignada.
- [ ] Agregar servicio histórico antes de facturar.
- [ ] Eliminar servicio antes de facturar.
- [ ] Agregar material con stock suficiente.
- [ ] Rechazar material sin stock.
- [ ] Revertir stock al eliminar detalle material antes de facturar.
- [ ] Impedir modificación de orden cerrada, entregada o cancelada.

## 7. Facturación

- [ ] Generar factura solo para estados elegibles.
- [ ] Impedir factura duplicada.
- [ ] Verificar subtotal desde detalle histórico.
- [ ] Verificar descuento.
- [ ] Verificar IVA predeterminado 19%.
- [ ] Verificar total y saldo.
- [ ] Impedir factura sin detalles facturables.
- [ ] Verificar vista de impresión.

## 8. Pagos

- [ ] Rechazar pago negativo o cero.
- [ ] Rechazar pago superior al saldo.
- [ ] Estado PagadaParcialmente después de abono.
- [ ] Estado Pagada después de completar el total.
- [ ] Impedir pagos sobre factura anulada.
- [ ] Validar métodos de pago existentes.

## 9. Garantías

- [ ] Impedir garantía en reparación no completada.
- [ ] Validar vencimiento posterior al inicio.
- [ ] Impedir garantías duplicadas.
- [ ] Marcar garantías vencidas por fecha real.
- [ ] Permitir la anulación.

## 10. Reportes

Realizar una comprobación individual de los 15 reportes:

- [ ] 01 Órdenes abiertas.
- [ ] 02 Órdenes cerradas.
- [ ] 03 Órdenes por técnico.
- [ ] 04 Tiempo promedio de reparación.
- [ ] 05 Equipos reparados.
- [ ] 06 Servicios más frecuentes.
- [ ] 07 Facturación mensual.
- [ ] 08 Clientes recurrentes.
- [ ] 09 Eficiencia por técnico.
- [ ] 10 Costos de reparación.
- [ ] 11 Órdenes en proceso.
- [ ] 12 Materiales utilizados.
- [ ] 13 Garantías activas.
- [ ] 14 Equipos por marca.
- [ ] 15 Productividad mensual.

Para cada reporte:

- [ ] Verificar filtros de fecha.
- [ ] Verificar estado vacío.
- [ ] Verificar tabla responsiva.
- [ ] Verificar impresión.
- [ ] Verificar CSV UTF-8.
- [ ] Verificar nombres de columnas en español.
- [ ] Verificar autorización del reporte.

## 11. Permisos por rol

- [ ] Administrador accede a todos los módulos y reportes financieros.
- [ ] Recepcionista accede a operaciones autorizadas y reportes operativos.
- [ ] Recepcionista no accede a reportes financieros reservados.
- [ ] Técnico no accede a clientes y finanzas no autorizados.
- [ ] Técnico no accede por URL a otras órdenes.
- [ ] Un usuario sin rol no accede a módulos protegidos.

## 12. Registro de evidencias

Para una entrega académica, registrar por caso:

- Fecha de prueba.
- Cuenta usada.
- Resultado esperado.
- Resultado obtenido.
- Evidencia o captura.
- Observaciones.
