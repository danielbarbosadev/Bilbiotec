using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Bibliotec_MVC.Data;
using Bibliotec_MVC.Models;
using Bibliotec_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bibliotec_MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;

        // Permite acessar as informações do ambiente de aplicação, como o caminho da pasta wwwroot.
        private readonly IWebHostEnvironment _environment;

        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _environment = environment;
            _passwordHasher = passwordHasher;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Carrega os cursos cadastrados no banco 
        private async Task CarregarCursos()
        {
            ViewBag.Cursos = await _context.Curso
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            //Carrega os cursos cadastrados
            await CarregarCursos();

            // Retorna a view com uma view model vazia 
            // por boas práticas, é legal retornar a view model para garantir que o model seja inicializado.
            return View(new CadastrarUsuarioViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
        {
            if (model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
            {
                ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido");
            }

            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.")
            }

            // Valida campos especificos de aluno
            if (model.TipoUsuario == "Aluno")
            {
                if (string.IsNullOrWhiteSpace(model.Matricula))
                {
                    // Valida se o campo está vazio ou se possui espaço em branco
                    ModelState.AddModelError("Matricula", "Informa a matrícula");
                }
                else
                {
                    bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula);

                    if (matriculaExiste)
                    {
                        ModelState.AddModelError("Matricula", "Esta matrícula já está cadastrada");
                    }
                }

                if (!model.DataNascimento.HasValue)
                {
                    ModelState.AddModelError("DataNascimento", "Informe a data de nascimento");
                }
                // Valida se a data cadastrada é maior que a data atual
                else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
                {
                    ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
                }

                bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

                if (!cursoExiste)
                {
                    ModelState.AddModelError("IdCurso", "Selecione um curso válido");
                }
            }
        }
    }
}