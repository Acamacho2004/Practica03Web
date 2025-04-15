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

        [HttpGet]
        public JsonResult ObtenerSaldoCompra(long id)
        {
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + $"Registro/ObtenerCompra/{id}";
                var response = api.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    var compra = response.Content.ReadFromJsonAsync<Principal>().Result;
                    if (compra != null)
                    {
                        return Json(new { saldo = compra.Saldo });
                    }
                }
            }

            return Json(new { error = "No se pudo obtener el saldo de la compra" });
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
                try
                {
                    var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/RegistrarPrincipal";
                    var response = api.PostAsJsonAsync(url, model).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("ObtenerTodasLasCompras");
                    }
                    else
                    {
                        var errorContent = response.Content.ReadFromJsonAsync<dynamic>().Result;
                        ViewBag.Msj = errorContent?.Error ?? "No se pudo completar su petición";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Msj = "Error al procesar la solicitud: " + ex.Message;
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult RegistrarAbono(long id = 0)
        {
            List<Principal> compras = new List<Principal>();
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/ObtenerTodasLasCompras";
                var response = api.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    compras = response.Content.ReadFromJsonAsync<List<Principal>>().Result ?? new List<Principal>();
                }
            }

            ViewBag.Compras = compras;
            ViewBag.Id_Compra = id;

            if (id > 0)
            {
                var compra = compras.FirstOrDefault(c => c.Id_Compra == id);
                if (compra != null)
                {
                    ViewBag.SaldoAnterior = compra.Saldo;
                }
            }

            return View();
        }

        [HttpPost]
        public IActionResult RegistrarAbono(Abonos model)
        {
            using (var api = _httpClient.CreateClient())
            {
                try
                {
                    var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/RegistrarAbono";
                    var response = api.PostAsJsonAsync(url, model).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var result = response.Content.ReadFromJsonAsync<dynamic>().Result;
                        if (result != null)
                        {
                            TempData["SuccessMessage"] = "Abono registrado correctamente";
                            return RedirectToAction("ObtenerTodasLasCompras");
                        }
                    }
                    else
                    {
                        var errorContent = response.Content.ReadFromJsonAsync<dynamic>().Result;
                        ViewBag.Msj = errorContent?.Error ?? "No se pudo completar su petición";
                        ViewBag.Id_Compra = model.Id_Compra;
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Msj = "Error al procesar la solicitud: " + ex.Message;
                    ViewBag.Id_Compra = model.Id_Compra;
                }
            }

            return View(model);
        }
    }
}
