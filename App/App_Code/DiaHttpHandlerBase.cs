using System;
using System.Web;
using System.Web.SessionState;
using DiaConst;
using Lib.Domain.MessageModels;
using Lib.Domain.TimeModels;

public abstract class DiaHttpHandlerBase : IHttpHandler, IReadOnlySessionState, IRequiresSessionState
{
	protected string currentKid = DaoConst.KidValue;

	protected string defaultEmptyJson = "{}";

	protected string defaultTimeFormat = "yyyy-MM-dd HH:mm:ss";

	protected string currentUserName = "";

	public virtual bool IsReusable => false;

	public DiaHttpHandlerBase()
	{
	}

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new MessageModel();
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new HttpException(DaoConst.noAuthority);
		}
		object obj = context.Session["LoginUser"];
		string strA = ((obj == null) ? "" : ((string)obj));
		if (string.Compare(strA, currentUserName, ignoreCase: false) != 0)
		{
			currentUserName = strA;
		}
		switch (context.Request.HttpMethod)
		{
		default:
			DiaDbgUtil.ASRT(condition: false);
			break;
		case "DELETE":
			DoDelete(context);
			break;
		case "PUT":
			DoPut(context);
			break;
		case "GET":
			DoGet(context);
			break;
		case "POST":
			DoPost(context);
			break;
		}
	}

	public abstract void DoPost(HttpContext context);

	public abstract void DoGet(HttpContext context);

	public abstract void DoPut(HttpContext context);

	public abstract void DoDelete(HttpContext context);

	protected void GetCurrentTime(HttpContext context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string response = string.Empty;
		try
		{
			response = DataHandlerCommon.ConvertToJsonString((object)new TimeModel
			{
				currentTime = DataHandlerDBCommon.GetCurrentTime().ToString(defaultTimeFormat)
			});
		}
		catch (Exception ex)
		{
			HandleErrorResponse(ex, ref response);
		}
		finally
		{
			WrapResponse(context, response);
		}
	}

	protected void HandleErrorResponse(Exception ex, ref string response)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		DiaExcUtil.LogException(ex);
		MessageModel pValue = new MessageModel
		{
			IsCompleted = false,
			MessagesDesc = ex.Message
		};
		response = DataHandlerCommon.ConvertToJsonString(pValue);
	}

	protected void WrapResponse(HttpContext context, string response)
	{
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(response);
		context.Response.End();
	}
}
