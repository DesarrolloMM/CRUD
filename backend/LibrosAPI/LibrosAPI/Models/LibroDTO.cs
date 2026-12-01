using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LibrosAPI.Models
{
    public class LibroDTO
    {
        public Guid? Id { get; set; }
        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(200, ErrorMessage = "El titulo no puede superar los 100 caracteres.")]
        public string Titulo { get; set; }
        [Range(1, 10000, ErrorMessage = "La cantidad de páginas no puede superar las 10.000.")]
        public int CantidadPaginas { get; set; }
        [Required(ErrorMessage = "La editorial es obligatoria.")]
        public string Editorial { get; set; }
        [Required(ErrorMessage = "El ISBN es obligarorio.")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "El ISBN debe contener exactamente 13 dígitos.")]
        public string Isbn { get; set; }
        [Range(0, 1000000, ErrorMessage = "El costo debe ser mayor o igual a 0.")]
        public decimal Costo { get; set; }

        public static string NormalizarIsbn(string isbn) =>
            isbn.Replace("-", "").Replace(" ", "").ToLowerInvariant();

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (!string.IsNullOrEmpty(Isbn) && !Regex.IsMatch(NormalizarIsbn(Isbn), @"^(\d{9}[\dX]|\d{13})$"))
            {
                yield return new ValidationResult(
                    "El ISBN debe tener 13 digitos.",
                    new[] { nameof(Isbn) });
            }
            if (decimal.Round(Costo, 2) != Costo)
            {
                yield return new ValidationResult(
                    "El costo admite como máximo 2 decimales",
                    new[] { nameof(Costo) });
            }

        }
    }
}
