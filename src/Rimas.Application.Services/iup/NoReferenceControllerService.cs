using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
//using MySql.Data.MySqlClient;
using Rimas.Application.ViewModels.iup;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.Services.iup
{
    public class NoReferenceControllerService : INoReferenceControllerService
    {

        private readonly ILogger<NoReferenceControllerService> _logger;
        private readonly IConfiguration _configuration;

        public NoReferenceControllerService(IConfiguration configuration
            , ILogger<NoReferenceControllerService> logger)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<NoReferenceVm>> GetAll()
        {
            try
            {
                List<NoReferenceVm> result = new List<NoReferenceVm>();
                string connetionString = "";
                string sql = "";

                SqlConnection connection;

                connetionString = _configuration.GetConnectionString("DefaultConnection");
                connection = new SqlConnection(connetionString);
                sql = "p_no_reference";

                var cmd = new SqlCommand(sql, connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();

                adapter.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    var vm = new NoReferenceVm();

                    vm.Key = dr["key"].ToString();
                    vm.KeyType = dr["keyType"].ToString();
                    vm.Account = dr["account"].ToString();
                    vm.Title = dr["title"].ToString();
                    vm.Platform = dr["platform"].ToString();
                    vm.FileName = dr["fileName"].ToString();

                    result.Add(vm);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

    }
}
