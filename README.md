\# MasterLoyalty - Examen Desarrollador .NET



Sistema de comercio electrónico con API .NET 10, Angular 21 y SQL Server 2022, todo dockerizado.



\## Requisitos



\- Docker Desktop (con Docker Compose v2)

\- Puertos libres: 1433 (SQL Server), 8080 (API), 4200 (Frontend)



\## Cómo levantar el proyecto



```bash

docker compose up --build -d

La primera vez tarda 3-5 minutos (descarga imágenes y compila).

URLs
Frontend: http://localhost:4200

Swagger API: http://localhost:8080/swagger

SQL Server: localhost,1433 (sa / YourStrong!Passw0rd)

Credenciales de prueba
Rol	Email	         Password
Admin	admin@Admin	 Admin1
Cliente	cliente@cliente  cliente



\## Seed de datos
Si las tablas están vacías tras el arranque, ejecuta el seed:

docker cp seed.sql masterloyalty-sql:/tmp/seed.sql
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong!Passw0rd' -C -d MasterLoyalty -i /tmp/seed.sql
