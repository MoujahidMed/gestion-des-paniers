namespace WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public class Commande
{
    public int Id { get; set; }
    public DateTime DateCommande { get; set; } = DateTime.Now;
    [Precision(18, 2)]
    public decimal MontantTotal { get; set; }
    public string Statut { get; set; } = "En attente";

    // Clé étrangère vers Client
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    // Navigation property vers les lignes de commande
    public ICollection<LigneCommande>? LignesCommande { get; set; }
}