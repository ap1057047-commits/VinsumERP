using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.API.Controllers
{
    [Route("api/schema-debug")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly ERP.Infrastructure.Data.OracleDbContext _context;

        public TestController(ERP.Infrastructure.Data.OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet("db-objects")]
        public async Task<IActionResult> GetDbObjects()
        {
            try
            {
                // Use ADO.NET for maximum compatibility + safety against EF model limitations
                var names = new System.Collections.Generic.List<string>();
                var tables = new System.Collections.Generic.List<string>();
                var rows = new System.Collections.Generic.List<dynamic>();
                
                using (var command = Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.GetDbConnection(_context.Database).CreateCommand())
                {
                    await _context.Database.OpenConnectionAsync();
                    
                    command.CommandText = @"
                        SELECT * FROM HRMSTEST.HRM_BUSNESS_UNIT_MAST";

                    var data = new System.Collections.Generic.List<object>();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new System.Collections.Generic.Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                row[reader.GetName(i)] = reader.GetValue(i);
                            data.Add(row);
                        }
                    }
                    return Ok(data);
                }

                return Ok(new { Columns = names, Data = rows });
            } // End Try
            catch (System.Exception ex)
            {
                return Ok(new { Error = ex.Message });
            }
        }
    }
}
