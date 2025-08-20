using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_hierarchyCarbonSQLRepository
{
	public static IEnumerable<DIAE_hierarchyCarbonMapModel> GetListByHier(short hier)
	{
		IEnumerable<DIAE_hierarchyCarbonMapModel> enumerable = null;
		string text = "select b.Name as areaName ,c.Name as carbonName, c.Reference from DIAE_hierarchyCarbon a left join DIAE_CarbonArea b on a.areaId=b.Id left join DIAE_Carbon c on a.carbonId=c.Id where hierId=@hierId";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_hierarchyCarbonMapModel>((IDbConnection)sqlConnection, text, (object)new
		{
			hierId = hier
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
