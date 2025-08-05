using CarRentalADO.DTOs.Vechicle;
using CarRentalADO.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CarRentalADO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VechicleController : ControllerBase
    {
        private readonly IConfiguration _configuration; //holder
        public VechicleController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpPost]
        [Route("InsertVechicle")]
        public IActionResult InsertNewVechicle(VechicleDTO dto)
        {
            //1- get connection with Db 
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            //SqlConnection connection1 = new SqlConnection(_configuration.GetValue<string>("sqlconnent"));
            //2- setup command 
            string query = $"INSERT INTO [dbo].[Vechicle]([type],[brand],[colour],[nOseat],[price],[model],[fuletype],[platenumber],[isAvailable],[description],[LastCheckupDate],[VechicleTYPEID],[IsActive])VALUES('{dto.Type}','{dto.Brand}','{dto.Color}',{dto.ns},{dto.price},{dto.model},'{dto.fuleType}','{dto.pno}',1,'{dto.desc}','{DateTime.Now}',1,1)";
            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();
            int rows = command.ExecuteNonQuery();
            connection.Close();
            return Ok(rows > 0 ? "Created new One " : "Something went Wrong ");
        }
        [HttpDelete]
        [Route("[action]/{Id}")]
        public IActionResult DeleteVechicle([FromRoute]int Id)
        {
            //1- get connection with Db 
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            //SqlConnection connection1 = new SqlConnection(_configuration.GetValue<string>("sqlconnent"));
            //2- setup command 
            string query = "UPDATE Vechicle SET ISACTIVE = 0 WHERE VechicleID = @vechicled";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@vechicled", Id);
            connection.Open();
            int rows = command.ExecuteNonQuery();
            connection.Close();
            return Ok(rows > 0 ? "Created new One " : "Something went Wrong ");
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllVechicle()
        {
            //1- get connection with Db 
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            //SqlConnection connection1 = new SqlConnection(_configuration.GetValue<string>("sqlconnent"));
            //2- setup command 
            string query = "SELECT * FROM Vechicle";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            dataAdapter.Fill(dataTable);
            //3-extract result
            //List<Vechicle> res = new List<Vechicle>();
            //foreach (DataRow row in dataTable.Rows)
            //{
            //    res.Add(new Vechicle()
            //    {
            //        Id=int.Parse(row["VechicleID"].ToString()),
            //        Name= row["type"].ToString()
            //    });
            //}
            //return Ok(res);
            return Ok(dataTable);
        }
    }
}
