using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nsted.Controllers;
using Nsted.Data;
using Nsted.Models;

namespace Nsted.Tests;

/// <summary>
/// Tester logikken i KundeController mot en database i minnet (EF Core InMemory),
/// slik at testene ikke trenger MariaDB. Hver test får sin egen tomme database.
/// </summary>
public class KundeControllerTester
{
    private static NstedDbContext NyDatabase()
    {
        var options = new DbContextOptionsBuilder<NstedDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new NstedDbContext(options);
    }

    private static KundeViewModel GyldigKunde() => new()
    {
        Fornavn = "Ola", Etternavn = "Nordmann", Telefon = 12345678,
        Email = "ola@nordmann.no", Adresse = "Storgata 1"
    };

    [Fact]
    public void Add_MedUgyldigSkjema_ViserSkjemaIgjenOgLagrerIkke()
    {
        using var db = NyDatabase();
        var controller = new KundeController(db);
        controller.ModelState.AddModelError("Fornavn", "Fornavn må fylles ut"); // simulerer feilet validering

        var resultat = controller.Add(GyldigKunde());

        var view = Assert.IsType<ViewResult>(resultat);
        Assert.IsType<KundeViewModel>(view.Model);
        Assert.Empty(db.Kunder);
    }

    [Fact]
    public void Add_MedGyldigSkjema_LagrerKundeOgSenderTilListen()
    {
        using var db = NyDatabase();
        var controller = new KundeController(db);
        var foer = DateTime.Now;

        var resultat = controller.Add(GyldigKunde());

        var redirect = Assert.IsType<RedirectToActionResult>(resultat);
        Assert.Equal("List", redirect.ActionName);
        var kunde = Assert.Single(db.Kunder);
        Assert.Equal("Ola", kunde.Fornavn);
        Assert.True(kunde.Registrert >= foer, "Registrert skal settes av serveren");
    }

    [Fact]
    public void Edit_KundeSomIkkeFinnes_GirNotFound()
    {
        using var db = NyDatabase();
        var controller = new KundeController(db);

        Assert.IsType<NotFoundResult>(controller.Edit(999));
    }

    [Fact]
    public void Edit_OppdatererSkjemafelt_OgBeholderRegistrert()
    {
        using var db = NyDatabase();
        var registrert = new DateTime(2023, 11, 14);
        db.Kunder.Add(new Kunde { Fornavn = "Ola", Etternavn = "Nordmann", Telefon = 12345678,
            Email = "ola@nordmann.no", Adresse = "Storgata 1", Registrert = registrert });
        db.SaveChanges();
        var id = db.Kunder.Single().KundeId;
        var controller = new KundeController(db);
        var endring = GyldigKunde();
        endring.Adresse = "Nygata 2";

        var resultat = controller.Edit(id, endring);

        Assert.IsType<RedirectToActionResult>(resultat);
        var kunde = db.Kunder.Single();
        Assert.Equal("Nygata 2", kunde.Adresse);
        Assert.Equal(registrert, kunde.Registrert); // overposting-beskyttelse: brukeren kan ikke endre Registrert
    }

    [Fact]
    public void List_UtenSok_ViserAlleKunder()
    {
        using var db = NyDatabase();
        db.Kunder.AddRange(
            new Kunde { Fornavn = "Ola", Etternavn = "A", Telefon = 12345678, Email = "a@a.no", Adresse = "X" },
            new Kunde { Fornavn = "Kari", Etternavn = "B", Telefon = 87654321, Email = "b@b.no", Adresse = "Y" });
        db.SaveChanges();
        var controller = new KundeController(db);

        var view = Assert.IsType<ViewResult>(controller.List(null));

        Assert.Equal(2, Assert.IsAssignableFrom<IEnumerable<Kunde>>(view.Model).Count());
    }
}
