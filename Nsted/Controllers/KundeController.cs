using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nsted.Data;
using Nsted.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Nsted.Controllers
{
    // Autorisasjon kreves for å få tilgang til metoder i denne kontrolleren.
    [Authorize]
    [Route("kunder")]
    public class KundeController : Controller
    {
        private readonly NstedDbContext nstedDbContext;

        // Konstruktør som initialiserer databasen kontekst.
        public KundeController(NstedDbContext nstedDbContext)
        {
            this.nstedDbContext = nstedDbContext;
        }

        // Viser siden for å legge til en ny kunde.
        [HttpGet("ny")]
        public IActionResult Add()
        {
            return View();
        }

        // Behandler forespørselen for å legge til en ny kunde.
        [HttpPost("ny")]
        public IActionResult Add(KundeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kunde = new Kunde
            {
                Fornavn = model.Fornavn,
                Etternavn = model.Etternavn,
                Telefon = model.Telefon,
                Email = model.Email,
                Adresse = model.Adresse,
                Registrert = DateTime.Now
            };

            nstedDbContext.Add(kunde);
            nstedDbContext.SaveChanges();

            return RedirectToAction("List");
        }

        // Viser siden for å redigere en eksisterende kunde.
        [HttpGet("{id:int}/rediger")]
        public IActionResult Edit(int id)
        {
            var kunde = nstedDbContext.Kunder.FirstOrDefault(k => k.KundeId == id);

            if (kunde == null)
            {
                return NotFound();
            }

            return View(new KundeViewModel
            {
                Fornavn = kunde.Fornavn,
                Etternavn = kunde.Etternavn,
                Telefon = kunde.Telefon,
                Email = kunde.Email,
                Adresse = kunde.Adresse
            });
        }

        // Behandler forespørselen for å oppdatere en eksisterende kunde.
        [HttpPost("{id:int}/rediger")]
        public IActionResult Edit(int id, KundeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingKunde = nstedDbContext.Kunder.FirstOrDefault(k => k.KundeId == id);
            if (existingKunde == null)
            {
                return NotFound();
            }

            // Oppdaterer eksisterende kundeinformasjon.
            existingKunde.Fornavn = model.Fornavn;
            existingKunde.Etternavn = model.Etternavn;
            existingKunde.Telefon = model.Telefon;
            existingKunde.Email = model.Email;
            existingKunde.Adresse = model.Adresse;

            nstedDbContext.SaveChanges();

            return RedirectToAction("List");
        }

        // Behandler forespørselen for å slette en kunde.
        [HttpPost("{id:int}/slett")]
        public IActionResult Delete(int id)
        {
            var kunde = nstedDbContext.Kunder.FirstOrDefault(k => k.KundeId == id);

            if (kunde != null)
            {
                nstedDbContext.Kunder.Remove(kunde);
                nstedDbContext.SaveChanges();
            }

            return RedirectToAction("List");
        }

        // Viser en liste over alle kunder.
        [HttpGet("")]
        public IActionResult List(string? sok)
        {
            // Uten søk: hent alle kunder med LINQ. Med søk: parameterisert SQL-spørring.
            // FromSqlInterpolated gjør {verdiene} om til SQL-parametre, så søketeksten aldri
            // limes direkte inn i SQL-strengen. Det beskytter mot SQL injection.
            var kunder = string.IsNullOrWhiteSpace(sok)
                ? nstedDbContext.Kunder.ToList()
                : nstedDbContext.Kunder
                    .FromSqlInterpolated($"SELECT * FROM Kunder WHERE Fornavn LIKE {"%" + sok + "%"} OR Etternavn LIKE {"%" + sok + "%"} OR Email LIKE {"%" + sok + "%"}")
                    .ToList();

            ViewData["Sok"] = sok;
            return View(kunder);
        }
    }
}
