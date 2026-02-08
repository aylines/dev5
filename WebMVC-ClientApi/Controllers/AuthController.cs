using Microsoft.AspNetCore.Mvc;
using WebMVC_ClientApi.Models;

namespace WebMVC_ClientApi.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient; 
        public AuthController(IHttpClientFactory httpClientFactory)
        { 
            _httpClient = httpClientFactory.CreateClient("ApiClient"); 
        
        }
        /*************Inscription**************/

        [HttpGet]
        public IActionResult Inscription()
        {
            return View(new InscriptionDto());

        }
        [HttpPost]
        public async Task<IActionResult> Inscription(InscriptionDto model)
        {
            if (!ModelState.IsValid) 
                return View(model);
            var response = await _httpClient.PostAsJsonAsync("api/auth/inscription", model);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Impossible de créer le compte");
                return View(model);
            }
            // Redirection vers la page de connexion après inscription
            return RedirectToAction("Login");
        }

        /*************Login**************/
        [HttpGet]
        public IActionResult Login() 
        { 
            
            return View(new LoginDto());
        
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid) 
                return View(model);
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);
            if (!response.IsSuccessStatusCode)
            { 
                ModelState.AddModelError("", "Identifiants incorrects");
                return View(model); 
            }
            var result = await response.Content.ReadFromJsonAsync<TokenResponse>(); 
            // Stocker le token en session
            HttpContext.Session.SetString("JWToken", result.Token); 
            return RedirectToAction("Index", "Produit"); 
        }

        /*************Logout**************/
        public IActionResult Logout() 
        { 
            HttpContext.Session.Remove("JWToken"); 
            return RedirectToAction("Login");
        
        }

        public class TokenResponse 
        { 
            public string Token { get; set; } 
        }

    }
}
