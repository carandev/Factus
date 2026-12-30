using Factus.SDK.Models.Payrolls;
using Factus.SDK.Validation;

namespace Factus.SDK.Tests.Validation;

public class CreatePayrollRequestValidatorTests
{
    private static CreatePayrollRequest ValidBaseRequest() => new()
    {
        ReferenceCode = "REF-001",
        NumberingRangeId = "01HXYZ",
        SettlementPeriod = new CreatePayrollSettlementPeriod
        {
            Month = "1",
            Year = "2024",
            PayrollPeriodCode = "1"
        },
        Worker = new CreatePayrollWorker
        {
            IdentificationNumber = "123456"
        },
        Payment = new CreatePayrollPayment
        {
            PaymentMethodCode = "1"
        },
        Accruals = new CreatePayrollAccruals()
    };

    [Fact]
    public void Validate_NullRequest_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => CreatePayrollRequestValidator.Validate(null!));
    }

    [Fact]
    public void Validate_AllTopLevelFieldsPresent_NoRequiredViolations()
    {
        var request = ValidBaseRequest();

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_MissingReferenceCode_ReturnsRequiredViolation()
    {
        var request = ValidBaseRequest();
        request.ReferenceCode = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "reference_code.required");
    }

    [Fact]
    public void Validate_MissingNumberingRangeId_IsAllowed()
    {
        var request = ValidBaseRequest();
        request.NumberingRangeId = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_MissingSettlementPeriod_ReturnsRequiredViolation()
    {
        var request = ValidBaseRequest();
        request.SettlementPeriod = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "settlement_period.required");
    }

    [Fact]
    public void Validate_MissingWorker_ReturnsRequiredViolation()
    {
        var request = ValidBaseRequest();
        request.Worker = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "worker.required");
    }

    [Fact]
    public void Validate_MissingPayment_ReturnsRequiredViolation()
    {
        var request = ValidBaseRequest();
        request.Payment = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "payment.required");
    }

    [Fact]
    public void Validate_MissingAccruals_ReturnsRequiredViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "accruals.required");
    }

    [Theory]
    [InlineData("42")]
    [InlineData("47")]
    [InlineData("98")]
    public void Validate_TransferPaymentMethodMissingBankFields_ReturnsBankFieldViolations(string paymentMethodCode)
    {
        var request = ValidBaseRequest();
        request.Payment!.PaymentMethodCode = paymentMethodCode;
        request.Payment!.BankName = null;
        request.Payment!.AccountType = null;
        request.Payment!.AccountNumber = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "payment.bank_name.required");
        Assert.Contains(result.Errors, e => e.Code == "payment.account_type.required");
        Assert.Contains(result.Errors, e => e.Code == "payment.account_number.required");
    }

    [Fact]
    public void Validate_NonTransferPaymentMethodMissingBankFields_NoBankFieldViolations()
    {
        var request = ValidBaseRequest();
        request.Payment!.PaymentMethodCode = "1";
        request.Payment!.BankName = null;
        request.Payment!.AccountType = null;
        request.Payment!.AccountNumber = null;

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "payment.bank_name.required");
        Assert.DoesNotContain(result.Errors, e => e.Code == "payment.account_type.required");
        Assert.DoesNotContain(result.Errors, e => e.Code == "payment.account_number.required");
    }

    [Fact]
    public void Validate_OvertimeEntryMissingQuantityPercentageAmount_ReturnsOvertimeFieldViolations()
    {
        var request = ValidBaseRequest();
        request.Accruals!.Overtime = [new PayrollOvertime { Quantity = null, Percentage = null, Amount = null }];

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "accruals.hora[i].quantity.required" && e.Path == "accruals.hora[0].quantity");
        Assert.Contains(result.Errors, e => e.Code == "accruals.hora[i].percentage.required" && e.Path == "accruals.hora[0].percentage");
        Assert.Contains(result.Errors, e => e.Code == "accruals.hora[i].amount.required" && e.Path == "accruals.hora[0].amount");
    }

    [Fact]
    public void Validate_OvertimeEntryAllFieldsPresent_NoOvertimeFieldViolations()
    {
        var request = ValidBaseRequest();
        request.Accruals!.Overtime = [new PayrollOvertime { Quantity = 1, Percentage = "25", Amount = "10000" }];

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code.StartsWith("accruals.hora[i]."));
    }

    [Fact]
    public void Validate_HealthDeductionMissingPercentageAndAmount_ReturnsHealthFieldViolations()
    {
        var request = ValidBaseRequest();
        request.Deductions = new CreatePayrollDeductions
        {
            Health = new PayrollDeductionPercentageAmount { Percentage = null, Amount = null }
        };

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "deductions.salu.percentage.required");
        Assert.Contains(result.Errors, e => e.Code == "deductions.salu.amount.required");
    }

    [Fact]
    public void Validate_PensionDeductionMissingAmount_ReturnsPensionAmountViolation()
    {
        var request = ValidBaseRequest();
        request.Deductions = new CreatePayrollDeductions
        {
            Pension = new PayrollDeductionPercentageAmount { Percentage = "4", Amount = null }
        };

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "deductions.pens.amount.required");
        Assert.DoesNotContain(result.Errors, e => e.Code == "deductions.pens.percentage.required");
    }

    [Fact]
    public void Validate_SeveranceFundTypeCodeTwoMissingPercentage_ReturnsPercentageViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals!.SeveranceFund =
            [new PayrollAccrualPercentageAmount { AccrualTypeCode = "2", Percentage = null, Amount = "1000" }];

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "accruals.cesa[i].percentage.required" && e.Path == "accruals.cesa[0].percentage");
    }

    [Fact]
    public void Validate_SeveranceFundTypeCodeOneMissingPercentage_NoPercentageViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals!.SeveranceFund =
            [new PayrollAccrualPercentageAmount { AccrualTypeCode = "1", Percentage = null, Amount = "1000" }];

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "accruals.cesa[i].percentage.required");
    }

    [Fact]
    public void Validate_ServiceBonusTypeCodeOneMissingQuantity_ReturnsQuantityViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals!.ServiceBonus = new PayrollAccrualQuantifiedAmount { AccrualTypeCode = "1", Quantity = null, Amount = "1000" };

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "accruals.prim.quantity.required");
    }

    [Fact]
    public void Validate_ServiceBonusTypeCodeTwoMissingQuantity_NoQuantityViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals!.ServiceBonus = new PayrollAccrualQuantifiedAmount { AccrualTypeCode = "2", Quantity = null, Amount = "1000" };

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "accruals.prim.quantity.required");
    }

    [Fact]
    public void Validate_LeaveTypeCodeNotThreeMissingAmount_ReturnsAmountViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals!.Leave = [new PayrollAccrualQuantifiedAmount { AccrualTypeCode = "1", Amount = null }];

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "accruals.lice[i].amount.required" && e.Path == "accruals.lice[0].amount");
    }

    [Fact]
    public void Validate_LeaveTypeCodeThreeMissingAmount_NoAmountViolation()
    {
        var request = ValidBaseRequest();
        request.Accruals!.Leave = [new PayrollAccrualQuantifiedAmount { AccrualTypeCode = "3", Amount = null }];

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "accruals.lice[i].amount.required");
    }

    [Fact]
    public void Validate_UnvalidatedCategoryPresent_DoesNotFailSolelyDueToThatCategory()
    {
        var request = ValidBaseRequest();
        request.Accruals!.Severance = new PayrollAccrualAmount { AccrualTypeCode = "1", Amount = null };

        var result = CreatePayrollRequestValidator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void RequestValidateInstanceMethod_DelegatesToValidator_SameViolationsAsStaticCall()
    {
        var request = ValidBaseRequest();
        request.ReferenceCode = null;

        var instanceResult = request.Validate();
        var staticResult = CreatePayrollRequestValidator.Validate(request);

        Assert.Equal(staticResult.Errors.Count, instanceResult.Errors.Count);
        Assert.Contains(instanceResult.Errors, e => e.Code == "reference_code.required");
    }
}
