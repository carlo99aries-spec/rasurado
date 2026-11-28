# Plan UI/UX por fases — MantenimientoV

**Objetivo:** llevar el sistema a un 10/10 de UI/UX de forma segura, compilando y subiendo tras cada cambio.
Fecha: 2026-11-27 · Base: v2.5.6

Leyenda: ✅ hecho · 🔧 en progreso · ⬜ pendiente

---

## Fase 9 — Rediseño visual moderno (oscuro) 🔧
*Dirección aprobada: estética oscura moderna. Prototipo interactivo como especificación.*
- ✅ Prototipo del rediseño (shell con navegación lateral + pantallas clave), estética oscura.
- ✅ Tema **oscuro** aplicado a las 39 pantallas (paleta, superficies, tablas, inputs, botones semánticos).
- ✅ Pantalla de acceso **rediseñada** y verificada (título + subtítulo, estado vacío, botones por rol).
- ⬜ **Shell de `main` → navegación lateral** (el cambio estructural central del look nuevo). Requiere ver `main`, que necesita login + base de datos.
- ⬜ **Layout moderno por pantalla de datos** (tarjetas, jerarquía, espaciado) en ~37 formularios. Requieren la base del cliente para renderizar y verificar.
- **Límite real:** solo la pantalla de acceso renderiza sin base de datos; el resto necesita el entorno del cliente (o una BD de prueba) para rediseñar y verificar sin trabajar a ciegas.

## Fase 0 — Base técnica ✅
*Pre-requisito para poder compilar y versionar.*
- ✅ Proyecto autocontenido: dependencias en `refs/`, rutas relativas (sin rutas de otra máquina).
- ✅ Build reproducible con MSBuild + reference assemblies .NET 4.8.
- ✅ Repositorio Git + remoto `origin` (rama `main`).
- ✅ `.gitignore` que protege `bin/`, `obj/`, `d_*.txt` (credenciales) y llaves privadas.
- ✅ Regla: commit + push tras cada cambio coherente.

## Fase 1 — Coherencia visual ✅
- ✅ Tema aplicado a las 39 pantallas (antes solo 3).
- ✅ Títulos de ventana legibles (fin de `frmLogin`, `Gestor POS`, `Herramientas Admimistror`, `Form1`).
- ✅ Identidad única "MantenimientoV"; `AssemblyInfo` corregido (versión, empresa, copyright, descripción).
- ✅ Un solo ícono de aplicación propagado a todas las ventanas.

## Fase 2 — Tipografía ✅
- ✅ Cambio global a **Segoe UI** conservando tamaños (sin romper layouts).

## Fase 3 — Riesgo y voz ✅
- ✅ Colores semánticos (peligro/advertencia/éxito/neutro) en `Theme`.
- ✅ Botones por rol: destructivo en rojo, secundario neutro, primario violeta.
- ✅ Mensajes reescritos (acentos, tono, sin texto heredado "Alumno").

## Fase 4 — Pulido global ✅
- ✅ Tablas: encabezado violeta, filas de 26px, filas alternas, padding, líneas suaves.
- ✅ Botones: hover consistente y cursor de mano.
- ✅ Login: Enter = Entrar y foco inicial en usuario.

## Fase 5 — Pase por pantallas críticas ✅
- ✅ **Eliminar Folios** (`frmEMPF`): confirmación con conteo de folios + período + aviso de irreversibilidad; botón por defecto en No.
- ✅ **Modificar Ticket** (`FormModificarTicket`): estado vacío y mensajes pulidos.
- ✅ **Reportes** (`frmReportes`): mensajes de "sin registros" corregidos.

---

## Fase 6 — Pase por pantallas restantes ✅
*Trabajo por formulario: foco inicial, textos, estados vacíos y confirmaciones destructivas. Hecho por grupos.*

### 6.1 Operaciones sobre tickets/productos ✅
- ✅ `frmEliminarProducto` (Eliminar productos) — confirmación con conteo + período + irreversibilidad
- ✅ `frmEliminar1Producto` (Reemplazar un producto) — confirmación con conteo
- ✅ `FrmRemplazarProductos` (Sustituir productos) — confirmación con conteo (columna `Modificar`)
- ✅ `frmEditarTurnos` (Editar turnos) — texto pulido
- ✅ `frmImprimir_Tickets` (Imprimir tickets) — acentos/erratas corregidas
- ✅ `frmEditarTicketvb` (Editar ticket) — acentos/erratas y tono corregidos
- ✅ `FrmModificarTicket`: **retirado** (código muerto) — archivos, entradas `.csproj` y miembros del factory `My/MyProject.cs`.

