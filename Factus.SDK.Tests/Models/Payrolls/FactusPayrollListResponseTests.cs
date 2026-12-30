using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class FactusPayrollListResponseTests
{
    [Fact]
    public void Deserialize_PaginatedList_ParsesItemsAndPagination()
    {
        const string json = """
            {
              "status": "OK",
              "message": "ok",
              "data": {
                "data": [
                  {
                    "reference_code": "NOM-1",
                    "number": "NM1-1",
                    "is_validated": true,
                    "validated_at": "2026-01-02 10:00:00",
                    "created_at": "2026-01-01 09:00:00"
                  }
                ],
                "pagination": {
                  "total": 1,
                  "per_page": 10,
                  "current_page": 1,
                  "last_page": 1
                }
              }
            }
            """;

        var response = JsonSerializer.Deserialize<FactusPayrollListResponse>(json, PayrollJsonTestOptions.Default);

        Assert.NotNull(response);
        Assert.Single(response!.Data.Data);
        Assert.Equal("NOM-1", response.Data.Data[0].ReferenceCode);
        Assert.Equal("NM1-1", response.Data.Data[0].Number);
        Assert.True(response.Data.Data[0].IsValidated);
        Assert.Equal(1, response.Data.Pagination.Total);
        Assert.Equal(10, response.Data.Pagination.PerPage);
    }
}

public class FactusPayrollListFilterTests
{
    [Fact]
    public void ToQueryString_WithAllFilters_EmitsIdentificationNumberNumberAndNames()
    {
        var filter = new FactusPayrollListFilter
        {
            IdentificationNumber = "123456789",
            Number = "NM1-1",
            Names = "Juan Perez",
        };

        var query = filter.ToQueryString();

        Assert.Contains("filter[identification_number]=123456789", query);
        Assert.Contains("filter[number]=NM1-1", query);
        Assert.Contains("filter[names]=Juan%20Perez", query);
    }

    [Fact]
    public void ToQueryString_WithNoFilters_ReturnsEmptyString()
    {
        var filter = new FactusPayrollListFilter();

        var query = filter.ToQueryString();

        Assert.Equal(string.Empty, query);
    }
}
