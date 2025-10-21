namespace WebApplication1.Services;
using WebApplication1.ViewModels;
using System.Text.Json;

public class PanierService
{
    private const string PANIER_KEY = "panier";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PanierService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public List<PanierItem> GetPanier()
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null) return new();

        // Lire depuis les cookies au lieu de la session
        if (request.Cookies.TryGetValue(PANIER_KEY, out var panierJson))
        {
            return JsonSerializer.Deserialize<List<PanierItem>>(panierJson) ?? new();
        }

        return new();
    }

    public void AjouterAuPanier(int articleId, string nom, decimal prix, string? imageUrl, int quantite = 1)
    {
        var panier = GetPanier();
        var item = panier.FirstOrDefault(p => p.ArticleId == articleId);

        if (item != null)
        {
            item.Quantite += quantite;
        }
        else
        {
            panier.Add(new PanierItem
            {
                ArticleId = articleId,
                Nom = nom,
                Prix = prix,
                ImageUrl = imageUrl,
                Quantite = quantite
            });
        }

        SauvegarderPanier(panier);
    }

    public void ModifierQuantite(int articleId, int quantite)
    {
        var panier = GetPanier();
        var item = panier.FirstOrDefault(p => p.ArticleId == articleId);

        if (item != null)
        {
            if (quantite <= 0)
                panier.Remove(item);
            else
                item.Quantite = quantite;

            SauvegarderPanier(panier);
        }
    }

    public void SupprimerDuPanier(int articleId)
    {
        var panier = GetPanier();
        var item = panier.FirstOrDefault(p => p.ArticleId == articleId);

        if (item != null)
        {
            panier.Remove(item);
            SauvegarderPanier(panier);
        }
    }

    public void ViderPanier()
    {
        var response = _httpContextAccessor.HttpContext?.Response;
        if (response != null)
        {
            response.Cookies.Delete(PANIER_KEY);
        }
    }

    private void SauvegarderPanier(List<PanierItem> panier)
    {
        var response = _httpContextAccessor.HttpContext?.Response;
        if (response != null)
        {
            var panierJson = JsonSerializer.Serialize(panier);

            // Sauvegarder dans les cookies avec une durée de 30 jours
            response.Cookies.Append(PANIER_KEY, panierJson, new Microsoft.AspNetCore.Http.CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,// inaccessible via JavaScript
                Secure = true, // Seulement HTTPS
                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax
            });
        }
    }
}