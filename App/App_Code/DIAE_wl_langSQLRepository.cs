using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain;

public class DIAE_wl_langSQLRepository
{
	private static readonly string vConnString = DaoConst.ConnString;

	public static DIAE_wl_lang GetObject(string pCd, string pLang)
	{
		string text = "select b.name from DIAE_wl a  ";
		text += " left join DIAE_wl_lang b on a.wlid=b.wlid ";
		text += " Where a.cd =@cd and b.lang =@lang ";
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{ "@cd", pCd },
			{ "@lang", pLang }
		};
		IEnumerable<DIAE_wl_lang> enumerable = null;
		try
		{
			enumerable = ADODB_MSSQL.GetDataWithParameters(vConnString, text, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_wl_lang>)((DataRow row) => new DIAE_wl_lang
			{
				name = row.Field<string>("name")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			throw;
		}
		return enumerable.FirstOrDefault();
	}
}
