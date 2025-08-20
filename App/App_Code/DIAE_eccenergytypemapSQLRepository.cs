using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_eccenergytypemapSQLRepository
{
	public static DIAE_eccenergytypemapMapModel GetObject(int eccid, int egy_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_eccenergytypemapMapModel val = new DIAE_eccenergytypemapMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_eccenergytypemap where eccid=@eccid and egy_id=@egy_id";
		return SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)new { eccid, egy_id }, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_eccenergytypemapMapModel> GetCollectionById(int eccid)
	{
		IEnumerable<DIAE_eccenergytypemapMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_eccenergytypemap where eccid=@eccid ";
		return SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)new { eccid }, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
