using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_mtSQLRepository
{
	private static string MTTableName = "DIAE_mt";

	private static string MtIdFieldName = "mtid";

	private static string KidFieldName = "kid";

	public static DIAE_mtMapModel GetObject(string mtid)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		DIAE_mtMapModel val = new DIAE_mtMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		stringBuilder.AppendFormat("Select * from {0}  where @{1} ={1}  ", MTTableName, MtIdFieldName);
		DynamicParameters val2 = new DynamicParameters();
		val2.Add(MtIdFieldName, (object)mtid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_mtMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}
}
