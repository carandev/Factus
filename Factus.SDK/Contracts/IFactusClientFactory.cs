using Factus.SDK.Utils;

namespace Factus.SDK.Contracts;

/// <summary>
/// Crea clientes para distintas cuentas de Factus en una misma aplicación, por ejemplo una por cada
/// empresa que factura. Las cuentas pueden llegar en cualquier momento, desde una base de datos.
/// </summary>
public interface IFactusClientFactory
{
    /// <summary>
    /// Crea el cliente de una cuenta. Es barato: se puede llamar en cada operación, porque el token se
    /// reutiliza mientras las credenciales sean las mismas y nunca se comparte entre cuentas.
    /// </summary>
    /// <exception cref="ArgumentException">Falta alguna credencial o la URL no es válida.</exception>
    IFactusClient Create(FactusOptions account);
}
