# ☕ CavoshCafe API

API desarrollada en **C# / .NET 8**, con **Entity Framework Core** y **SQL Server**, siguiendo el enfoque **Database First**.  
La migración incluida crea la base de datos y las tablas, **sin insertar datos**.

---

## 🚀 Requisitos

- .NET 8 SDK  
- SQL Server (LocalDB, Express o Docker)  
- Git  
- EF Core CLI (`dotnet tool install --global dotnet-ef`)

---

## 📦 Clonar el repositorio

```bash
git clone https://github.com/PacoChinchay/CavoshCafe_API.git
cd CavoshCafe_API
dotnet restore
```

Ejecuta estos comandos desde la Consola del Administrador de Paquetes o terminal del proyecto:
```bash
Add-Migration InitialCreate
Update-Database
```

Puedes agregar productos mediante una petición POST al endpoint /api/products
```bash
curl -X POST "https://localhost:5001/api/products" ^
  -H "Content-Type: application/json" ^
  -d "{
    \"name\": \"Café Molido 250g\",
    \"description\": \"Café arábica premium\",
    \"price\": 12.5,
    \"isAvailable\": true,
    \"imageUrl\": \"https://ejemplo.com/cafe.jpg\"
  }"
```

O directamente desde SQL Server:
```bash
INSERT INTO Products (Name, Description, Price, IsAvailable, ImageUrl)
VALUES ('Café Molido 250g', 'Café arábica premium', 12.50, 1, 'https://ejemplo.com/cafe.jpg');
```

## 🧠 Notas

- La migración solo crea la estructura (DB + tablas).
- No inserta datos automáticamente.
- Puedes crear nuevas migraciones si cambias las entidades.

## ✍️ Autor PACODEV
