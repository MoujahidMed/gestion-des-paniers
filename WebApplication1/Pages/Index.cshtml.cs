namespace WebApplication1.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services;
using WebApplication1.ViewModels;

public class IndexModel : PageModel
{
    // Injection des dépendances : contexte BD et service panier
    private readonly AppDbContext _context;
    private readonly PanierService _panierService;

    // Propriétés liées au formulaire pour ajouter au panier
    [BindProperty]
    public int ArticleIdToAdd { get; set; }  // ID de l'article à ajouter

    [BindProperty]
    public int QuantiteToAdd { get; set; } = 1;  // Quantité par défaut = 1

    // ViewModel pour afficher les données dans la vue
    public HomeViewModel ViewModel { get; set; } = new();

    // Constructeur avec injection de dépendances
    public IndexModel(AppDbContext context, PanierService panierService)
    {
        _context = context;
        _panierService = panierService;
    }

    // Méthode exécutée lors d'une requête GET (affichage de la page)
    public void OnGet()
    {
        // Charger tous les articles depuis la base de données
        ViewModel.Articles = _context.Articles.ToList();

        // Récupérer le panier actuel depuis les cookies
        ViewModel.Panier = _panierService.GetPanier();
    }

    // Méthode exécutée lors du clic sur "Ajouter au panier"
    public IActionResult OnPostAjouter()
    {
        // Rechercher l'article dans la base de données par son ID
        var article = _context.Articles.Find(ArticleIdToAdd);

        // Si l'article existe, l'ajouter au panier
        if (article != null)
        {
            _panierService.AjouterAuPanier(
                article.Id,
                article.Nom,
                article.Prix,
                article.ImageUrl,
                QuantiteToAdd
            );
        }

        // Recharger la page pour afficher les modifications
        return RedirectToPage();
    }

    // Méthode pour modifier la quantité d'un article dans le panier
    public IActionResult OnPostModifier(int articleId, int quantite)
    {
        // Appeler le service pour mettre à jour la quantité
        _panierService.ModifierQuantite(articleId, quantite);
        return RedirectToPage();
    }

    // Méthode pour supprimer un article du panier
    public IActionResult OnPostSupprimer(int articleId)
    {
        // Appeler le service pour supprimer l'article
        _panierService.SupprimerDuPanier(articleId);
        return RedirectToPage();
    }

    // Méthode pour vider complètement le panier
    public IActionResult OnPostVider()
    {
        // Appeler le service pour vider le panier
        _panierService.ViderPanier();
        return RedirectToPage();
    }
}