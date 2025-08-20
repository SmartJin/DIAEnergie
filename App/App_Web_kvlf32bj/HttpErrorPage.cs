using System;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using ASP;

public class HttpErrorPage : Page, IRequiresSessionState
{
	protected Label innerMessage;

	protected Label innerTrace;

	protected Panel InnerErrorPanel;

	protected Label exMessage;

	protected Label exTrace;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		HttpException ex = (HttpException)base.Server.GetLastError();
		int httpCode = ex.GetHttpCode();
		ex = ((httpCode >= 400 && httpCode < 500) ? new HttpException(httpCode, "Safe message for 4xx HTTP codes.", ex) : ((httpCode < 500) ? new HttpException(httpCode, "Safe message for unexpected HTTP codes.", ex) : new HttpException(ex.ErrorCode, "Safe message for 5xx HTTP codes.", ex)));
		DiaExcUtil.LogException(ex, "HttpErrorPage");
		DiaExcUtil.NotifySystemOps(ex);
		exMessage.Text = ex.Message;
		exTrace.Text = ex.StackTrace;
		if (ex.InnerException != null)
		{
			innerTrace.Text = ex.InnerException.StackTrace;
			InnerErrorPanel.Visible = base.Request.IsLocal;
			innerMessage.Text = $"HTTP {httpCode}: {ex.InnerException.Message}";
		}
		exTrace.Visible = base.Request.IsLocal;
		base.Server.ClearError();
	}

	protected string GetMainPage()
	{
		return VirtualPathUtility.ToAbsolute("~/MainPage.aspx");
	}
}
