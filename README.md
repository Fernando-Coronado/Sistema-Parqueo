# 🚗 Sistema Web de Control y Cobro de Parqueo Automatizado

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![MySQL](https://img.shields.io/badge/mysql-4479A1.svg?style=for-the-badge&logo=mysql&logoColor=white)
![Bootstrap](https://img.shields.io/badge/bootstrap-%238511FA.svg?style=for-the-badge&logo=bootstrap&logoColor=white)

Este proyecto es la solución de software desarrollada como **Proyecto Final del curso de Ingeniería del Software** de la Universidad Mesoamericana. Consiste en un sistema web dinámico para gestionar la entrada, salida y cobro de vehículos en un parqueo privado, utilizando una estricta **Arquitectura en N-Capas** y Programación Orientada a Objetos (POO).

---

## 🎯 Características Principales

* **Generación de Tickets Inteligentes:** Creación de códigos únicos (`TCK-AAMMDDHHMMSS`) incrustando la estampa de tiempo local para evitar colisiones y desfases de zona horaria con servidores en la nube.
* **Motor de Cobro Dinámico:** Cálculo matemático exacto de la estadía (redondeo superior por hora/fracción) acoplado a tarifas dinámicas desde la base de datos (Ej: **Q 3.00** para bicicletas, **Q 10.00** para automóviles).
* **Reportes Financieros:** Módulo de auditoría que permite filtrar tickets cobrados por rango de fechas, calculando automáticamente la sumatoria total de ingresos.
* **Seguridad y Mantenimiento:** Sistema de Login con contraseñas encriptadas y módulo CRUD para la gestión de usuarios autorizados.
* **Tolerancia a Fallos:** Algoritmos de contingencia con bloques `try-catch` que garantizan que el sistema pueda efectuar cobros incluso si la respuesta de la base de datos es lenta o intermitente.

---

## 🏗️ Arquitectura N-Capas

El proyecto rompe el acoplamiento tradicional dividiendo sus responsabilidades en tres capas fundamentales:

1.  **Capa de Acceso a Datos (`SistemaParqueo.DAL`):** Gestiona la persistencia de la información en un clúster MySQL alojado en Clever Cloud. Mapea las entidades de `Ticket`, `Usuario` y `TipoCobro`.
2.  **Capa de Lógica de Negocio (`SistemaParqueo.BLL`):** Contiene los servicios (`TicketService`, `TarifaService`) encargados de validar las reglas del negocio, el cálculo financiero y el procesamiento transaccional.
3.  **Capa de Presentación Web (`SistemaParqueo.Web`):** Desarrollada con ASP.NET Core MVC y Bootstrap 5. Consume la capa BLL para mostrar interfaces responsivas, intuitivas y con validación estricta de formularios.

---

## ⚙️ Configuración y Despliegue

### Requisitos Previos
* [.NET SDK 10.0](https://dotnet.microsoft.com/)
* Conexión a internet (para enlazar con Clever Cloud).

### Instrucciones de Ejecución
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/TU_USUARIO/Sistema-Parqueo.git](https://github.com/TU_USUARIO/Sistema-Parqueo.git)

   cd Sistema-Parqueo/SistemaParqueo.Web

   Configurar la cadena de conexión en el archivo appsettings.json (reemplazando con las credenciales de Clever Cloud):
   "ConnectionStrings": {
  "DefaultConnection": "Server=n9xxx-mysql.services.clever-cloud.com;Port=3306;Database=bgf99ldi24hamsleemx5;Uid=TU_USUARIO;Pwd=TU_PASSWORD;SslMode=Required;"
}

dotnet clean
dotnet build
dotnet run
