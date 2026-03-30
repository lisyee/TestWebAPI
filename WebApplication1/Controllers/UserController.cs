using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly string _connectionString;

        // Mengambil connection string dari appsettings.json
        public UserController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost("save-batch")]
        public IActionResult SaveUsers([FromBody] List<User> users)
        {
            try
            {
                // 1. Ubah List Object menjadi JSON String
                string jsonPayload = JsonSerializer.Serialize(users);

                // 2. Koneksi ke SQL Server
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_InsertUsersBatch", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // 3. Masukkan parameter ke Stored Procedure
                        cmd.Parameters.AddWithValue("@JsonData", jsonPayload);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                return Ok(new { message = "Data berhasil disimpan ke database!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}