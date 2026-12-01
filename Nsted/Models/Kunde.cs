using System;
using System.ComponentModel.DataAnnotations;

namespace Nsted.Models
{
    /// <summary>
    /// Modell som representerer en kunde. Inneholder kundens grunnleggende informasjon.
    /// </summary>
    public class Kunde
    {
        public int KundeId { get; set; }

        [Required(ErrorMessage = "Fornavn må fylles ut")]
        public string Fornavn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Etternavn må fylles ut")]
        public string Etternavn { get; set; } = string.Empty;

        [Range(10000000, 99999999, ErrorMessage = "Telefonnummer må ha 8 siffer")]
        public int Telefon { get; set; }

        [Required(ErrorMessage = "E-post må fylles ut")]
        [EmailAddress(ErrorMessage = "Ugyldig e-postadresse")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresse må fylles ut")]
        public string Adresse { get; set; } = string.Empty;

        public DateTime Registrert { get; set; }
    }

}
