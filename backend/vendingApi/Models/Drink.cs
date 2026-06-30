using System.ComponentModel.DataAnnotations;

namespace VendingApi.Models
{
    /// <summary>
    /// Класс напиток.
    /// </summary>
    public class Drink
    {
        // Id.
        public int Id { get; set; }

        /// <summary>
        /// Наименование.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Цена.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Напитков в наличии.
        /// </summary>
        public int Count { get; set; }

        //public byte[] FileData { get; set; }

        public byte[]? Image { get; set; }
    }
}
