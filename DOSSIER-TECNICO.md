# DOSSIER TÉCNICO — MantenimientoV v2.5.6

**Documento para análisis y reparación por otra IA / programador Senior.**
Fecha: 2026-11-27 · Versión del binario: 2.5.6 · Plataforma: Windows x64, .NET Framework 4.8

---

## 1. Resumen ejecutivo

**MantenimientoV** es un módulo de escritorio (WinForms, C#) que administra la operación de **SoftRestaurant 12** (SQL Server) sin usar el POS: consulta y modifica tickets, edita turnos, elimina folios, elimina/reemplaza/sustituye productos, reimprime tickets, genera reportes, mantiene bitácora y respaldos.

Se integra con un **panel web de licencias** (Flask + MySQL) y una **API HTTPS firmada** que valida el derecho a operar **mes por mes**. El login siempre se permite; las operaciones destructivas se bloquean si el mes no está activo en el panel.

El código proviene de **decompilación** (nombres `text`, `flag3`, métodos de miles de líneas), por lo que el objetivo de una reparación debe ser: **estabilizar, parametrizar SQL, separar capas y cubrir con pruebas**, sin romper las inicializaciones críticas del arranque.

---

## 2. Stack y arquitectura

| Capa | Tecnología |
|---|---|
| UI | WinForms (C#), .NET Framework 4.8 |
| Datos | SQL Server (System.Data.SqlClient), bases `taqueria_hipodromo` (operativa) y `AConfig` (módulo) |
| Licencias | Panel Flask + Gunicorn + MySQL (`modlic_priv`), API `/api/validar` |
| Seguridad licencias | AES-256-CBC + PBKDF2-SHA1 (código) y RSA-SHA256 (respuesta API) |
| Empaquetado | Un solo `MantenimientoV.exe` + `d_XXXXX.txt` (2 líneas cifradas) |

### 2.1 Componentes

1. **Módulo Windows** (`src/ModuloAdicional`): operaciones sobre la base del cliente.
2. **Panel web** (`src/PanelLicencias/app.py`): clientes, emisiones/revocaciones, API.
3. **API firmada**: valida códigos y meses; respuesta con `payload` + `firma`.

---

## 3. Estructura del repositorio

```
src/ModuloAdicional/          Proyecto C# (113 .cs + .Designer.cs + .resx + .csproj)
src/PanelLicencias/           app.py, lic_public.pem, licencias-web.service.txt
bin/MantenimientoV_v2.5.6.exe
docs/                         Documentación (este dossier incluido)
LEEME-PRIMERO.txt
```

Archivos clave del módulo (sin diseñadores):

- Núcleo: `main.cs`, `Tools.cs`, `Conn_Local.cs`, `SqlQuery.cs`, `SqlQuery_Conn.cs`, `LicenciaOnline.cs`, `Theme.cs`.
- Acceso: `frmElegirEmpresa.cs`, `frmLogin.cs`.
- Tickets: `FormModificarTicket.cs`, `FrmModificarTicket.cs`, `frmEditarTicketvb.cs`, `frmEditarTurnos.cs`, `frmEMPF.cs`, `frmEliminarProducto.cs`, `frmEliminar1Producto.cs`, `FrmRemplazarProductos.cs`, `frmImprimir_Tickets.cs`.
- Catálogos: `frmProductos.cs`, `FormListadoFormasDePago.cs`, `frmEliminarProdFormasdePago.cs`.
- Reportes: `frmReportes.cs`, `FrmBitacora.cs`, `FormRespaldoSQL.cs`.
- Configuración: `frmParametros.cs`, `frmServConfig.cs`, `frmServLocales.cs`, `frmTablasSQL.cs`, `frmDatosEmpresa.cs`.
- Licencias: `frmLicencia.cs`, `frmLicencias.cs`, `frmDownLicencias.cs`, `LicenciaOnline.cs`.
- Usuarios: `frmUsuario.cs`, `FrmUsuariosPerfiles.cs`.
- Comunicación: `frmEmail.cs`, `frmAutoFactura.cs`, `frmAutoUpdate.cs`.
- Alertas: `FrmAlertaDePanico.cs`, `frmAlertaVentasFiscales.cs`, `frmAvisoDistintoTodas.cs`, `frmAvisoTodas.cs`.
- Utilidades: `RawPrinterHelper.cs`, `OrdenaComoYoQuiero.cs`, `RowComparer.cs`, `aletras.cs`, `DBApiJC.cs`, `Customers.cs`, `Form1.cs`, `frmWaitMsg.cs`, `gIco.cs`, `rIco.cs`.

---

## 4. Especificación por módulo

### 4.1 `main.cs` — contenedor principal y arranque

**Responsabilidad:** formulario MDI principal; lee la configuración, inicializa variables globales, muestra el login y abre las pantallas.

**Flujo de `main_Load` (crítico):**
1. Lee el archivo `Tools.ArchivoEjecutar` (config `d_*.txt`).
2. Descifra **línea 1** → `Conn_Local.strFile_conn` (conexión a la base del módulo).
3. Descifra **línea 2** → `Tools.strFile` (conexión a SoftRestaurant).
4. `Tools.strConexionServerLocal = Tools.strFile`.
5. Inicializa: `Tools.strCte` (empresa), `Tools.strServ` (servidor antes de `\`), `Tools.strId` (desde `H.t`), `Tools.id_Empresa` (desde `empresas`).
6. Muestra `frmLogin` (modal). El login siempre se permite.
7. Tras el login: oculta paneles de configuración y muestra el menú.

**Riesgo/regla:** estas cuatro inicializaciones estaban dentro del bloque de esquema eliminado; **no deben volver a quedar implícitas**. Si se toca el arranque, verificar en `trace.log`: `strServ`, `strId`, `idEmpresa`.

**Métodos relevantes:** `main_Load`, `AbrirFormEnPanel`, `btnSalir_Click`, `BtnModificar1Ticket_Click_1`, `BtnServerConfig_Click`, `OrdenarMenuSuperior`, `ConnValue` (parser de cadena).

### 4.2 `Tools.cs` — utilidades y estado global

**Responsabilidad:** estado compartido y utilidades (cifrado, licencias, fechas, conexión).

**Campos clave:** `strCte`, `strServ`, `strId`, `id_Empresa`, `strFile`, `strConexionServerLocal`, `licencia`, `licenciaDec`, `strFormatoFechaLargo`, `ArchivoEjecutar`.

**Métodos clave:**
- `ValidaLicencia()`: descifra `licencia` con `strCte + strServ + strId`.
- `Decrypt/GetAlgorithm`: Rfc2898DeriveBytes (PBKDF2-SHA1, 1000) + AES-256-CBC; salt = `"vault-core-9174 ops key" + strCte+strServ+strId`.
- `ConexionLocal()`: prueba conexión a SR.
- `Encriptar/Desencriptar`: campos internos (config, tablas H/G).

**Riesgo:** la clave de licencia depende de tres valores exactos; un espacio/mayúscula rompe el descifrado.

### 4.3 `Conn_Local.cs` — conexión al módulo

**Responsabilidad:** resuelve y prueba la conexión a la base del módulo (`AConfig`), expone `strFile_conn` y `strConexionServerLocal_Local_Modulo_DBO`, y `id_Empresa_conn`.

**Riesgo:** el `Substring` de extracción de la línea 1 (delimitadores `;#####;` / `;######;`) es frágil; tolerar variantes.

### 4.4 `SqlQuery.cs` / `SqlQuery_Conn.cs` — acceso a datos

**Responsabilidad:** ejecutar consultas contra SR (`SqlQuery`) y contra el módulo (`SqlQuery_Conn`).

**Métodos:** `execQuery`, `execQuery_conn`, `execReader`, `execReader_conn`.

**Comportamiento actual:**
- `CommandTimeout = 30` s (antes 30000).
- Si la cadena de conexión está vacía → `execQuery`/`execQuery_conn` regresan `0` sin abrir conexión.
- Los errores SQL ya **no muestran MessageBox**; se registran en `trace.log` (`SQL EX ...`).

**Riesgo alto:** concatenación de SQL en todos los llamadores (inyección). Reparación recomendada: parametrizar y devolver errores tipados.

### 4.5 `LicenciaOnline.cs` — validación en línea

**Responsabilidad:** `POST /api/validar` con códigos/meses/nonce/ts; verifica firma RSA, pinning, nonce, timestamp; caché 72 h.

**Métodos:** `Validar(...)`, `MesActivo(anio, mes)`, `MesNombre(mes)`, manejo de caché.

**Riesgo:** el nonce no se persiste en servidor; el pinning usa hash de certificado (rotación manual).

### 4.6 `frmElegirEmpresa.cs` — selección de empresa

**Responsabilidad:** lista `d_*.txt`, descifra la primera línea para mostrar empresa y valida el separador `;#####;`.

**Riesgo:** si la configuración es inválida, muestra aviso y agrega la fila como “(empresa sin configurar)”.

### 4.7 `frmLogin.cs` — autenticación

**Responsabilidad:** usuario/contraseña contra tablas `D` (usuarios) y `E` (perfiles); establece `Tools`/permisos; cierra `frmElegirEmpresa`.

**Flujo:** `LOGIN_Load` consulta `SELECT * FROM D`; `Button1_Click` valida credenciales cifradas, carga perfil y abre el menú.

**Riesgo:** contraseñas cifradas con esquema propietario; no hay bloqueo por intentos en el módulo (solo en el panel web).

### 4.8 Operaciones sobre tickets

| Archivo | Función | Tablas | Riesgo |
|---|---|---|---|
| `FormModificarTicket.cs` | Modificar tickets por periodo | `cheques`, `cheqdet`, `chequespagos` | SQL concatenado; filtros por `idempresa`/`idturno`; validación por mes |
| `FrmModificarTicket.cs` | Variante/versión del modificador | idem | Duplicidad de lógica |
| `frmEditarTicketvb.cs` | Edición de ticket individual | idem | Mensajes “No existe el ticket…” |
| `frmEditarTurnos.cs` | Editar efectivo/importes de turno | `turnos`, `turnosf` | Actualización directa; validación por mes |
| `frmEMPF.cs` | Eliminar folios y refoliar | `cheques`, `cheqdet`, `chequespagos` | Operación más destructiva; filtros por serie/turno; correo |
| `frmEliminarProducto.cs` | Eliminar productos de tickets | `cheqdet`, `cheques` | Recalculo de totales |
| `frmEliminar1Producto.cs` | Reemplazar un producto | `cheqdet`, `cheques` | Igual |
| `FrmRemplazarProductos.cs` | Sustitución masiva | `cheqdet`, `cheques` | Igual |
| `frmImprimir_Tickets.cs` | Reimprimir tickets | solo lectura | Impresión RawPrinterHelper |
| `frmProductos.cs` | Catálogo de productos | `productos` | Mantenimiento |
| `FormListadoFormasDePago.cs` | Listado de formas de pago | `formasdepago` | Lectura |
| `frmEliminarProdFormasdePago.cs` | Filtro por forma de pago | `formasdepago` | Lectura |

**Regla de licencia:** las operaciones destructivas validan el mes con `LicenciaOnline.MesActivo(anio, mes)` antes de ejecutar; si falla, muestran aviso y no ejecutan.

### 4.9 Reportes, bitácora y respaldos

- `frmReportes.cs`: ventas por día/formas de pago/turnos; exportación.
- `FrmBitacora.cs`: auditoría de operaciones por usuario.
- `FormRespaldoSQL.cs`: `BACKUP DATABASE` / `RESTORE DATABASE`; selección de base.

**Riesgo:** respaldos/restauraciones requieren permisos elevados; validar rutas y nombres lógicos.

### 4.10 Configuración

- `frmParametros.cs`: opciones (almacenamiento, bitácora, inventarios) y **mapeo de formas de pago** (`H.o/p/q/r` = efectivo/tarjeta/vales/otros; `H.i..m` para procesos).
- `frmServConfig.cs`: conexión SQL, pruebas, creación de base del módulo.
- `frmServLocales.cs`: detección de servidores/instancias locales.
- `frmTablasSQL.cs`: configuración de tablas/campos.
- `frmDatosEmpresa.cs`: datos de la empresa.

**Regla de negocio:** el módulo agrupa pagos por `formasdepago.tipo` (1 efectivo, 2 tarjeta, 3 vales, 4 otros). Varias tarjetas con `tipo=2` se incluyen automáticamente; el combo único de “Tarjeta” no es el filtro.

### 4.11 Licencias

- `frmLicencia.cs`: pegar códigos (uno por línea), validar (`Tools.ValidaLicencia`), guardar en `G` (a=código, b=año cifrado, c=mes cifrado).
- `frmLicencias.cs`: lista/refresca licencias; descifra con `strCte + strServ + strId`.
- `frmDownLicencias.cs`: descarga/gestión de licencias (si aplica).
- `LicenciaOnline.cs`: validación por mes y caché.

**Riesgo:** si `strServ`/`strId` no coinciden con el panel, el código dice “Oops, la licencia no es válida”.

### 4.12 Usuarios y comunicación

- `frmUsuario.cs`, `FrmUsuariosPerfiles.cs`: alta/edición de usuarios y perfiles.
- `frmEmail.cs`: configuración SMTP y envío.
- `frmAutoFactura.cs`: automatización de facturación.
- `frmAutoUpdate.cs`: actualización del módulo.

### 4.13 Alertas y utilidades

- `FrmAlertaDePanico.cs`, `frmAlertaVentasFiscales.cs`, `frmAvisoDistintoTodas.cs`, `frmAvisoTodas.cs`: avisos operativos.
- `RawPrinterHelper.cs`: impresión RAW (tickets).
- `OrdenaComoYoQuiero.cs`, `RowComparer.cs`, `aletras.cs`: ordenamiento/utilidades de UI.
- `DBApiJC.cs`, `Customers.cs`: integraciones/consultas auxiliares.
- `Form1.cs`, `frmWaitMsg.cs`: pantallas auxiliares.

---

## 5. Flujos críticos

### 5.1 Arranque (v2.5.6)

```
frmElegirEmpresa → main_Load
  ├─ leer d_*.txt (2 líneas cifradas)
  ├─ línea 1 → Conn_Local (AConfig)
  ├─ línea 2 → Tools.strFile (SR)
  ├─ strCte/strServ/strId/id_Empresa
  ├─ login (siempre)
  └─ menú
```

### 5.2 Licencia (offline)

```
código pegado → Tools.ValidaLicencia
  → Decrypt(código, strCte+strServ+strId)
  → si OK: parsea "empresa;##;anio;###;mes;####;1"
  → guarda/actualiza G
```

### 5.3 Licencia (online, por mes)

```
operación → LicenciaOnline.Validar(codigos, meses, nonce, ts)
  → POST /api/validar (HTTPS, pinning)
  → verifica firma RSA + nonce + ts
  → activa/meses_ok
  → si no activo: bloquea operación
```

### 5.4 Salida

```
btnSalir_Click → limpieza en Task.Run (segundo plano) → cerrar formularios
```
Los `DELETE` de limpieza (`chequespagos/cheqdet/cheques` con `numcheque=0`) **no deben bloquear** la UI.

---

## 6. Modelo de datos

### 6.1 SR12 (operativa: `taqueria_hipodromo`)

- `empresas(idempresa, nombre)`.
- `turnos(idturno, apertura, cierre, efectivo, ...)`, `turnosf`.
- `cheques(folio, seriefolio, numcheque, fecha, idturno, idempresa, totales, ...)`, `chequesf`.
- `cheqdet(foliodet, idproducto, cantidad, precio, impuesto1, total, ...)`, `cheqdetf`.
- `chequespagos(folio, idformadepago, importe, propina, ...)`, `chequespagosf`.
- `formasdepago(idformadepago, descripcion, tipo)`.
- `movtoscaja(...)`.

### 6.2 Módulo (`AConfig`)

- `H` (configuración): `s`=servidor, `t`=idInstalacion, `am`=empresa, `ai`=código auxiliar, `o/p/q/r`=mapeo formas de pago, `ao`=tipo archivo.
- `G` (licencias): `a`=código, `b`=año cifrado, `c`=mes cifrado.
- `F`, `FF`, `K` (temporales/limpieza).
- `D` (usuarios), `E` (perfiles/permisos), `I`, `N`.

### 6.3 Panel (MySQL `modlic_priv`)

- `Clientes(id, nombre, empresa, servidor, idInstalacion, activo)`.
- `Emisiones(cliente, empresa, servidor, idInstalacion, anio, mes, licencia, operador, notas)`.
- `UsuariosWeb`, `Intentos`.

---

## 7. Licenciamiento (detalle)

- **Generación (panel):** `secret = empresa + servidor + idInstalacion`; `plain = "{empresa};##;{anio};###;{mes};####;1"`; AES-256-CBC + PBKDF2-SHA1 (1000), salt = `"vault-core-9174 ops key" + secret` (UTF-16LE).
- **Descifrado (módulo):** `Rfc2898DeriveBytes(secret, Unicode(prefix + strCte+strServ+strId))`; AES-256-CBC.
- **API:** `POST /api/validar` con `idinstalacion`, `empresa`, `codigos`, `meses`, `nonce`, `ts`; respuesta `payload` + `firma` RSA-SHA256; verificación de firma, nonce, timestamp (±5 min), pinning y caché 72 h.
- **Regla:** el panel es la autoridad; un mes sin fila en `Emisiones` no habilita operar.

---

## 8. Configuración, build y despliegue

- **Config:** `d_*.txt` (2 líneas cifradas). Línea 1 = módulo; línea 2 = SR. No incluir en repositorio.
- **Build:** MSBuild, .NET Framework 4.8 (o `refs\refasm-net48`). Ver `COMPILACION-Y-DESPLIEGUE.md`.
- **Instalación:** carpeta con exe + `d_*.txt`; permisos SQL de lectura/escritura.
- **Panel:** Gunicorn + HTTPS; MySQL `modlic_priv`; llaves RSA (privada fuera del repo).

---

## 9. Historial de cambios y regresiones (importante para no reintroducir)

| Versión | Cambio |
|---|---|
| v2.4.0 | Validación por mes en todas las operaciones; login siempre. |
| v2.4.1 | Parser seguro de cadena de conexión. |
| v2.4.2–v2.4.5 | Trazas de arranque; diagnóstico del bloqueo de esquema. |
| v2.4.6–v2.4.7 | Timeout 30000→30 s; bloqueo de esquema omitido; MessageBox SQL eliminado. |
| v2.4.8 | Bloque de esquema eliminado del arranque (causó pérdida de 4 inicializaciones). |
| v2.4.9 | Guardas de conexión vacía; Salir con try/catch. |
| v2.5.0 | Restauración de `Tools.strFile` (2.ª línea del config). |
| v2.5.2 | `Tools.strServ` + `strId` en descifrado de licencias. |
| v2.5.4 | Parser tolerante a espacios (`Server =`). |
| v2.5.5 | `Tools.strId` desde `H.t`. |
| v2.5.6 | `Tools.id_Empresa` desde `empresas`; Salir en segundo plano. |

**Regla de oro:** si se elimina o mueve el bloque de esquema, **restaurar explícitamente** `strFile`, `strServ`, `strId` e `id_Empresa`. Sin ellos: conexión vacía, licencias inválidas y “no existen tickets”.

---

## 10. Deuda técnica y guía de reparación

### P0 (crítico)
1. **Parametrizar SQL** en `SqlQuery*` y llamadores (tickets, licencias, usuarios). Evitar concatenación.
2. **Migración de esquema versionada**: reponer columnas de `cheques/cheqdet/chequespagos` (y fiscal) con script idempotente + tabla de versión.
3. **Usuario SQL dedicado** (no `sa`) con permisos mínimos.
4. **Validación de arranque**: si faltan `strServ`/`strId`/`id_Empresa`, avisar con mensaje claro (no seguir silenciosamente).

### P1
5. `async/await` en operaciones de BD; timeouts por consulta; cancelación.
6. Logging centralizado con rotación (hoy `trace.log`/`error.log` locales).
7. Pruebas de humo por pantalla (abrir, consultar, cancelar, salir).
8. Revisar duplicidad `FormModificarTicket` vs `FrmModificarTicket` vs `frmEditarTicketvb`.

### P2
9. Refactor por capas (UI/servicios/repositorios), nombres significativos.
10. Firma de código/ofuscación; pinning con rotación documentada.
11. Dominio + certificado válido para el panel; monitoreo.
12. Documentar ciclo de vida de llaves.

### Pistas de reparación por síntoma

| Síntoma | Dónde mirar |
|---|---|
| “No se ha inicializado ConnectionString” | `main_Load` (strFile), `SqlQuery.execQuery`, `btnSalir_Click` |
| “Oops la licencia no es válida” | `Tools.ValidaLicencia`, `strCte/strServ/strId`, `H.t`, panel `Clientes` |
| “No existen tickets del periodo” | `FormModificarTicket` (filtro `idempresa`), `Tools.id_Empresa` |
| App “no responde” al abrir/salir | bloque de esquema, timeouts, `btnSalir_Click` |
| Licencia válida en panel pero no en módulo | comparar `empresa+servidor+idInstalacion` exactos |

---

## 11. Pruebas recomendadas

1. Arranque con config válida → login en <2 s; `trace.log` con `strServ`, `strId`, `idEmpresa`.
2. Licencia: pegar código del mes → acepta; mes revocado → rechaza; código manipulado → rechaza.
3. Modificar Ticket: periodo con datos → lista; periodo sin datos → aviso.
4. Eliminar Folios: mes activo → ejecuta; mes revocado → bloquea.
5. Salir → cierre inmediato; sin MessageBox.
6. API: 17 casos (meses activos/revocados, códigos, cliente inactivo, firma, nonce, payload manipulado).

---

## 12. Prompt sugerido para la IA reparadora

> Analiza el proyecto `MantenimientoV` (WinForms .NET 4.8) incluido en este paquete. Objetivo: estabilizar y modernizar sin romper la operación. Prioriza: (1) parametrizar todo SQL; (2) crear migraciones versionadas para las columnas de `cheques/cheqdet/chequespagos`; (3) garantizar que `main_Load` inicialice `Tools.strFile`, `strServ`, `strId` e `id_Empresa` (hoy restaurados explícitamente); (4) mover operaciones de BD a async con timeouts; (5) añadir pruebas de humo por pantalla. No elimines el bloque de inicialización del arranque sin sustituirlo. Documenta cada cambio y conserva la compatibilidad con el panel de licencias (clave = empresa+servidor+idInstalacion; API /api/validar firmada con RSA).
