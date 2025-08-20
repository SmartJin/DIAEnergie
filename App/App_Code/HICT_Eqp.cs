using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Newtonsoft.Json;

public class HICT_Eqp : IHICT_History
{
	private static string cnnstr = DaoConst.ConnString;

	private string _kid = "";

	private string _eid = "";

	public HICT_Eqp(string eid, string kid)
	{
		_kid = kid;
		_eid = eid;
	}

	public string _GetDataWithCarbon(string sdt, string edt, string tlnm, string carbon)
	{
		return "[]";
	}

	public string _GetData(string sdt, string edt, string tlnm)
	{
		return "[]";
	}

	public string _GetAllData(string sdt, string edt, string tlnm)
	{
		return "[]";
	}

	public string _GetDdlLstbyUser(string user)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		string result = "[]";
		string text = "";
		new DataTable();
		new DataTable();
		DynamicParameters val = new DynamicParameters();
		IEnumerable<DIAE_equipMapModel> enumerable = null;
		if (user.Length <= 0)
		{
			return result;
		}
		try
		{
			IList<short> hierList = DIAE_privgrpSQLRepository.GetHierList(user, DaoConst.KidValue);
			text = "select DIAE_eq.eid as value, DIAE_eq.eqnm as text , DIAE_pg.hier_id as hier_id from DIAE_eq inner join DIAE_pg on DIAE_eq.pgid=DIAE_pg.pgid where DIAE_pg.del='0' and DIAE_eq.del='0' and search='1' and DIAE_eq.tp not in ('ICS','Router') and hier_id in @hiers order by text";
			val.Add("hiers", (object)hierList, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				enumerable = SqlMapper.Query<DIAE_equipMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			if (enumerable == null)
			{
				return result;
			}
			if (enumerable.Count() == 0)
			{
				return result;
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		return DataHandlerCommon.ConvertToJsonString(enumerable);
	}

	public string _GetDdlLst(string[] lst)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		string result = "[]";
		string text = "";
		new DataTable();
		new DataTable();
		DynamicParameters val = new DynamicParameters();
		if (lst.Length == 0)
		{
			return result;
		}
		val.Add("hiers", (object)lst, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<PgDropDownMapModel> enumerable = null;
		try
		{
			text = "select DIAE_eq.eid as value, DIAE_eq.eqnm as text from DIAE_eq inner join DIAE_pg on DIAE_eq.pgid=DIAE_pg.pgid where DIAE_pg.del='0' and DIAE_eq.del='0' and search='1' and DIAE_eq.tp not in ('ICS','Router') and DIAE_pg.hier_id in @hiers order by text";
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				enumerable = SqlMapper.Query<PgDropDownMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			if (enumerable == null)
			{
				return result;
			}
			if (enumerable.Count() == 0)
			{
				return result;
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		return DataHandlerCommon.ConvertToJsonString(enumerable);
	}

	private static string DT_To_Json(DataTable dt)
	{
		if (dt.Rows.Count == 0)
		{
			DataRow row = dt.NewRow();
			dt.Rows.Add(row);
		}
		return JsonConvert.SerializeObject((object)dt, (Formatting)1);
	}

	public string _GetConf()
	{
		string result = "[]";
		DataTable dataTable = new DataTable();
		string text = "";
		string pError = "";
		if (_eid == "" && _kid == "")
		{
			return result;
		}
		int result2 = 0;
		if (!int.TryParse(_eid, out result2))
		{
			return result;
		}
		text = $"select *   from DIAE_eq  where  eid={_eid}    order by ts asc ";
		dataTable = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return DT_To_Json(dataTable);
	}

	public string _GetConfbyCln(string clmn)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		string result = "";
		new DataTable();
		string text = "";
		if (_eid == "" && _kid == "")
		{
			return result;
		}
		int result2 = 0;
		if (!int.TryParse(_eid, out result2))
		{
			return result;
		}
		DynamicParameters val = new DynamicParameters();
		val.Add("eid", (object)result2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text = "select *  from DIAE_eq  where  eid=@eid   order by ts asc ";
		DIAE_equipMapModel val2 = new DIAE_equipMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_equipMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 == null)
		{
			return result;
		}
		PropertyInfo[] properties = typeof(DIAE_equipMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, clmn, ignoreCase: true) == 0)
			{
				result = Convert.ToString(((object)val2).GetType().GetProperty(propertyInfo.Name).GetValue(val2, null));
			}
		}
		return result;
	}

	public string _GetTagParent()
	{
		return "[]";
	}

	public double _GetEccVal(DateTime ts, short egy_id, int ecc_id)
	{
		throw new NotImplementedException();
	}
}
