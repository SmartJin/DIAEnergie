using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_DIACloud_DisConnectionJobDetailSQLRepository
{
	public static IEnumerable<DIAE_DIACloud_DisConnectionJobDetailMapModel> GetCollectionby(DIAE_DIACloud_DisConnectionJobDetailQbeModel pQbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select b.eqnm,c.tagnm,d.imputationData,d.ts from DIAE_DIACloud_DisConnectionJob a left join DIAE_eq b on a.eid =b.eid left join DIAE_tag c on a.tid =c.tid left join DIAE_DIACloud_DisConnectionJobDetail d on a.id=d.cid  where 1=1 ";
		if (pQbe.cid != 0)
		{
			val.Add("cid", (object)pQbe.cid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And d.cid =@cid ";
		}
		if (pQbe.eid != 0)
		{
			val.Add("eid", (object)pQbe.eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And b.eid =@eid ";
		}
		if (pQbe.tid != 0)
		{
			val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And c.tid =@tid ";
		}
		return SqlMapper.Query<DIAE_DIACloud_DisConnectionJobDetailMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
