using Factus.SDK.Models.Invoices;
using Factus.SDK.ReferenceTables;
using Xunit;

namespace Factus.SDK.Tests;

public class FactusReferenceTablesTests
{
    [Fact]
    public void Countries_LoadsAllEntries()
    {
        IReadOnlyList<FactusCodeName> countries = FactusReferenceTables.Countries;

        Assert.True(countries.Count > 200);
    }

    [Fact]
    public void Countries_ResolvesKnownEntry()
    {
        FactusCodeName colombia = Assert.Single(
            FactusReferenceTables.Countries, c => c.Code == "CO");

        Assert.Equal("Colombia", colombia.Name);
    }

    [Fact]
    public void Currencies_LoadsAllEntries()
    {
        IReadOnlyList<FactusCodeName> currencies = FactusReferenceTables.Currencies;

        Assert.True(currencies.Count > 150);
    }

    [Fact]
    public void Currencies_ResolvesKnownEntry()
    {
        FactusCodeName usd = Assert.Single(
            FactusReferenceTables.Currencies, c => c.Code == "USD");

        Assert.Equal("Dólar estadounidense", usd.Name);
    }

    [Fact]
    public void Municipalities_LoadsAllEntries()
    {
        IReadOnlyList<FactusMunicipality> municipalities = FactusReferenceTables.Municipalities;

        Assert.True(municipalities.Count > 1000);
    }

    [Fact]
    public void Municipalities_ResolvesKnownEntryWithDepartment()
    {
        FactusMunicipality leticia = Assert.Single(
            FactusReferenceTables.Municipalities, m => m.Code == "91001");

        Assert.Equal("Leticia", leticia.Name);
        Assert.Equal("91", leticia.Department.Code);
        Assert.Equal("Amazonas", leticia.Department.Name);
    }

    [Fact]
    public void UnitMeasures_LoadsAllEntries()
    {
        IReadOnlyList<FactusCodeName> unitMeasures = FactusReferenceTables.UnitMeasures;

        Assert.True(unitMeasures.Count > 1000);
    }

    [Fact]
    public void UnitMeasures_ResolvesKnownEntry()
    {
        FactusCodeName kilogram = Assert.Single(
            FactusReferenceTables.UnitMeasures, u => u.Code == "KGM");

        Assert.Equal("kilogramo", kilogram.Name);
    }

    [Fact]
    public void AllTables_AreCachedAcrossCalls()
    {
        IReadOnlyList<FactusCodeName> first = FactusReferenceTables.Countries;
        IReadOnlyList<FactusCodeName> second = FactusReferenceTables.Countries;

        Assert.Same(first, second);
    }
}