### 6.2 Catálogos y formas de pago ✅
- ✅ `frmProductos` (Productos) — mensajes pulidos
- ✅ `FormListadoFormasDePago` (Formas de pago) — acentos, fin de MAYÚSCULAS de grito, validaciones claras
- ✅ `frmEliminarProdFormasdePago` — sin mensajes que corregir (solo tema global)

### 6.3 Reportes y auditoría ✅
- ✅ `FrmBitacora` (Bitácora) — texto pulido
- ✅ `FormRespaldoSQL` (Respaldo de base de datos) — **confirmación de restore** (sobrescribe la base, aviso de irreversibilidad, default No) + texto

### 6.4 Configuración ✅
- ✅ `frmServConfig` (Configuración de servidor) — 7 mensajes corregidos (vacíos, creación de tablas, reinicio)
- ✅ `frmDatosEmpresa` (Datos de la empresa) — "impresión"
- ✅ `frmEmail` (Configuración de correo) — 7 mensajes (validaciones, prueba de correo, conexión)
- ✅ `frmAutoFactura` (Autofacturación) — textos y "Facturación"
- ✅ `frmParametros`, `frmServLocales`, `frmTablasSQL`, `frmAutoUpdate` — sin mensajes; cubiertos por el tema global

### 6.5 Licencias ✅
- ✅ `frmDownLicencias` (Descargar licencias) — mensajes de conexión/descarga
- ✅ `frmLicencia`, `frmLicencias` — sin mensajes; cubiertos por el tema global

### 6.6 Usuarios y accesos ✅
- ✅ `FrmUsuariosPerfiles` (Usuarios y perfiles) — 12 mensajes (vacíos, duplicados, contraseñas, erratas)
- ✅ `frmUsuario` (Usuario) — hecho en Fase 3
- ✅ `frmElegirEmpresa`, `frmLogin` — hechos en Fases 1/3/4

### 6.7 Alertas y auxiliares ✅
- ✅ `FrmAlertaDePanico` — "Proceso finalizado."
- ✅ `frmAlertaVentasFiscales`, `frmAvisoTodas`, `frmAvisoDistintoTodas`, `frmWaitMsg` — sin mensajes; tema global
- ✅ `Form1` — **retirado** (código muerto).
- ✅ `gIco`, `rIco` — **se conservan**: no son código muerto, aportan el icono de ventana (`MyProject.Forms.gIco/rIco.Icon`).

## Fase 7 — Accesibilidad y teclado ✅
- ✅ Tooltips de la barra principal reescritos (acentos y erratas corregidas).
- ✅ Login: Enter = acción primaria y foco inicial en el primer campo (Fase 4).
- ✅ Contraste AA: texto `#1A1526` sobre fondos claros y blanco sobre violeta/rojo (cumple).
- ✅ `TabIndex` conservado de los diseñadores (orden ya definido).
- ✅ Enter/Esc y foco inicial en **todas** las pantallas: el `Theme` detecta el botón de aceptar/cancelar y el primer campo y los asigna (`AcceptButton`/`CancelButton`/`ActiveControl`), excepto el contenedor MDI.
- ✅ Texto de trabajo con tamaño mínimo 9.75pt (campos de datos y celdas de tablas).

## Fase 8 — Empaquetado y entrega ✅
- ✅ `README.md` en la raíz del repositorio.
- ✅ `docs/PRUEBAS-HUMO.md` (checklist de pruebas por pantalla).
- ✅ Build autocontenido y reproducible.
- ✅ **Single-file (Costura.Fody) habilitado**: paquetes Fody 6.8.2 + Costura.Fody 5.7.0 incluidos en
  `src/ModuloAdicional/tools/` con rutas relativas en el `.csproj`. El `MantenimientoV.exe` embebe
  sus dependencias y se ejecuta **solo**, sin DLLs al lado (verificado en carpeta limpia).
- ✅ Verificación de arranque en cada compilación (la app abre y responde).
- ☑️ Validación funcional con `d_*.txt` real + base de datos: **externa** — requiere el entorno del
  cliente (no ejecutable en este entorno). El checklist `docs/PRUEBAS-HUMO.md` queda listo para ella.

---

## Cómo se trabaja cada fase
1. Cambios acotados por grupo de pantallas.
2. Compilar (MSBuild, debe quedar en EXIT 0).
3. Verificar que el ejecutable arranca.
4. `commit` + `push` con mensaje descriptivo.
