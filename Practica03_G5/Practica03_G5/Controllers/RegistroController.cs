using Microsoft.AspNetCore.Mvc;
using Practica03_G5.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Practica03_G5.Controllers
{
    public class RegistroController : Controller
    {
        private readonly IHttpClientFactory _httpClient;
        private readonly IConfiguration _configuration;

        public RegistroController(IHttpClientFactory httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

        }

        [HttpGet]
        public IActionResult ObtenerTodasLasCompras()
        {
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/ObtenerTodasLasCompras";

                var response = api.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    var datosResult = response.Content.ReadFromJsonAsync<List<Principal>>().Result;

                    if (datosResult != null)
                    {
                        return View(datosResult);
                    }
                }
            }

            return View(new List<Principal>());
        }

        [HttpGet]
        public IActionResult ObtenerComprasPendientes()
        {
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/ObtenerComprasPendientes";

                var response = api.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    var datosResult = response.Content.ReadFromJsonAsync<List<Principal>>().Result;

                    if (datosResult != null)
                    {
                        return View(datosResult);
                    }
                }
            }

            return View(new List<Principal>());
        }

        public IActionResult ObtenerSaldoCompra()
        {
            return View();
        }

        public IActionResult RegistrarAbono()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegistrarPrincipal()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegistrarPrincipal(Principal model)
        {
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/RegistrarPrincipal";

                var response = api.PostAsJsonAsync(url, model).Result;

                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadFromJsonAsync<Respuesta>().Result;
                    if (result != null && result.Indicador)
                        return RedirectToAction("ObtenerTodasLasCompras", "Registro");
                    else
                        ViewBag.Msj = result!.Mensaje;
                }
                else
                {
                  
                    try
                    {
                        var errorResponse = response.Content.ReadFromJsonAsync<dynamic>().Result;
                        ViewBag.Msj = errorResponse?.Error ?? "No se pudo completar su petición";
                    }
                    catch
                    {
                        ViewBag.Msj = "No se pudo completar su petición";
                    }
                }
            }
            return View(model);
        }

    }
}
