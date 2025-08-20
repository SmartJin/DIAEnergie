using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_tp_langSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static IEnumerable<DIAE_tp_lang> GetCollectionby(DIAE_tp_langQbeModel pQbe, string pLang, out int pTotal)
	{
		IEnumerable<DIAE_tp_lang> enumerable = null;
		string pError = "";
		string text = "select tp,name,lang ";
		text += " From DIAE_tp_lang ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				text2 = text2 + " And name=" + Common._Addquotation(pQbe.name);
			}
			if (!string.IsNullOrEmpty(pQbe.lang))
			{
				text2 = text2 + " And lang=" + Common._Addquotation(pQbe.lang);
			}
			if (pQbe.tp != 0)
			{
				text2 = text2 + " and tp =" + pQbe.tp;
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		DataTable source = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError, vDBType);
		try
		{
			enumerable = source.AsEnumerable().Select((Func<DataRow, DIAE_tp_lang>)((DataRow a) => new DIAE_tp_lang
			{
				tp = a.Field<int>("tp"),
				name = a.Field<string>("name"),
				lang = a.Field<string>("lang")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
		}
		pTotal = enumerable.Count();
		return enumerable;
	}
}
