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
    public class EditModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public EditModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        // Só para mostrar o perfil na tela. O perfil não muda na edição.
        public Usuario Usuario { get; set; }

        [BindProperty]
        public int Id { get; set; }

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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            Usuario = usuario;
            Id = usuario.Id;
            Nome = usuario.Nome;
            Email = usuario.Email;
            if (usuario is Vistoriador vistoriador)
            {
                Complemento = vistoriador.Registro;
            }
            else if (usuario is Administrador administrador)
            {
                Complemento = administrador.Cargo;
            }
            return Page();
        }

        // Ajuste no código gerado: carrega o usuário do banco e troca só os campos do formulário.
        public async Task<IActionResult> OnPostAsync()
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == Id);
            if (usuario == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                Usuario = usuario;
                return Page();
            }

            usuario.Nome = Nome;
            usuario.Email = Email;
            if (usuario is Vistoriador vistoriador)
            {
                vistoriador.Registro = Complemento;
            }
            else if (usuario is Administrador administrador)
            {
                administrador.Cargo = Complemento;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
