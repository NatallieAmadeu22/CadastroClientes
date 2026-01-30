using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CadastroClientes.Data;
using CadastroClientes.Models;

namespace CadastroClientes.Controllers
{

    public class ClienteController : Controller
    {
        private static List<Cliente> clientes = new();

        public IActionResult Index()
        {
            return View(clientes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.Id = clientes.Count + 1;
                clientes.Add(cliente);
                return RedirectToAction("Index");
            }

            return View(cliente);
        }
    }
}
        