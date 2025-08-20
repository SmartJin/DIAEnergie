using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_privfuncHandler : IHttpHandler, IRequiresSessionState
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new MessageModel();
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string httpMethod = context.Request.HttpMethod;
		if (httpMethod == "GET")
		{
			switch (context.Request.QueryString["ttype"] ?? string.Empty)
			{
			case "GETFUNCLIST":
				GETFUNCLIST(context);
				break;
			case "GETFUNCLISTBYGRP":
				GETFUNCLISTBYGRP(context);
				break;
			case "GETCHILDLIST":
				GETCHILDLIST(context);
				break;
			case "GETSYSTLIST":
				GETSYSTLIST(context);
				break;
			}
		}
	}

	private void GETFUNCLISTBYGRP(HttpContext pContext)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		string obj = pContext.Request.QueryString["pGrps"] ?? string.Empty;
		string lang_id = pContext.Request.QueryString["pLang"] ?? string.Empty;
		string[] source = obj.Split(',');
		DIAE_privfuncQbeModel val = new DIAE_privfuncQbeModel
		{
			lang_id = lang_id,
			kid = DataHandlerDBCommon.GetDeviceID(),
			OrderBy = "b.name",
			grps = source.ToList().ConvertAll<short>(DataHandlerCommon.TransToShort)
		};
		int pTotal = 0;
		IEnumerable<ComboItemModel<int, string>> pValue = from a in DIAE_privfuncSQLRepository.GetCollectionby(val, out pTotal)
			where a.parent.Equals(1) || a.parent.Equals(0)
			orderby a.parent, a.func_sort
			select new ComboItemModel<int, string>
			{
				Value = a.func_id,
				Text = a.name
			};
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
		pContext.Response.End();
	}

	private void GETFUNCLIST(HttpContext pContext)
	{
		IEnumerable<ComboItemModel<int, string>> pValue = from a in DIAE_privfuncSQLRepository.GetAll(pContext.Request.QueryString["pLang"] ?? string.Empty)
			where a.parent.Equals(1) || a.parent.Equals(0)
			orderby a.func_sort
			select new ComboItemModel<int, string>
			{
				Value = a.func_id,
				Text = a.name
			};
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
		pContext.Response.End();
	}

	private void GETCHILDLIST(HttpContext pContext)
	{
		string pPage = pContext.Request.QueryString["pPage"] ?? string.Empty;
		string pUser = DataHandlerCommon.tokenToUser((pContext.Request.Headers["Authorization"] ?? string.Empty).Replace("Bearer", "").Trim());
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string pLang = pContext.Request.QueryString["pLang"] ?? string.Empty;
		IEnumerable<DIAE_privfuncMapModel> child = DIAE_privfuncSQLRepository.GetChild(pPage, pUser, deviceID, pLang);
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(child));
		pContext.Response.End();
	}

	private void GETSYSTLIST(HttpContext pContext)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		string pUser = DataHandlerCommon.tokenToUser((pContext.Request.Headers["Authorization"] ?? string.Empty).Replace("Bearer", "").Trim());
		DataHandlerDBCommon.GetDeviceID();
		string pLang = pContext.Request.QueryString["pLang"] ?? string.Empty;
		int pTotal = 0;
		DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(pUser);
		IEnumerable<DIAE_privusergrpMapModel> collectionby = DIAE_privusergrpSQLRepository.GetCollectionby(new DIAE_privusergrpQbeModel
		{
			uid = val.uid,
			OrderBy = "uid"
		}, out pTotal);
		IList<ComboItemModel<string, string>> list = new List<ComboItemModel<string, string>>();
		foreach (DIAE_privusergrpMapModel item in collectionby)
		{
			foreach (DIAE_privfuncmapMapModel vFunc in DIAE_privgrpSQLRepository.GetMultiObject(item.grp_id, item.kid, pLang).DIAE_privfuncmapMaps)
			{
				ComboItemModel<string, string> val2 = new ComboItemModel<string, string>();
				val2.Text = vFunc.func_name;
				val2.Value = vFunc.func_page;
				if (vFunc.parent == 1 && vFunc.lev_id != 3 && list.Where((ComboItemModel<string, string> a) => a.Value == vFunc.func_page).Count() == 0)
				{
					list.Add(val2);
				}
			}
		}
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(list.AsEnumerable()));
		pContext.Response.End();
	}
}
