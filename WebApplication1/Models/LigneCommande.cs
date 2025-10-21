namespace WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public class LigneCommande
{
    public int Id { get; set; }
    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }
    public int ArticleId { get; set; }
    public Article? Article { get; set; }
    public int Quantite { get; set; }
    [Precision(18, 2)]
    public decimal PrixUnitaire { get; set; }
    [NotMapped]
    public decimal Subtotal => Quantite * PrixUnitaire;
}