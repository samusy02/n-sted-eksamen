using System;
using System.ComponentModel.DataAnnotations;

namespace Nsted.Models
{
    /// <summary>
    /// Skjemamodell for å opprette og redigere kunde. Har bare feltene brukeren skal fylle ut (beskytter mot overposting).
    /// </summary>
    public class KundeViewModel
    {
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
    }

}
