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
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public LigneCommande LigneCommande { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lignecommande = await _context.LignesCommande.FirstOrDefaultAsync(m => m.Id == id);

            if (lignecommande == null)
            {
                return NotFound();
            }
            else
            {
                LigneCommande = lignecommande;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lignecommande = await _context.LignesCommande.FindAsync(id);
            if (lignecommande != null)
            {
                LigneCommande = lignecommande;
                _context.LignesCommande.Remove(LigneCommande);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
