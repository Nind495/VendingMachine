namespace VendingApi.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Contexts;
    using VendingApi.Models;

    /// <summary>
    /// Контроллер для управления монетами.
    /// </summary>
    [ApiController]
    [Route("api/coins")] // В REST принято использовать существительные во множественном числе и нижнем регистре
    public class CoinsController : ControllerBase // Наследуемся от ControllerBase для REST API
    {
        private readonly RepositoryContextMSSQL _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CoinsController"/> class.
        /// </summary>
        /// <param name="contextDb">Контекст базы данных.</param>
        public CoinsController(RepositoryContextMSSQL contextDb)
        {
            _context = contextDb;
        }

        /// <summary>
        /// Получить список всех монет.
        /// </summary>
        /// <returns>Список монет, отсортированный по номиналу.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Coin>>> GetCoins()
        {
            var coins = await _context.Coins
                .OrderByDescending(p => p.Denomination)
                .ToListAsync();

            return Ok(coins); // Возвращаем 200 OK со списком данных
        }

        /// <summary>
        /// Обновить данные конкретной монеты по её ID.
        /// </summary>
        /// <param name="id">Идентификатор монеты.</param>
        /// <param name="updateCoin">Обновленные данные монеты.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpPut("{id:int}")] // ID передается в URL: api/coins/5
        public async Task<IActionResult> UpdateCoin(int id, [FromBody] Coin updateCoin)
        {
            // Для безопасности проверяем, совпадает ли ID из URL с ID в теле запроса
            if (id != updateCoin.Id)
            {
                return BadRequest("ID в URL не совпадает с ID в теле запроса.");
            }

            var dbCoin = await _context.Coins.FindAsync(id);
            if (dbCoin == null)
            {
                return NotFound($"Монета с ID {id} не найдена.");
            }

            dbCoin.Count = updateCoin.Count;
            dbCoin.IsBlocked = updateCoin.IsBlocked;

            _context.Coins.Update(dbCoin);
            await _context.SaveChangesAsync(); // Используем асинхронное сохранение

            return NoContent();
        }

        /// <summary>
        /// Массовое обновление списка монет (например, обновление количества).
        /// </summary>
        /// <param name="updateCoins">Список монет с новыми значениями.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpPut] // api/coins
        public async Task<IActionResult> UpdateCoinList([FromBody] List<Coin> updateCoins)
        {
            if (updateCoins == null || updateCoins.Count == 0)
            {
                return BadRequest("Список монет не может быть пустым.");
            }

            foreach (var coin in updateCoins)
            {
                var dbCoin = await _context.Coins.FindAsync(coin.Id);
                if (dbCoin == null)
                {
                    return NotFound($"Монета с ID {coin.Id} не найдена в процессе массового обновления.");
                }

                dbCoin.Count = coin.Count;
                _context.Coins.Update(dbCoin);
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}