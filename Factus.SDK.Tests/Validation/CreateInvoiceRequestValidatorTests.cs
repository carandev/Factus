using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Invoices.Enums;
using Factus.SDK.Validation;

namespace Factus.SDK.Tests.Validation;

public class CreateInvoiceRequestValidatorTests
{
    private static CreateInvoiceRequest ValidBaseRequest(string operationType) => new()
    {
        OperationType = operationType
    };

    [Fact]
    public void Validate_NullRequest_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => CreateInvoiceRequestValidator.Validate(null!));
    }

    [Theory]
    [InlineData(FactusOperationTypes.HealthCufe)]
    [InlineData(FactusOperationTypes.HealthReport)]
    [InlineData(FactusOperationTypes.HealthWithoutContribution)]
    public void Validate_MissingHealthOnRequiredOperationType_ReturnsHealthRequiredViolation(string operationType)
    {
        var request = ValidBaseRequest(operationType);
        request.Health = null;

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "health.required");
    }

    [Fact]
    public void Validate_MissingHealthOnHealthCollection_NoHealthRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCollection);
        request.Health = null;
        request.Beneficiary = new FactusBeneficiary();

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "health.required");
    }

    [Fact]
    public void Validate_MissingBeneficiaryOnHealthCollection_ReturnsBeneficiaryRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCollection);
        request.Beneficiary = null;

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "beneficiary.required");
    }

    [Fact]
    public void Validate_BeneficiaryPresentOnHealthCollection_NoBeneficiaryRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCollection);
        request.Beneficiary = new FactusBeneficiary();

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "beneficiary.required");
    }

    [Theory]
    [InlineData(FactusOperationTypes.Mandates)]
    [InlineData(FactusOperationTypes.HealthCollection)]
    public void Validate_SchemeIdOneMissingMandate_ReturnsMandateRequiredViolation(string operationType)
    {
        var request = ValidBaseRequest(operationType);
        request.Beneficiary = new FactusBeneficiary();
        request.Items = [new CreateInvoiceItem { SchemeId = "1", Mandate = null }];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "items[i].mandate.required" && e.Path == "items[0].mandate");
    }

    [Fact]
    public void Validate_SchemeIdNotOneMissingMandate_NoMandateRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Mandates);
        request.Items = [new CreateInvoiceItem { SchemeId = "2", Mandate = null }];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "items[i].mandate.required");
    }

    [Fact]
    public void Validate_Transport_MissingAdditionalProperties_ReturnsAdditionalPropertiesRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items = [new CreateInvoiceItem { AdditionalProperties = null }];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e =>
            e.Code == "items[i].additional_properties.required" && e.Path == "items[0].additional_properties");
    }

    [Fact]
    public void Validate_Transport_EmptyAdditionalProperties_ReturnsAdditionalPropertiesRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items = [new CreateInvoiceItem { AdditionalProperties = [] }];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "items[i].additional_properties.required");
    }

    [Theory]
    [InlineData("00")]
    [InlineData("04")]
    public void Validate_Transport_CodeNotInAllowedSet_ReturnsCodeInvalidViolation(string invalidCode)
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items =
        [
            new CreateInvoiceItem
            {
                AdditionalProperties = [new CreateInvoiceItemAdditionalProperty { Code = invalidCode, Value = "x" }]
            }
        ];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e =>
            e.Code == "items[i].additional_properties.code.invalid" &&
            e.Path == "items[0].additional_properties[0].code");
    }

    [Fact]
    public void Validate_Transport_Code03MissingQuantityAndUnit_ReturnsBothRequiredViolations()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items =
        [
            new CreateInvoiceItem
            {
                AdditionalProperties =
                [
                    new CreateInvoiceItemAdditionalProperty
                    {
                        Code = "03",
                        Value = "x",
                        Quantity = null,
                        UnitMeasureCode = null
                    }
                ]
            }
        ];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "items[i].additional_properties.quantity.required");
        Assert.Contains(result.Errors, e => e.Code == "items[i].additional_properties.unit_measure_code.required");
    }

    [Fact]
    public void Validate_Transport_Code03WithInvalidUnit_ReturnsUnitMeasureCodeInvalidViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items =
        [
            new CreateInvoiceItem
            {
                AdditionalProperties =
                [
                    new CreateInvoiceItemAdditionalProperty
                    {
                        Code = "03",
                        Value = "x",
                        Quantity = "10",
                        UnitMeasureCode = "999"
                    }
                ]
            }
        ];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "items[i].additional_properties.unit_measure_code.invalid");
    }

    [Fact]
    public void Validate_Transport_Code01MissingQuantityAndUnit_NoQuantityOrUnitViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items =
        [
            new CreateInvoiceItem
            {
                AdditionalProperties =
                [
                    new CreateInvoiceItemAdditionalProperty
                    {
                        Code = "01",
                        Value = "x",
                        Quantity = null,
                        UnitMeasureCode = null
                    }
                ]
            }
        ];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "items[i].additional_properties.quantity.required");
        Assert.DoesNotContain(result.Errors, e => e.Code == "items[i].additional_properties.unit_measure_code.required");
    }

    [Theory]
    [InlineData("KGM", "250000", "10")]
    [InlineData("GLL", "250000.00", "10")]
    public void Validate_Transport_ValidFreight_IsValid(string unit, string value, string quantity)
    {
        var result = CreateInvoiceRequestValidator.Validate(FreightRequest(unit, value, quantity));

        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("414", "250000", "10", "unit_measure_code.invalid")]
    [InlineData("KGM", "2500.50", "10", "value.invalid")]
    [InlineData("KGM", "250000", "10.5", "quantity.invalid")]
    public void Validate_Transport_InvalidFreight_ReturnsSingleViolation(
        string unit, string value, string quantity, string expected)
    {
        var result = CreateInvoiceRequestValidator.Validate(FreightRequest(unit, value, quantity));

        Assert.Equal($"items[i].additional_properties.{expected}", Assert.Single(result.Errors).Code);
    }

    private static CreateInvoiceRequest FreightRequest(string unit, string value, string quantity)
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items =
        [
            new CreateInvoiceItem
            {
                SchemeId = "1",
                AdditionalProperties =
                [
                    new CreateInvoiceItemAdditionalProperty
                    {
                        Code = "03", Value = value, Quantity = quantity, UnitMeasureCode = unit
                    }
                ]
            }
        ];
        return request;
    }

    [Fact]
    public void Validate_Transport_AdditionalServiceWithoutProperties_IsValid()
    {
        var request = ValidBaseRequest(FactusOperationTypes.Transport);
        request.Items = [new CreateInvoiceItem { SchemeId = "0" }];

        Assert.Empty(CreateInvoiceRequestValidator.Validate(request).Errors);
    }

    [Theory]
    [InlineData(null, "items[i].collection_concept_code.required")]
    [InlineData("XXX", "items[i].collection_concept_code.invalid")]
    [InlineData("COP", null)]
    [InlineData("CUO", null)]
    [InlineData("PAC", null)]
    public void Validate_HealthCollection_CollectionConceptCode(string? code, string? expectedError)
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCollection);
        request.Beneficiary = new FactusBeneficiary();
        request.Items = [new CreateInvoiceItem { CollectionConceptCode = code }];

        var errors = CreateInvoiceRequestValidator.Validate(request).Errors;

        Assert.Equal(expectedError, errors.SingleOrDefault()?.Code);
    }

    [Fact]
    public void Validate_HealthWithNeitherContractNumberNorWithoutContractCode_ReturnsContractRequiredViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCufe);
        request.Health = new FactusHealth { ContractNumber = null, WithoutContractCode = null };

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "health.contract.required");
    }

    [Fact]
    public void Validate_HealthWithBothContractNumberAndWithoutContractCode_ReturnsExclusiveViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCufe);
        request.Health = new FactusHealth { ContractNumber = "123", WithoutContractCode = "07" };

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Contains(result.Errors, e => e.Code == "health.contract.exclusive");
    }

    [Theory]
    [InlineData("03", null, true)]
    [InlineData("03", 5, false)]
    [InlineData("01", null, false)]
    public void Validate_ContingencyWithoutNumberingRange_ReturnsViolation(string document, int? rangeId, bool expected)
    {
        var request = ValidBaseRequest("10");
        request.Document = document;
        request.NumberingRangeId = rangeId;

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Equal(expected, result.Errors.Any(e => e.Code == "numbering_range_id.required"));
    }

    [Fact]
    public void Validate_HealthWithExactlyOneOfContractNumberOrWithoutContractCode_NoContractViolation()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCufe);
        request.Health = new FactusHealth { ContractNumber = null, WithoutContractCode = "true" };

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.Code == "health.contract.required");
    }

    [Fact]
    public void Validate_RequestBreakingThreeRules_ReturnsThreeDistinctViolations()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCollection);
        request.Beneficiary = null;
        request.Health = new FactusHealth { ContractNumber = null, WithoutContractCode = null };
        request.Items = [new CreateInvoiceItem { SchemeId = "1", Mandate = null, CollectionConceptCode = "COP" }];

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.Equal(3, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.Code == "beneficiary.required");
        Assert.Contains(result.Errors, e => e.Code == "health.contract.required");
        Assert.Contains(result.Errors, e => e.Code == "items[i].mandate.required");
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_StandardRequest_IsValidWithNoViolations()
    {
        var request = new CreateInvoiceRequest();

        var result = CreateInvoiceRequestValidator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void RequestValidateInstanceMethod_DelegatesToValidator_SameViolationsAsStaticCall()
    {
        var request = ValidBaseRequest(FactusOperationTypes.HealthCufe);
        request.Health = null;

        var instanceResult = request.Validate();
        var staticResult = CreateInvoiceRequestValidator.Validate(request);

        Assert.Equal(staticResult.Errors.Count, instanceResult.Errors.Count);
        Assert.Contains(instanceResult.Errors, e => e.Code == "health.required");
    }
}
