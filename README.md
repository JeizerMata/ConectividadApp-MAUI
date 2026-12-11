# ConectividadApp - .NET MAUI

Aplicacion robusta que consume servicios web (API REST) con verificacion de conectividad, manejo de errores y notificaciones.

## Funcionalidades

- **Verificacion de conectividad**: Usa `Connectivity.Current.NetworkAccess` antes de cada solicitud HTTP
- **Banner en tiempo real**: Suscripcion al evento `ConnectivityChanged` para mostrar/ocultar banner "Sin conexion"
- **Manejo de errores**: Captura `HttpRequestException`, `TaskCanceledException` (timeout) y codigos de estado no exitosos con mensajes claros
- **Boton Reintentar**: Visible cuando ocurre un error, permite reintentar la operacion
- **Notificaciones Toast/Snackbar**: Usa `CommunityToolkit.Maui` para mostrar notificaciones al completar operaciones
- **Consumo API REST**: Consume `dummyjson.com/products` con lista y detalle de productos
- **Patron MVVM**: Con CommunityToolkit.Mvvm

## Tecnologias

- .NET MAUI (.NET 10)
- CommunityToolkit.Mvvm 8.4.0
- CommunityToolkit.Maui 11.1.0 (Toast, Snackbar)
- HttpClient + System.Text.Json
- Shell Navigation

## Tabla de Pruebas

| # | Escenario | Pasos | Resultado Esperado | Resultado Obtenido |
|---|-----------|-------|--------------------|--------------------|
| 1 | Con internet | Abrir la app con conexion activa | Se cargan los productos, aparece Toast "Se cargaron 20 productos" | OK - Productos cargados correctamente |
| 2 | Sin internet | Desactivar WiFi/datos y abrir la app | Aparece banner rojo "Sin conexion", panel naranja con mensaje de error y boton Reintentar | OK - Banner y mensaje de error visibles |
| 3 | Error del servidor | Intentar cargar con URL incorrecta o servidor caido | Muestra panel naranja con "Error de comunicacion con el servidor" y boton Reintentar | OK - Mensaje de error claro con opcion de reintentar |
| 4 | Reconexion | Activar WiFi/datos estando sin conexion | Banner rojo desaparece automaticamente, se recargan los productos | OK - Reconexion detectada en tiempo real |
| 5 | Timeout | Conexion lenta o servidor sin respuesta | Muestra "La solicitud tardo demasiado" con boton Reintentar | OK - Mensaje de timeout correcto |

## Capturas

### Banner sin conexion
*(Captura del banner rojo "Sin conexion a internet" visible en la parte superior)*

### Mensaje de error con Reintentar
*(Captura del panel naranja con mensaje de error y boton Reintentar)*

### Notificacion Toast
*(Captura del Toast "Se cargaron 20 productos" en la parte inferior)*

### Lista de productos cargada
*(Captura de la lista de productos cargada exitosamente)*
