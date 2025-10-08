using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_DB_First_Approach.Models;

namespace WebAPI_DB_First_Approach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocksItemsController : ControllerBase
    {
        private readonly StocksContext _context;

        public StocksItemsController(StocksContext context)
        {
            _context = context;
        }

        // GET: api/StocksItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StocksItem>>> GetStocksItems()
        {
            return await _context.StocksItems.ToListAsync();
        }

        // GET: api/StocksItems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StocksItem>> GetStocksItem(int id)
        {
            var stocksItem = await _context.StocksItems.FindAsync(id);

            if (stocksItem == null)
            {
                return NotFound();
            }

            return stocksItem;
        }

        // PUT: api/StocksItems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStocksItem(int id, StocksItem stocksItem)
        {
            if (id != stocksItem.Id)
            {
                return BadRequest();
            }

            _context.Entry(stocksItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StocksItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/StocksItems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<StocksItem>> PostStocksItem(StocksItem stocksItem)
        {
            _context.StocksItems.Add(stocksItem);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (StocksItemExists(stocksItem.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetStocksItem", new { id = stocksItem.Id }, stocksItem);
        }

        // DELETE: api/StocksItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStocksItem(int id)
        {
            var stocksItem = await _context.StocksItems.FindAsync(id);
            if (stocksItem == null)
            {
                return NotFound();
            }

            _context.StocksItems.Remove(stocksItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StocksItemExists(int id)
        {
            return _context.StocksItems.Any(e => e.Id == id);
        }
    }
}
