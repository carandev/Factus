using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Invoices.Enums;
using Factus.SDK.Utils;

namespace Factus.SDK.Validation;

/// <summary>
/// Valida reglas condicionalmente obligatorias de DIAN para <see cref="CreateInvoiceRequest"/>
/// que la API Factus no valida localmente antes del envío.
/// </summary>
/// <remarks>
/// La validación es opt-in: ningún método de este tipo se invoca automáticamente desde
/// <c>CreateInvoiceAsync</c>. El llamador decide si invoca <see cref="Validate"/> antes de enviar.
/// </remarks>
public static class CreateInvoiceRequestValidator
{
    private static readonly HashSet<string> HealthRequiredOperationTypes = new(StringComparer.Ordinal)
    {
        FactusOperationTypes.HealthCufe,
        FactusOperationTypes.HealthReport,
        FactusOperationTypes.HealthWithoutContribution
    };

    private static readonly HashSet<string> MandateRequiredOperationTypes = new(StringComparer.Ordinal)
    {
        FactusOperationTypes.Mandates,
        FactusOperationTypes.HealthCollection
    };

    private static readonly HashSet<string> AllowedTransportAdditionalPropertyCodes = new(StringComparer.Ordinal)
    {
        "01", "02", "03"
    };

    private static readonly HashSet<string> AllowedTransportUnitMeasureCodes = new(StringComparer.Ordinal)
    {
        "KGM", "GLL"
    };

    private static readonly HashSet<string> AllowedCollectionConceptCodes = new(StringComparer.Ordinal)
    {
        "COP", "CUO", "PAC"
    };

    /// <summary>
    /// Valida la solicitud contra todas las reglas condicionalmente obligatorias aplicables.
    /// </summary>
    /// <param name="request">La solicitud de creación de factura a validar.</param>
    /// <returns>Un <see cref="FactusValidationResult"/> con todas las violaciones encontradas.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public static FactusValidationResult Validate(CreateInvoiceRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new List<FactusValidationError>();

        ValidateHealthRequired(request, errors);
        ValidateBeneficiaryRequired(request, errors);
        ValidateItemMandateRequired(request, errors);
        ValidateItemCollectionConcept(request, errors);
        ValidateTransportAdditionalProperties(request, errors);
        ValidateHealthContractRequired(request, errors);
        ValidateContingencyNumberingRange(request, errors);

