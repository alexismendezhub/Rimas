using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using MySql.Data.MySqlClient;

namespace Rimas.Server.Pages
{
    public class CreateTableModel : PageModel
    {
        private readonly ILogger<CreateTableModel> _logger;
        private readonly IConfiguration _configuration;

        public CreateTableModel(IConfiguration configuration, ILogger<CreateTableModel> logger)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public void OnGet()
        {
            
            //using (var cnn = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            //{
            //    cnn.Open();
            //    using (var cmd = new MySqlCommand("CREATE TABLE TEST (ID INT PRIMARY KEY NOT NULL)", cnn))
            //    {
            //        cmd.ExecuteNonQuery();
            //    }
            //}
        }
    }
}