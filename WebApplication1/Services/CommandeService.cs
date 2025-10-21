namespace WebApplication1.Services;
using WebApplication1.Models;
using WebApplication1.ViewModels;

public class CommandeService
{
    private readonly AppDbContext _context;

    public CommandeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreerCommande(CheckoutViewModel model, List<PanierItem> panier)
    {
        // Créer le client
        var client = new Client
        {
            Nom = model.Nom,
            Prenom = model.Prenom,
            Email = model.Email,
            Telephone = model.Telephone,
            Adresse = model.Adresse
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        // Créer la commande
        decimal montantTotal = panier.Sum(p => p.Subtotal);
        var commande = new Commande
        {
            ClientId = client.Id,
            MontantTotal = montantTotal,
            DateCommande = DateTime.Now,
            Statut = "En attente"
        };

        _context.Commandes.Add(commande);
        await _context.SaveChangesAsync();

        // Créer les lignes de commande
        foreach (var item in panier)
        {
            var ligneCommande = new LigneCommande
            {
                CommandeId = commande.Id,
                ArticleId = item.ArticleId,
                Quantite = item.Quantite,
                PrixUnitaire = item.Prix
            };

            _context.LignesCommande.Add(ligneCommande);
        }

        await _context.SaveChangesAsync();
        return commande.Id;
    }
}