# Compilación y despliegue

## 1. Requisitos de compilación

- Windows 10/11 (x64).
- **Visual Studio Build Tools** o Visual Studio con MSBuild.
- **.NET Framework 4.8** (targeting pack) o el conjunto de referencia usado en este proyecto (`refs\refasm-net48`).
- Proyecto: `src/ModuloAdicional/ModuloAdicional.csproj`.

## 2. Compilación

```powershell
$msb = "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$proj = "src\ModuloAdicional\ModuloAdicional.csproj"
& $msb $proj /t:Rebuild /p:Configuration=Release `
  "/p:TargetFrameworkRootPath=C:\Users\carlos\rev\refs\refasm-net48\build\" `
  /v:minimal /nologo
```

Salida esperada: `src\ModuloAdicional\bin\Release\MantenimientoV.exe`.

> Si el proyecto se abre en Visual Studio, basta con compilar en Release. Las referencias a `Microsoft.VisualBasic` y `System.Data.SqlClient` deben estar disponibles.

## 3. Configuración del cliente (`d_XXXXX.txt`)

Archivo de **2 líneas cifradas** (formato propietario):

1. **Línea 1:** `EMPRESA;#####;Server=...;Database=<BD_MODULO>;User Id=...;Password=...;Connect Timeout=10;######;`
2. **Línea 2:** `Server=...;Database=<BD_SOFT_RESTAURANT>;User Id=...;Password=...;Connect Timeout=10;`

- Línea 1 → base del módulo (`AConfig`).
- Línea 2 → base operativa de SoftRestaurant (`taqueria_hipodromo`).

El módulo descifra ambas al arrancar. **No incluir estos archivos en el repositorio** (contienen credenciales).

## 4. Instalación en el equipo del cliente

1. Crear carpeta (p. ej. `C:\MantenimientoV`).
2. Copiar `MantenimientoV.exe`.
3. Copiar el `d_XXXXX.txt` correspondiente.
4. Verificar acceso SQL al servidor de SoftRestaurant (usuario con permisos de lectura/escritura sobre la base operativa y la del módulo).
5. Ejecutar. El login siempre permite entrar; las operaciones se habilitan según el mes activo en el panel.

## 5. Panel de licencias (VPS)

- Servicio: `licencias-web.service` (Gunicorn, 2 workers, HTTPS en el puerto configurado).
- Código: `src/PanelLicencias/app.py`.
- Base: MySQL `modlic_priv` (`Clientes`, `Emisiones`, `UsuariosWeb`, `Intentos`).
- Llaves: `lic_private.pem` / `lic_public.pem` (la privada **no se distribuye**).
- Variables de entorno: `DB_USER`, `DB_PASS`, `DB_NAME`, `DB_HOST`, `SECRET_KEY`.

### 5.1 Publicación recomendada

- Servir el panel detrás de un dominio con certificado válido (Caddy/Nginx) en lugar de IP:8443.
- Restringir el acceso por firewall/VPN.
- Rotar `SECRET_KEY` y la contraseña de la base periódicamente.

## 6. Actualización del módulo

1. Compilar la nueva versión.
2. Cerrar todas las instancias del módulo.
3. Respaldar el `.exe` anterior.
4. Copiar el nuevo `.exe` en la carpeta de instalación (mismo nombre).
5. Ejecutar y validar login + una operación de lectura.

## 7. Migración de esquema (pendiente)

El bloque de `ALTER TABLE` que agregaba columnas faltantes se **omitió** en v2.5.6 para destrabar el arranque. Para instalaciones nuevas o bases desactualizadas:

- Ejecutar un script de migración versionado (ver `REVISION-SENIOR.md`).
- Verificar las columnas de `cheques`, `cheqdet`, `chequespagos`, `chequesf`, `cheqdetf`, `chequespagosf` antes de operar.
