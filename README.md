# PetCare.Web

Aplicación Blazor Web App con interactividad de servidor y .NET 10 para buscar servicios de cuidado de mascotas, gestionar perfiles y administrar reservas mediante PetCare.Api.

## Ejecutar en Rider o PowerShell

1. Inicia PetCare.Api con el perfil HTTPS desde la carpeta de su solución. La API necesita su propia configuración JWT y acceso a PostgreSQL.

   ```powershell
   dotnet run --project PetCare.Api --launch-profile https
   ```

2. Abre `PetCare.Web.slnx` en Rider y ejecuta el perfil **https**. También puedes iniciarlo desde la carpeta de la solución web.

   ```powershell
   dotnet restore
   dotnet build
   dotnet run --project PetCare.Web --launch-profile https
   ```

3. Abre `https://localhost:7018`. Usa **Iniciar sesión** con una cuenta activa. **Regístrate** permite crear una cuenta y **Explorar servicios** abre el catálogo público.

## Dirección de la API

`PetCare.Web/appsettings.json` contiene la dirección usada por todos los servicios.

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7247/"
  }
}
```

Puedes sobrescribirla en `appsettings.Development.json` o con la variable de entorno `ApiSettings__BaseUrl`. Reinicia la web al cambiarla. La dirección debe ser HTTPS, accesible desde el servidor Blazor y tener un certificado de confianza. El frontend utiliza la validación TLS predeterminada.

## Pantallas

| Acceso | Rutas | Operaciones |
| --- | --- | --- |
| Público | `/`, `/ingresar`, `/registro` | Alta de usuario e inicio de sesión por correo y contraseña. |
| Público | `/buscar`, `/prestador/{id}` | Búsqueda por categoría y nombre, perfil comercial, promedio y opiniones. Precios, servicios y horarios requieren iniciar sesión. |
| Cliente | `/inicio`, `/perfil`, `/mascotas` | Panel, perfil personal y administración de mascotas. |
| Cliente | `/reservar/{prestador}`, `/reservar/{prestador}/{servicio}` | Selección de servicio, mascota, fecha y franja disponible. La API calcula el precio, la hora final y el estado. |
| Cliente | `/reservas`, `/reservas/{id}` | Listado, resumen persistido, cancelación con motivo y administración de calificaciones de reservas completadas. |
| Prestador | `/inicio`, `/perfil`, `/negocio`, `/servicios`, `/disponibilidad`, `/agenda` | Panel, perfiles personal y comercial, gestión de servicios, horarios semanales y cambios de estado de reservas. |

## Sesión JWT

`POST Auth/login` recibe `correo` y `contrasena`. Devuelve un `Result<LoginResponse, int>` con `token`, `expiraUtc`, `id`, `nombre`, `correo` y `tipoUsuario` dentro de `value`. El access token se guarda en el navegador con la clave **petcare.access_token**.

- `Authentication/TokenStorageService.cs` y `wwwroot/js/session.js` gestionan el almacenamiento. Al cambiar de cuenta o salir, las demás pestañas de ese origen recargan su circuito.
- `Authentication/AccessToken.cs` lee los claims emitidos por la API. Usa `ClaimTypes.NameIdentifier`, `ClaimTypes.Name`, `ClaimTypes.Email`, `ClaimTypes.Role`, el claim numérico `TipoUsuario` y `exp`. Los perfiles son Cliente (1) y Prestador (2).
- `Authentication/JwtSession.cs` mantiene el principal de cada circuito y avisa a Blazor cuando cambia. `Components/Routes.razor` espera al navegador para recuperar el token y consulta `User/me` antes de montar pantallas privadas con una sesión restaurada. La API valida la firma y los permisos.
- `Services/ApiClient.cs` obtiene el JWT de la sesión actual y añade `Authorization: Bearer` al mensaje individual para cualquier verbo HTTP protegido. Las llamadas públicas se identifican explícitamente. La fábrica comparte el transporte, mientras que cada circuito utiliza su propio servicio de sesión. El cliente limita el destino a la base configurada y desactiva el seguimiento automático de redirecciones.
- Al vencer `exp` o recibir un 401 en una operación protegida, se descarta la credencial de esa solicitud y se regresa al login. Un 403 muestra el error de permisos y conserva la sesión. Un 401 de login presenta el mensaje devuelto por la API.
- El cierre de sesión es local. PetCare.Api expone el login y carece de operaciones de renovación o revocación. Al salir se elimina la credencial del navegador y se abre un circuito nuevo. La expiración original de un JWT ya emitido sigue dependiendo de la API.

**Decisión del MVP.** Se usa localStorage para conservar la sesión entre visitas. Un script que se ejecute en el mismo origen puede acceder a ese almacenamiento. Para producción conviene evaluar una sesión gestionada por el servidor con cookies HttpOnly. La contraseña, el hash, los secretos de firma y los refresh tokens quedan fuera del almacenamiento del frontend.

## Servicios y contratos

| Servicio | Rutas relativas a la API |
| --- | --- |
| Auth | `POST Auth/login` |
| User | `POST User/insert`, `GET User/me`, `PUT User/update` |
| Pet | `GET Pet/get`, `GET Pet/get/{id}`, `POST Pet/insert`, `PUT Pet/update/{id}`, `PATCH Pet/activate/{id}`, `PATCH Pet/deactivate/{id}`, `DELETE Pet/delete/{id}` |
| Category | `GET Category/get?active=true` |
| Provider | `GET Provider/get` con filtros, `GET Provider/get/{id}`, `GET Provider/me`, `POST Provider/insert`, `PUT Provider/update/{id}` |
| Service | `GET Service/get/{id}`, `GET Service/get/provider/{providerId}`, `POST Service/insert`, `PUT Service/update/{id}`, `PATCH Service/activate/{id}`, `PATCH Service/deactivate/{id}`, `DELETE Service/delete/{id}` |
| Availability | `GET Availability/get/provider/{providerId}`, `GET Availability/slots/provider/{providerId}/service/{serviceId}?fecha=yyyy-MM-dd`, `POST Availability/insert`, `PUT Availability/update/{id}`, `PATCH Availability/activate/{id}`, `PATCH Availability/deactivate/{id}`, `DELETE Availability/delete/{id}` |
| Reservation | `GET Reservation/get/client`, `GET Reservation/get/provider`, `GET Reservation/get/{id}`, `POST Reservation/insert`, `PATCH Reservation/confirm/{id}`, `PATCH Reservation/reject/{id}`, `PATCH Reservation/cancel/{id}`, `PATCH Reservation/complete/{id}` |
| Review | `GET Review/get/provider/{providerId}`, `GET Review/average/provider/{providerId}`, `GET Review/get/reservation/{reservationId}`, `POST Review/insert`, `PUT Review/update/{id}`, `DELETE Review/delete/{id}` |

El backend resuelve el propietario desde el token. La creación de un servicio o bloque horario envía sus datos comerciales. La reserva conserva `mascotaId`, `prestadorId` y `servicioId` para identificar los recursos seleccionados. El perfil comercial se obtiene mediante `Provider/me`.

## Límites de los contratos actuales

- La agenda recibe los identificadores de mascota y cliente. La API limita la consulta individual de mascotas al propietario y la reserva no incluye los nombres. La agenda identifica esos registros por su número.
- `POST Reservation/insert` devuelve un mensaje sin ID. Tras el alta se acusa recibo y el cliente puede consultar la reserva persistida desde su listado.
- Las operaciones privadas del perfil comercial, incluida `Provider/me`, conservan el filtro `DevelopmentOnly` de la API. Fuera de Development ese filtro responde 401 incluso con credenciales vigentes, lo que activa el manejo de sesión inválida de la web.

## Verificación de esta integración

La compilación Release terminó con cero errores y cero advertencias. Los 45 contratos utilizados por el frontend coincidieron con OpenAPI en verbo, ruta y acceso público o protegido. Se ejecutaron las 418 pruebas disponibles de PetCare.Api. La solución web carece de un proyecto propio de pruebas automatizadas.

En Edge se verificaron la conexión HTTPS, el catálogo y registro públicos, el mensaje real de credenciales incorrectas, la ausencia de token después del rechazo, la eliminación de un valor malformado al restaurar la sesión y la redirección de diez rutas privadas. Las consultas protegidas sin credenciales devolvieron 401 y las consultas públicas de categorías y prestadores devolvieron 200.

La verificación fue de solo lectura. Sin credenciales de una cuenta activa, quedan pendientes las pruebas de navegador con login exitoso, persistencia y vencimiento de un JWT válido, aislamiento entre cuentas autenticadas, 403 con sesión activa, cierre de una sesión real y operaciones privadas de cliente o prestador.
