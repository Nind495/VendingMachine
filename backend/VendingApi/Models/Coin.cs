namespace VendingApi.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Coin
    {
        /// <summary>
        /// id.
        /// </summary>
        public int Id { get; set; }

        [Length(0, 1000)]
        /// <summary>
        /// Номинал.
        /// </summary>
        public int Denomination { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        /// <summary>
        /// Количество.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Флаг блокировки монеты.
        /// </summary>
        public bool IsBlocked { get; set; }
    }
}
