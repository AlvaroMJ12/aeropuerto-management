# Aeropuerto Management

Proyecto personal para practicar desarrollo backend con .NET y despliegue en Azure. Es una API para gestionar vuelos y aeropuertos. Sigue en desarrollo.

## Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 con PostgreSQL (Npgsql)
- Swagger para documentar y probar la API
- xUnit para los tests
- Pendiente: Angular para el frontend y Azure para el despliegue

## Estructura

La solución está dividida en capas, y cada una solo conoce a las de dentro:

```
src/
  Aeropuerto.Domain          entidades (Vuelo, Aerodromo)
  Aeropuerto.Application     DTOs e interfaces (IVueloRepository)
  Aeropuerto.Infrastructure  DbContext, repositorios y migraciones
  Aeropuerto.Api             controladores y configuración
tests/
  Aeropuerto.Tests
```

Los repositorios se registran en `Program.cs` y se inyectan en los controladores, que trabajan con DTOs en lugar de exponer las entidades directamente.

## Requisitos

- .NET SDK 8
- PostgreSQL
- La herramienta de migraciones: `dotnet tool install --global dotnet-ef`

## Puesta en marcha

Clonar el repositorio:

```bash
git clone https://github.com/alvaromj12/aeropuerto-management.git
cd aeropuerto-management
```

Si usas Linux o WSL2, PostgreSQL hay que arrancarlo a mano:

```bash
sudo service postgresql start
```

### Cadena de conexión

La contraseña no está en el repositorio. En desarrollo se guarda con User Secrets:

```bash
cd src/Aeropuerto.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:AeropuertoDb" "Host=localhost;Port=5432;Database=aeropuerto_db;Username=postgres;Password=<tu_password>"
cd ../..
```

Los secretos son locales a cada máquina, así que hay que repetir este paso en cada equipo donde se trabaje.

### Base de datos

```bash
dotnet ef database update --project src/Aeropuerto.Infrastructure --startup-project src/Aeropuerto.Api
```

Crea la base de datos `aeropuerto_db` y aplica las migraciones.

### Ejecutar

```bash
dotnet run --project src/Aeropuerto.Api
```

Swagger queda en http://localhost:5191/swagger

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | /api/Vuelo | Lista los vuelos |
| GET | /api/Vuelo/{id} | Devuelve un vuelo (404 si no existe) |
| POST | /api/Vuelo | Crea un vuelo con estado Programado |

Ejemplo de cuerpo para el POST:

```json
{
  "numeroVuelo": "IB1234",
  "horaSalida": "2026-09-01T10:00:00Z",
  "horaLlegada": "2026-09-01T12:30:00Z",
  "aeropuertoOrigenId": 1,
  "aeropuertoDestinoId": 2
}
```

Las fechas van en UTC (con la `Z` final) y los aeropuertos indicados tienen que existir ya en la base de datos.

## Tests

```bash
dotnet test
```

## Pendiente

- [x] Estructura en capas
- [x] Entidades Vuelo y Aerodromo con migración inicial
- [x] Controlador de vuelos (GET y POST)
- [ ] Repositorio y controlador de Aerodromo
- [ ] PUT, DELETE y validación
- [ ] Tests unitarios
- [ ] Autenticación con JWT
- [ ] Más entidades (pasajeros, reservas, aerolíneas)
- [ ] Frontend en Angular
- [ ] Despliegue en Azure y CI/CD
- [ ] Notificación de vuelos retrasados con Service Bus o Functions
