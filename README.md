
# 📅 ReservaSalones

Proyecto de sistema de reservas de salones desarrollado con **.NET 8** utilizando **Blazor Server** en el front y una **API REST** con arquitectura hexagonal. 

---

## 🧩 Descripción General

Esta solución permite realizar reservas de salones por parte de los usuarios desde el cliente Blazor, gestionando las reservas, salones y clientes desde una API.

Incluye un conjunto de pruebas unitarias, scripts de base de datos y fue diseñado con principios sólidos de arquitectura y patrones de diseño para asegurar escalabilidad y mantenibilidad.

---

## 🗂️ Estructura del Proyecto

```plaintext
ReservaSalones/
├── Api/
│   ├── ReservaSalones.API               # API REST principal (.NET 8)
│   ├── ReservaSalones.Application       # Lógica de aplicación + validaciones
│   ├── ReservaSalones.Common            # Utilitarios comunes
│   ├── ReservaSalones.Domain            # Entidades de dominio
│   ├── ReservaSalones.Infrastructure    # Conexión con base de datos + scripts
│   └── ReservaSalones.Tests             # Proyecto de Unit Testing
├── Docker/
│   ├── docker-compose.yml
│   ├── Dockerfile.api
│   └── Dockerfile.client
└── Front/
    └── BlazorAppReservas                # Frontend con Blazor Server
```

---

## 💻 Tecnologías Utilizadas

- ASP.NET Core 8
- Blazor Server
- Entity Framework Core
- SQL Server
- xUnit
- Docker (estructura presente, no funcional)
- Patrón Hexagonal
- Chain of Responsibility (para validaciones)

---

## 🏗️ Arquitectura

El proyecto sigue una **arquitectura hexagonal** donde la lógica de negocio se encuentra desacoplada de las interfaces externas. Las validaciones en `Application` y los tests utilizan el **patrón Chain of Responsibility** para componer reglas reutilizables.

---

## ⚙️ Configuración Inicial

1. Clonar el repositorio.
2. Restaurar los paquetes NuGet.
3. Ejecutar el script SQL ubicado en:

   ```
   /Api/ReservaSalones.Infrastructure/ScriptDB/
   ```

   Este script crea la base de datos, las tablas, y precarga datos de clientes y salones. Genere el script para que no se tenga que correr las migrations
   aunque tambien puede realizarse de esa manera pero considero que es mas práctico ejecutar el script.

4. Modificar el archivo:

   ```
   /Front/BlazorAppReservas/appsettings.json
   ```

   Cambiar la cadena de conexión dentro del proyecto ReservaSalones.API archivo appsettings.json(`ConnectionStrings.ConnectionDB`) para apuntar al servidor donde se ejecutó el script.

---

## ▶️ Ejecución del Proyecto

Desde Visual Studio o terminal:
Conveniente es configurar para que inicien ambos proyectos al mismo tiempo.
1. Ejecutar el proyecto `ReservaSalones.API`.
2. Ejecutar el proyecto `BlazorAppReservas`.
3. Acceder a la interfaz Blazor desde el navegador.


---

## ✅ Pruebas Unitarias

El proyecto `ReservaSalones.Tests` contiene pruebas unitarias que validan las reglas de negocio usando el mismo patrón `Chain of Responsibility`.

Podés ejecutarlas desde Visual Studio o usando el siguiente comando en CLI:

```bash
dotnet test
```

---

## 🛢️ Scripts de Base de Datos

Incluidos en:

```
/Api/ReservaSalones.Infrastructure/ScriptDB/
```

Contienen:

- Creación de base de datos
- Tablas necesarias
- Datos de ejemplo para clientes y salones

---

## 🔐 Seguridad (pendiente)

Actualmente el sistema no cuenta con autenticación. Se consideró agregar:

- **Middleware personalizado** para validación de usuarios
- **JWT (JSON Web Tokens)** para proteger endpoints

Esto se puede extender fácilmente en el futuro.

---

## 🐳 Docker (estructura presente)

El proyecto contiene:

- `docker-compose.yml`
- `Dockerfile.api`
- `Dockerfile.client`

⚠️ Actualmente no está funcional. Se recomienda completar la configuración y resolver errores pendientes para despliegue con contenedores.

---

## 👨‍💻 Autor

Desarrollado por **Luciano Leonel Gomez Cherino**  
Contacto: *mail Lucianolgomez@gmail.com > cel : 1168473930*


