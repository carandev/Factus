using Factus.SDK.Models.Payrolls;

namespace Factus.SDK.Validation;

/// <summary>
/// Valida reglas condicionalmente obligatorias de nómina electrónica para
/// <see cref="CreatePayrollRequest"/> que la API Factus no valida localmente antes del envío.
/// </summary>
/// <remarks>
/// La validación es opt-in: ningún método de este tipo se invoca automáticamente desde
/// <c>CreatePayrollAsync</c>. El llamador decide si invoca <see cref="Validate"/> antes de enviar.
/// Cubre únicamente las seis reglas confirmadas documentalmente; no valida la totalidad de las
/// categorías de devengados/deducciones ni impone una regla genérica de "objeto presente
/// implica todos los campos internos obligatorios" (ver especificación, requisito "Non-Goals").
/// </remarks>
public static class CreatePayrollRequestValidator
{
    private static readonly HashSet<string> TransferPaymentMethodCodes = new(StringComparer.Ordinal)
    {
        "42", "47", "98"
    };

    /// <summary>
    /// Valida la solicitud contra todas las reglas condicionalmente obligatorias aplicables.
    /// </summary>
    /// <param name="request">La solicitud de creación de nómina a validar.</param>
    /// <returns>Un <see cref="FactusValidationResult"/> con todas las violaciones encontradas.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public static FactusValidationResult Validate(CreatePayrollRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new List<FactusValidationError>();

        ValidateTopLevelRequired(request, errors);
        ValidateBankFieldsRequired(request, errors);
        ValidateOvertimeFieldsRequired(request, errors);
        ValidateHealthPensionFieldsRequired(request, errors);
        ValidateSeveranceFundPercentageRequired(request, errors);
        ValidateServiceBonusQuantityRequired(request, errors);
        ValidateLeaveAmountRequired(request, errors);

        return new FactusValidationResult(errors);
    }

    private static void ValidateTopLevelRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        if (string.IsNullOrWhiteSpace(request.ReferenceCode))
        {
            errors.Add(new FactusValidationError(
                "reference_code.required", "reference_code", "reference_code is required."));
        }

        if (request.SettlementPeriod is null)
        {
            errors.Add(new FactusValidationError(
                "settlement_period.required", "settlement_period", "settlement_period is required."));
        }

        if (request.Worker is null)
        {
            errors.Add(new FactusValidationError(
                "worker.required", "worker", "worker is required."));
        }

        if (request.Payment is null)
        {
            errors.Add(new FactusValidationError(
                "payment.required", "payment", "payment is required."));
        }

        if (request.Accruals is null)
        {
            errors.Add(new FactusValidationError(
                "accruals.required", "accruals", "accruals is required."));
        }
    }

    private static void ValidateBankFieldsRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        var payment = request.Payment;
        if (payment is null)
            return;

        if (payment.PaymentMethodCode is null || !TransferPaymentMethodCodes.Contains(payment.PaymentMethodCode))
            return;

        if (string.IsNullOrWhiteSpace(payment.BankName))
        {
            errors.Add(new FactusValidationError(
                "payment.bank_name.required",
                "payment.bank_name",
                $"payment.bank_name is required when payment_method_code is \"{payment.PaymentMethodCode}\"."));
        }

        if (string.IsNullOrWhiteSpace(payment.AccountType))
        {
            errors.Add(new FactusValidationError(
                "payment.account_type.required",
                "payment.account_type",
                $"payment.account_type is required when payment_method_code is \"{payment.PaymentMethodCode}\"."));
        }

        if (string.IsNullOrWhiteSpace(payment.AccountNumber))
        {
            errors.Add(new FactusValidationError(
                "payment.account_number.required",
                "payment.account_number",
                $"payment.account_number is required when payment_method_code is \"{payment.PaymentMethodCode}\"."));
        }
    }

    private static void ValidateOvertimeFieldsRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        var overtime = request.Accruals?.Overtime;
        if (overtime is null)
            return;

        for (var i = 0; i < overtime.Count; i++)
        {
            var entry = overtime[i];
            var path = $"accruals.hora[{i}]";

            if (entry.Quantity is null)
            {
                errors.Add(new FactusValidationError(
                    "accruals.hora[i].quantity.required", $"{path}.quantity", $"{path}.quantity is required."));
            }

            if (string.IsNullOrWhiteSpace(entry.Percentage))
            {
                errors.Add(new FactusValidationError(
                    "accruals.hora[i].percentage.required", $"{path}.percentage", $"{path}.percentage is required."));
            }

            if (string.IsNullOrWhiteSpace(entry.Amount))
            {
                errors.Add(new FactusValidationError(
                    "accruals.hora[i].amount.required", $"{path}.amount", $"{path}.amount is required."));
            }
        }
    }

    private static void ValidateHealthPensionFieldsRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        var deductions = request.Deductions;
        if (deductions is null)
            return;

        ValidatePercentageAmountEntry(deductions.Health, "deductions.salu", errors);
        ValidatePercentageAmountEntry(deductions.Pension, "deductions.pens", errors);
    }

    private static void ValidatePercentageAmountEntry(
        PayrollDeductionPercentageAmount? entry, string path, List<FactusValidationError> errors)
    {
        if (entry is null)
            return;

        if (string.IsNullOrWhiteSpace(entry.Percentage))
        {
            errors.Add(new FactusValidationError(
                $"{path}.percentage.required", $"{path}.percentage", $"{path}.percentage is required."));
        }

        if (string.IsNullOrWhiteSpace(entry.Amount))
        {
            errors.Add(new FactusValidationError(
                $"{path}.amount.required", $"{path}.amount", $"{path}.amount is required."));
        }
    }

    private static void ValidateSeveranceFundPercentageRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        var severanceFund = request.Accruals?.SeveranceFund;
        if (severanceFund is null)
            return;

        for (var i = 0; i < severanceFund.Count; i++)
        {
            var entry = severanceFund[i];

            if (!string.Equals(entry.AccrualTypeCode, "2", StringComparison.Ordinal))
                continue;

            if (!string.IsNullOrWhiteSpace(entry.Percentage))
                continue;

            errors.Add(new FactusValidationError(
                "accruals.cesa[i].percentage.required",
                $"accruals.cesa[{i}].percentage",
                $"accruals.cesa[{i}].percentage is required when accrual_type_code is \"2\"."));
        }
    }

    private static void ValidateServiceBonusQuantityRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        var serviceBonus = request.Accruals?.ServiceBonus;
        if (serviceBonus is null)
            return;

        if (!string.Equals(serviceBonus.AccrualTypeCode, "1", StringComparison.Ordinal))
            return;

        if (serviceBonus.Quantity is not null)
            return;

        errors.Add(new FactusValidationError(
            "accruals.prim.quantity.required",
            "accruals.prim.quantity",
            "accruals.prim.quantity is required when accrual_type_code is \"1\"."));
    }

    private static void ValidateLeaveAmountRequired(CreatePayrollRequest request, List<FactusValidationError> errors)
    {
        var leave = request.Accruals?.Leave;
        if (leave is null)
            return;

        for (var i = 0; i < leave.Count; i++)
        {
            var entry = leave[i];

            if (string.Equals(entry.AccrualTypeCode, "3", StringComparison.Ordinal))
                continue;

            if (!string.IsNullOrWhiteSpace(entry.Amount))
                continue;

            errors.Add(new FactusValidationError(
                "accruals.lice[i].amount.required",
                $"accruals.lice[{i}].amount",
                $"accruals.lice[{i}].amount is required unless accrual_type_code is \"3\"."));
        }
    }
}
