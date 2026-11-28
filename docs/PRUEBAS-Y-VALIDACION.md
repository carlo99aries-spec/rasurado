# Pruebas y validación ejecutadas

## 1. Licenciamiento (API y descifrado)

| Prueba | Resultado |
|---|---|
| Panel sin emisiones → meses Feb/Oct/Nov | `activa=false` |
| Emisión de Febrero → mes Febrero | `activa=true` |
| Octubre/Noviembre revocados | `activa=false` |
| Código de Febrero vigente | `activa=true`, `codigos_activos=1` |
| Código viejo (Oct/Nov) | `activa=false`, `codigos_activos=0` |
| Cliente inactivo | `activa=false` |
| Payload manipulado | firma inválida (rechazado) |
| Firma RSA de cada respuesta | verificada con llave pública |
| Nonce y timestamp | verificados |

Total: **17/17 pruebas aprobadas** en la batería de la API.

## 2. Descifrado de licencias en el módulo

Con `strCte=TCS`, `strServ=PCCARLOS`, `strId=TAVKG841682` y el código de **Agosto 2026**:

```
Valida = True
Dec    = TCS;##;2026;###;Agosto;####;1
```

## 3. Arranque y variables

Traza real (v2.5.6):

```
main_Load inicio
config leida TCS
cfgLines=2 l2=224 strFileLen=160
conexion parseada
strServ=PCCARLOS
strId=[TAVKG841682]
idEmpresa=[1]
labels ok
delete F ok
icono ok
menú ok
login load inicio
login load fin
```

Tiempo de arranque: **~0.2–0.4 s** (antes se colgaba en el bloque de esquema).

## 4. Base de datos

- `taqueria_hipodromo` contiene **2,501 tickets de agosto 2026** (consulta `cheques` por año/mes).
- `empresas.idempresa = 1`.
- `H.t` descifrado = `TAVKG841682`.

## 5. Operaciones

| Pantalla | Resultado |
|---|---|
| Modificar Ticket | Abre y encuentra tickets del periodo (tras restaurar `id_Empresa`) |
| Licencias | Acepta el código de Agosto (tras restaurar `strServ`/`strId`) |
| Salir | Cierra de inmediato (limpieza en segundo plano) |
| Eliminar Folios / Editar Turnos / Productos | Validación por mes integrada |

## 6. Cómo reproducir

1. Compilar (ver `COMPILACION-Y-DESPLIEGUE.md`).
2. Ejecutar con un `d_XXXXX.txt` de prueba.
3. Revisar `trace.log` junto al ejecutable.
4. Para la API: `POST /api/validar` con `codigos` y `meses`; verificar firma con `lic_public.pem`.
