namespace VendingApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Contexts;
    using VendingApi.Models;

    /// <summary>
    /// Контроллер напитков.
    /// </summary>
    public class DrinksController : Controller
    {
        private readonly RepositoryContextMSSQL _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="DrinksController"/> class.
        /// Конструктор контроллера напитков.
        /// </summary>
        /// <param name="context">DB context.</param>
        public DrinksController(RepositoryContextMSSQL context)
        {
            _context = context;
        }

        /// <summary>
        /// Вывести список напитков.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/Drinks")]
        public async Task<List<Drink>> Index()
        {
            return await _context.Drinks.ToListAsync();
        }

        /// <summary>
        /// Изменить количество напитков.
        /// </summary>
        /// <param name="updateDrink">Обновляемый напиток.</param>
        /// <returns></returns>
        [HttpPatch]
        [Route("api/Drinks/Count")]
        public async Task<IActionResult> UpdateCoinList([FromBody] Drink updateDrink)
        {
            var bdDrink = _context.Drinks.Find(updateDrink.Id);
            if (bdDrink == null) return BadRequest();
            bdDrink.Count = updateDrink.Count;

            _context.Drinks.Update(bdDrink);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut]
        [Route("api/Drinks")]
        public async Task<IActionResult> UpdateCoin([FromBody] Drink updateDrink)
        { 
            if (updateDrink == null || updateDrink.Id <= 0) return BadRequest();
            var bdDrink = await _context.Drinks.FindAsync(updateDrink.Id);
            if (bdDrink == null)
                return NotFound();
          
            if (bdDrink == null) return BadRequest();
            bdDrink.Count = updateDrink.Count;
            bdDrink.Price = updateDrink.Price;
            bdDrink.Name = updateDrink.Name;
            _context.Drinks.Update(bdDrink);
            _context.SaveChanges();
            return NoContent();
        }

        /// <summary>
        /// Создание напитка.
        /// </summary>
        /// <param name="dto">Напиток dto.</param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/Drinks/Create")]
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
                Price = dto.Price
            };
        
            _context.Drinks.Add(drink);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = drink.Id }, drink);
        }

        /// <summary>
        /// Изменение напитка.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var drink = await _context.Drinks.FindAsync(id);
            if (drink == null)
            {
                return NotFound();
            }
            return View(drink);
        }

        /// <summary>
        /// Удаление напитка.
        /// </summary>
        /// <param name="id">Id напитка.</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("api/Drinks/{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var drink = await _context.Drinks
                .FirstOrDefaultAsync(m => m.Id == id);
            if (drink == null)
            {
                return NotFound();
            }

           
            if (drink != null)
            {
                _context.Drinks.Remove(drink);
            } else
            {
                return NotFound();
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
