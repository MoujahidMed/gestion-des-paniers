namespace WebApplication1.ViewModels;

public class CheckoutViewModel
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
    public List<PanierItem> Panier { get; set; } = new();
    public decimal TotalPanier => Panier.Sum(p => p.Subtotal);
}