using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AtelierCeasuri.Web.Data;
using AtelierCeasuri.Web.Modele;

namespace AtelierCeasuri.Web.Pages.Ceasuri
{
    public class EditModel : PageModel
    {
        private readonly AtelierCeasuri.Web.Data.ApplicationDbContext _context;

        public EditModel(AtelierCeasuri.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Ceas Ceas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ceas =  await _context.Ceasuri.FirstOrDefaultAsync(m => m.Id == id);
            if (ceas == null)
            {
                return NotFound();
            }
            Ceas = ceas;
           ViewData["ClientId"] = new SelectList(_context.Clienti, "Id", "Nume");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Ceas).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CeasExists(Ceas.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool CeasExists(int id)
        {
            return _context.Ceasuri.Any(e => e.Id == id);
        }
    }
}
