# Funcionalidad — pantalla por pantalla

## 1. Acceso y menú principal

| Pantalla | Función |
|---|---|
| `frmElegirEmpresa` | Lista los archivos `d_*.txt` (empresas/configuraciones) y permite seleccionar una. |
| `frmLogin` | Usuario y contraseña; valida contra las tablas `D` y `E` del módulo. |
| `main` | Contenedor MDI con el menú de operaciones. |

## 2. Operaciones sobre tickets

### 2.1 Modificar Ticket (`FormModificarTicket`)

- Filtra por empresa, rango de fechas/horas y serie.
- Muestra los tickets del periodo (`cheques` + `cheqdet`).
- Permite modificar importes, descuentos, propinas, formas de pago y productos.
- Al aplicar: actualiza `cheques`, `cheqdet` y `chequespagos` en transacción.
- Valida que el **mes** esté activo en el panel antes de ejecutar.

### 2.2 Editar Turnos (`frmEditarTurnos`)

- Consulta turnos por rango (`turnos`).
- Permite ajustar efectivo y otros importes del turno.
- Actualiza `turnos` / `turnosf`.
- Valida el mes contra el panel.

### 2.3 Eliminar Folios / refoliar (`frmEMPF`)

- Filtra turnos y tickets por rango.
- Elimina folios seleccionados (`cheques`, `cheqdet`, `chequespagos`) y **re numera** los consecutivos.
- Es la operación más destructiva; valida el mes contra el panel y pide confirmación.
- Registra el evento y envía correo si está configurado.

### 2.4 Eliminar Productos (`frmEliminarProducto`)

- Elimina productos de los tickets de un periodo (aleatorio o seleccionado).
- Toca `cheqdet` y recalcula totales en `cheques`.
- Valida el mes contra el panel.

### 2.5 Reemplazar 1 Producto (`frmEliminar1Producto`)

- Sustituye un producto específico por otro en los tickets del periodo.
- Actualiza `cheqdet` y totales.
- Valida el mes contra el panel.

### 2.6 Sustituir Productos (`FrmRemplazarProductos`)

- Reemplaza productos de forma masiva según reglas.
- Actualiza `cheqdet` y totales.
- Valida el mes contra el panel.

### 2.7 Imprimir / Reimprimir Tickets (`frmImprimir_Tickets`)

- Consulta tickets del periodo y los imprime/reimprime.
- Solo lectura (no bloquea por licencia).

## 3. Reportes y auditoría

| Pantalla | Función |
|---|---|
| `frmReportes` | Ventas por día, formas de pago, turnos y exportación. |
| `FrmBitacora` | Bitácora de operaciones realizadas por usuario. |
| `FormRespaldoSQL` | Respaldo y restauración de la base. |

## 4. Configuración

### 4.1 Parámetros (`frmParametros`)

Incluye, entre otros:

- Almacenamiento de ventas / bitácora / inventarios.
- **Formas de pago — Procesos por producto** (mapeo de equivalencias).
- **Formas de pago — Editar 1 Ticket**.
- **Formas de pago — Cuentas con 2 formas de pago**.

> El módulo **agrupa los pagos por el campo `tipo` de `formasdepago`**: 1 = efectivo, 2 = tarjeta, 3 = vales, 4 = otros. Por eso varias tarjetas (VISA, MC, AMEX, débito, crédito) se incluyen automáticamente si tienen `tipo = 2`. El combo único de “Tarjeta” es para procesos específicos, no para el filtro.

### 4.2 Configuración de servidor (`frmServConfig`)

- Conexión a SQL Server, pruebas de conexión, creación de la base del módulo.

### 4.3 Licencias (`frmLicencia` / `frmLicencias`)

- Pegar códigos de licencia (uno por línea).
- Valida el código (descifrado local con `empresa + servidor + idInstalacion`).
- Guarda en la tabla `G` (código, año, mes cifrados).
- Lista y refresca las licencias cargadas.

## 5. Reglas de negocio clave

1. **Login siempre permitido** (empresa + contraseña), haya o no licencias cargadas.
2. **Operar requiere mes activo en el panel**: si el mes no está emitido, la operación se bloquea con aviso.
3. **El panel es la autoridad**: revocar un mes en el panel bloquea las operaciones de ese mes en la siguiente validación.
4. **Caché offline**: la validación en línea guarda una respuesta firmada por 72 h; sin internet se usa hasta su vencimiento.
5. **Salir** no debe bloquear: la limpieza corre en segundo plano.
