using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AtelierCeasuri.Web.Data;
using AtelierCeasuri.Web.Modele;

namespace AtelierCeasuri.Web.Pages.Reparatii
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reparatie Reparatie { get; set; } = default!;

        public SelectList AngajatiList { get; set; } = default!;
        public SelectList CeasuriList { get; set; } = default!;

        public IActionResult OnGet()
        {
            CeasuriList = new SelectList(_context.Ceasuri, "Id", "Model");
            AngajatiList = new SelectList(_context.Angajati, "Id", "Nume");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            CeasuriList = new SelectList(_context.Ceasuri, "Id", "Model");
            AngajatiList = new SelectList(_context.Angajati, "Id", "Nume");

            if (!ModelState.IsValid)
                return Page();

            _context.Reparatii.Add(Reparatie);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
