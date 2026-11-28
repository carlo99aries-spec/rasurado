# Identidad del Sistema — MantenimientoV

**Documento de identidad visual, verbal y de experiencia (UI/UX).**
Derivado de una evaluación del código fuente v2.5.6 · Fecha: 2026-11-27
Ámbito: módulo de escritorio (WinForms, .NET Framework 4.8) y, por extensión, panel web de licencias.

> Este documento define **cómo se ve, cómo habla y cómo se comporta** el sistema.
> Es la fuente única de verdad para cualquier pantalla nueva o rediseño. Si algo en el
> código contradice este documento, el código es la deuda; este documento es el objetivo.

---

## 1. Diagnóstico de la identidad actual

El sistema **hoy no tiene una identidad única**. La evaluación encontró tres "marcas" conviviendo en el mismo ejecutable:

| Dónde | Nombre / aspecto que muestra |
|---|---|
| Binario y paquete (`AssemblyTitle`, docs) | `MantenimientoV` |
| Título de la ventana principal (`main`) | `Gestor POS` |
| Pantalla de herramientas | `Herramientas Admimistror` *(2 errores ortográficos)* |
| Iconos en disco | `CCorona.ico`, `neutral.ico`, `icon_neutral.png` *(sin criterio)* |
| `AssemblyVersion` | `1.0.1.0` *(el producto real es 2.5.6)* |
| `AssemblyCompany` | *(vacío)* |

**Decisión de este documento:** se adopta un nombre y una identidad únicos (sección 2) y se
corrige todo lo anterior. Nada de "neutral", "Corona", "Gestor POS" ni "Admimistror" en UI.

### 1.1 Hallazgos UI/UX que esta identidad corrige

1. **Tema aplicado solo en 3 de 39 formularios.** `Theme.Apply()` se invoca en `frmLogin`, `frmElegirEmpresa` y `main`; las otras 36 pantallas usan `SystemColors` (look gris de Windows). → Objetivo: 100% de las pantallas con el tema.
2. **20+ tamaños de fuente** (de 4.875pt a 20pt) sin escala, en `Microsoft Sans Serif`. → Objetivo: una sola familia y una escala de 6 tamaños (sección 4).
3. **Títulos de ventana con nombres internos** (`frmLogin`, `frmParametros`, `Form1`…). → Objetivo: títulos legibles para humanos (sección 6.4).
4. **Restos de plantilla ajena** ("…eliminar a este **Alumno**"). → Objetivo: vocabulario de dominio (sección 5).
5. **Acentuación inconsistente** ("invalido", "numerico", "Ocurrio"). → Objetivo: español correcto y acentuado (sección 5).
6. **Sin jerarquía de riesgo**: acciones destructivas con el mismo aspecto que las de lectura. → Objetivo: color semántico (sección 3.2).

---

## 2. Nombre y posicionamiento

- **Nombre del producto:** **MantenimientoV**
  (consistente con el binario, el paquete y la documentación; es el nombre con más presencia real).
- **Descriptor de una línea (tagline funcional):**
  *"Administración y mantenimiento de operación para SoftRestaurant."*
- **Qué es:** herramienta de escritorio para administrar tickets, turnos, folios y productos de
  un POS SoftRestaurant 12 desde fuera del punto de venta, con licenciamiento mensual.
- **Qué NO es:** no es el POS, no es un sistema escolar, no es "Gestor POS" genérico.
- **Tono de marca:** técnico, sobrio, confiable. Herramienta de administrador, no de cajero.

**Uso del nombre en UI:**
- Barra de título de la ventana principal: `MantenimientoV` (sin versión).
- Acerca de / pie: `MantenimientoV v2.5.6`.
- Nunca mostrar: `Gestor POS`, `Herramientas Admimistror`, `MantenimientoV_v2.5.6.exe`, nombres `frmXxx`.

---

## 3. Color

La paleta oficial **ya existe** en el código (`Theme.cs`) y es correcta. Este documento la
formaliza y la completa con colores semánticos que hoy faltan.

### 3.1 Paleta base (fuente: `Theme.cs`)

| Rol | Nombre | HEX | RGB | Uso |
|---|---|---|---|---|
| Acento / marca | Violeta | `#6D28D9` | 109, 40, 217 | Botones primarios, encabezados de tabla, selección, foco |
| Fondo | Lavanda muy claro | `#F6F4FB` | 246, 244, 251 | Fondo de formularios |
| Panel | Blanco | `#FFFFFF` | 255, 255, 255 | Tarjetas, paneles, campos, celdas |
| Texto | Casi negro violáceo | `#1A1526` | 26, 21, 38 | Todo el texto principal |
| Línea de rejilla | Gris lavanda | `#D8D4E6` | 216, 212, 230 | Bordes de `DataGridView` y separadores |

### 3.2 Colores semánticos (NUEVOS — agregar a `Theme.cs`)

Hoy no existen y por eso las acciones peligrosas no se distinguen. Definir:

