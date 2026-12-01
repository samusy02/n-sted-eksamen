using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nsted.Data;
using Nsted.Models;
using System.Linq;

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
        public IActionResult Add(Kunde kunde)
        {
            if (!ModelState.IsValid)
            {
                return View(kunde);
            }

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

            return View(kunde);
        }

        // Behandler forespørselen for å oppdatere en eksisterende kunde.
        [HttpPost("{id:int}/rediger")]
        public IActionResult Edit(int id, Kunde kunde)
        {
            if (id != kunde.KundeId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(kunde);
            }

            var existingKunde = nstedDbContext.Kunder.FirstOrDefault(k => k.KundeId == id);
            if (existingKunde == null)
            {
                return NotFound();
            }

            // Oppdaterer eksisterende kundeinformasjon.
            existingKunde.Fornavn = kunde.Fornavn;
            existingKunde.Etternavn = kunde.Etternavn;
            existingKunde.Telefon = kunde.Telefon;
            existingKunde.Email = kunde.Email;
            existingKunde.Adresse = kunde.Adresse;
            existingKunde.Registrert = kunde.Registrert;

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
        public IActionResult List()
        {
            var kunder = nstedDbContext.Kunder.ToList();
            return View(kunder);
        }
    }
}
