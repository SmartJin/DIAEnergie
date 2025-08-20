using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_privusergrpSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static IEnumerable<DIAE_privgrpMultiModel> GetAuthorityDetail(string pUser, string pKid, string pLang)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Expected O, but got Unknown
		IList<DIAE_privgrpMultiModel> list = new List<DIAE_privgrpMultiModel>();
		DIAE_privgrpMultiModel val = new DIAE_privgrpMultiModel();
		string pError = "";
		DIAE_privgrpMapModel val2 = new DIAE_privgrpMapModel();
		DIAE_privfuncmapMapModel val3 = new DIAE_privfuncmapMapModel();
		IList<DIAE_privfuncmapMapModel> list2 = new List<DIAE_privfuncmapMapModel>();
		DIAE_privgrphiermapMapModel val4 = new DIAE_privgrphiermapMapModel();
		IList<DIAE_privgrphiermapMapModel> list3 = new List<DIAE_privgrphiermapMapModel>();
		string text = "select grp_id from DIAE_privusergrp ";
		text = text + " where uid in (select uid from DIAE_us where unm =" + Common._Addquotation(pUser) + " and kid =" + Common._Addquotation(pKid) + ")";
		text = text + " and kid=" + Common._Addquotation(pKid);
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out pError);
		if (dataTable.Rows.Count > 0)
		{
			for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
			{
				val = new DIAE_privgrpMultiModel();
				text = "Select grp_id,name,kid, ts ";
				text += " From DIAE_privgrp ";
				text = text + " where grp_id =" + Common._Addquotation(dataTable.Rows[i]["grp_id"].ToString());
				text = text + " and kid=" + Common._Addquotation(pKid);
				DataTable dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out pError);
				if (dataTable2.Rows.Count > 0)
				{
					val2.grp_id = (short)dataTable2.Rows[0]["grp_id"];
					val2.name = (string)dataTable2.Rows[0]["name"];
					val2.kid = (string)dataTable2.Rows[0]["kid"];
					val2.ts = (DateTime)dataTable2.Rows[0]["ts"];
					val.DIAE_privgrpMap = val2;
				}
				text = "Select a.grp_id,a.func_id,a.kid ,a.lev_id ,a.ts, d.name ,c.name as grp_name,coalesce(b.func_page,'') as func_page ";
				text += " From DIAE_privfuncmap a ";
				text += "left join DIAE_privfunc b on a.func_id=b.func_id and a.kid=b.kid ";
				text += "left join DIAE_privgrp c on a.grp_id=c.grp_id and a.kid=c.kid  ";
				text += "left join DIAE_privfunc_lang d on b.func_id=d.func_id and b.kid=d.kid ";
				string text2 = " where a.grp_id =" + Common._Addquotation(dataTable.Rows[i]["grp_id"].ToString());
				text2 = text2 + " and a.kid =" + Common._Addquotation(pKid);
				text2 = text2 + " and b.kid =" + Common._Addquotation(pKid);
				text2 = text2 + " and c.kid =" + Common._Addquotation(pKid);
				text2 = text2 + " and d.kid =" + Common._Addquotation(pKid);
				text2 = text2 + " and d.lang_id =" + Common._Addquotation(pLang);
				dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text + text2, out pError);
				if (dataTable2.Rows.Count > 0)
				{
					for (int j = 0; j <= dataTable2.Rows.Count - 1; j++)
					{
						val3 = new DIAE_privfuncmapMapModel();
						val3.func_id = (short)dataTable2.Rows[j]["func_id"];
						val3.grp_id = (short)dataTable2.Rows[j]["grp_id"];
						val3.kid = (string)dataTable2.Rows[j]["kid"];
						val3.ts = (DateTime)dataTable2.Rows[j]["ts"];
						val3.lev_id = (short)dataTable2.Rows[j]["lev_id"];
						val3.lev_name = (((short)dataTable2.Rows[j]["lev_id"] == 1) ? "設定" : (((short)dataTable2.Rows[j]["lev_id"] == 2) ? "檢視" : "不允許"));
						val3.func_name = (string)dataTable2.Rows[j]["name"];
						val3.grp_name = (string)dataTable2.Rows[j]["grp_name"];
						val3.func_page = ((dataTable2.Rows[j]["func_page"] == null) ? "aaaa" : ((string)dataTable2.Rows[j]["func_page"]));
						list2.Add(val3);
					}
				}
				val.DIAE_privfuncmapMaps = list2.AsEnumerable();
				text = "select a.grp_hier_id,a.grp_id,a.hier_id,b.name as grp_name,c.name as hier_name ";
				text += " from  DIAE_privgrphiermap a ";
				text += " left join DIAE_privgrp b on a.grp_id = b.grp_id";
				text += " left join DIAE_hierarchy  c on a.hier_id =c.hier_id ";
				text = text + " where a.grp_id=" + Common._Addquotation(dataTable.Rows[i]["grp_id"].ToString());
				text = text + " and a.kid=" + Common._Addquotation(pKid);
				dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out pError);
				if (dataTable2.Rows.Count > 0)
				{
					for (int k = 0; k <= dataTable2.Rows.Count - 1; k++)
					{
						val4 = new DIAE_privgrphiermapMapModel();
						val4.grp_hier_id = (short)dataTable2.Rows[k]["grp_hier_id"];
						val4.hier_id = (short)dataTable2.Rows[k]["hier_id"];
						val4.grp_id = (short)dataTable2.Rows[k]["grp_id"];
						val4.hier_name = (string)dataTable2.Rows[k]["hier_name"];
						val4.grp_name = (string)dataTable2.Rows[k]["grp_name"];
						list3.Add(val4);
					}
				}
				val.DIAE_privgrphiermapMaps = list3.AsEnumerable();
				list.Add(val);
			}
		}
		return list.AsEnumerable();
	}

	public static DIAE_privfuncmapMapModel IsAuthorityPage(string pUser, string pPage, string pKid, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_privfuncmapMapModel result = new DIAE_privfuncmapMapModel();
		foreach (DIAE_privgrpMultiModel item in GetAuthorityDetail(pUser, pKid, pLang))
		{
			foreach (DIAE_privfuncmapMapModel dIAE_privfuncmapMap in item.DIAE_privfuncmapMaps)
			{
				if ((pPage.IndexOf(".aspx-") <= 0) ? (pPage.Contains(dIAE_privfuncmapMap.func_page) && dIAE_privfuncmapMap.lev_id != 3) : pPage.Equals(dIAE_privfuncmapMap.func_page))
				{
					result = dIAE_privfuncmapMap;
					break;
				}
			}
		}
		return result;
	}

	public static IEnumerable<DIAE_privfuncmapMapModel> GetAuthorityPages(string pUser, string pKid, string pLang)
	{
		IList<DIAE_privfuncmapMapModel> list = new List<DIAE_privfuncmapMapModel>();
		foreach (DIAE_privgrpMultiModel item in GetAuthorityDetail(pUser, pKid, pLang))
		{
			foreach (DIAE_privfuncmapMapModel dIAE_privfuncmapMap in item.DIAE_privfuncmapMaps)
			{
				if (dIAE_privfuncmapMap.lev_id != 3 && !list.Contains(dIAE_privfuncmapMap))
				{
					list.Add(dIAE_privfuncmapMap);
				}
			}
		}
		return list.AsEnumerable();
	}

	public static IEnumerable<DIAE_privgrphiermapMapModel> GetAuthorityHiers(string pUser, string pKid, string pLang)
	{
		IList<DIAE_privgrphiermapMapModel> list = new List<DIAE_privgrphiermapMapModel>();
		foreach (DIAE_privgrpMultiModel item in GetAuthorityDetail(pUser, pKid, pLang))
		{
			foreach (DIAE_privgrphiermapMapModel dIAE_privgrphiermapMap in item.DIAE_privgrphiermapMaps)
			{
				if (!list.Contains(dIAE_privgrphiermapMap))
				{
					list.Add(dIAE_privgrphiermapMap);
				}
			}
		}
		return list.AsEnumerable();
	}

	public static IEnumerable<DIAE_privusergrp> GetAll()
	{
		IEnumerable<DIAE_privusergrp> result = null;
		string pError = "";
		string text = "select usergrp_id,uid,grp_id,kid, ts ";
		text += " From DIAE_privusergrp ";
		DataTable source = ADODBInterface.OpenDataTable(pSql: (!(vDBType == "MSSQL")) ? (text + " Where 1==1  order by  uid ") : (text + " Where 1=1  order by  uid "), pConnStr: vConnStr, pError: out pError);
		try
		{
			result = source.AsEnumerable().Select((Func<DataRow, DIAE_privusergrp>)((DataRow a) => new DIAE_privusergrp
			{
				usergrp_id = a.Field<short>("usergrp_id"),
				grp_id = a.Field<short>("grp_id"),
				uid = a.Field<short>("uid"),
				kid = a.Field<string>("kid"),
				ts = a.Field<DateTime>("ts")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
		}
		return result;
	}

	public static IEnumerable<DIAE_privusergrpMapModel> GetCollectionby(DIAE_privusergrpQbeModel pQbe, out int pTotal)
	{
		IEnumerable<DIAE_privusergrpMapModel> source = null;
		new List<DIAE_privusergrpMapModel>();
		string pError = "";
		string text = "select a.grp_id,b.unm,c.name as grp_name,a.kid,a.uid ";
		text += " From DIAE_privusergrp a ";
		text += " left join DIAE_us b on a.uid = b.uid";
		text += " left join DIAE_privgrp c on a.grp_id =c.grp_id ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1  "));
		string text2 = "";
		if (pQbe != null)
		{
			if (pQbe.grp_id != 0)
			{
				text2 = text2 + " And grp_id=" + pQbe.grp_id;
			}
			if (pQbe.uid != 0)
			{
				text2 = text2 + " And a.uid =" + pQbe.uid;
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		DataTable source2 = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError);
		try
		{
			source = source2.AsEnumerable().Select((Func<DataRow, DIAE_privusergrpMapModel>)((DataRow a) => new DIAE_privusergrpMapModel
			{
				grp_id = a.Field<short>("grp_id"),
				grp_name = a.Field<string>("grp_name"),
				kid = a.Field<string>("kid"),
				uid = a.Field<int>("uid"),
				unm = a.Field<string>("unm")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
		}
		pTotal = source.Count();
		return source.AsEnumerable();
	}
}
