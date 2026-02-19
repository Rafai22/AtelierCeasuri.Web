using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AtelierCeasuri.Web.Data;
using AtelierCeasuri.Web.Modele;

namespace AtelierCeasuri.Web.Pages.Operatii
{
    public class CreateModel : PageModel
    {
        private readonly AtelierCeasuri.Web.Data.ApplicationDbContext _context;

        public CreateModel(AtelierCeasuri.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["ReparatieId"] = new SelectList(_context.Reparatii, "Id", "Status");
            return Page();
        }

        [BindProperty]
        public Operatie Operatie { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Operatii.Add(Operatie);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
