using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Bibliotec_MVC.Data;
using Bibliotec_MVC.Models;
using Bibliotec_MVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;

namespace Bibliotec_MVC.Controllers
{
    public class LoginController : Controller
    {
        // Injeção de Dependencia: Permite consultar e manipular os dados do banco
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        // Vão ser comparado o _context com _passwordHasher e verificar se as senhas digitadas forem iguais
        /*
            EXEMPLO:

            Usuário digitou a senha "randon345"
            Sistema cria um hash a partir dessa senha hash: AWDYUP54
            Sistema atráves do _context procura o email digitado verifica a senha correspondente a esse email,
            depois verifica se o a senha que já está com o hash no banco 
        */

        public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Recebe os dados enviados pelo formulário
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModels loginModel)
        {
            // Verifica se os dados recebidos atendem as regras de validação.
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            Usuario? usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Email == loginModel.Email && u.Excluido == false);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos1.");
                return View(loginModel);
            }

            // Verifica se a senha informada corresponde ao hash armazenado.
            // o método recebe 3 parâmetros
            var resultadoSenha = _passwordHasher.VerifyHashedPassword
            (
                usuario,            // Objeto que representa o usuário encontrado no banco.
                usuario.Senha,      // Hash da senha armazenada no banco de dados.
                loginModel.Senha    // Senha digitada pelo usuário no formulário de login.
            );

            // Verifica se a senha está incorreta
            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos2.");
                return View(loginModel);
            }

            // Verifica se a senha está correta, mas o hash precisa ser atualizado
            if (resultadoSenha == PasswordVerificationResult.Success)
            {
                // Gera um novo hash da senha utilizando as configurações de segurança atuais.
                usuario.Senha = _passwordHasher.HashPassword(usuario, loginModel.Senha);

                // Salva o novo hash no banco de dados
                await _context.SaveChangesAsync();
            }

            // Verifica se o usuário está cadastrado como administrador
            // Verifica dentro da tabela adm se o usuário possui registro
            // Retorna true se existir pelo menos um registro que atende a condição informada.
            bool administrador = await _context.Administrador.AnyAsync(a => a.IdAdministrador == usuario.IdUsuario);

            bool aluno = await _context.Aluno.AnyAsync(a => a.IdAluno == usuario.IdUsuario);

            // Coloca o tipo do perfil de usuário na variável tipoUsuario.
            string? tipoUsuario = administrador ? "Administrador" : aluno ? "Aluno" : null;

            // Cria uma lista de Claims com as informações do usuário autenticado

            var claims = new List<Claim>
            {
                // Armazena o identificador(id) do usuário
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),

                // Armazena o nome do usuário
                new Claim(ClaimTypes.Name, usuario.Nome),
                
                // Armazena o email do usuário
                new Claim(ClaimTypes.Email, usuario.Email),

                // Armazena o tipo de usuário para o controle de acesso
                new Claim(ClaimTypes.Role, tipoUsuario)
            };

            // Cria a identidade do usuário utilizando as Claims
            // ClaimsIdentity -> Como se fosse uma carteira de identificação do usuário dentro do sistema
            // Cookies -> Informa que estmaos utilizando o tipo de autenticação por cookies
            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);


            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Remove os cookies de autenticação
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        // [Authorize]
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }  
}