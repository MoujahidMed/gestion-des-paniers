namespace WebApplication1.ViewModels;

public class PanierItem
{
    public int ArticleId { get; set; }
    public string? Nom { get; set; }
    public decimal Prix { get; set; }
    public int Quantite { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Subtotal => Prix * Quantite;
}