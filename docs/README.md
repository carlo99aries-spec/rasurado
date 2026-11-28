# MantenimientoV — Paquete de código y documentación

**Versión:** 2.5.6  
**Fecha:** 5 de noviembre de 2026  
**Plataforma:** Windows (WinForms, .NET Framework 4.8) + SoftRestaurant 12 (SQL Server)  
**Propósito del paquete:** entrega completa para revisión de un programador Senior.

---

## 1. Qué es MantenimientoV

Módulo de escritorio que permite administrar la operación de **SoftRestaurant 12** desde fuera del POS:

- Consultar y modificar tickets.
- Editar turnos.
- Eliminar folios y refoliar.
- Eliminar, reemplazar y sustituir productos.
- Reimprimir tickets.
- Reportes, bitácora y respaldos.
- Configuración de parámetros (formas de pago, procesos por producto).

Se complementa con un **panel web de licencias** y una **API firmada** que validan, mes por mes, si el cliente puede operar.

## 2. Contenido del paquete

```
MantenimientoV_v2.5.6/
├─ src/
│  ├─ ModuloAdicional/        Código fuente completo del módulo (C#)
│  └─ PanelLicencias/         Panel web (Flask) + llave pública RSA + unit systemd
├─ bin/
│  └─ MantenimientoV_v2.5.6.exe
├─ docs/
│  ├─ README.md                        Este documento
│  ├─ ARQUITECTURA.md                  Componentes, flujos y variables clave
│  ├─ FUNCIONALIDAD.md                 Pantalla por pantalla y tablas que toca
│  ├─ MODELO-DATOS.md                  Tablas de SoftRestaurant y del módulo
│  ├─ LICENCIAMIENTO.md                Cifrado, API, firma y validación por mes
│  ├─ COMPILACION-Y-DESPLIEGUE.md      Build, configuración e instalación
│  ├─ CAMBIOS-v2.5.6.md                Bitácora de cambios e incidentes
│  ├─ REVISION-SENIOR.md               Deuda técnica, riesgos y recomendaciones
│  └─ PRUEBAS-Y-VALIDACION.md          Evidencia de pruebas ejecutadas
└─ LEEME-PRIMERO.txt
```

## 3. Inicio rápido

1. **Compilar** (ver `COMPILACION-Y-DESPLIEGUE.md`).
2. Copiar `MantenimientoV.exe` a una carpeta de instalación.
3. Colocar el archivo de configuración `d_XXXXX.txt` (2 líneas cifradas: conexión al módulo y conexión a SoftRestaurant).
4. Ejecutar. El login siempre permite entrar; las operaciones se habilitan según el mes activo en el panel.

## 4. Advertencia de seguridad

Este paquete **no incluye secretos**:

- No incluye `key.pem`, `lic_private.pem`, certificados privados ni contraseñas.
- El `licencias-web.service` está **saneado** (`DB_PASS=***REDACTED***`).
- Los archivos `d_*.txt` de clientes **no** se incluyen.
- Las credenciales de base de datos deben gestionarse por variables de entorno o un almacén de secretos.

## 5. Documentación recomendada de lectura

Para una revisión Senior, leer en este orden:

1. `ARQUITECTURA.md`
2. `LICENCIAMIENTO.md`
3. `MODELO-DATOS.md`
4. `REVISION-SENIOR.md`
5. `CAMBIOS-v2.5.6.md`
