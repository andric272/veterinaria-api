# VeterinariaApi - Proyecto Final Módulo 3

API REST en ASP.NET Core con Entity Framework Core y SQL Server para el registro de dueños y mascotas.

## Base de datos

Ejecutar el script [VeterinariaBD.sql](VeterinariaBD.sql) en SQL Server antes de iniciar la API.

## Endpoints

- `POST /api/duenos` — Registrar un dueño (HTTP 201)
- `GET /api/duenos` — Listar todos los dueños (HTTP 200)
- `POST /api/mascotas` — Registrar una mascota (HTTP 201 / HTTP 404 si el dueño no existe)
- `GET /api/mascotas` — Listar todas las mascotas con `NombreDueno` (HTTP 200)
- `GET /api/mascotas?idDueno=1` — Filtrar mascotas por dueño (HTTP 200)
- `DELETE /api/mascotas/1` — Eliminar una mascota por ID (HTTP 204 / HTTP 404 si no existe)

## Pruebas

Se incluye el archivo [VeterinariaApi/VeterinariaApi.http](VeterinariaApi/VeterinariaApi.http) con todos los casos de prueba obligatorios.
