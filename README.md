# Mini PideYa

## Integrantes

| Nombre | Carné |
|---|---|
| José Antonio García Roca | 202401166 |
| Pablo Daniel Solares Samayoa | 202400044 |
| Ángel Emanuel Rodríguez Corado | 202404856 |

## Ejecución

Desde la carpeta que contiene MiniPideYa.slnx, con el SDK de .NET 10 instalado, ejecuta

```sh
dotnet restore MiniPideYa.slnx
dotnet run --project Web/Web.csproj --urls http://localhost:5080
```

Abre http://localhost:5080. EF Core crea Web/menu.db y carga cuatro productos al iniciar por primera vez.

| Carné de demostración | Clave |
|---|---|
| 202400044 | pan15 |
| 202400045 | cafe6 |

## Trazabilidad

| Historia | Acción de PedidosController | Servicio y datos | Vista en Web/Views/Pedidos |
|---|---|---|---|
| HU-01 · Armar pedido | GET Armar y POST Armar | PedidoService.MenuAsync y CrearAsync → Cafeteria.ActivosAsync y GuardarAsync | Armar.cshtml |
| HU-05 · Mis pedidos | GET MisPedidos | PedidoService.DelDiaAsync → Cafeteria.ConsultarAsync | MisPedidos.cshtml |

El formulario admite hasta 20 unidades por producto. El servidor toma los precios del catálogo y exige al menos una unidad. Al guardar, redirige a MisPedidos (POST → Redirect → GET). Recargar esa página conserva el mismo pedido.

El historial usa el carné de la sesión y el día de Guatemala (UTC−6). Los pedidos nuevos quedan en preparación. Para simular la entrega desde un editor SQLite, ejecuta en Web/menu.db y actualiza Mis pedidos.

```sql
UPDATE Pedidos SET Estado = 'Listo' WHERE Id = (SELECT MAX(Id) FROM Pedidos);
```

La gestión de cocina queda fuera de estas dos historias. Las cuentas fijas sirven para la demostración local.
