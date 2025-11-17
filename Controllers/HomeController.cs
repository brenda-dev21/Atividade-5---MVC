using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        //Clientes
        Cliente cliente1 = new Cliente(01, "Brenda Santos", "671.025.100-47", "brenda.silvaa@gmail.com", "Douguinho");
        Cliente cliente2 = new Cliente(02, "Henrique Pereira", "793.978.250-97", "henrique.pereira22@gmail.com", "Enolinha");
        Cliente cliente3 = new Cliente(03, "Katia Gonzaga", "731.137.770-62", "katia.gon3@gmail.com", "Gordinha");
        Cliente cliente4 = new Cliente(04, "Marcio Gonzaga", "804.414.950-36", "marcio.gonzaga@gmail.com", "Nekozin");
        Cliente cliente5 = new Cliente(05, "Barbara Romagna", "013.057.050-84", "babi.romagna@gmail.com", "Kai");
        Cliente cliente6 = new Cliente(06, "Beatrice Gonzaga", "544.770.570-32", "haru.nick@gmail.com", "Marley Akira");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        listaClientes.Add(cliente4);
        listaClientes.Add(cliente5);
        listaClientes.Add(cliente6);

        ViewBag.listaClientes = listaClientes;

        //Fornecedores
        Fornecedor fornecedor1 = new Fornecedor(01, "PetStore", "92.220.491/0001-02", "petstore@outlook.br");
        Fornecedor fornecedor2 = new Fornecedor(02, "PetLove", "69.803.339/0001-22", "petlove@outlook.br");
        Fornecedor fornecedor3 = new Fornecedor(03, "PetCenter", "03.102.822/0001-71", "petcenter@outlook.br");
        Fornecedor fornecedor4 = new Fornecedor(04, "PetLivre", "56.093.468/0001-22", "petlivre@outlook.br");

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);
        listaFornecedores.Add(fornecedor3);
        listaFornecedores.Add(fornecedor4);

        ViewBag.listaFornecedores = listaFornecedores;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
