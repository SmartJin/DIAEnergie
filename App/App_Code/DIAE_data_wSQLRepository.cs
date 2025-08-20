using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_data_wSQLRepository
{
	private const string Data_yTableName = "DIAE_vwdata_d";

	private const string TidFieldName = "tid";

	private const string ResultFieldName = "result";

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	public static IEnumerable<DIAE_data_d> GetCollectionby(DIAE_data_dQbeModel pQbe, out int pTotal)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		pTotal = 0;
		IList<DIAE_data_d> list = new List<DIAE_data_d>();
		DynamicParameters val = new DynamicParameters();
		if (DataHandlerCommon.GetWeekStartDay() != null)
		{
			Convert.ToInt32(DataHandlerCommon.GetWeekStartDay());
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "";
		if (pQbe.tid != 0)
		{
			text = string.Format("select {0},{1},{4} from {2} where {3} =@{3} and ts >= @stime and ts < @etime ", "tid", "result", "DIAE_vwdata_d", "tid", "ts");
			val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("stime", (object)pQbe.stime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("etime", (object)pQbe.etime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		else
		{
			text = string.Format("select {0},{1},{4} from {2} where {3} in @{3} and ts >= @stime and ts < @etime ", "tid", "result", "DIAE_vwdata_d", "tid", "ts");
			val.Add("tid", (object)pQbe.tids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("stime", (object)pQbe.stime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("etime", (object)pQbe.etime.ToString("yyyy-MM-dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		list = (from a in SqlMapper.Query<DIAE_data_d>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null)
			select (a)).ToList();
		pTotal = list.Count();
		return list.AsEnumerable();
	}
}
