# Cambios v2.5.6 — bitácora técnica

## Contexto

Entre v2.4.0 y v2.5.6 se corrigieron problemas de arranque, conexión, licenciamiento y salida detectados en pruebas reales con el cliente `TAQUERIA HIPODROMO`.

## 1. Arranque y cuelgues

| Cambio | Motivo |
|---|---|
| `CommandTimeout` 30,000 s → **30 s** | Cualquier consulta bloqueada dejaba la app colgada ~8 horas. |
| Bloque de verificación de esquema (62 `IF NOT EXISTS … ALTER TABLE`) **omitido** | Se ejecutaba **antes del login** sobre tablas grandes (`cheques`, `cheqdet`) y bloqueaba la UI. Todas las columnas ya existen en las bases del cliente. |
| Errores SQL ya **no muestran MessageBox modal** | El diálogo quedaba detrás de la ventana principal y parecía un cuelgue. Ahora se registran en `trace.log`. |
| Botón **Salir** en segundo plano | Sus `DELETE` de limpieza tardaban 30 s cada uno y bloqueaban el cierre. |

## 2. Conexión y variables de arranque

Al eliminar el bloque de esquema se perdieron cuatro inicializaciones que **no eran de esquema**. Se restauraron explícitamente:

| Variable | Restauración |
|---|---|
| `Tools.strFile` | Lectura de la **2.ª línea** del config (conexión a SoftRestaurant). |
| `Tools.strServ` | Servidor de la cadena (`PCCARLOS`), normalizando espacios (`Server =`). |
| `Tools.strId` | `H.t` (ID de instalación `TAVKG841682`). |
| `Tools.id_Empresa` | `empresas.idempresa` (`1`). |

Además:

- Parser de cadena de conexión tolerante a espacios (`Data Source =`, `Server =`, `User Id =`, `Password =`, `Database =`).
- Guardas: si la cadena está vacía, `execQuery`/`execQuery_conn` **no abren conexión** y regresan sin lanzar.
- Se agregó `trace.log` con marcas de arranque y valores clave (sin contraseñas).

## 3. Licenciamiento

- Validación **por mes** contra el panel (`meses` en `/api/validar`).
- Login **siempre permitido**; operaciones bloqueadas si el mes no está activo.
- Corregido el descifrado de licencias: la clave es `empresa + servidor + idInstalacion`; cualquier diferencia rompe el código.
- Corregido el descifrado en la pantalla secundaria de licencias (incluye `strId`).
- Pruebas: 17/17 de la API y descifrado de Agosto (`Valida=true`, payload `TCS;##;2026;###;Agosto;####;1`).

## 4. Observaciones

- El bloque de migración de esquema **debe** reponerse como script versionado para instalaciones nuevas.
- Las limpiezas de Salir van en segundo plano: pueden no completarse si la app se cierra de inmediato (decisión deliberada para no colgar).
- El `CommandTimeout` global de 30 s puede ser corto para reportes muy pesados; ajustar por consulta si hace falta.
