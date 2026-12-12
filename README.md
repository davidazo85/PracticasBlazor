# Prácticas C# con Blazor

## Ejemplo realizar scaffolding desde base de datos con entity framework

```bash
dotnet ef dbcontext scaffold "Host=localhost;Port=5433;Database=practicas;Username=usr_practicas;Password=Mipassword;Search Path=subvenciones,public" Npgsql.EntityFrameworkCore.PostgreSQL --context AppDbContext --context-dir Data --output-dir Models --no-onconfiguring
```

