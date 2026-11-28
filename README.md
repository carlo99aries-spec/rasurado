# MantenimientoV

Módulo de escritorio (WinForms, C#, .NET Framework 4.8) para administrar la operación de
**SoftRestaurant 12** desde fuera del POS: consultar y modificar tickets, editar turnos,
eliminar folios y refoliar, eliminar/reemplazar/sustituir productos, reimprimir tickets,
reportes, bitácora y respaldos. Se complementa con un panel web de licencias que valida el
derecho a operar mes por mes.

**Versión:** 2.5.6 · **Plataforma:** Windows 10/11 x64

---

## Estructura

```
src/ModuloAdicional/   Código fuente del módulo (C# / WinForms) + refs/ (dependencias)
src/PanelLicencias/     Panel web de licencias (Flask) + llave pública
bin/                    Ejecutable de referencia
docs/                   Documentación técnica y de diseño
```

## Compilar

Requisitos: Windows, MSBuild (Visual Studio Build Tools) y los *reference assemblies* de
.NET Framework 4.8.

```powershell
$msb  = "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$proj = "src\ModuloAdicional\ModuloAdicional.csproj"
& $msb $proj /t:Rebuild /p:Configuration=Release /v:minimal /nologo
```

> Si falta el developer pack de .NET 4.8 (error MSB3644), se puede usar el paquete NuGet
> `Microsoft.NETFramework.ReferenceAssemblies.net48` y pasar
> `/p:TargetFrameworkRootPath=<ruta>\build`.

Las dependencias externas (MySqlConnector, Newtonsoft.Json, etc.) están **incluidas** en
`src/ModuloAdicional/refs/` y referenciadas con rutas relativas, por lo que el proyecto
compila sin configurar rutas de otra máquina.

Salida: `src/ModuloAdicional/bin/Release/MantenimientoV.exe` (junto con sus DLLs).

## Ejecutar

1. Copiar `MantenimientoV.exe` y sus DLLs a una carpeta.
2. Colocar el archivo de configuración del cliente `d_XXXXX.txt` (2 líneas cifradas:
   conexión al módulo y a SoftRestaurant) en esa carpeta. **No se versiona** (contiene credenciales).
3. Ejecutar. El login siempre permite entrar; las operaciones se habilitan según el mes
   activo en el panel de licencias.

## Documentación

- `docs/README.md` — visión general del paquete.
- `docs/ARQUITECTURA.md`, `docs/LICENCIAMIENTO.md`, `docs/MODELO-DATOS.md`, `docs/FUNCIONALIDAD.md`.
- `docs/IDENTIDAD-DEL-SISTEMA.md` — identidad visual, verbal y de UX.
- `docs/PLAN-UIUX-FASES.md` — plan de mejora UI/UX por fases (estado actual).
- `docs/PRUEBAS-HUMO.md` — checklist de pruebas de humo por pantalla.

## Seguridad

El repositorio **no** incluye secretos: ni `d_*.txt` de clientes, ni llaves privadas, ni
contraseñas. La única llave versionada es `lic_public.pem` (pública). Ver `.gitignore`.
