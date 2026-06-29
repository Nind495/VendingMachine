using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingApi.Contexts;
using VendingApi.Models;

namespace VendingApi.Controllers
{
    public class CoinController : Controller
    {
        private readonly RepositoryContext _context;

        public CoinController (RepositoryContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Вывести список монет.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/Coins")]
        public async Task<List<Coin>> Index()
        {
            return await _context.Coins.OrderByDescending(p=>p.Denomination).ToListAsync();
        }

        [HttpPost]
        [Route("api/Coins")]
        public async Task<IActionResult> UpdateCoin ([FromBody] Coin UpdateCoin)
        {
           var bdCoin = _context.Coins.Find(UpdateCoin.Id);
           if (bdCoin == null) return BadRequest();
            bdCoin.Count = UpdateCoin.Count;
            _context.Coins.Update(bdCoin);
            _context.SaveChanges();
            return NoContent(); 
        }

        [HttpPut]
        [Route("api/Coins")]
        public async Task<IActionResult> UpdateCoinList([FromBody] List<Coin> UpdateCoins)
        {
            foreach (var coin in UpdateCoins)
            {
                var bdCoin = _context.Coins.Find(coin.Id);
                if (bdCoin == null) return BadRequest();
                bdCoin.Count = coin.Count;
                _context.Coins.Update(bdCoin);
            }
            _context.SaveChanges();
            return NoContent();
        }


        public bool IsBlockCoin (int nomination)
        {
            return false;
        }
    }
}
