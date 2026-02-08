using WebApiF.DTOs;
using WebApiF.Model;

namespace WebApiF.Services
{
    public interface IProduitService
    {
        Task<Produit> CreerProduit(ProduitDto dto);
        Task<Produit?> GetProduitById(int id);
        Task<IEnumerable<Produit>> GetAllProduit();
        Task<Produit?> UpdateProduit(int id, ProduitDto dto);
        Task<bool> SupprimerProduit(int id);
        Task<bool> AjouterStock(int id, int quantite);
        Task<bool> RetirerStock(int id, int quantite);


    }
}
