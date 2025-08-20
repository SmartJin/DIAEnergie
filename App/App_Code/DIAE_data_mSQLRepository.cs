using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_data_mSQLRepository
{
	private const string Data_yTableName = "DIAE_vwdata_m";

	private const string TidFieldName = "tid";

	private const string ResultFieldName = "result";

	private const string TsFieldName = "ts";

	public static IEnumerable<DIAE_data_d> GetCollectionby(DIAE_data_dQbeModel pQbe, out int pTotal)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_data_d> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "";
		if (pQbe.tid != 0)
		{
			text = string.Format("select {0},{1},{4} from {2} where {3} =@{3} and ts >= @stime and ts < @etime ", "tid", "result", "DIAE_vwdata_m", "tid", "ts");
			val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("stime", (object)pQbe.stime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("etime", (object)pQbe.etime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		else
		{
			text = string.Format("select {0},{1},{4} from {2} where {3} in @{3} and ts >= @stime and ts < @etime ", "tid", "result", "DIAE_vwdata_m", "tid", "ts");
			val.Add("tid", (object)pQbe.tids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("stime", (object)pQbe.stime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("etime", (object)pQbe.etime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		enumerable = SqlMapper.Query<DIAE_data_d>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}
}
