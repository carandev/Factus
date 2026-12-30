using System.Net;
using System.Text.Json;
using Factus.SDK.Exceptions;
using Factus.SDK.Utils;

namespace Factus.SDK.Helpers;

/// <summary>
/// Interpreta las respuestas de Factus de forma consistente: un código de error siempre lanza
/// <see cref="FactusApiException"/>, aunque el cuerpo tenga la forma de la respuesta esperada.
/// Si la respuesta fue exitosa pero el cuerpo no se pudo interpretar, también lanza: la operación
/// pudo haberse ejecutado en Factus, y retornar null invitaría a reintentar y duplicar el documento.
/// </summary>
internal static class FactusResponseParser
{
    // El cuerpo trae datos personales y suele terminar en los registros: basta con el inicio.
    private const int MaxBodyInMessage = 500;

    public static T? ParseOrThrow<T>(HttpResponseMessage response, string content)
    {
        if (!response.IsSuccessStatusCode)
            throw new FactusApiException(response.StatusCode, content);

        if (response.StatusCode == HttpStatusCode.NoContent)
            return default;

        JsonException? parseError = null;
        try
        {
            if (JsonSerializer.Deserialize<T>(content, FactusJson.Default) is { } result)
                return result;
        }
        catch (JsonException ex)
        {
            parseError = ex;
        }

        throw new JsonException(
            $"Factus respondió con éxito ({(int)response.StatusCode}) pero el cuerpo no se pudo interpretar como {typeof(T).Name}. "
            + $"La operación pudo haberse ejecutado: verifique antes de reintentar. Cuerpo: {(content.Length > MaxBodyInMessage ? content[..MaxBodyInMessage] + "…" : content)}",
            parseError);
    }
}
