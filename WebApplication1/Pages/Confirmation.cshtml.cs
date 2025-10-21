namespace WebApplication1.Pages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class ConfirmationModel : PageModel
{
    // Injection du contexte de base de données
    private readonly AppDbContext _context;

    // Commande à afficher (peut être null si non trouvée)
    public Models.Commande? Commande { get; set; }

    // Constructeur avec injection de dépendance
    public ConfirmationModel(AppDbContext context)
    {
        _context = context;
    }

    // Méthode exécutée lors de l'affichage de la page de confirmation
    public void OnGet(int id)  // 'id' est l'ID de la commande passée dans l'URL
    {
        // Charger la commande depuis la base de données avec toutes ses relations
        Commande = _context.Commandes
            .Include(c => c.Client)  // Inclure les informations du client
            .Include(c => c.LignesCommande)  // Inclure les lignes de commande
            .ThenInclude(lc => lc.Article)  // Inclure les articles de chaque ligne
            .FirstOrDefault(c => c.Id == id);  // Rechercher par ID

        // Si Commande est null, la page affichera un message d'erreur
        // (géré dans la vue HTML)
    }
}