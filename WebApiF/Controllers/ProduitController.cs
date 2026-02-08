using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebApiF.DTOs;
using WebApiF.Services;

namespace WebApiF.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProduitController : ControllerBase
    {
        private readonly IProduitService _produitService;

        public ProduitController(IProduitService produitService)
        {
            _produitService = produitService;
        }
        //Afficher 
        [HttpGet] 
        public async Task<IActionResult> GetProduits() 
        { 
            var produits = await _produitService.GetAllProduit();
            return Ok(produits); 
        }

        //Creer un nouveau Produit
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProduitDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

             try
            {
                var produitCree = await _produitService.CreerProduit(dto);

                return StatusCode(201, $"Produit à été creer avec  success");

            }
           catch (Exception ex)
           {
            return StatusCode(500, new { message = ex.Message });
          }
        }


        // Récupérer un produit par Id

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var produit = await _produitService.GetProduitById(id);

            if (produit == null)
                return NotFound(); // 404

            var dto = new ProduitDto
            {
                Nom = produit.Nom,
                Prix = produit.Prix,
                //.ToString("0.##", CultureInfo.GetCultureInfo("fr-FR")),
                Stock = produit.Stock
            };

            return Ok(dto); // 200 + JSON
        }

        //modifier un produit
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProduitDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // 400

            try
            {
                var updated = await _produitService.UpdateProduit(id, dto);

                if (updated == null)
                    return NotFound(); // 404

                return Ok(updated); // 200 + JSON
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Impossible de contacter le serveur d’authentification.");
                return StatusCode(500, new { message = ex.Message }); // 500
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var produit = await _produitService.GetProduitById(id);

            if (produit == null)
                return NotFound(); // 404

            try
            {
                await _produitService.SupprimerProduit(id);
                return NoContent(); // 204 : suppression réussie, pas de contenu
               
                //return Ok(new { message = "Produit supprimé avec succès" }); //:renvoyer un message JSON
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message }); // 500
            }
        }

    }
}
