using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udgroupdetailSQLRepository
{
	private const string UDGroupDetailTableName = "DIAE_udgroupdetail";

	public static DIAE_udgroupdetailMapModel GetObject(int groupid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new DIAE_udgroupdetailMapModel();
	}

	public static IEnumerable<DIAE_udgroupdetailMapModel> GetCollectionby(DIAE_udgroupdetailQbeModel qbe)
	{
		IEnumerable<DIAE_udgroupdetailMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "";
		if (qbe.groupid != 0)
		{
			text = ((text == "") ? $" where groupid ={qbe.groupid}" : $" and groupid ={qbe.groupid}");
		}
		string text2 = string.Format("select * from {0} " + text, "DIAE_udgroupdetail");
		return SqlMapper.Query<DIAE_udgroupdetailMapModel>((IDbConnection)sqlConnection, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
