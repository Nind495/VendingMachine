namespace VendingApi.Models
{
    public class Coin
    {
        /// <summary>
        /// id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номинал.
        /// </summary>
        public int Denomination { get; set; }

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