| Rol | HEX | RGB | Uso |
|---|---|---|---|
| Peligro / destructivo | `#DC2626` | 220, 38, 38 | Botón "Eliminar Folios", "Eliminar Productos", confirmaciones destructivas |
| Advertencia | `#D97706` | 217, 119, 6 | Avisos de licencia por vencer, mes inactivo |
| Éxito | `#059669` | 5, 150, 105 | Operación aplicada, conexión OK |
| Neutro / secundario | `#E9E6F2` | 233, 230, 242 | Botones secundarios (fondo), con texto `#1A1526` |

### 3.3 Reglas de color

- **Prohibido** usar `SystemColors.*` en formularios nuevos. Reemplazar los existentes por los tokens de arriba.
- Un solo acento de marca: el violeta `#6D28D9`. No introducir azules/verdes del sistema.
- **Jerarquía por color, no solo por texto:** acción primaria = violeta; destructiva = rojo `#DC2626`; secundaria = neutro. El botón más peligroso de la pantalla nunca debe verse igual que "Reportes".
- Contraste mínimo AA: texto `#1A1526` sobre blanco/lavanda cumple; texto blanco sobre violeta/rojo cumple.

---

## 4. Tipografía

### 4.1 Familia

- **Oficial: `Segoe UI`** (nativa de Windows 10/11, moderna, legible). Reemplaza a `Microsoft Sans Serif`.
- Fallback: `Segoe UI` → `Microsoft Sans Serif` (solo si la primera no está disponible).

### 4.2 Escala (reemplaza los 20+ tamaños actuales)

| Token | Tamaño | Estilo | Uso |
|---|---|---|---|
| Título | 18 pt | Semibold | Encabezado de pantalla / login |
| Subtítulo | 14 pt | Semibold | Secciones, nombre de empresa |
| Cuerpo | 10 pt | Regular | Texto general, etiquetas, campos |
| Cuerpo fuerte | 10 pt | Bold | Énfasis, totales |
| Botón | 10 pt | Semibold | Texto de botones |
| Micro | 8 pt | Regular | Pies, metadatos, versión |

### 4.3 Reglas

- **Nunca** usar fuentes menores a 8 pt (hoy hay controles a 4.875–7 pt, ilegibles).
- Máximo 6 tamaños en todo el sistema (los de la tabla). Prohibido inventar tamaños nuevos.
- Números de montos/importes: mismo tamaño de cuerpo, alineados a la derecha en tablas.

---

## 5. Voz y tono (textos de UI)

### 5.1 Principios

1. **Español correcto y acentuado.** Siempre: inválido, numérico, ocurrió, eliminó, contraseña. (Hoy faltan acentos en muchos mensajes.)
2. **Vocabulario del dominio.** Términos reales: ticket, folio, turno, producto, forma de pago, empresa. **Prohibido** "Alumno", "registro genérico" u otros restos de plantilla.
3. **Claro y directo, sin regañar.** "El usuario o la contraseña no son correctos." en vez de "Usuario o Contraseña NO VALIDOS, Favor de intentar Nuevamente". Sin MAYÚSCULAS de grito, sin "Oops".
4. **Confirmación proporcional al riesgo.** Las operaciones destructivas nombran exactamente qué se va a afectar y cuántos registros.

### 5.2 Patrones de mensaje

| Situación | Mal (actual) | Bien (objetivo) |
|---|---|---|
| Validación | `Valor invalido columna : Importe - Ingresa un valor numerico!` | `El importe debe ser un número.` |
| Login | `Usuario o Contraseña NO VALIDOS , Favor de intentar Nuevamente` | `El usuario o la contraseña no son correctos.` |
| Destructivo | `Realmente deseas eliminar a este Alumno` | `¿Eliminar los folios seleccionados? Se afectarán 12 tickets. Esta acción no se puede deshacer.` |
| Licencia | `Oops la licencia no es válida` | `La licencia no es válida para esta empresa o este mes.` |
| Error | `Ocurrio un error inesperado.` | `Ocurrió un error. Revisa la conexión e inténtalo de nuevo.` |

### 5.3 Títulos de diálogo

- Usar títulos con sentido: "Confirmar eliminación", "Licencia", "Conexión". Nunca el nombre interno del formulario.

---

## 6. Componentes y patrones de UI

### 6.1 Botones

- **Primario:** fondo violeta `#6D28D9`, texto blanco, `FlatStyle.Flat`, sin borde, cursor mano.
- **Destructivo:** fondo rojo `#DC2626`, texto blanco. Exclusivo de acciones irreversibles.
- **Secundario:** fondo neutro `#E9E6F2`, texto `#1A1526`.
- Alto mínimo cómodo, texto en una o dos líneas, ícono opcional a la izquierda.
- `Theme.cs` ya pinta los botones sin imagen; extenderlo para respetar el rol (primario/destructivo/secundario) en vez de pintar todo de violeta.

### 6.2 Tablas (`DataGridView`)

