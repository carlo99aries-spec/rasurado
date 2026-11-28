# Modelo de datos

## 1. Base operativa de SoftRestaurant 12 (SQL Server)

Tablas principales utilizadas por el módulo (nombres reales de SR12):

| Tabla | Uso en el módulo |
|---|---|
| `empresas` | `idempresa`, nombre; filtro base de tickets. |
| `turnos` | Turnos (apertura, cierre, efectivo, usuario). `turnosf` es la contraparte fiscal. |
| `cheques` | Tickets/cuentas: folio, serie, numcheque, fecha, totales, formas de pago, propina, `idempresa`, `idturno`. `chequesf` = fiscal. |
| `cheqdet` | Detalle de productos por ticket: folio, producto, cantidad, precio, impuestos. `cheqdetf` = fiscal. |
| `chequespagos` | Pagos por ticket (forma de pago, importe, propina). `chequespagosf` = fiscal. |
| `formasdepago` | Catálogo de formas de pago; campo `tipo` = 1 efectivo, 2 tarjeta, 3 vales, 4 otros. |
| `movtoscaja` | Movimientos de caja (pagos, propinas). |
| `productos`, `grupos`, `subgrupos` | Catálogo de productos (para reemplazos/sustituciones). |

### 1.1 Campos relevantes de `cheques`

- `folio`, `seriefolio`, `numcheque`, `fecha`, `idturno`, `idempresa`.
- Totales: `total`, `efectivo`, `tarjeta`, `vales`, `otros`, `propina`, `descuento`, `facturado`, `cancelado`.
- Campos extendidos (agregados por el módulo si faltan): `totalconpropinacargo_ec`, `mv_room`, `mv_lastname`, `subtotal_ec`, `total_ec`.

### 1.2 Campos relevantes de `cheqdet`

- `foliodet`, `idproducto`, `cantidad`, `precio`, `impuesto1`, `total`.
- Extendidos: `precio_ec`, `preciosinimpuestos_ec`, `escargoarea`, `idlistaprecio`, `tipocambio`, `impuestoimporte3`, `saledetailid`, `prodsyncidsr`, `procesado`, etc.

> **Importante:** el módulo antiguo agregaba estas columnas con un bloque de `ALTER TABLE` al arrancar. En v2.5.6 ese bloque se **omitió** porque las columnas ya existen; para instalaciones nuevas se requiere una **migración versionada** (ver `REVISION-SENIOR.md`).

## 2. Base del módulo (`AConfig`)

| Tabla | Uso |
|---|---|
| `H` | Configuración del módulo (una fila). Campos cifrados: empresa, servidor, ID de instalación (`t`), formas de pago, rutas, etc. |
| `G` | Licencias cargadas: `a` = código, `b` = año cifrado, `c` = mes cifrado. |
| `F` | Tabla temporal de trabajo (se limpia al iniciar y al salir). |
| `FF` | Tabla temporal fiscal. |
| `K` | Tabla auxiliar de limpieza. |
| `D` | Usuarios del módulo (login, contraseña cifrada, perfil, administrador). |
| `E` | Perfiles/permisos por usuario. |
| `I`, `N` | Tablas auxiliares de configuración. |

### 2.1 Campos clave de `H`

| Campo | Contenido (descifrado) | Uso |
|---|---|---|
| `s` | `PCCARLOS` | Servidor (clave de licencia) |
| `t` | `TAVKG841682` | ID de instalación (clave de licencia / API) |
| `am` | `TCS` | Empresa (clave de licencia) |
| `ai` | `HEHUW15279` | Código auxiliar de empresa |
| `o`, `p`, `q`, `r` | IDs de forma de pago | Mapeo efectivo/tarjeta/vales/otros |
| `ao` | `ARCHIVO REAL` | Tipo de archivo por defecto |

## 3. Base del panel de licencias (MySQL `modlic_priv`)

| Tabla | Uso |
|---|---|
| `Clientes` | `id`, `nombre`, `empresa`, `servidor`, `idInstalacion`, `activo`, `notas`. |
| `Emisiones` | `cliente`, `empresa`, `servidor`, `idInstalacion`, `anio`, `mes`, `licencia`, `operador`, `notas`, `creado`. Una fila por mes emitido. |
| `UsuariosWeb` | Usuarios del panel (hash PBKDF2-SHA256 + salt). |
| `Intentos` | Control de intentos de login. |

### 3.1 Regla de vigencia

Un mes está activo si existe una fila en `Emisiones` para `cliente + anio + mes`. Al desmarcar un mes en el panel, su fila se elimina y el módulo deja de poder operar ese mes.

## 4. Relaciones clave

```
Clientes (1) ──< Emisiones (N)
Clientes.idInstalacion ──► Tools.strId (módulo)
Clientes.empresa + servidor + idInstalacion ──► clave de cifrado de licencia
G.a (código) ──► Emisiones.licencia (para validación por código)
cheques.folio ──< cheqdet.foliodet
cheques.folio ──< chequespagos.folio
turnos.idturno ──< cheques.idturno
```
