namespace WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public class Article
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public string? Description { get; set; }
    [Precision(18, 2)]
    public decimal Prix { get; set; }
    public string? ImageUrl { get; set; } // Chemin de l'image

    // Navigation property
    public ICollection<LigneCommande>? LignesCommande { get; set; }
}
