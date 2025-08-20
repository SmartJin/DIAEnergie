using System.Web;
using Lib.Domain.MessageModels;

public class DataHandlerAuth : IHttpHandler
{
	public bool IsReusable => false;

	public virtual void ProcessRequest(HttpContext context)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		string text = context.Request.Headers["Authorization"] ?? string.Empty;
		if (!text.StartsWith("Bearer") || text == "")
		{
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			MessageModel val = new MessageModel();
			val.IsCompleted = false;
			val.MessagesDesc = "Missing token";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
		}
	}
}
