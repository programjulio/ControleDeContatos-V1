using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using ControleDeContatos.Models;

namespace ControleDeContatos.Controllers
{
    public class EntregadorController : Controller
    {
        private static List<EntregadorModel> _entregadores = new List<EntregadorModel>();

        public IActionResult Index()
        {
            return View(_entregadores);
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Criar(EntregadorModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _entregadores.Add(model);
            TempData["MensagemSucesso"] = "Entregador cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
