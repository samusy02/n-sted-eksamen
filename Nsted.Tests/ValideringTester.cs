using System.ComponentModel.DataAnnotations;
using Nsted.Models;

namespace Nsted.Tests;

/// <summary>
/// Tester at DataAnnotations-reglene på skjemamodellene stopper ugyldig input.
/// Bruker samme validering som MVC kjører før ModelState.IsValid.
/// </summary>
public class ValideringTester
{
    // Hjelpemetode: validerer et objekt og returnerer alle feil.
    private static List<ValidationResult> Valider(object modell)
    {
        var resultater = new List<ValidationResult>();
        Validator.TryValidateObject(modell, new ValidationContext(modell), resultater, validateAllProperties: true);
        return resultater;
    }

    private static KundeViewModel GyldigKunde() => new()
    {
        Fornavn = "Ola", Etternavn = "Nordmann", Telefon = 12345678,
        Email = "ola@nordmann.no", Adresse = "Storgata 1"
    };

    [Fact]
    public void GyldigKunde_GirIngenFeil()
    {
        Assert.Empty(Valider(GyldigKunde()));
    }

    [Fact]
    public void Kunde_UtenFornavn_GirFeil()
    {
        var kunde = GyldigKunde();
        kunde.Fornavn = "";
        Assert.Contains(Valider(kunde), r => r.MemberNames.Contains(nameof(KundeViewModel.Fornavn)));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("ola@")]
    public void Kunde_MedUgyldigEpost_GirFeil(string epost)
    {
        var kunde = GyldigKunde();
        kunde.Email = epost;
        Assert.Contains(Valider(kunde), r => r.MemberNames.Contains(nameof(KundeViewModel.Email)));
    }

    [Theory]
    [InlineData(123)]
    [InlineData(123456789)]
    public void Kunde_MedTelefonnummerSomIkkeHar8Siffer_GirFeil(int telefon)
    {
        var kunde = GyldigKunde();
        kunde.Telefon = telefon;
        Assert.Contains(Valider(kunde), r => r.MemberNames.Contains(nameof(KundeViewModel.Telefon)));
    }

    [Fact]
    public void Registrering_MedForKortPassord_GirFeil()
    {
        var modell = new UserRegistrationModel { Email = "ny@nosted.no", Password = "1234567", ConfirmPassword = "1234567" };
        Assert.Contains(Valider(modell), r => r.MemberNames.Contains(nameof(UserRegistrationModel.Password)));
    }

    [Fact]
    public void Registrering_MedUlikePassord_GirFeil()
    {
        var modell = new UserRegistrationModel { Email = "ny@nosted.no", Password = "Passord123", ConfirmPassword = "Passord456" };
        Assert.Contains(Valider(modell), r => r.MemberNames.Contains(nameof(UserRegistrationModel.ConfirmPassword)));
    }

    [Fact]
    public void GyldigRegistrering_GirIngenFeil()
    {
        var modell = new UserRegistrationModel { Email = "ny@nosted.no", Password = "Passord123", ConfirmPassword = "Passord123" };
        Assert.Empty(Valider(modell));
    }
}
