using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PedidoApi.Infra.Dados
{
    public class ConexaoBanco
    {
        public IDbConnection Criar()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["PedidosDb"].ConnectionString);
        }
    }
}
