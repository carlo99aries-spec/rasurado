# Arquitectura — MantenimientoV

## 1. Vista general

```
┌──────────────────────────┐        ┌──────────────────────────┐
│  MantenimientoV (WinForms)│        │  Panel de licencias (web) │
│  .NET Framework 4.8       │        │  Flask + Gunicorn         │
│  Windows del cliente      │        │  VPS Linux + MySQL        │
└────────────┬─────────────┘        └────────────┬─────────────┘
             │ HTTPS (API firmada)                 │
             └──────────────► API /api/validar ◄──┘
                                 │
                    RSA-SHA256 + certificado fijado
                                 │
             ┌───────────────────┴───────────────────┐
             │  SQL Server (SoftRestaurant 12)       │
             │  Base operativa del cliente           │
             └───────────────────────────────────────┘
```

## 2. Componentes

### 2.1 Módulo de escritorio (`src/ModuloAdicional`)

- **Tecnología:** C# / WinForms, .NET Framework 4.8.
- **Entrada:** `MantenimientoV.exe` + `d_XXXXX.txt`.
- **Acceso a datos:** SQL Server mediante `System.Data.SqlClient` (clases `SqlQuery`, `SqlQuery_Conn`, `Conn_Local`).
- **Pantallas:** `main` (contenedor), `frmElegirEmpresa`, `frmLogin`, `FormModificarTicket`, `frmEditarTurnos`, `frmEMPF` (Eliminar Folios), `frmEliminarProducto`, `frmEliminar1Producto`, `FrmRemplazarProductos`, `frmImprimir_Tickets`, `frmReportes`, `FrmBitacora`, `frmLicencia`, `frmLicencias`, `frmParametros`, `frmServConfig`, etc.

### 2.2 Panel de licencias (`src/PanelLicencias`)

- **Tecnología:** Python 3 + Flask + Gunicorn, MySQL (`modlic_priv`).
- **Funciones:** alta de clientes, emisión/revocación de meses, usuarios web, API de validación.
- **Generación de licencia:** AES-CBC con clave derivada de `empresa + servidor + idInstalacion`.
- **API:** `POST /api/validar` con firma RSA-SHA256; validación por códigos y/o por meses.

### 2.3 Base operativa (SoftRestaurant 12)

- SQL Server del cliente (por ejemplo `PCCARLOS\SOFTRESTAURANT`).
- Base operativa (por ejemplo `taqueria_hipodromo`).
- Base del módulo (por ejemplo `AConfig`) para configuración y licencias locales.

## 3. Flujos principales

### 3.1 Arranque

1. `frmElegirEmpresa` lista los archivos `d_*.txt`.
2. Al seleccionar empresa, `main_Load`:
   - Lee y descifra el archivo de configuración (2 líneas).
   - Línea 1 → conexión a la base del **módulo** (`Conn_Local.strFile_conn`).
   - Línea 2 → conexión a **SoftRestaurant** (`Tools.strFile`).
   - Inicializa variables clave: `Tools.strCte` (empresa), `Tools.strServ` (servidor), `Tools.strId` (ID de instalación desde `H.t`), `Tools.id_Empresa` (desde `empresas`).
   - Muestra `frmLogin` (login siempre accesible).
3. Tras el login, el menú principal queda disponible.

### 3.2 Validación de licencia

- **Local (offline):** `Tools.ValidaLicencia()` descifra el código con `empresa + servidor + idInstalacion` (Rfc2898DeriveBytes / AES). Sirve para aceptar el código en la pantalla de Licencias.
- **En línea (por mes):** `LicenciaOnline` consulta `POST /api/validar` con los códigos locales (tabla `G`) y/o los meses de la operación. La respuesta se firma con RSA; el módulo verifica firma, nonce, timestamp y certificado fijado (pinning).
- **Aplicación:** las pantallas destructivas validan el mes antes de ejecutar (Eliminar Folios, Editar Turnos, Modificar Ticket, Eliminar/Reemplazar/Sustituir Productos).

### 3.3 Operaciones sobre tickets

Ejemplo (Modificar Ticket):
1. Filtra turnos por rango de fechas/horas y `idempresa`.
2. Carga tickets en la grilla.
3. Al aplicar, actualiza `cheques` / `cheqdet` / `chequespagos` en transacción.
4. Registra el evento en bitácora y envía correo si está configurado.

## 4. Variables y estados clave (Tools)

| Variable | Origen | Uso |
|---|---|---|
| `strCte` | Línea 1 del config (parte antes de `;#####;`) | Empresa / licencias |
| `strServ` | Servidor de la línea 2 (antes de `\`) | Clave de licencia |
| `strId` | `H.t` (ID de instalación) | Clave de licencia / API |
| `id_Empresa` | `empresas.idempresa` | Filtros de tickets |
| `strConexionServerLocal` | Línea 2 del config | Conexión a SoftRestaurant |
| `Conn_Local.strConexionServerLocal_Local_Modulo_DBO` | Línea 1 del config | Conexión al módulo (AConfig) |

## 5. Manejo de errores y tiempos

- `CommandTimeout` de SQL: **30 s** (antes 30,000 s, un error).
- `SqlQuery.execQuery` / `SqlQuery_Conn.execQuery_conn`: si la cadena de conexión está vacía, **regresan sin abrir conexión**.
- Los errores SQL ya **no muestran MessageBox modal**; se registran en `trace.log`.
- El botón **Salir** ejecuta su limpieza en **segundo plano** para no bloquear la UI.

## 6. Despliegue

- **Módulo:** copiar el `.exe` y el `d_*.txt` a la carpeta del cliente. Requiere acceso SQL a SoftRestaurant.
- **Panel:** servicio `licencias-web` (Gunicorn + certificado) en el VPS; base MySQL `modlic_priv`.
- **API:** HTTPS en el puerto configurado; certificado autofirmado o dominio con certificado válido.