- Encabezado violeta `#6D28D9` con texto blanco (ya implementado en `Theme`).
- Fondo blanco, líneas `#D8D4E6`, selección violeta con texto blanco.
- Montos alineados a la derecha; fechas en formato largo consistente (`Tools.strFormatoFechaLargo`).

### 6.3 Formularios y espaciado

- Fondo lavanda `#F6F4FB`; contenido agrupado en paneles blancos (tarjetas).
- Rejilla de espaciado base **8 px** (márgenes y separaciones múltiplos de 8).
- Etiqueta encima del campo o alineada a la izquierda, nunca texto recortado.

### 6.4 Barra de título de ventanas

- **Siempre** un título legible para humanos. Tabla de corrección:

| Formulario | Título interno (mal) | Título a mostrar |
|---|---|---|
| `main` | `Gestor POS` | `MantenimientoV` |
| `frmLogin` | `frmLogin` | `Iniciar sesión` |
| `frmElegirEmpresa` | `frmElegirEmpresa` | `Seleccionar empresa` |
| `FormModificarTicket` | `FormModificarTicket` | `Modificar ticket` |
| `frmEditarTurnos` | `frmEditarTurnos` | `Editar turnos` |
| `frmEMPF` | `Eliminar Tickets Por Folio` | `Eliminar folios` |
| `frmReportes` | `frmReportes` | `Reportes` |
| `frmParametros` | `frmParametros` | `Parámetros` |
| `frmProductos` | `frmProductos` | `Productos` |
| `Form1` | `Form1` | *(renombrar o eliminar)* |

- Regla general: ninguna ventana muestra un texto que empiece por `frm`, `Form`, ni nombres como `gIco`, `rIco`.

---

## 7. Iconografía y logo

- **Un solo ícono de aplicación**, usado en el `.exe`, todas las ventanas y accesos directos.
  Retirar de la identidad `CCorona.ico`, `neutral.ico`, `icon_neutral.png`, `icon_neutral`.
- Estilo de ícono: silueta simple sobre el violeta de marca, legible a 16×16 y 256×256.
- Concepto de logotipo sugerido: monograma **"MV"** o un símbolo de "mantenimiento/herramienta"
  en violeta `#6D28D9`, fondo transparente o blanco. Evitar degradados y detalle fino.
- Los íconos dentro de botones deben compartir grosor de línea y tamaño; hoy son dispares.

---

## 8. Principios de diseño (resumen accionable)

1. **Una sola piel.** Toda pantalla pasa por el tema; cero `SystemColors` en UI.
2. **Una sola voz.** Español correcto, vocabulario de restaurante/POS, sin restos de plantilla.
3. **El riesgo se ve.** Lo destructivo es rojo y pide confirmación nombrando el impacto.
4. **Legible siempre.** Segoe UI, nunca menos de 8 pt, máximo 6 tamaños.
5. **Nada de nombres internos.** El usuario jamás ve `frmXxx`, `Form1`, rutas ni `.exe`.
6. **Consistencia sobre decoración.** Mismos botones, tablas y espaciados en todo el sistema.

---

## 9. Pendientes para alinear el código con esta identidad

> Orden sugerido; no rompe la lógica de negocio, solo la capa visual y de textos.

- [ ] Agregar colores semánticos (peligro/advertencia/éxito/neutro) a `Theme.cs`.
- [ ] Extender `Theme.Apply` para distinguir botón primario/destructivo/secundario por rol.
- [ ] Llamar `Theme.Apply(this)` en el `Load` de **las 36 pantallas** que hoy no lo hacen.
- [ ] Cambiar la familia a `Segoe UI` y normalizar a los 6 tamaños de la escala.
- [ ] Corregir todos los `this.Text` de las ventanas (tabla 6.4).
- [ ] Revisar y reescribir los textos de `MessageBox` (acentos, tono, quitar "Alumno").
- [ ] Unificar el ícono de la app y retirar los iconos "neutral"/"Corona".
- [ ] Corregir `AssemblyVersion` a `2.5.6`, llenar `AssemblyCompany` y el copyright.
- [ ] Renombrar o eliminar `Form1`, `gIco`, `rIco` si no tienen uso visible.

---

## 10. Referencia rápida (tokens)

```text
Marca / acento   #6D28D9   rgb(109,40,217)
Fondo            #F6F4FB   rgb(246,244,251)
Panel / blanco   #FFFFFF   rgb(255,255,255)
Texto            #1A1526   rgb(26,21,38)
Rejilla          #D8D4E6   rgb(216,212,230)
Peligro          #DC2626   rgb(220,38,38)
Advertencia      #D97706   rgb(217,119,6)
Éxito            #059669   rgb(5,150,105)
Neutro (fondo)   #E9E6F2   rgb(233,230,242)

Tipografía       Segoe UI
Escala (pt)      18 / 14 / 10 / 10b / 10sb / 8
Rejilla espacio  8 px
Nombre producto  MantenimientoV
Tagline          Administración y mantenimiento de operación para SoftRestaurant
```
