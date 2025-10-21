namespace WebApplication1.ViewModels;
using WebApplication1.Models;

public class HomeViewModel
{
    public List<Article> Articles { get; set; } = new();
    public List<PanierItem> Panier { get; set; } = new();
    public decimal TotalPanier => Panier.Sum(p => p.Subtotal);
}