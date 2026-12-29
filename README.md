# Safeart

Plataforma de comercio electrónico e intermediación con sistema de custodia (*escrow*) desarrollada en **C#**, **ASP.NET Web Forms** y **SQL Server** para comprar y vender arte y servicios digitales de forma segura, incorporando control de accesos, cifrado y auditoría.

---

## Características principales

* **Intermediación con custodia (*Escrow*):** Gestión segura de pedidos y pagos entre artistas y clientes.
* **Control de accesos basado en roles (RBAC):** Gestión de permisos y familias de acceso según el perfil de usuario.
* **Seguridad y criptografía:** Protección de datos y contraseñas mediante **AES-256** y **SHA-256**.
* **Integridad de datos:** Verificación mediante dígitos verificadores horizontales y verticales (**DVH / DVV**).
* **Auditoría y trazabilidad:** Registro histórico de eventos y operaciones críticas del sistema (*bitácora*).
* **Respaldo y restauración:** Funcionalidad integrada de *backup* y *restore* de la base de datos.
* **Multilenguaje:** Soporte de localización dinámica mediante archivos **JSON**.
* **Reportes y métricas:** Visualización de indicadores (KPI), gráficos de servicios y tablas de detalle con exportación.

---

## Arquitectura

El proyecto sigue una arquitectura en capas para separar responsabilidades y facilitar el mantenimiento:

```text
SafeArt/
├── UI / Web/        # ASP.NET Web Forms (.aspx, Master Pages, estilos, reportes)
├── BLL/             # Lógica de negocio y reglas de validación
├── DAL/             # Acceso a datos con ADO.NET y SQL Server
├── BE/              # Entidades de negocio (modelos)
└── Services/        # Servicios transversales (seguridad, cifrado, bitácora, idioma, integridad)
```

## Tecnologías utilizadas

* **Lenguaje:** C# (.NET Framework)
* **Frontend / Web:** ASP.NET Web Forms, HTML5, CSS3
* **Base de datos:** Microsoft SQL Server (`SafeArtDB`)
* **Acceso a datos:** ADO.NET
* **Gráficos:** `System.Web.DataVisualization.Charting`
* **Internacionalización:** JSON

---

## Requisitos previos

* **Visual Studio** con la carga de trabajo de *Desarrollo web y ASP.NET*.
* **SQL Server** (Express, Developer o superior) y **SQL Server Management Studio (SSMS)**.
* **.NET Framework** compatible con la solución.

---

## Instalación y puesta en marcha

1. **Clonar el repositorio:**
   ```bash
   git clone [https://github.com/sanchel0/Safeart.git](https://github.com/sanchel0/Safeart.git)
   ```
2. **Crear la base de datos:**
   * Abrir `Scripts/SafeArtDB.sql` en **SQL Server Management Studio (SSMS)** (o ejecutarlo con `sqlcmd`).
   * Ejecutar el script para crear la base de datos y los objetos iniciales.
3. **Abrir la solución:**
   Abrir `Safeart.sln` con Visual Studio.
4. **Configurar la aplicación:**
   * Revisar `Web.config` (en tu proyecto no hay `<connectionStrings>`, pero sí `<appSettings>` con `EmergencyUser`/`EmergencyPassword`, `WebmasterUser`/`WebmasterPassword` y `ChartImageHandler`, además de los endpoints SOAP en `<system.serviceModel>` apuntando a `https://localhost:44377/...`).
   * Si en tu entorno local necesitás cambiar puertos o servicios SOAP (`PasarelaService.asmx`, `ReporteAdminService.asmx`, `ReporteArtistService.asmx`), ajustalos en `Web.config`.
   > **Nota de seguridad:** Evitá publicar credenciales reales o claves sensibles en repositorios públicos.
5. **Compilar y ejecutar:**
   Restaurar paquetes si corresponde y ejecutar la aplicación desde Visual Studio (IIS Express).

---

## Documentación adicional

* **Manual de instalación:** [Ver en Google Drive](https://drive.google.com/file/d/1V_R4bbyw9I_fsWR6wQtUaN0ivcMk62qp/view?usp=drive_link) — guía detallada paso a paso.
* **Manual de usuario:** [Ver en Google Drive](https://drive.google.com/file/d/1aftNU47Ah4ivr9IVH8q44d2c_SZs10OC/view?usp=drive_link) — recorridos por cada pantalla.

---

## Autor

**Santiago Bravo** — [GitHub (@sanchel0)](https://github.com/sanchel0)