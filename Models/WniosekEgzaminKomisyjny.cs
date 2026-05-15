using System.ComponentModel.DataAnnotations;

namespace Lab9EgzaminKomisyjny.Models
{
	public class WniosekEgzaminKomisyjny
	{
		public int Id { get; set; }

		[Required]
		[Display(Name = "Miejscowość")]
		public string Miejscowosc { get; set; } = string.Empty;

		[Required]
		[DataType(DataType.Date)]
		[Display(Name = "Data złożenia")]
		public DateTime DataZlozenia { get; set; } = DateTime.Today;

		[Required]
		[Display(Name = "Imię")]
		public string Imie { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Nazwisko")]
		public string Nazwisko { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Numer albumu")]
		public string NumerAlbumu { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Kierunek studiów")]
		public string KierunekStudiow { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Stopień studiów")]
		public string StopienStudiow { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Forma studiów")]
		public string FormaStudiow { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Semestr")]
		public string Semestr { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Rok akademicki")]
		public string RokAkademicki { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Nazwa przedmiotu")]
		public string NazwaPrzedmiotu { get; set; } = string.Empty;

		[Required]
		[Display(Name = "Prowadzący przedmiot")]
		public string Prowadzacy { get; set; } = string.Empty;

		[Required]
		[DataType(DataType.Date)]
		[Display(Name = "Data egzaminu")]
		public DateTime DataEgzaminu { get; set; } = DateTime.Today;

		[Required]
		[Display(Name = "Uzasadnienie wniosku")]
		public string Uzasadnienie { get; set; } = string.Empty;

		[Required]
		[EmailAddress]
		[Display(Name = "Adres e-mail")]
		public string Email { get; set; } = string.Empty;
	}
}