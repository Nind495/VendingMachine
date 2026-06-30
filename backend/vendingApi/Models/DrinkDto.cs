namespace VendingApi.Models
{
    public class DrinkDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        /// <summary>
        /// Напитков в наличии.
        /// </summary>
        public int Count { get; set; }
        public IFormFile File { get; set; }
    }
}
