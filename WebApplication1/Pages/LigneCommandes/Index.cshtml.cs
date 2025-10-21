using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Pages.LigneCommandes
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<LigneCommande> LigneCommande { get;set; } = default!;

        public async Task OnGetAsync()
        {
            LigneCommande = await _context.LignesCommande
                .Include(l => l.Article)
                .Include(l => l.Commande).ToListAsync();
        }
    }
}
