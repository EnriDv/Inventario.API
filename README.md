# Sales.API — README

## Configuración
- Archivo: `appsettings.json`
- Valores importantes:
  - `ConnectionStrings:DefaultConnection` — cadena Postgres


## Base de datos (rápido)
1. Crear la base:

```
dotnet ef database update --project Inventario.API
```

## Compilar y ejecutar
```bash
cd Inventario.API
dotnet restore
dotnet build
dotnet run
```

Swagger: `http://localhost:5026/swagger`