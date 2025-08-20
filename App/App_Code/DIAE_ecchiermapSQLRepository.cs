using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_ecchiermapSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static IEnumerable<DIAE_ecchiermapMapModel> GetCollectionby(DIAE_ecchiermapQbeModel pQbe, out int pTotal)
	{
		pTotal = 0;
		IEnumerable<DIAE_ecchiermapMapModel> enumerable = null;
		string pError = "";
		string text = "select a.kid,a.eccid,a.hier_id,a.ecckid ";
		text += " From DIAE_ecchiermap a ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (pQbe.eccid != 0)
			{
				text2 = text2 + " And a.eccid=" + pQbe.eccid;
			}
			if (pQbe.hier_id != 0)
			{
				text2 = text2 + " And a.hier_id=" + pQbe.hier_id;
			}
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 = text2 + " And a.kid =" + Common._Addquotation(pQbe.kid);
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError, vDBType);
		if (dataTable.Rows.Count > 0)
		{
			try
			{
				enumerable = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_ecchiermapMapModel>)((DataRow a) => new DIAE_ecchiermapMapModel
				{
					eccid = a.Field<int>("eccid"),
					ecckid = a.Field<string>("ecckid"),
					hier_id = a.Field<short>("hier_id"),
					kid = a.Field<string>("kid")
				}));
				pTotal = enumerable.Count();
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			}
		}
		return enumerable;
	}
}
