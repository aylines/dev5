using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WebApiF.Data;
using WebApiF.Model;

namespace WebApiF.Services
{
    public class UserService
    {
        private readonly MydbContext _context; public UserService(MydbContext context) { _context = context; }


        // methode creer user
        public async Task<User> CreateUser(string username, string password, string role)
        {
            // Vérifier si l'utilisateur existe déjà
            var exists = await _context.Utilisateurs.AnyAsync(u => u.Username == username);
            if (exists)
                throw new Exception("Nom d'utilisateur déjà utilisé");

            var user = new User
            {
                Username = username,
                PasswordHash = ComputeHash(password),
                //ajouter un role
                Role = role
            }
            ;
            _context.Utilisateurs.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }


        public async Task<User?> ValidateUser(string username, string password)
        {
            var user = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Username == username); 
            
            if (user == null) 
                return null; 
            // Vérifier le hash
            /*var hash = ComputeHash(password); 
            if (user.PasswordHash != hash) 
               return null;*/
            return user;
        } 
        public static string ComputeHash(string input) 
        { 
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        } 
    }
        }
