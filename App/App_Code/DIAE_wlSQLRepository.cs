using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_wlSQLRepository
{
	private static readonly string ConnString = DaoConst.ConnString;

	public static DIAE_wlMapModel GetObject(string cityCode)
	{
		string queryString = "select cty from DIAE_wl where cd=@cd";
		Dictionary<string, string> paraDict = new Dictionary<string, string> { { "@cd", cityCode } };
		IEnumerable<DIAE_wlMapModel> enumerable = null;
		try
		{
			enumerable = ADODB_MSSQL.GetDataWithParameters(ConnString, queryString, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_wlMapModel>)((DataRow row) => new DIAE_wlMapModel
			{
				cty = row.Field<string>("cty")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			throw;
		}
		return enumerable.FirstOrDefault();
	}

	public static DIAE_wlMapModel GetObject(string cityCode, string lang)
	{
		string queryString = string.Format("select w.wlid, wl.name, w.cty \r\n                from DIAE_wl as w\r\n                inner join DIAE_wl_lang as wl on w.wlid=wl.wlid\r\n                where {0} = @{0} and {1}=@{1}", "cd", "lang");
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "cd"),
				cityCode
			},
			{
				string.Format("@{0}", "lang"),
				lang
			}
		};
		IEnumerable<DIAE_wlMapModel> enumerable = null;
		try
		{
			enumerable = ADODB_MSSQL.GetDataWithParameters(ConnString, queryString, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_wlMapModel>)((DataRow row) => new DIAE_wlMapModel
			{
				wlid = row.Field<long>("wlid"),
				name = row.Field<string>("name"),
				cty = row.Field<string>("cty"),
				cd = cityCode
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			throw;
		}
		return enumerable.FirstOrDefault();
	}

	public static IEnumerable<DIAE_wlMapModel> GetCollectionby(string countryCode, string lang)
	{
		string queryString = "select w.wlid, cd, name, cty from DIAE_wl as w \r\n                inner join DIAE_wl_lang as wl on w.wlid=wl.wlid\r\n                where w.cty=@cty and wl.lang=@lang ";
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{ "@cty", countryCode },
			{ "@lang", lang }
		};
		IEnumerable<DIAE_wlMapModel> enumerable = null;
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(ConnString, queryString, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_wlMapModel>)((DataRow row) => new DIAE_wlMapModel
			{
				wlid = row.Field<long>("wlid"),
				name = row.Field<string>("name"),
				cty = row.Field<string>("cty"),
				cd = row.Field<string>("cd")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			throw;
		}
	}

	public static List<CountryCityMapModel> GetCountryCityMapping(string lang)
	{
		string pSql = $"select code as countryCode, ctylang.name as countryName, \r\n            cd as cityCode, wllang.name as cityName\r\n            from DIAE_cty_lang as ctylang\r\n            inner join DIAE_wl as wl on ctylang.code = wl.cty\r\n            inner join DIAE_wl_lang as wllang on wllang.wlid = wl.wlid and wllang.lang = ctylang.lang\r\n            where wl.del <> 1 and ctylang.lang = '{lang}'\r\n            order by ctylang.name, wllang.name";
		List<CountryCityMapModel> result = new List<CountryCityMapModel>();
		try
		{
			string pError;
			DataTable dataTable = ADODBInterface.OpenDataTable(ConnString, pSql, out pError, "MSSQL", bRethrow: true);
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable.AsEnumerable().Select((Func<DataRow, CountryCityMapModel>)((DataRow row) => new CountryCityMapModel
				{
					CountryCode = row.Field<string>("countryCode"),
					CountryName = row.Field<string>("countryName"),
					CityCode = row.Field<string>("cityCode"),
					CityName = row.Field<string>("cityName")
				})).ToList();
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			throw;
		}
		return result;
	}
}
