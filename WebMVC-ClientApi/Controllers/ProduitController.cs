using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebMVC_ClientApi.Models;
using WebMVC_ClientApi.Services;

namespace WebMVC_ClientApi.Controllers
{
    public class ProduitController : Controller
    {
        private readonly ProduitApiClient _apiClient;
        public ProduitController(ProduitApiClient apiClient)
        { 
            _apiClient = apiClient; 
        }
     
        public async Task<IActionResult> Index()
        { 
            var produits = await _apiClient.GetAllAsync(); 
            return View(produits); 
        }

        [HttpGet] 
        public IActionResult Create() 
        { 
            return View(); 
        
        }

        [HttpPost] 
        public async Task<IActionResult> Create(ProduitDto dto) 
        { 
            if (!ModelState.IsValid) 
                return View(dto); 
            await _apiClient.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id) 
        { 
            var produit = await _apiClient.GetByIdAsync(id);
            if (produit == null) return NotFound(); 
            return View(produit); 
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var produit = await _apiClient.GetByIdAsync(id);
            if (produit == null)
                return NotFound();
            return View(produit);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProduitDto dto)
        { 
            if (!ModelState.IsValid) 
                return View(dto); 
            await _apiClient.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index)); 
        }

        [HttpGet] 
        public async Task<IActionResult> Delete(int id)
        { 
            var produit = await _apiClient.GetByIdAsync(id); 
            if (produit == null) 
                return NotFound();
            return View(produit);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id) 
        { 
            await _apiClient.DeleteAsync(id); 
            return RedirectToAction(nameof(Index));
        }


    }
}
