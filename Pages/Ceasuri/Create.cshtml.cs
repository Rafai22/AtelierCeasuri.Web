using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AtelierCeasuri.Web.Data;
using AtelierCeasuri.Web.Modele;

namespace AtelierCeasuri.Web.Pages.Ceasuri
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Ceas Ceas { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["ClientId"] = new SelectList(_context.Clienti, "Id", "Nume");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ClientId"] = new SelectList(_context.Clienti, "Id", "Nume");
                return Page();
            }

            _context.Ceasuri.Add(Ceas);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
