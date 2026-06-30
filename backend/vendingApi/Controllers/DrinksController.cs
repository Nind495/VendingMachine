using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VendingApi.Contexts;
using VendingApi.Models;

namespace VendingApi.Controllers
{
    public class DrinksController : Controller
    {
        private readonly RepositoryContext _context;

        public DrinksController(RepositoryContext context)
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
            var bdDrink = _context.Drinks.Find(updateDrink.Id);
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
        /// <param name="drink"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/Drinks/Create")]
        public async Task<IActionResult> Create([FromForm] DrinkDto dto)
        {

            // 1. Проверяем валидность модели (аннотации данных в DrinkDto)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Проверяем, передан ли файл
            if (dto.File == null || dto.File.Length == 0)
            {
                return BadRequest("Файл не выбран или пуст.");
            }

            // 3. Читаем файл в массив байт
            using var memoryStream = new MemoryStream();
            await dto.File.CopyToAsync(memoryStream);
            byte[] fileBytes = memoryStream.ToArray();

            // 4. Создаем сущность и маппим данные
            var drink = new Drink
            {
                Name = dto.Name,
                Count = dto.Count,
                Image = fileBytes,
                Price = dto.Price
            };

            // 5. Сохраняем в базу данных
            _context.Drinks.Add(drink);
            await _context.SaveChangesAsync();

            // 6. Вместо NoContent лучше возвращать CreatedAtAction или Id созданного объекта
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

        // POST: Drinks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Count")] Drink drink)
        {
            if (id != drink.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(drink);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DrinkExists(drink.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(drink);
        }

        // GET: Drinks/Delete/5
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

        // POST: Drinks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var drink = await _context.Drinks.FindAsync(id);
            if (drink != null)
            {
                _context.Drinks.Remove(drink);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DrinkExists(int id)
        {
            return _context.Drinks.Any(e => e.Id == id);
        }
    }
}
