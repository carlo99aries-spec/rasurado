# Revisión técnica para programador Senior

## 1. Alcance

Revisión del módulo de escritorio (`src/ModuloAdicional`), del panel de licencias (`src/PanelLicencias`) y de su integración (API firmada, validación por mes). El objetivo es que un Senior evalúe riesgos, deuda técnica y siguientes pasos.

## 2. Hallazgos principales

### 2.1 Calidad del código

- El código proviene de **decompilación** (nombres `text`, `text2`, `flag3`, métodos de miles de líneas). Dificulta el mantenimiento y las pruebas.
- Uso intensivo de **SQL por concatenación de cadenas** → riesgo de inyección SQL y errores por comillas/acentos.
- Lógica de negocio mezclada con UI (eventos de botones con decenas de pasos y accesos directos a BD).
- Cadenas y mensajes **hardcodeados**; sin recursos de idioma.
- Sin separación en capas (UI / dominio / datos) ni inyección de dependencias.

### 2.2 Datos y operaciones destructivas

- Operaciones como **Eliminar Folios**, Eliminar/Sustituir productos y Modificar Ticket escriben directamente sobre `cheques`, `cheqdet`, `chequespagos` y sus tablas fiscales.
- Los `DELETE` de limpieza del botón Salir (`numcheque=0`) pueden ser costosos; se movieron a segundo plano, pero siguen siendo consultas pesadas.
- Se usa el usuario **`sa`** en las cadenas de conexión: no hay principio de mínimo privilegio.

### 2.3 Arranque y estabilidad

- El arranque ejecutaba un bloque de **62 verificaciones `ALTER TABLE`** antes del login; en bases grandes y con el POS abierto podía tardar minutos. Se omitió en v2.5.6.
- `CommandTimeout` estaba en **30,000 segundos**; corregido a 30 s.
- Cuatro inicializaciones críticas (`strFile`, `strServ`, `strId`, `id_Empresa`) estaban dentro de ese bloque y se perdieron al quitarlo; ya se restauraron explícitamente.
- La UI se bloquea durante operaciones síncronas de BD (no hay `async/await`).

### 2.4 Licenciamiento

- **Fortalezas:** código cifrado con AES-256-CBC + PBKDF2; API con firma RSA-SHA256, certificado fijado (pinning), nonce y timestamp; caché offline de 72 h; validación por mes.
- **Riesgos:**
  - La clave depende de `empresa + servidor + idInstalacion`; un espacio o mayúscula rompe el descifrado (causa del incidente de Agosto).
  - El `SALT_PREFIX` está en el código; la seguridad depende de la llave privada del panel.
  - El **nonce no se almacena** en el servidor: no hay protección real contra replay más allá del timestamp (±5 min) y del nonce local.
  - El panel usa **certificado autofirmado** en IP:8443; se recomienda dominio + certificado válido y restricción por firewall/VPN.
  - No hay rotación de llaves documentada.
  - La licencia se valida en el cliente; un atacante con control del equipo podría parchear el binario (mitigable con ofuscación/firma de código, no eliminable).

### 2.5 Operación y soporte

- Logs locales (`trace.log`, `error.log`) sin rotación ni envío central.
- No hay pruebas automatizadas ni CI.
- No hay migraciones de esquema versionadas (se eliminó el bloque que las hacía).
- El panel no expone auditoría de cambios de licencias más allá de `Emisiones.operador/notas`.

## 3. Matriz de riesgos

| Riesgo | Severidad | Probabilidad | Mitigación recomendada |
|---|---|---|---|
| Inyección SQL por concatenación | Alta | Media | Consultas parametrizadas / ORM ligero |
| Bloqueo de UI por consultas largas | Alta | Alta | `async`, timeouts por consulta, operaciones en segundo plano |
| Migración de esquema ausente | Alta | Media | Script SQL versionado + verificación al iniciar |
| Credenciales `sa` en config | Alta | Alta | Usuario dedicado con permisos mínimos |
| Replay de respuestas | Media | Baja | Nonce persistido en servidor + expiración |
| Certificado autofirmado | Media | Alta | Dominio + Let's Encrypt, firewall/VPN |
| Código decompilado difícil de mantener | Media | Alta | Refactor incremental por módulo |
| Sin pruebas/CI | Media | Alta | Suite de humo + CI de compilación |

## 4. Recomendaciones priorizadas

### P0 (inmediatas)

1. **Migración versionada**: reponer las columnas que agregaba el bloque eliminado, con un script idempotente y una tabla de versión de esquema.
2. **Parametrizar SQL** en las rutas críticas (tickets, licencias, usuarios).
3. **Usuario SQL dedicado** (sin `sa`) con permisos mínimos.
4. **Checklist de arranque**: validar `strServ`, `strId`, `id_Empresa` y mostrar error claro si faltan (ya hay trazas; falta validación bloqueante amable).

### P1 (corto plazo)

5. Sacar las operaciones pesadas del hilo de UI (`async/await`, `Task.Run` con cancelación).
6. Timeouts por tipo de consulta (reportes vs. DDL) y reintentos controlados.
7. Logging centralizado con rotación y nivel configurable.
8. Suite de pruebas de humo por pantalla (abrir, consultar, cancelar).

### P2 (mediano plazo)

9. Refactor por capas (UI / servicios / repositorios) y nombres significativos.
10. Firma de código y ofuscación del binario.
11. Dominio + certificado válido para el panel; monitoreo (Zabbix/Healthchecks).
12. Documentar el ciclo de vida de llaves (generación, rotación, revocación).

## 5. Preguntas abiertas para el dueño

- ¿Se requiere soporte multimoneda/impuestos especiales por cliente?
- ¿La bitácora debe ser inmutable/exportable?
- ¿Se planea versión web del módulo o solo escritorio?
- ¿Se requiere operación sin internet por más de 72 h?
