namespace WebApplication1.Models;

public class Client
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required string Email { get; set; }
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }

    public ICollection<Commande>? Commandes { get; set; }
}