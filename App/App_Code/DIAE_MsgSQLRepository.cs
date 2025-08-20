using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_MsgSQLRepository
{
	private const string MsgTableName = "DIAE_msg";

	private const string TidFieldName = "tid";

	private const string MsgFieldName = "msg";

	public static DIAE_msgMapModel GetObject(int pTid)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0},{1} from {2} where {3} =@tid ", "tid", "msg", "DIAE_msg", "tid");
		DynamicParameters val = new DynamicParameters();
		val.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_msgMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}
}
