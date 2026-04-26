using EquipmentRental.Data;
using EquipmentRental.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EquipmentRental.Controllers
{
    //[Authorize(Roles = "Admin")]
    public class EquipmentItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EquipmentItems
        public async Task<IActionResult> Index(string searchString)
        {
            var items = from e in _context.EquipmentItems
                        select e;

            if (!string.IsNullOrEmpty(searchString))
            {
                items = items.Where(e => e.Name.Contains(searchString));
            }

            return View(await items.ToListAsync()); 
                
        }

        // GET: EquipmentItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentItem = await _context.EquipmentItems
                .FirstOrDefaultAsync(m => m.Id == id);
            if (equipmentItem == null)
            {
                return NotFound();
            }

            return View(equipmentItem);
        }

        // GET: EquipmentItems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EquipmentItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Quantity,ImageUrl,Condition")] EquipmentItem equipmentItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipmentItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(equipmentItem);
        }

        // GET: EquipmentItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentItem = await _context.EquipmentItems.FindAsync(id);
            if (equipmentItem == null)
            {
                return NotFound();
            }
            return View(equipmentItem);
        }

        // POST: EquipmentItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Quantity,ImageUrl,Condition")] EquipmentItem equipmentItem)
        {
            if (id != equipmentItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipmentItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentItemExists(equipmentItem.Id))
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
            return View(equipmentItem);
        }

        // GET: EquipmentItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentItem = await _context.EquipmentItems
                .FirstOrDefaultAsync(m => m.Id == id);
            if (equipmentItem == null)
            {
                return NotFound();
            }

            return View(equipmentItem);
        }

        // POST: EquipmentItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipmentItem = await _context.EquipmentItems.FindAsync(id);
            if (equipmentItem != null)
            {
                _context.EquipmentItems.Remove(equipmentItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentItemExists(int id)
        {
            return _context.EquipmentItems.Any(e => e.Id == id);
        }
    }
}
