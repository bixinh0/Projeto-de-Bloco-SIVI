using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SIVI.Data;
using SIVI.Models;

namespace SIVI.Pages.Usuarios
{
    public class CreateModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public CreateModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        // Ajuste no código gerado: Usuario é abstrata e não pode ser criada direto,
        // então o formulário recebe os campos soltos e a página cria a subclasse certa.
        [BindProperty]
        public string Perfil { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(100)]
        public string Nome { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Informe o e-mail.")]
        [StringLength(150)]
        [Display(Name = "E-mail")]
        public string Email { get; set; }

        [BindProperty]
        [Display(Name = "Registro ou cargo")]
        public string Complemento { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Polimorfismo: a variável é do tipo Usuario,
            // mas o objeto criado depende do perfil escolhido.
            Usuario usuario;
            if (Perfil == "Administrador")
            {
                Administrador administrador = new Administrador();
                administrador.Cargo = Complemento;
                usuario = administrador;
            }
            else
            {
                Vistoriador vistoriador = new Vistoriador();
                vistoriador.Registro = Complemento;
                usuario = vistoriador;
            }

            usuario.Nome = Nome;
            usuario.Email = Email;

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
