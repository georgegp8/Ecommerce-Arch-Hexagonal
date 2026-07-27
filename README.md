# Mix&Match — E-commerce Hexagonal (.NET 9)

API REST de comercio electrónico de ropa construida con **Arquitectura Hexagonal** (Ports & Adapters), **Clean Architecture** y **CQRS** (MediatR) sobre **.NET 9**.

> Repositorio: [georgegp8/Ecommerce-Arch-Hexagonal](https://github.com/georgegp8/Ecommerce-Arch-Hexagonal)

---

## Descripción

Backend de tienda online (Mix&Match) orientado a catálogo, carrito, ventas, pagos, envíos, descuentos, reseñas y notificaciones. El dominio queda aislado de detalles de infraestructura mediante puertos y adaptadores.

---

## Stack

| Tecnología | Uso |
|---|---|
| .NET 9 / ASP.NET Core | API HTTP |
| Entity Framework Core + PostgreSQL | Persistencia |
| MediatR + FluentValidation | CQRS y validación |
| JWT (RSA) + BCrypt | Autenticación |
| Redis | Caché |
| SMTP / MercadoPago · PayPal | Emails y pagos |
| Docker Compose | PostgreSQL + Redis |
| Swagger | Documentación |

---

## Arquitectura

```
MixAndMatch.sln
├── MixAndMatch.Domain/           # Entidades, Value Objects, Ports
├── MixAndMatch.Application/      # Commands, Queries, Handlers, DTOs
├── MixAndMatch.Infrastructure/   # EF Core, Redis, SMTP, pagos (Adapters)
└── MixAndMatch.Api/              # Controllers, Program.cs, Swagger
```

**Dependencias:** `Api → Infrastructure → Application → Domain`  
El Domain no depende de capas externas.

---

## Módulos

| Módulo | Alcance |
|---|---|
| Identity | Registro, login JWT, Google, recuperación de contraseña |
| Catalog | Prendas, categorías, marcas, tallas, imágenes |
| Cart | Carrito por usuario |
| Orders | Ventas y ciclo de pedido |
| Payment | Pasarelas (MercadoPago / PayPal) |
| Shipping | Envíos y tracking |
| Discounts | Descuentos y códigos promocionales |
| Reviews | Reseñas y moderación |
| Notifications | Emails transaccionales |

---

## Inicio rápido

### Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) + Docker Compose

### Clonar

```bash
git clone https://github.com/georgegp8/Ecommerce-Arch-Hexagonal.git
cd Ecommerce-Arch-Hexagonal
```

### Infraestructura local

```bash
docker compose up -d
```

Servicios:

- PostgreSQL → `localhost:5435`
- Redis → `localhost:6380`

### Configuración

Copia `.env.example` si aplica y configura `MixAndMatch.Api/appsettings.Development.json` (no se versiona):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5435;Database=mixandmatch;Username=postgres;Password=postgres"
  }
}
```

### Migraciones y arranque

```bash
dotnet ef database update --project MixAndMatch.Infrastructure --startup-project MixAndMatch.Api
dotnet run --project MixAndMatch.Api
```

Swagger: `http://localhost:5221`

---

## Ramas principales

| Rama | Tema |
|---|---|
| `main` | Integración estable |
| `feat/auth` | Autenticación e identidad |
| `feat/catalogo` | Catálogo de prendas |
| `feat/carrito-venta` | Carrito y ventas |
| `feat/descuentos` | Descuentos y promos |
| `feat/envios` | Envíos |
| `feat/notification` | Notificaciones |
| `feat/resenias-busqueda` | Reseñas y búsqueda |

---

## Documentación adicional

- `docs/` — contratos y flujos por módulo (auth, prendas, carrito, ventas, pago, envío, admin…)
- `HEXAGONAL_CSHARP.md` — guía de arquitectura
- `GUIA_NUEVO_MODULO.md` / `ESTANDAR_MODULOS.md` — convenciones de implementación

---

## Integrantes

| N° | Apellidos y Nombres |
|----|---------------------|
| 1 | Cama Quea, Luz Clarita |
| 2 | Estrada Perez, Alexander Willian |
| 3 | Guerra Pacheco, George Miky |
| 4 | Huillca Pumachara, Yhon Italo |
| 5 | Quispe Quispe, Diego Zahid |
| 6 | Yucra Quispe, Angel Sebastian |

---

## Licencia

Uso académico / del equipo del proyecto. Consulta a los mantenedores antes de redistribuir.
