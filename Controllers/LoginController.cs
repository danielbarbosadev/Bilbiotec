using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Bibliotec_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;

namespace Bibliotec_MVC.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Recebe os dados enviados pelo formulário
        [HttpPost]
        public IActionResult Index(LoginViewModels loginModel)
        {
            // Verifica se os dados recebidos atendem as regras de validação.
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            // Mensagem temporária para testar
            ModelState.AddModelError("", "Autenticação ainda não implementada");
            return View(loginModel);
        }

        
    }
}