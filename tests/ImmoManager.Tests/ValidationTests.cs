using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Validation;
using Xunit;

namespace ImmoManager.Tests;

public sealed class ValidationTests
{
    [Fact]
    public void ImmobilieValidator_RejectsMissingAdresseAndFlurnummer()
    {
        var validator = new ImmobilieValidator();
        var result = validator.Validate(new Immobilie { Adresse = "  ", Flurnummer = "" });

        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void ImmobilieValidator_AcceptsValidImmobilie()
    {
        var validator = new ImmobilieValidator();
        var result = validator.Validate(new Immobilie
        {
            Bezeichnung = "Haus Nord",
            Adresse = "Hauptstraße 10, 10115 Berlin",
            Flurnummer = "Flur 5 / 123"
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void WohnungValidator_RejectsInvalidRoomAndArea()
    {
        var validator = new WohnungValidator();
        var result = validator.Validate(new Wohnung
        {
            ImmobilieId = 1,
            Bezeichnung = "EG links",
            Wohnflaeche = 0,
            AnzahlRaeume = 0,
            Raeume = [new Raum { Bezeichnung = "", Quadratmeter = -5 }]
        });

        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count >= 4);
    }

    [Fact]
    public void MieterValidator_EnforcesAgeAndNonNegativeFinancials()
    {
        var validator = new MieterValidator();
        var result = validator.Validate(new Mieter
        {
            Vorname = "Max",
            Nachname = "Mustermann",
            Alter = 16,
            Telefonnummer = "0170 123456",
            Grundmiete = -100,
            Nebenkosten = -20,
            BezahlteKaution = -50
        });

        Assert.False(result.IsValid);
        Assert.Equal(4, result.Errors.Count);
    }

    [Fact]
    public void MieterValidator_AllowsNullAuszugsdatum_AndRejectsAuszugBeforeEinzug()
    {
        var validator = new MieterValidator();

        var validWithoutMoveOut = validator.Validate(new Mieter
        {
            Vorname = "Anna",
            Nachname = "Schmidt",
            Alter = 30,
            Telefonnummer = "0170 999888",
            Grundmiete = 900m,
            Nebenkosten = 200m,
            BezahlteKaution = 2700m,
            Einzugsdatum = new DateTime(2025, 3, 1),
            Auszugsdatum = null
        });
        Assert.True(validWithoutMoveOut.IsValid);

        var invalidRange = validator.Validate(new Mieter
        {
            Vorname = "Anna",
            Nachname = "Schmidt",
            Alter = 30,
            Telefonnummer = "0170 999888",
            Grundmiete = 900m,
            Nebenkosten = 200m,
            BezahlteKaution = 2700m,
            Einzugsdatum = new DateTime(2025, 3, 1),
            Auszugsdatum = new DateTime(2025, 2, 15)
        });
        Assert.False(invalidRange.IsValid);
        Assert.Single(invalidRange.Errors);
    }

    [Fact]
    public void ImmobilieDokumentValidator_ValidatesFileTypesAndAmounts()
    {
        var validator = new ImmobilieDokumentValidator();

        var validPdfWithoutNetto = validator.Validate(new ImmobilieDokument
        {
            ImmobilieId = 1,
            Typ = DokumentTyp.Grundsteuer,
            Bezeichnung = "Grundsteuerbescheid 2026",
            Dateiname = "grundsteuer_2026.pdf",
            Dateiinhalt = [1, 2, 3],
            BetragOhneMwst = null,
            BetragInklMwst = 420.50m
        });
        Assert.True(validPdfWithoutNetto.IsValid);

        var validExcelWithNetto = validator.Validate(new ImmobilieDokument
        {
            ImmobilieId = 1,
            Typ = DokumentTyp.Rechnung,
            Bezeichnung = "Nebenkostenabrechnung",
            Dateiname = "abrechnung.xlsx",
            Dateiinhalt = [1, 2, 3],
            BetragOhneMwst = 100.00m,
            BetragInklMwst = 119.00m
        });
        Assert.True(validExcelWithNetto.IsValid);

        var invalidDoc = validator.Validate(new ImmobilieDokument
        {
            ImmobilieId = 1,
            Typ = DokumentTyp.Sonstiges,
            Bezeichnung = "Skript",
            Dateiname = "malware.exe",
            Dateiinhalt = [],
            BetragOhneMwst = 200.00m,
            BetragInklMwst = 150.00m
        });
        Assert.False(invalidDoc.IsValid);
        Assert.Equal(3, invalidDoc.Errors.Count);
    }
}
