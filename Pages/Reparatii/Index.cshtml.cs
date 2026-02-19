using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AtelierCeasuri.Web.Data;
using AtelierCeasuri.Web.Modele;

namespace AtelierCeasuri.Web.Pages.Reparatii
{
    public class IndexModel : PageModel
    {
        private readonly AtelierCeasuri.Web.Data.ApplicationDbContext _context;

        public IndexModel(AtelierCeasuri.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Reparatie> Reparatie { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Reparatie = await _context.Reparatii
                .Include(r => r.Ceas).ToListAsync();
        }
    }
}
