using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;

public class IHICT_Common
{
	private static string cnnstr = DaoConst.ConnString;

	public static string GetVisualTag(int tid)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		string result = "";
		string text = "";
		new DataTable();
		if (tid == 0)
		{
			return result;
		}
		text = "select reg,tid,tp  from DIAE_tag where tid = @tid ";
		DynamicParameters val = new DynamicParameters();
		val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		return (val2.tp == "Visual") ? val2.reg : val2.tid.ToString();
	}

	public static void GetTagByclmn(string tid, string kid, string Inclmn, out string Outclmn)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		new DataTable();
		string text = "";
		Outclmn = "";
		if (tid == "" && kid == "")
		{
			return;
		}
		text = "select *   from DIAE_tag  where  tid=@tid    order by ts asc ";
		DIAE_shifttagMapModel val = new DIAE_shifttagMapModel();
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val == null)
		{
			return;
		}
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, Inclmn, ignoreCase: true) == 0)
			{
				Outclmn = Convert.ToString(((object)val).GetType().GetProperty(propertyInfo.Name).GetValue(val, null));
			}
		}
	}
}
