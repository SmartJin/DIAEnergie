using System.Web;
using System.Web.Script.Serialization;
using DiaServerSentEventsContainer;

public class ImportExportStatusSse : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		string user = context.Request.QueryString["id"];
		string value = HttpContext.Current.Request.Cookies.Get("token").Value;
		_ = context.Request.QueryString["csrftoken"];
		_ = HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken").Value;
		if (DataHandlerCommon.tokenToUser(value) == "")
		{
			context.Response.Write("token missing");
			context.Response.End();
			return;
		}
		string status = SseQueueContainer.DequeueImportExport(user);
		string arg = new JavaScriptSerializer().Serialize(new { status });
		string s = $"data:{arg}\n\n";
		string s2 = $"retry:{1000}\n\n";
		context.Response.Expires = -1;
		context.Response.ContentType = "text/event-stream";
		context.Response.Write(s);
		context.Response.Write(s2);
		context.Response.Flush();
	}
}
