# Cambios

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y las versiones siguen
[SemVer](https://semver.org/lang/es/). Antes de la 1.0 puede haber cambios incompatibles entre versiones menores.

## [0.1.0-beta]

Primera versión pública.

- Clientes para facturas, notas crédito y débito, documentos soporte y sus ajustes, nómina electrónica y
  sus ajustes, recepción de documentos y eventos RADIAN, rangos de numeración, empresa, suscripción y adquirientes.
- Una o varias empresas en la misma aplicación, con `IFactusClientFactory`.
- Token de acceso automático, reutilizado y renovado por cuenta.
- `FactusApiException` con los errores por campo y `FactusAuthenticationException` para credenciales inválidas.
- Reintentos automáticos solo en las consultas.
- Validación previa de facturas y nóminas.
- Tablas de países, monedas, municipios y unidades de medida.
- Compatible con .NET 8 y .NET 10.
