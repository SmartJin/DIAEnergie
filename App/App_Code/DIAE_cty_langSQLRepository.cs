using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_cty_langSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static DIAE_cty_langMapModel GetObject(string countryCode, string lang)
	{
		string queryString = string.Format("select name from DIAE_cty_lang where {0}=@{0} and {1}=@{1}", "code", "lang");
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "code"),
				countryCode
			},
			{
				string.Format("@{0}", "lang"),
				lang
			}
		};
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(vConnStr, queryString, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_cty_langMapModel>)((DataRow row) => new DIAE_cty_langMapModel
			{
				code = countryCode,
				name = row.Field<string>("name"),
				lang = lang
			}))
				.FirstOrDefault();
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			throw;
		}
	}

	public static IEnumerable<DIAE_cty_langMapModel> GetCollectionby(DIAE_cty_langQbeModel pQbe, out int pTotal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_cty_langMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "select code,name,lang ";
		text += " From DIAE_cty_lang ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.code))
			{
				text2 += " And code=@code";
				val.Add("code", (object)pQbe.code, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.lang))
			{
				text2 += " And lang=@lang";
				val.Add("lang", (object)pQbe.lang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_cty_langMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable.Count();
		return enumerable;
	}
}
