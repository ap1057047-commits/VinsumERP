//using Oracle.ManagedDataAccess.Client;
//using ERP.Application.DTOs;
//using ERP.Infrastructure.Queries;
//using Microsoft.Extensions.Configuration;
//using System.Collections.Generic;

//namespace ERP.Infrastructure.Data
//{
//    public class ManagerRepository
//    {
//        private readonly IConfiguration _configuration;

//        public ManagerRepository(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        public List<ManagerDto> GetManagers(string divCode)
//        {
//            List<ManagerDto> list = new();

//            using OracleConnection con =
//                new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

//            using OracleCommand cmd =
//                new OracleCommand(ManagerQueries.GET_MANAGERS, con);

//            cmd.Parameters.Add(new OracleParameter("DIV_CODE", divCode));

//            con.Open();
//            using OracleDataReader dr = cmd.ExecuteReader();
//            while (dr.Read())
//            {
//                list.Add(new ManagerDto
//                {
//                    ManagerId = dr["MANAGER_ID"].ToString(),
//                    ManagerName = dr["MANAGER_NAME"].ToString()
//                });
//            }

//            return list;
//        }
//    }
//}
