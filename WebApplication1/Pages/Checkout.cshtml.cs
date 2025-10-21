namespace WebApplication1.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services;
using WebApplication1.ViewModels;

public class CheckoutModel : PageModel
{
    // Injection des services nécessaires
    private readonly PanierService _panierService;
    private readonly CommandeService _commandeService;

    // ViewModel lié au formulaire de validation
    [BindProperty]
    public CheckoutViewModel ViewModel { get; set; } = new();

    // Constructeur avec injection des services
    public CheckoutModel(PanierService panierService, CommandeService commandeService)
    {
        _panierService = panierService;
        _commandeService = commandeService;
    }

    // Méthode exécutée lors de l'affichage de la page de validation
    public IActionResult OnGet()
    {
        // Récupérer le panier actuel
        var panier = _panierService.GetPanier();

        // Si le panier est vide, rediriger vers la page d'accueil
        if (panier.Count == 0)
            return RedirectToPage("Index");

        // Assigner le panier au ViewModel pour l'affichage
        ViewModel.Panier = panier;

        // Afficher la page
        return Page();
    }

    // Méthode exécutée lors de la soumission du formulaire de commande
    public async Task<IActionResult> OnPostAsync()
    {
        // Vérifier si les données du formulaire sont valides
        if (!ModelState.IsValid)
        {
            // Recharger le panier et réafficher la page avec les erreurs
            ViewModel.Panier = _panierService.GetPanier();
            return Page();
        }

        // Récupérer le panier actuel
        var panier = _panierService.GetPanier();

        // Vérifier à nouveau que le panier n'est pas vide
        if (panier.Count == 0)
            return RedirectToPage("Index");

        try
        {
            // ÉTAPE CRITIQUE : Créer la commande en base de données
            // - Crée le client
            // - Crée la commande 
            // - Crée les lignes de commande
            int commandeId = await _commandeService.CreerCommande(ViewModel, panier);

            // Vider le panier après création réussie de la commande
            _panierService.ViderPanier();

            // Rediriger vers la page de confirmation avec l'ID de la commande
            return RedirectToPage("Confirmation", new { id = commandeId });
        }
        catch (Exception ex)
        {
            // En cas d'erreur, afficher un message et réafficher le formulaire
            ModelState.AddModelError(string.Empty, "Erreur lors de la création de la commande: " + ex.Message);
            ViewModel.Panier = panier;
            return Page();
        }
    }
}