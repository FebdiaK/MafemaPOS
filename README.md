# MafemaPOS

**Sistema de punto de venta y gestión comercial para Windows.**

MafemaPOS es una aplicación de escritorio desarrollada en C# con WPF, diseñada para administrar las operaciones diarias de un pequeño comercio: productos, inventario, compras, ventas, caja y reportes.

Su objetivo es ofrecer una herramienta práctica, rápida y sencilla de utilizar, con almacenamiento local y sin depender de una conexión a Internet.

## Características

- **Productos y categorías:** administración del catálogo, precios, códigos de barras y niveles de stock.
- **Proveedores:** registro y gestión de proveedores.
- **Compras:** registro de compras y recepción de mercadería.
- **Inventario FIFO:** seguimiento del costo de la mercadería mediante capas de inventario.
- **Ventas:** registro de operaciones y consulta del historial.
- **Pagos:** gestión de cobros y pagos.
- **Ajustes de inventario:** correcciones de stock con motivo registrado.
- **Caja:** movimientos, ingresos, egresos y arqueos.
- **Reportes:** resumen financiero, rentabilidad, reserva para reposición e información del inventario.

## Descarga

Podés descargar la última versión desde la sección de Releases:

**[Descargar MafemaPOS](https://github.com/FebdiaK/MafemaPOS/releases/latest)**

Cada versión publicada incluye dos alternativas:

| Archivo | Descripción |
|---|---|
| `MafemaPOS-Setup-1.0.0.exe` | Instalador para Windows. |
| `MafemaPOS-1.0.0-win-x64.zip` | Versión portable, sin instalación. |

### Requisitos

- Windows 10 o Windows 11 de 64 bits.
- No es necesario instalar .NET manualmente: las versiones distribuidas incluyen el runtime necesario.

### Instalación

**Opción 1: Instalador**

1. Descargá `MafemaPOS-Setup-1.0.0.exe` desde Releases.
2. Ejecutá el instalador.
3. Seguí los pasos indicados.
4. Iniciá MafemaPOS desde el acceso directo creado.

**Opción 2: Versión portable**

1. Descargá `MafemaPOS-1.0.0-win-x64.zip`.
2. Extraé el contenido en una carpeta.
3. Ejecutá `MafemaPOS.WPF.exe`.

## Almacenamiento de datos

MafemaPOS utiliza SQLite para almacenar la información localmente.

La base de datos se crea automáticamente y se encuentra en:

```text
%LOCALAPPDATA%\MafemaPOS\mafemapos.db
```

La información permanece almacenada en el equipo, independientemente de la carpeta donde se encuentre instalada la aplicación.

**Importante:** al actualizar o desinstalar MafemaPOS, la base de datos no se elimina. Se recomienda realizar copias de seguridad periódicas del archivo `mafemapos.db`.

## Tecnologías utilizadas

- C#
- .NET 9
- WPF
- Entity Framework Core 9
- SQLite
- CommunityToolkit.Mvvm
- Microsoft.Extensions.Hosting
- Arquitectura por capas

## Arquitectura

La solución está organizada en cuatro proyectos:

```text
MafemaPOS/
├── src/
│   ├── MafemaPOS.Domain/
│   ├── MafemaPOS.Application/
│   ├── MafemaPOS.Infrastructure/
│   └── MafemaPOS.WPF/
├── installer/
│   └── MafemaPOS.iss
├── MafemaPOS.sln
└── README.md
```

- **Domain:** entidades y reglas del dominio.
- **Application:** casos de uso, servicios y contratos.
- **Infrastructure:** persistencia, SQLite y Entity Framework Core.
- **WPF:** interfaz gráfica de escritorio.

## Desarrollo

Para abrir el proyecto desde el código fuente necesitás:

- Visual Studio 2022.
- .NET 9 SDK.
- Carga de trabajo de desarrollo de escritorio de .NET.

Cloná el repositorio:

```bash
git clone https://github.com/FebdiaK/MafemaPOS.git
```

Abrí `MafemaPOS.sln` en Visual Studio y compilá la solución.

## Autor

Desarrollado por **Federico Diaz**.

---

*MafemaPOS — Gestión simple y eficiente para tu comercio.*
