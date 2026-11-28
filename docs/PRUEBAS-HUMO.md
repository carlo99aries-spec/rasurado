# Pruebas de humo por pantalla — MantenimientoV

Checklist mínimo para validar una compilación antes de entregar. Requiere un `d_*.txt`
válido y acceso al SQL Server del cliente. Marcar cada ítem: abrir → operar → cancelar → cerrar.

## Arranque y acceso
- [ ] La app abre con título **MantenimientoV** (no "Gestor POS").
- [ ] "Seleccionar empresa" lista los `d_*.txt`.
- [ ] Login: **Enter** entra; foco inicial en el campo usuario; credenciales inválidas muestran mensaje claro.
- [ ] El menú principal se ve con el tema (violeta/blanco), tooltips al pasar el mouse.

## Operaciones sobre tickets
- [ ] **Modificar ticket**: periodo con datos lista tickets; sin datos muestra aviso claro.
- [ ] **Editar turnos**: carga turnos; guarda con mensaje de éxito.
- [ ] **Eliminar folios**: la confirmación indica **cuántos folios** y el período, y advierte que es irreversible; el botón por defecto es **No**.
- [ ] **Eliminar productos** / **Reemplazar 1 producto** / **Sustituir productos**: confirmación con conteo antes de aplicar.
- [ ] **Imprimir tickets**: reimprime; sin datos muestra aviso.

## Reportes y auditoría
- [ ] **Reportes**: genera; sin registros muestra aviso; exporta.
- [ ] **Bitácora**: muestra operaciones.
- [ ] **Respaldo**: backup genera archivo; **restaurar** pide confirmación que advierte que sobrescribe la base.

## Configuración
- [ ] **Parámetros**, **Configuración de servidor**, **Correo**, **Usuarios y perfiles**: abren con el tema, validaciones con mensajes claros y acentuados.
- [ ] **Licencias**: pegar código válido lo acepta; mes revocado lo rechaza.

## Salida
- [ ] "Salir" cierra de inmediato, sin cuadros de error; la limpieza corre en segundo plano.

## Visual (transversal)
- [ ] Todas las pantallas usan Segoe UI y la paleta de marca (sin gris del sistema).
- [ ] Ningún título de ventana muestra nombres internos (`frmX`, `Form1`).
- [ ] Acciones destructivas en rojo; botones primarios en violeta.
