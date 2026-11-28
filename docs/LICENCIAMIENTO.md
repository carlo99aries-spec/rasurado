# Licenciamiento — diseño y operación

## 1. Modelo de negocio

- La licencia se vende **por mes**.
- El **panel web es la autoridad**: si un mes no está emitido (o se revoca), el módulo no permite operar ese mes.
- El **login siempre se permite** (empresa + contraseña), aunque no haya licencias cargadas.
- Las operaciones (Eliminar Folios, Editar Turnos, Modificar Ticket, Eliminar/Reemplazar/Sustituir Productos) validan el **mes de la operación** contra el panel.

## 2. Generación del código (panel)

En `app.py`:

```python
def lic_encrypt(plain, secret):
    salt = (SALT_PREFIX + secret).encode("utf-16-le")
    dk = pbkdf2_hmac("sha1", secret.encode("utf-8"), salt, 1000, 48)
    iv, key = dk[:16], dk[16:48]
    # AES-256-CBC + PKCS7 sobre plain.encode("utf-16-le")
    return base64(...)
```

- `SALT_PREFIX = "vault-core-9174 ops key"`.
- `secret = empresa + servidor + idInstalacion` **concatenados, sin separadores**.
- `plain = "{empresa};##;{anio};###;{mes};####;1"`.
- El código resultante es el que se pega en el módulo.

## 3. Descifrado en el módulo

`Tools.ValidaLicencia()`:

```csharp
Tools.licenciaDec = Tools.Decrypt(Tools.licencia, Tools.strCte + Tools.strServ + Tools.strId);
```

`Tools.Decrypt` usa `Rfc2898DeriveBytes` (PBKDF2-SHA1, 1000 iteraciones) con:

- **Password:** `strCte + strServ + strId`.
- **Salt:** `Encoding.Unicode("vault-core-9174 ops key" + strCte + strServ + strId)`.
- **AES-256-CBC**, IV de 16 bytes, clave de 32 bytes.

> Para que una licencia valide, **los tres valores deben coincidir exactamente** con los del panel: `empresa`, `servidor`, `idInstalacion`. Un espacio o mayúscula de diferencia rompe el descifrado (“Oops, la licencia no es válida”).

### 3.1 Origen de los tres valores

| Valor | Origen en el módulo |
|---|---|
| `strCte` | Línea 1 del config (antes de `;#####;`) |
| `strServ` | Servidor de la línea 2 (texto antes de `\`, p. ej. `PCCARLOS`) |
| `strId` | `H.t` (ID de instalación, p. ej. `TAVKG841682`) |

## 4. API de validación en línea

### 4.1 Endpoint

`POST https://<host>:8443/api/validar` (HTTPS).

### 4.2 Request

```json
{
  "idinstalacion": "TAVKG841682",
  "empresa": "TCS",
  "codigos": ["..."],
  "meses": ["2026-08"],
  "nonce": "uuid",
  "ts": 1234567890
}
```

- `codigos`: códigos instalados (tabla `G`).
- `meses`: meses de la operación (validación por mes).
- `nonce`/`ts`: anti-replay.

### 4.3 Response

```json
{
  "payload": "{\"activa\":true,\"cliente\":\"...\",\"meses_ok\":{\"2026-08\":true},...}",
  "firma": "<RSA-SHA256 base64>"
}
```

- `activa`: resultado global.
- `meses_ok`: por mes solicitado.
- `codigos_activos`: cuántos códigos enviados siguen vigentes.
- `firma`: RSA-SHA256 del `payload` con la llave privada del panel.

### 4.4 Verificación en el módulo

`LicenciaOnline` valida:

1. **Firma RSA** con la llave pública embebida.
2. **Pinning** del certificado del servidor (hash SHA-256).
3. **Nonce** devuelto igual al enviado.
4. **Timestamp** dentro de ±5 minutos.
5. **Caché** de la última respuesta válida por **72 horas** (modo offline).

## 5. Reglas de aplicación

| Caso | Comportamiento |
|---|---|
| Mes activo en panel | Operación permitida |
| Mes sin emisión / revocado | Operación bloqueada con aviso |
| Sin internet y caché vigente | Se usa la caché firmada |
| Sin internet y caché vencida | Se bloquea (no hay validación) |
| Código instalado pero sin emisión | No habilita operar ese mes |

## 6. Diagnóstico

- `trace.log` (junto al ejecutable): pasos de arranque, `strServ`, `strId`, `idEmpresa`, errores SQL.
- `error.log`: excepciones no controladas.
- Panel: `Emisiones` por cliente/mes; `Clientes.servidor` e `idInstalacion` deben coincidir con el módulo.

## 7. Operación del panel

1. Crear cliente con `empresa`, `servidor`, `idInstalacion` exactos.
2. Marcar los meses a emitir y guardar → se genera un código por mes.
3. Entregar el código al cliente o cargarlo en el módulo (Licencias → pegar → guardar).
4. Para revocar: desmarcar el mes y guardar (elimina la fila de `Emisiones`).
5. El módulo validará en la siguiente operación.