        return new FactusValidationResult(errors);
    }

    private static void ValidateHealthRequired(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (request.Health is not null)
            return;

        if (!HealthRequiredOperationTypes.Contains(request.OperationType))
            return;

        errors.Add(new FactusValidationError(
            "health.required",
            "health",
            $"health is required when operation_type is \"{request.OperationType}\"."));
    }

    private static void ValidateBeneficiaryRequired(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (request.Beneficiary is not null)
            return;

        if (!string.Equals(request.OperationType, FactusOperationTypes.HealthCollection, StringComparison.Ordinal))
            return;

        errors.Add(new FactusValidationError(
            "beneficiary.required",
            "beneficiary",
            $"beneficiary is required when operation_type is \"{FactusOperationTypes.HealthCollection}\"."));
    }

    private static void ValidateItemMandateRequired(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (!MandateRequiredOperationTypes.Contains(request.OperationType))
            return;

        for (var i = 0; i < request.Items.Count; i++)
        {
            var item = request.Items[i];

            if (!string.Equals(item.SchemeId, "1", StringComparison.Ordinal))
                continue;

            if (item.Mandate is not null)
                continue;

            errors.Add(new FactusValidationError(
                "items[i].mandate.required",
                $"items[{i}].mandate",
                $"items[{i}].mandate is required when scheme_id is \"1\" and operation_type is \"{request.OperationType}\"."));
        }
    }

    private static void ValidateItemCollectionConcept(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (!string.Equals(request.OperationType, FactusOperationTypes.HealthCollection, StringComparison.Ordinal))
            return;

        for (var i = 0; i < request.Items.Count; i++)
        {
            var code = request.Items[i].CollectionConceptCode;
            var path = $"items[{i}].collection_concept_code";

            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add(new FactusValidationError(
                    "items[i].collection_concept_code.required",
                    path,
                    $"{path} is required when operation_type is \"{FactusOperationTypes.HealthCollection}\"."));
            }
            else if (!AllowedCollectionConceptCodes.Contains(code))
            {
                errors.Add(new FactusValidationError(
                    "items[i].collection_concept_code.invalid",
                    path,
                    $"{path} must be one of \"COP\", \"CUO\" or \"PAC\"."));
            }
        }
    }

    private static void ValidateTransportAdditionalProperties(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (!string.Equals(request.OperationType, FactusOperationTypes.Transport, StringComparison.Ordinal))
            return;

        for (var i = 0; i < request.Items.Count; i++)
        {
            var item = request.Items[i];

            if (item.AdditionalProperties is null || item.AdditionalProperties.Count == 0)
            {
                // scheme_id "0" es un servicio adicional, no una remesa: no lleva propiedades.
                if (string.Equals(item.SchemeId, "0", StringComparison.Ordinal))
                    continue;

                errors.Add(new FactusValidationError(
                    "items[i].additional_properties.required",
                    $"items[{i}].additional_properties",
                    $"items[{i}].additional_properties is required when operation_type is \"{FactusOperationTypes.Transport}\", unless scheme_id is \"0\"."));
                continue;
            }

            for (var j = 0; j < item.AdditionalProperties.Count; j++)
            {
                var property = item.AdditionalProperties[j];
                var propertyPath = $"items[{i}].additional_properties[{j}]";

                if (!AllowedTransportAdditionalPropertyCodes.Contains(property.Code))
                {
                    errors.Add(new FactusValidationError(
                        "items[i].additional_properties.code.invalid",
                        $"{propertyPath}.code",
                        $"{propertyPath}.code must be one of \"01\", \"02\" or \"03\"."));
                    continue;
                }

                if (!string.Equals(property.Code, "03", StringComparison.Ordinal))
                    continue;

                if (!TransportPropertyJsonConverter.TryParseInteger(property.Value, out _))
                {
                    errors.Add(new FactusValidationError(
                        "items[i].additional_properties.value.invalid",
                        $"{propertyPath}.value",
                        $"{propertyPath}.value must be an integer when code is \"03\"."));
                }

                if (string.IsNullOrWhiteSpace(property.Quantity))
                {
                    errors.Add(new FactusValidationError(
                        "items[i].additional_properties.quantity.required",
                        $"{propertyPath}.quantity",
                        $"{propertyPath}.quantity is required when code is \"03\"."));
                }
                else if (!TransportPropertyJsonConverter.TryParseInteger(property.Quantity, out _))
                {
                    errors.Add(new FactusValidationError(
                        "items[i].additional_properties.quantity.invalid",
                        $"{propertyPath}.quantity",
                        $"{propertyPath}.quantity must be an integer when code is \"03\"."));
                }

                if (string.IsNullOrWhiteSpace(property.UnitMeasureCode))
                {
                    errors.Add(new FactusValidationError(
                        "items[i].additional_properties.unit_measure_code.required",
                        $"{propertyPath}.unit_measure_code",
                        $"{propertyPath}.unit_measure_code is required when code is \"03\"."));
                }
                else if (!AllowedTransportUnitMeasureCodes.Contains(property.UnitMeasureCode))
                {
                    errors.Add(new FactusValidationError(
                        "items[i].additional_properties.unit_measure_code.invalid",
                        $"{propertyPath}.unit_measure_code",
                        $"{propertyPath}.unit_measure_code must be \"KGM\" or \"GLL\"."));
                }
            }
        }
    }

    private static void ValidateHealthContractRequired(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (request.Health is null)
            return;

        var hasContractNumber = !string.IsNullOrWhiteSpace(request.Health.ContractNumber);
        var hasWithoutContractCode = !string.IsNullOrWhiteSpace(request.Health.WithoutContractCode);

        if (hasContractNumber && hasWithoutContractCode)
        {
            errors.Add(new FactusValidationError(
                "health.contract.exclusive",
                "health.without_contract_code",
                "health.without_contract_code must not be set when health.contract_number is set."));
        }

        if (hasContractNumber || hasWithoutContractCode)
            return;

        errors.Add(new FactusValidationError(
            "health.contract.required",
            "health",
            "health.without_contract_code is required when health.contract_number is not set."));
    }

    private static void ValidateContingencyNumberingRange(CreateInvoiceRequest request, List<FactusValidationError> errors)
    {
        if (request.Document != "03" || request.NumberingRangeId is not null)
            return;

        errors.Add(new FactusValidationError(
            "numbering_range_id.required",
            "numbering_range_id",
            "numbering_range_id is required when document is \"03\"."));
    }
}
