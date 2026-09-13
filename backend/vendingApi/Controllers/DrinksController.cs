namespace VendingApi.Controllers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Contexts;
    using VendingApi.Models;

    /// <summary>
    /// Контроллер напитков.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DrinksController : ControllerBase
    {
        private readonly RepositoryContextMSSQL _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="DrinksController"/> class.
        /// </summary>
        /// <param name="context">context.</param>
        public DrinksController(RepositoryContextMSSQL context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех напитков.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Drink>>> GetAll()
        {
            return await _context.Drinks.ToListAsync();
        }

        /// <summary>
        /// Получить напиток по ID.
        /// </summary>
        /// <param name="id">id.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Drink>> GetById(int id)
        {
            var drink = await _context.Drinks.FindAsync(id);
            if (drink == null)
            {
                return NotFound();
            }

            return drink;
        }

        /// <summary>
        /// Создание нового напитка.
        /// </summary>
        /// <param name="dto">dto.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] DrinkDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (dto.File == null || dto.File.Length == 0)
            {
                return BadRequest("Файл не выбран или пуст.");
            }

            using var memoryStream = new MemoryStream();
            await dto.File.CopyToAsync(memoryStream);
            byte[] fileBytes = memoryStream.ToArray();

            var drink = new Drink
            {
                Name = dto.Name,
                Count = dto.Count,
                Image = fileBytes,
                Price = dto.Price,
            };

            _context.Drinks.Add(drink);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = drink.Id }, drink);
        }

        /// <summary>
        /// Полное обновление напитка (замена ресурса).
        /// </summary>
        /// <param name="id">id.</param>
        /// <param name="updateDrink">updateDrink.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Drink updateDrink)
        {
            if (updateDrink == null || id != updateDrink.Id)
            {
                return BadRequest("ID в URL не совпадает с ID в теле запроса.");
            }

            var dbDrink = await _context.Drinks.FindAsync(id);
            if (dbDrink == null)
            {
                return NotFound();
            }

            dbDrink.Count = updateDrink.Count;
            dbDrink.Price = updateDrink.Price;
            dbDrink.Name = updateDrink.Name;

            _context.Drinks.Update(dbDrink);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Частичное обновление: изменение количества напитка.
        /// </summary>
        /// <param name="id">id.</param>
        /// <param name="count">count.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpPatch("{id}/count")]
        public async Task<IActionResult> UpdateCount(int id, [FromBody] int count)
        {
            var dbDrink = await _context.Drinks.FindAsync(id);
            if (dbDrink == null)
            {
                return NotFound();
            }

            dbDrink.Count = count;

            _context.Drinks.Update(dbDrink);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Удаление напитка.
        /// </summary>
        /// <param name="id">id.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var drink = await _context.Drinks.FindAsync(id);
            if (drink == null)
            {
                return NotFound();
            }

            _context.Drinks.Remove(drink);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}