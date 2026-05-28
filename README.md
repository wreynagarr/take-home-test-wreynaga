# Loan Management System

Sistema para gestionar solicitudes de préstamo y pagos.

- Backend: .NET 10 Web API (Clean Architecture, CQRS con MediatR, EF Core).
- Frontend: Angular 21 (SPA), servido en producción con nginx.
- Base de datos: SQLite por defecto (sin configuración); SQL Server opcional.
- Autenticación: JWT. La aplicación requiere iniciar sesión.

---

## Requisitos

Elige una de las dos formas de ejecución:

- Con Docker (recomendado): solo necesitas Docker Desktop.
- Sin Docker (local): .NET 10 SDK y Node.js 22.

---

## Ejecutar con Docker (recomendado)

Desde la raíz del repositorio:

```
docker compose up -d --build
```

La primera vez tarda unos minutos (compila la API y construye el frontend).
Verifica que los contenedores estén arriba:

```
docker compose ps
```

Una vez en marcha, abre en el navegador:

- Aplicación web: http://localhost:8088
- API - Swagger:  http://localhost:8080/swagger
- API - Scalar:   http://localhost:8080/scalar

La base de datos se crea sola con datos de ejemplo. El frontend (nginx) reenvía
las llamadas `/api/...` a la API por la red interna de Docker.

Para detener:

```
docker compose down
```

---

## Iniciar sesión

Al abrir la aplicación web se muestra una pantalla de inicio de sesión.
Usa las credenciales de demostración (ya vienen precargadas en el formulario):

- Usuario: `admin`
- Contraseña: `Admin@123`

Tras iniciar sesión verás el listado de préstamos y podrás crear préstamos y
registrar pagos. El botón "Sign out" cierra la sesión.

> El usuario administrador se crea automáticamente al arrancar la API.
> Estas credenciales son solo para la demo; en producción se configuran por
> variables de entorno.

---

## Ejecutar sin Docker (local)

### Backend

```
cd backend
dotnet run --project src/LoanManagement.Service.WebAPI
```

- API:     http://localhost:8080
- Swagger: http://localhost:8080/swagger
- Scalar:  http://localhost:8080/scalar

Usa SQLite (archivo creado automáticamente con datos de ejemplo).

### Frontend

```
cd frontend/loan-app
npm install
npm start
```

- Aplicación: http://localhost:4200

---

## Probar la API

Los endpoints de `/loans` requieren un token JWT. Primero inicia sesión para
obtener el token y luego envíalo en la cabecera `Authorization: Bearer <token>`.
En Swagger (http://localhost:8080/swagger) puedes pulsar "Authorize" y pegar el
token; Scalar también incluye un cliente para enviar peticiones.

Endpoints disponibles:

| Método | Ruta                  | Auth | Descripción                          |
|--------|-----------------------|------|--------------------------------------|
| POST   | `/auth/login`         | No   | Devuelve un token JWT                |
| GET    | `/loans`              | Sí   | Lista todos los préstamos            |
| GET    | `/loans/{id}`         | Sí   | Obtiene un préstamo por su ID        |
| POST   | `/loans`              | Sí   | Crea una solicitud de préstamo       |
| POST   | `/loans/{id}/payment` | Sí   | Aplica un pago al saldo del préstamo |

### 1) Iniciar sesión y obtener el token

```
curl -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d "{ \"username\": \"admin\", \"password\": \"Admin@123\" }"
```

Respuesta:

```json
{ "token": "eyJ...", "expiresAt": "...", "username": "admin", "role": "Admin" }
```

### 2) Usar el token en las llamadas a /loans

```
curl http://localhost:8080/loans \
  -H "Authorization: Bearer <token>"

curl -X POST http://localhost:8080/loans \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d "{ \"amount\": 5000, \"applicantName\": \"Maria Silva\" }"
```

Cuerpo para registrar un pago (`POST /loans/{id}/payment`):

```json
{ "amount": 500.00 }
```

Notas:
- Sin token, los endpoints de `/loans` responden 401.
- Validaciones: el monto debe ser mayor que 0 y el nombre es obligatorio;
  en caso contrario la API responde 400 con los mensajes de error.

---

## Ejecutar con SQL Server (opcional)

En lugar de SQLite, levanta el stack con SQL Server:

```
docker compose -f docker-compose.sqlserver.yml up -d --build
```

Incluye tres servicios: base de datos (SQL Server 2022), API y frontend.
La API espera a que la base esté lista antes de arrancar.

---

## Ejecutar las pruebas

Requiere el .NET 10 SDK:

```
cd backend
dotnet test
```

Cubre los casos de uso (crear préstamo, listar, procesar pago) y reglas de validación.

---

## Estructura del proyecto

```
backend/
  src/
    LoanManagement.Domain          Entidades y reglas de negocio
    LoanManagement.App             Casos de uso (CQRS/MediatR), validadores
    LoanManagement.Infra           Persistencia con EF Core (SQLite/SQL Server)
    LoanManagement.Service.WebAPI  Controladores REST, middleware, configuracion
  tests/
    LoanManagement.UnitTests       Pruebas unitarias (xUnit)
frontend/
  loan-app                         Aplicacion Angular
docker-compose.yml                 Stack principal (API + frontend, SQLite)
docker-compose.sqlserver.yml       Stack con SQL Server
```

---

## Problemas comunes

- Error al iniciar por un puerto ocupado (por ejemplo, "bind ... access permissions"
  en el puerto 80 en Windows): cambia el mapeo de puertos en `docker-compose.yml`
  (por ejemplo `"8090:80"`) y vuelve a ejecutar.
- El listado aparece vacío justo tras arrancar: la API todavía está iniciando;
  espera unos segundos y refresca. Revisa los logs con `docker compose logs -f api`.
- Reconstruir desde cero: `docker compose down -v` y luego `docker compose up -d --build`.
