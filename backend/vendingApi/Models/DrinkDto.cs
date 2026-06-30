using System.ComponentModel.DataAnnotations;

namespace VendingApi.Models
{
    /// <summary>
    /// Dto для класса Drink.
    /// </summary>
    public class DrinkDto
    {
        /// <summary>
        /// Наименование.
        /// </summary>
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        /// <summary>
        /// Цена.
        /// </summary>
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        /// <summary>
        /// Напитков в наличии.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Файл иконки.
        /// </summary>
        public IFormFile File { get; set; }
    }
}
