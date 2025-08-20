using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_DIACloud_DisConnectionJobSQLRepository
{
	public static IEnumerable<DIAE_DIACloud_DisConnectionJobMapModel> GetCollectionby(DIAE_DIACloud_DisConnectionJobQbeModel pQbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select a.*,b.eqnm,c.tagnm from DIAE_DIACloud_DisConnectionJob a left join DIAE_eq b on a.eid =b.eid left join DIAE_tag c on a.tid =c.tid where 1=1 ";
		if (pQbe.eid != 0)
		{
			val.Add("eid", (object)pQbe.eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.eid =@eid ";
		}
		if (pQbe.tid != 0)
		{
			val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.tid =@tid ";
		}
		if (pQbe.status != 0)
		{
			val.Add("status", (object)pQbe.status, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.status =@status ";
		}
		if (!string.IsNullOrEmpty(pQbe.starttime))
		{
			val.Add("starttime", (object)pQbe.starttime, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.starttime >=@starttime ";
		}
		if (!string.IsNullOrEmpty(pQbe.endtime))
		{
			val.Add("endtime", (object)pQbe.endtime, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.endtime <=@endtime ";
		}
		return SqlMapper.Query<DIAE_DIACloud_DisConnectionJobMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
