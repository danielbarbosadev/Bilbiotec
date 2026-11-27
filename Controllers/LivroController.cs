using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Bibliotec_MVC.Data;
using Bibliotec_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bibliotec_MVC.Controllers
{   
    // Denomina quem vai ter autorização para realizar método ou class (Nesse caso a Classe inteira)
    [Authorize(Roles = "Administrador, Aluno")]
    public class LivroController : Controller
    {
        private readonly AppDbContext _context;

        public LivroController(AppDbContext context)
        {
            _context = context;
        }

        // Lista os livros cadastrados no banco de dados
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Livro> livros = await _context.Livro
                .Include(l => l.IdAutorNavigation)
                .Include(l => l.IdStatusNavigation)
                .Include(l => l.IdCategoria)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
            
            if (User.IsInRole("Administrador"))
            {
                return View("ListagemAdministrador", livros);
            }

            return View("ListagemAluno", livros);
        }


    }
}