using System;
using System.Web;
using System.Web.SessionState;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class DIAE_privusergrpHandler : IHttpHandler, IRequiresSessionState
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
			case "":
				GET(context);
				break;
			case "GetObject":
				GETOBJECT(context);
				break;
			case "IsAuthorityPage":
				GETISAUTHPAGE(context);
				break;
			}
		}
	}

	private void GETISAUTHPAGE(HttpContext pContext)
	{
		string pUser = ((pContext.Session["LoginUser"] == null) ? "" : ((string)pContext.Session["LoginUser"]));
		string pLang = pContext.Request.QueryString["pLang"] ?? string.Empty;
		string text = pContext.Request.QueryString["pPage"] ?? string.Empty;
		string text2 = pContext.Request.QueryString["pSub"] ?? string.Empty;
		DIAE_privfuncmapMapModel pValue = DIAE_privusergrpSQLRepository.IsAuthorityPage(pKid: DataHandlerDBCommon.GetDeviceID(), pUser: pUser, pPage: text + text2, pLang: pLang);
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
		pContext.Response.End();
	}

	private void GETOBJECT(HttpContext pContext)
	{
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(""));
		pContext.Response.End();
	}

	private void GET(HttpContext pContext)
	{
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(""));
		pContext.Response.End();
	}
}
