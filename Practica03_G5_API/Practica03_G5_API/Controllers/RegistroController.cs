using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Practica03_G5_API.Models;
using System.Data;

namespace Practica03_G5_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public RegistroController(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("BDConnection");
        }


        [HttpGet("ObtenerTodasLasCompras")]
        public IActionResult ObtenerTodasLasCompras()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("ObtenerTodasLasCompras", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            List<Principal> compras = new List<Principal>();
                            while (reader.Read())
                            {
                                compras.Add(new Principal
                                {
                                    Id_Compra = reader.GetInt64(reader.GetOrdinal("Id_Compra")),
                                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                                    Saldo = reader.GetDecimal(reader.GetOrdinal("Saldo")),
                                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
                                    Precio = reader.GetDecimal(reader.GetOrdinal("Precio"))
                                });
                            }
                            return Ok(compras);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Error interno del servidor: {ex.Message}" });
            }
        }


        [HttpGet("ObtenerComprasPendientes")]
        public IActionResult ObtenerComprasPendientes()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    
                    // Usar el procedimiento almacenado ObtenerComprasPendientes
                    using (SqlCommand command = new SqlCommand("ObtenerComprasPendientes", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            List<Principal> comprasPendientes = new List<Principal>();
                            
                            while (reader.Read())
                            {
                                comprasPendientes.Add(new Principal
                                {
                                    Id_Compra = Convert.ToInt64(reader["Id_Compra"]),
                                    Precio = Convert.ToDecimal(reader["Precio"]),
                                    Saldo = Convert.ToDecimal(reader["Saldo"]),
                                    Descripcion = reader["Descripcion"].ToString(),
                                    Estado = reader["Estado"] != DBNull.Value ? reader["Estado"].ToString() : "Pendiente" // Asegurar que Estado no sea null
                                });
                            }
                            
                            return Ok(comprasPendientes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Error interno del servidor: {ex.Message}" });
            }
        }

        [HttpGet("ObtenerSaldoCompra/{idCompra}")]
        public IActionResult ObtenerSaldoCompra(long idCompra)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("ObtenerSaldoCompra", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id_Compra", idCompra);
                        object result = command.ExecuteScalar();

                        if (result == null)
                        {
                            return NotFound(new { Error = $"No se encontró la compra con ID {idCompra}" });
                        }

                        decimal saldo = Convert.ToDecimal(result);
                        return Ok(new { Saldo = saldo });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Error interno del servidor: {ex.Message}" });
            }
        }


        [HttpPost("RegistrarAbono")]
        public IActionResult RegistrarAbono([FromBody] Abonos abono)
        {
            try
            {
                // Validar que el objeto no sea nulo
                if (abono == null)
                {
                    return BadRequest(new { Error = "Los datos del abono no pueden ser nulos" });
                }

                // Validar que Id_Compra y Monto sean válidos
                if (abono.Id_Compra <= 0)
                {
                    return BadRequest(new { Error = "El Id_Compra debe ser mayor que cero" });
                }

                if (abono.Monto <= 0)
                {
                    return BadRequest(new { Error = "El Monto debe ser mayor que cero" });
                }

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    
                    // Verificar si la compra existe
                    using (SqlCommand checkCommand = new SqlCommand("SELECT COUNT(*) FROM dbo.Principal WHERE Id_Compra = @Id_Compra", connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Id_Compra", abono.Id_Compra);
                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                        
                        if (count == 0)
                        {
                            return BadRequest(new { Error = $"La compra con ID {abono.Id_Compra} no existe en la base de datos." });
                        }
                    }
                    
                    // Registrar el abono
                    using (SqlCommand command = new SqlCommand("RegistrarAbono", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id_Compra", abono.Id_Compra);
                        command.Parameters.AddWithValue("@Monto", abono.Monto);

                        command.ExecuteNonQuery();
                        
                        // Obtener el nuevo saldo después del abono
                        using (SqlCommand saldoCommand = new SqlCommand("SELECT Saldo, Estado FROM dbo.Principal WHERE Id_Compra = @Id_Compra", connection))
                        {
                            saldoCommand.Parameters.AddWithValue("@Id_Compra", abono.Id_Compra);
                            using (SqlDataReader reader = saldoCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    decimal nuevoSaldo = reader.GetDecimal(0);
                                    string estado = reader.GetString(1);
                                    
                                    return Ok(new { 
                                        Mensaje = "Abono registrado correctamente",
                                        Id_Compra = abono.Id_Compra,
                                        NuevoSaldo = nuevoSaldo,
                                        Estado = estado,
                                        Redireccionar = true
                                    });
                                }
                            }
                        }
                        
                        return Ok(new { 
                            Mensaje = "Abono registrado correctamente",
                            Id_Compra = abono.Id_Compra,
                            Redireccionar = true
                        });
                    }
                }
            }
            catch (SqlException ex)
            {
                // Manejar errores específicos de SQL
                if (ex.Number == 50000) // Error personalizado de RAISERROR
                {
                    return BadRequest(new { Error = ex.Message });
                }
                return StatusCode(500, new { Error = $"Error interno del servidor: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Error interno del servidor: {ex.Message}" });
            }
        }

        [HttpPost("RegistrarPrincipal")]
        public IActionResult RegistrarPrincipal([FromBody] Principal principal)
        {
            try
            {
                // Validar que el objeto no sea nulo
                if (principal == null)
                {
                    return BadRequest(new { Error = "Los datos de la compra no pueden ser nulos" });
                }

                // Validar campos requeridos
                if (string.IsNullOrEmpty(principal.Descripcion))
                {
                    return BadRequest(new { Error = "La descripción es requerida" });
                }

                if (principal.Precio <= 0)
                {
                    return BadRequest(new { Error = "El precio debe ser mayor que cero" });
                }

                if (principal.Saldo <= 0)
                {
                    return BadRequest(new { Error = "El saldo debe ser mayor que cero" });
                }

                // Si no se proporciona un estado, establecerlo como "Pendiente"
                if (string.IsNullOrEmpty(principal.Estado))
                {
                    principal.Estado = "Pendiente";
                }

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    
                    // Insertar el registro en la tabla Principal usando el procedimiento almacenado
                    using (SqlCommand command = new SqlCommand("RegistrarPrincipal", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Precio", principal.Precio);
                        command.Parameters.AddWithValue("@Saldo", principal.Saldo);
                        command.Parameters.AddWithValue("@Descripcion", principal.Descripcion);
                        command.Parameters.AddWithValue("@Estado", principal.Estado);

                        // Obtener el ID generado
                        decimal idGenerado = Convert.ToDecimal(command.ExecuteScalar());
                        long idCompra = Convert.ToInt64(idGenerado);
                        
                        return Ok(new { 
                            Mensaje = "Compra registrada correctamente",
                            Id_Compra = idCompra,
                            Descripcion = principal.Descripcion,
                            Precio = principal.Precio,
                            Saldo = principal.Saldo,
                            Estado = principal.Estado
                        });
                    }
                }
            }
            catch (SqlException ex)
            {
                // Manejar errores específicos de SQL
                if (ex.Number == 50000) // Error personalizado de RAISERROR
                {
                    return BadRequest(new { Error = ex.Message });
                }
                return StatusCode(500, new { Error = $"Error de base de datos: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Error interno del servidor: {ex.Message}" });
            }
        }


        [HttpGet]
        [Route("ConsultarAbono")]
        public async Task<IActionResult> ConsultarAbono()
        {
            try
            {
                using (var conexion = new SqlConnection(_connectionString))
                {
                    var abonos = await conexion.QueryAsync<Abonos>("ConsultarAbono",
                        commandType: CommandType.StoredProcedure);

                    return Ok(abonos);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

    }
} 