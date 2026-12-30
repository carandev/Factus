namespace Factus.Client.Services;

/// <summary>
/// Ejecuta todas las consultas posibles: los listados y, con el primer documento de cada uno, sus
/// detalles y descargas. No crea, modifica ni elimina nada.
/// </summary>
public static class QuerySweep
{
    public static async Task RunAsync(FactusSession session, Action<Operation> onStart, CancellationToken cancellationToken)
    {
        foreach (var module in Catalog.Groups.SelectMany(g => g.Modules))
        {
            object? first = null;

            foreach (var operation in module.Operations.Where(o => o.RunsUnattended))
            {
                cancellationToken.ThrowIfCancellationRequested();
                onStart(operation);

                var arguments = operation.Parameters.Select(p => OperationArgument.Create(p).Value).ToArray();
                var result = await session.ExecuteAsync(operation, arguments);

                if (operation.Slug == "listar" && ResponseReader.AsList(result.Value) is { Items.Count: > 0 } page)
                    first = page.Items[0];
            }

            if (first is null)
                continue;

            foreach (var operation in module.Operations.Where(o => o.Kind == OperationKind.Query && o.Parameters.Count == 1 && !o.RunsUnattended))
            {
                if (DocumentLinks.KeyOf(first, operation) is not { } key)
                    continue;

                cancellationToken.ThrowIfCancellationRequested();
                onStart(operation);
                await session.ExecuteAsync(operation, [key]);
            }
        }
    }
}
