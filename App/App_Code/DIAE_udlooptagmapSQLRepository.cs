using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udlooptagmapSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static IEnumerable<DIAE_udlooptagmapMapModel> GetCollectionby(DIAE_udlooptagmapQbeModel pQbe, out int pTotal)
	{
		IEnumerable<DIAE_udlooptagmapMapModel> enumerable = null;
		string pError = "";
		string text = "select a.tid,a.kid,a.udloopmapid,a.tp ,a.udlooptagmapid ";
		text += " From DIAE_udlooptagmap a ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 = text2 + " And a.kid =" + Common._Addquotation(pQbe.kid);
			}
			if (pQbe.tid != 0)
			{
				text2 = text2 + " And a.tid =" + pQbe.tid;
			}
			if (pQbe.udloopmapid != 0)
			{
				text2 = text2 + " And a.udloopmapid =" + pQbe.udloopmapid;
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError, vDBType);
		if (dataTable.Rows.Count > 0)
		{
			try
			{
				enumerable = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_udlooptagmapMapModel>)((DataRow a) => new DIAE_udlooptagmapMapModel
				{
					tid = a.Field<int>("tid"),
					tp = a.Field<byte>("tp"),
					kid = a.Field<string>("kid"),
					udlooptagmapid = a.Field<int>("udlooptagmapid"),
					udloopmapid = a.Field<short>("udloopmapid")
				}));
				pTotal = enumerable.Count();
			}
			catch (Exception ex)
			{
				pTotal = 0;
				Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			}
		}
		else
		{
			pTotal = 0;
		}
		return enumerable;
	}
}
