using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain;

public class DIAE_eccyearmonthlistmapSQLRepository
{
	public static DIAE_eccyearmonthlistmap GetObject(int ecceid, int year, DateTime eccdate)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_eccyearmonthlistmap val = new DIAE_eccyearmonthlistmap();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_eccyearmonthlistmap where ecceid=@ecceid and year=@year and eccdate=@eccdate";
		return SqlMapper.Query<DIAE_eccyearmonthlistmap>((IDbConnection)sqlConnection, text, (object)new { ecceid, year, eccdate }, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_eccyearmonthlistmap> GetAllById(int eccid)
	{
		IEnumerable<DIAE_eccyearmonthlistmap> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select a.* from DIAE_eccyearmonthlistmap a left join DIAE_eccenergytypemap b on a.ecceid=b.ecceid where b.eccid=@eccid ";
		return SqlMapper.Query<DIAE_eccyearmonthlistmap>((IDbConnection)sqlConnection, text, (object)new { eccid }, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
