namespace VendingApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Contexts;
    using VendingApi.Models;

    /// <summary>
    /// Контроллер монет.
    /// </summary>
    public class CoinController : Controller
    {
        private readonly RepositoryContextMSSQL contextMssql;

        /// <summary>
        /// Initializes a new instance of the <see cref="CoinController"/> class.
        /// </summary>
        /// <param name="context">Context.</param>
        public CoinController (RepositoryContextMSSQL context)
        {
            this.contextMssql = context;
        }

        /// <summary>
        /// Вывести список монет.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpGet]
        [Route("api/Coins")]
        public async Task<List<Coin>> Index()
        {
            return await this.contextMssql.Coins.OrderByDescending(p=>p.Denomination).ToListAsync();
        }

        /// <summary>
        /// Обновление монеты.
        /// </summary>
        /// <param name="updateCoin">Обновляемая монета.</param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/Coins")]
        public async Task<IActionResult> UpdateCoin([FromBody] Coin updateCoin)
        {
           var bdCoin = this.contextMssql.Coins.Find(updateCoin.Id);
           if (bdCoin == null) return BadRequest();
            bdCoin.Count = updateCoin.Count;
            bdCoin.IsBlocked = updateCoin.IsBlocked;

            contextMssql.Coins.Update(bdCoin);
            contextMssql.SaveChanges();
            return NoContent(); 
        }

        [HttpPut]
        [Route("api/Coins")]
        public async Task<IActionResult> UpdateCoinList([FromBody] List<Coin> UpdateCoins)
        {
            foreach (var coin in UpdateCoins)
            {
                var bdCoin = contextMssql.Coins.Find(coin.Id);
                if (bdCoin == null) return BadRequest();
                bdCoin.Count = coin.Count;
                contextMssql.Coins.Update(bdCoin);
            }
            contextMssql.SaveChanges();
            return NoContent();
        }
    }
}
