using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebApiF.Data;
using WebApiF.DTOs;
using WebApiF.Model;

namespace WebApiF.Services
{
    public class ProduitService : IProduitService
    {

        private readonly MydbContext _context;
        public ProduitService(MydbContext context)
        {
            _context = context;

        }


        public async Task<Produit> CreerProduit(ProduitDto dto)
        {
            // On laisse EF gérer l'Id (Identity)

            var prix = Convert.ToDecimal(dto.Prix, CultureInfo.GetCultureInfo("fr-FR"));
            //“Voici des données. Vérifie-les et crée un produit valide selon tes règles métier.”
            // Ici, tu utilises les valeurs contenues dans le DTO pour instancier un objet du domaine(Produit).
            var produit = new Produit(dto.Nom, prix, dto.Stock);
            // ton constructeur exige un Id > 0. 
            // Si tu ajoutes un constructeur sans paramètre, tu pourras faire : //
            //var produit = new Produit(dto.Nom,dto.Prix,dto.Stock); //
            produit.ChangerNom(dto.Nom);
            produit.ChangerPrix(prix);
            produit.ChangerStock(dto.Stock);
            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
            return produit;
        }

        // Récupérer tous les produits

        public async Task<IEnumerable<Produit>> GetAllProduit()
        {
            return await _context.Produits.ToListAsync();
        }


        // Mise à jour d'un produit (nom, prix, stock)
        public async Task<Produit?> UpdateProduit(int id, ProduitDto dto)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return null;
           // var prix = Convert.ToDecimal(dto.Prix, CultureInfo.GetCultureInfo("fr-FR"));

            // On utilise les règles métier existantes
            produit.ChangerNom(dto.Nom);

            produit.ChangerPrix(dto.Prix);
            produit.ChangerStock(dto.Stock);
            await _context.SaveChangesAsync();
            return produit;
        }

        // Récupérer un produit par Id
        public async Task<Produit?> GetProduitById(int id)
        {
            return await _context.Produits.FindAsync(id);

        }

        // Suppression d'un produit
        public async Task<bool> SupprimerProduit(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return false;
            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
            return true;
        }

        // Ajouter au stock
        public async Task<bool> AjouterStock(int id, int quantite)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return false;
            produit.AjouterAuStock(quantite);
            await _context.SaveChangesAsync();
            return true;
        }
        // Retirer du stock
        public async Task<bool> RetirerStock(int id, int quantite)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return false;
            produit.RetirerDuStock(quantite);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
