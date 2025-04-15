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
            System.Diagnostics.Debug.WriteLine($"ObtenerSaldoCompra - ID recibido: {id}");

            if (id <= 0)
            {
                System.Diagnostics.Debug.WriteLine("ID inválido, retornando saldo 0");
                return Json(new { saldo = 0 });
            }

            using (var api = _httpClient.CreateClient())
            {
                var baseUrl = _configuration.GetSection("Variables:urlApi").Value;
                if (!baseUrl.EndsWith("/"))
                {
                    baseUrl += "/";
                }
                System.Diagnostics.Debug.WriteLine($"URL base de la API: {baseUrl}");

                var url = $"{baseUrl}Registro/ObtenerSaldoCompra/{id}";
                System.Diagnostics.Debug.WriteLine($"URL completa de la API: {url}");

                try
                {
                    api.DefaultRequestHeaders.Accept.Clear();
                    api.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    var response = api.GetAsync(url).Result;
                    System.Diagnostics.Debug.WriteLine($"Código de respuesta: {response.StatusCode}");

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = response.Content.ReadAsStringAsync().Result;
                        System.Diagnostics.Debug.WriteLine($"Contenido de la respuesta: {responseContent}");

                        var result = System.Text.Json.JsonSerializer.Deserialize<SaldoResponse>(responseContent);
                        if (result != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"Saldo encontrado: {result.Saldo}");
                            return Json(new { saldo = result.Saldo });
                        }
                    }
                    else
                    {
                        var errorContent = response.Content.ReadAsStringAsync().Result;
                        System.Diagnostics.Debug.WriteLine($"Error en la respuesta: {errorContent}");
                        System.Diagnostics.Debug.WriteLine($"URL que falló: {url}");
                        System.Diagnostics.Debug.WriteLine($"Status code: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Excepción al obtener saldo: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    if (ex.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine("No se pudo obtener el saldo, retornando 0");
            return Json(new { saldo = 0 });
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

            return View(new AbonoDTO());
        }

        [HttpPost]
        public IActionResult RegistrarAbono(AbonoDTO model)
        {
            // Log para verificar los datos recibidos del formulario
            System.Diagnostics.Debug.WriteLine($"Datos recibidos - Id_Compra: {model.Id_Compra}, Monto: {model.Monto}");

            using (var api = _httpClient.CreateClient())
            {
                try
                {
                    // Primero obtener la información de la compra
                    var urlCompras = _configuration.GetSection("Variables:urlApi").Value + "Registro/ObtenerTodasLasCompras";
                    System.Diagnostics.Debug.WriteLine($"URL para obtener compras: {urlCompras}");
                    
                    // Configurar los headers para aceptar JSON
                    api.DefaultRequestHeaders.Accept.Clear();
                    api.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    
                    var responseCompras = api.GetAsync(urlCompras).Result;
                    System.Diagnostics.Debug.WriteLine($"Código de respuesta al obtener compras: {responseCompras.StatusCode}");

                    if (!responseCompras.IsSuccessStatusCode)
                    {
                        var errorContent = responseCompras.Content.ReadAsStringAsync().Result;
                        System.Diagnostics.Debug.WriteLine($"Error al obtener compras: {errorContent}");
                        ViewBag.Msj = $"No se pudo obtener la información de las compras. Error: {responseCompras.StatusCode}";
                        return View(model);
                    }

                    var responseContent = responseCompras.Content.ReadAsStringAsync().Result;
                    System.Diagnostics.Debug.WriteLine($"Contenido de la respuesta: {responseContent}");

                    try
                    {
                        var compras = System.Text.Json.JsonSerializer.Deserialize<List<Principal>>(responseContent);
                        if (compras == null || !compras.Any())
                        {
                            System.Diagnostics.Debug.WriteLine("No se encontraron compras");
                            ViewBag.Msj = "No se encontraron compras";
                            return View(model);
                        }

                        var compra = compras.FirstOrDefault(c => c.Id_Compra == model.Id_Compra);
                        if (compra == null)
                        {
                            System.Diagnostics.Debug.WriteLine($"No se encontró la compra con ID: {model.Id_Compra}");
                            ViewBag.Msj = "No se encontró la compra seleccionada";
                            return View(model);
                        }

                        System.Diagnostics.Debug.WriteLine($"Compra obtenida - ID: {compra.Id_Compra}, Descripción: {compra.Descripcion}");

                        // Crear el objeto para el registro del abono
                        var abonoRequest = new
                        {
                            Id_Compra = model.Id_Compra,
                            Monto = model.Monto,
                            Principal = compra
                        };

                        var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/RegistrarAbono";
                        System.Diagnostics.Debug.WriteLine($"URL de la API: {url}");
                        System.Diagnostics.Debug.WriteLine($"Datos a enviar: {System.Text.Json.JsonSerializer.Serialize(abonoRequest)}");

                        // Configurar los headers para la solicitud POST
                        api.DefaultRequestHeaders.Accept.Clear();
                        api.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                        var response = api.PostAsJsonAsync(url, abonoRequest).Result;
                        System.Diagnostics.Debug.WriteLine($"Código de respuesta: {response.StatusCode}");

                        if (response.IsSuccessStatusCode)
                        {
                            var abonoResponseContent = response.Content.ReadAsStringAsync().Result;
                            System.Diagnostics.Debug.WriteLine($"Contenido de la respuesta: {abonoResponseContent}");

                            try
                            {
                                var result = System.Text.Json.JsonSerializer.Deserialize<dynamic>(abonoResponseContent);
                                System.Diagnostics.Debug.WriteLine($"Respuesta exitosa: {result}");

                                // Verificar si la respuesta tiene la propiedad Redireccionar
                                if (result != null && result.GetProperty("Redireccionar").GetBoolean())
                                {
                                    var mensaje = result.GetProperty("Mensaje").GetString();
                                    TempData["SuccessMessage"] = mensaje ?? "Abono registrado correctamente";
                                    return RedirectToAction("ConsultarAbono");
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error al deserializar respuesta: {ex.Message}");
                                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                                // Si hay un error en la deserialización pero el abono se registró correctamente,
                                // redirigimos de todas formas
                                TempData["SuccessMessage"] = "Abono registrado correctamente";
                                return RedirectToAction("ConsultarAbono");
                            }
                        }
                        else
                        {
                            var errorResponseContent = response.Content.ReadAsStringAsync().Result;
                            System.Diagnostics.Debug.WriteLine($"Contenido del error: {errorResponseContent}");
                            
                            try
                            {
                                var errorObj = System.Text.Json.JsonSerializer.Deserialize<dynamic>(errorResponseContent);
                                var errorMessage = errorObj?.GetProperty("Error").GetString();
                                if (string.IsNullOrEmpty(errorMessage))
                                {
                                    errorMessage = errorResponseContent;
                                }
                                ViewBag.Msj = errorMessage ?? "No se pudo completar su petición";
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error al deserializar: {ex.Message}");
                                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                                ViewBag.Msj = $"Error al procesar la respuesta: {errorResponseContent}";
                            }
                            ViewBag.Id_Compra = model.Id_Compra;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al deserializar: {ex.Message}");
                        ViewBag.Msj = $"Error: {responseContent}";
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Excepción: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                    ViewBag.Msj = $"Error al procesar la solicitud: {ex.Message}";
                    ViewBag.Id_Compra = model.Id_Compra;
                }
            }

            // Si llegamos aquí, significa que hubo un error o no se pudo procesar la solicitud
            // Necesitamos recargar los datos de las compras para el dropdown
            List<Principal> listaCompras = new List<Principal>();
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/ObtenerTodasLasCompras";
                var response = api.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    listaCompras = response.Content.ReadFromJsonAsync<List<Principal>>().Result ?? new List<Principal>();
                }
            }

            ViewBag.Compras = listaCompras;
            return View(model);
        }

        [HttpGet]
        public IActionResult ConsultarAbono()
        {
            using (var api = _httpClient.CreateClient())
            {
                var url = _configuration.GetSection("Variables:urlApi").Value + "Registro/ConsultarAbono";
                System.Diagnostics.Debug.WriteLine($"URL para obtener abonos: {url}");

                try
                {
                    api.DefaultRequestHeaders.Accept.Clear();
                    api.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var response = api.GetAsync(url).Result;
                    System.Diagnostics.Debug.WriteLine($"Código de respuesta: {response.StatusCode}");

                    if (response.IsSuccessStatusCode)
                    {
                        var content = response.Content.ReadAsStringAsync().Result;
                        System.Diagnostics.Debug.WriteLine($"Contenido de la respuesta: {content}");

                        var abonos = JsonSerializer.Deserialize<List<Abonos>>(content);
                        return View(abonos ?? new List<Abonos>());
                    }
                    else
                    {
                        ViewBag.Msj = "El servicio de consulta de abonos no está disponible en este momento.";
                        return View(new List<Abonos>());
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al obtener abonos: {ex.Message}");
                    ViewBag.Msj = "Error al obtener los abonos";
                    return View(new List<Abonos>());
                }
            }
        }

        // Clase para deserializar la respuesta de la API
        private class SaldoResponse
        {
            public decimal Saldo { get; set; }
        }
    }
}
