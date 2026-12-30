using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Tests;

public class FactusInvoiceListFilterTests
{
    [Fact]
    public void ToQueryString_EscapesIdentification()
    {
        var filter = new FactusInvoiceListFilter { Identification = "123&456" };

        Assert.Equal("filter[identification]=123%26456", filter.ToQueryString());
    }

    [Fact]
    public void ToQueryString_EscapesNumber()
    {
        var filter = new FactusInvoiceListFilter { Number = "A#1" };

        Assert.Equal("filter[number]=A%231", filter.ToQueryString());
    }

    [Fact]
    public void ToQueryString_EscapesPrefix()
    {
        var filter = new FactusInvoiceListFilter { Prefix = "PRE FIX" };

        Assert.Equal("filter[prefix]=PRE%20FIX", filter.ToQueryString());
    }
}
