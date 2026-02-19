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
    public class IndexModel : PageModel
    {
        private readonly AtelierCeasuri.Web.Data.ApplicationDbContext _context;

        public IndexModel(AtelierCeasuri.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Ceas> Ceas { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Ceas = await _context.Ceasuri
                .Include(c => c.Client).ToListAsync();
        }
    }
}
