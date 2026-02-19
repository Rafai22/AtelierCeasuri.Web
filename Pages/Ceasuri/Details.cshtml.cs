using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AtelierCeasuri.Web.Data;
using AtelierCeasuri.Web.Modele;

namespace AtelierCeasuri.Web.Pages.Ceasuri
{
    public class DetailsModel : PageModel
    {
        private readonly AtelierCeasuri.Web.Data.ApplicationDbContext _context;

        public DetailsModel(AtelierCeasuri.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Ceas Ceas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ceas = await _context.Ceasuri.FirstOrDefaultAsync(m => m.Id == id);
            if (ceas == null)
            {
                return NotFound();
            }
            else
            {
                Ceas = ceas;
            }
            return Page();
        }
    }
}
