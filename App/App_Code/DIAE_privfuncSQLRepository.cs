using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_privfuncSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static IEnumerable<DIAE_privfuncMapModel> GetChild(string pPage, string pUser, string pKid, string pLang)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		IEnumerable<DIAE_privfuncMapModel> enumerable = null;
		string text = "select a.func_id,a.kid, a.ts,a.func_page,a.func_icon,a.func_sort,b.name ";
		text += " From DIAE_privfunc a ";
		text += " left join DIAE_privfunc_lang b on a.func_id=b.func_id and a.kid =b.kid ";
		DynamicParameters val = new DynamicParameters();
		val.Add("lang_id", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("func_page", (object)pPage, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("unm", (object)pUser, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1   and b.lang_id =@lang_id") : (text + " Where 1=1  and b.lang_id =@lang_id"));
		string text2 = " And a.parent in (select func_id from DIAE_privfunc where func_page=@func_page)";
		text2 += " And a.func_id in (select func_id from DIAE_privfuncmap where lev_id <>'3' and grp_id in ";
		text2 += " (select grp_id from DIAE_privusergrp where uid in ";
		text2 += " (select uid from DIAE_us where unm=@unm) ";
		text2 += " And kid =@kid) ";
		text2 += " And kid =@kid)";
		text2 += " And a.kid =@kid";
		text2 += " And b.lang_id=@lang_id";
		text2 += " And a.en=1 ";
		string text3 = " order by a.func_sort ";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_privfuncMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_privfuncMapModel> GetCollectionby(DIAE_privfuncQbeModel pQbe, out int pTotal)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		IEnumerable<DIAE_privfuncMapModel> enumerable = null;
		new List<DIAE_privfuncMapModel>();
		DynamicParameters val = new DynamicParameters();
		val.Add("lang_id", (object)pQbe.lang_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		string text = "select a.func_id,a.func_page,b.name,a.parent,a.kid,a.levels,a.func_sort ";
		text += " from  DIAE_privfunc a";
		text += " left join DIAE_privfunc_lang b on a.func_id=b.func_id and a.kid=b.kid ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  and b.lang_id =@lang_id") : (text + " Where 1=1  and b.lang_id =@lang_id"));
		string text2 = " And a.en=1 ";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 += " And a.kid=@kid And b.kid=@kid";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				text2 += " And b.name =@name";
				val.Add("name", (object)pQbe.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.func_page))
			{
				text2 += " And a.func_page =@func_page";
				val.Add("func_page", (object)pQbe.func_page, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.parent != 0)
			{
				text2 += " And a.parent =@parent";
				val.Add("parent", (object)pQbe.parent, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.grps != null && pQbe.grps.Count() > 0)
			{
				text2 += " And (a.func_id in (select func_id from DIAE_privfuncmap where grp_id in @grp_id and lev_id <>'3')) or (a.parent ='0' and b.lang_id =@lang_id)";
				val.Add("grp_id", (object)pQbe.grps, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_privfuncMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static IEnumerable<DIAE_privfuncMapModel> GetAll(string pLang)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		IEnumerable<DIAE_privfuncMapModel> enumerable = null;
		string text = "select a.func_id,b.name,a.kid, a.ts ,a.parent ,a.func_sort ";
		text += " From DIAE_privfunc a ";
		text += " left join DIAE_privfunc_lang b on a.func_id=b.func_id and a.kid=b.kid ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1 and b.lang_id=@lang_id And a.en=1 order by  a.func_sort ") : (text + " Where 1=1  and b.lang_id=@lang_id And a.en=1  order by  a.func_sort "));
		DynamicParameters val = new DynamicParameters();
		val.Add("lang_id", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_privfuncMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_privfuncMapModel GetObject(int pId, string pKid, string pLang)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		string pError = "";
		string text = "Select a.func_id,b.name,a.kid, a.ts,a.func_page,a.parent,a.func_sort,a.func_icon ";
		text += " From DIAE_privfunc a ";
		text += " left join DIAE_privfunc_lang b on a.func_id= b.func_id and a.kid=b.kid ";
		string text2 = " where a.func_id =" + pId;
		text2 = text2 + " and a.kid=" + Common._Addquotation(pKid);
		text2 = text2 + " and b.kid=" + Common._Addquotation(pKid);
		text2 = text2 + " and b.lang_id =" + Common._Addquotation(pLang);
		text2 += " and a.en=1 ";
		DIAE_privfuncMapModel result = new DIAE_privfuncMapModel();
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text + text2, out pError);
		if (dataTable.Rows.Count > 0)
		{
			result = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_privfuncMapModel>)((DataRow a) => new DIAE_privfuncMapModel
			{
				func_id = a.Field<short>("func_id"),
				name = a.Field<string>("name"),
				kid = a.Field<string>("kid"),
				func_page = a.Field<string>("func_page"),
				parent = a.Field<short>("parent"),
				func_sort = a.Field<string>("func_sort"),
				func_icon = a.Field<string>("func_icon"),
				ts = a.Field<DateTime>("ts")
			})).FirstOrDefault();
		}
		return result;
	}

	public static DIAE_privgrpMultiModel GetMultiObject(string pLang, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		DIAE_privgrpMultiModel val = new DIAE_privgrpMultiModel();
		DIAE_privfuncmapMapModel val2 = new DIAE_privfuncmapMapModel();
		IList<DIAE_privfuncmapMapModel> list = new List<DIAE_privfuncmapMapModel>();
		string pError = "";
		string text = "Select a.func_id, a.kid ,b.name,a.parent,a.levels ";
		text += " From  DIAE_privfunc  a ";
		text += " left join DIAE_privfunc_lang b on a.func_id=b.func_id and a.kid=b.kid ";
		string text2 = " where  a.parent <> 0 and b.lang_id=" + Common._Addquotation(pLang);
		text2 = text2 + " and a.kid=" + Common._Addquotation(pKid) + " and b.kid=" + Common._Addquotation(pKid);
		text2 += " and a.en=1 ";
		string text3 = " order by a.func_sort asc";
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError);
		if (dataTable.Rows.Count > 0)
		{
			for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
			{
				val2 = new DIAE_privfuncmapMapModel();
				val2.func_id = (short)dataTable.Rows[i]["func_id"];
				val2.parent = (short)dataTable.Rows[i]["parent"];
				val2.levels = (string)dataTable.Rows[i]["levels"];
				val2.lev_id = 3;
				val2.kid = (string)dataTable.Rows[i]["kid"];
				val2.func_name = (string)dataTable.Rows[i]["name"];
				list.Add(val2);
			}
		}
		val.DIAE_privfuncmapMaps = list.AsEnumerable();
		return val;
	}
}
