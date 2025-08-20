using System;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using ASP;
using DiaBespokeException;

public class GenericErrorPage : Page, IRequiresSessionState
{
	protected Label exMessage;

	protected Label exSqlPart1;

	protected Label exSqlCode;

	protected Label exTrace;

	protected Label innerMessage;

	protected Label innerTrace;

	protected Panel InnerErrorPanel;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		Exception ex = base.Server.GetLastError();
		if (ex == null)
		{
			string text = base.Request.QueryString["exno"];
			ex = base.Application.Get($"_DIAEXP_{text}") as Exception;
			if (text != null && ex != null)
			{
				base.Application.Lock();
				base.Application.Remove($"_DIAEXP_{text}");
				base.Application.UnLock();
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
				base.Server.Transfer(Path.Combine("~", "ErrorPages/DefaultRedirectErrorPage.aspx"));
			}
		}
		if (typeof(DiaException) == ex.GetType())
		{
			DiaException ex2 = (DiaException)ex;
			StringBuilder stringBuilder = new StringBuilder();
			if (typeof(SqlException) == ex.InnerException.GetType())
			{
				foreach (SqlError error in ((SqlException)ex.InnerException).Errors)
				{
					stringBuilder.Append(error.State + " ");
				}
			}
			else if (typeof(OleDbException) == ex.InnerException.GetType())
			{
				foreach (OleDbError error2 in ((OleDbException)ex.InnerException).Errors)
				{
					stringBuilder.Append(error2.SQLState + " ");
				}
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
			}
			exMessage.Text = ex2.InnerException.Message;
			exSqlCode.Text = $"{ex2.Message} ({stringBuilder.ToString().Trim()})";
			exSqlPart1.Visible = true;
			exSqlCode.Visible = true;
		}
		else
		{
			exMessage.Text = ex.Message;
		}
		exTrace.Text = ex.StackTrace;
		if (ex.InnerException != null)
		{
			innerTrace.Text = ex.InnerException.StackTrace;
			InnerErrorPanel.Visible = base.Request.IsLocal;
			innerMessage.Text = ex.InnerException.Message;
		}
		if (base.Request.IsLocal)
		{
			exTrace.Visible = true;
		}
		else
		{
			ex = new Exception("A problem has occurred in the web site.", ex);
		}
		DiaExcUtil.LogException(ex, "Generic Error Page");
		DiaExcUtil.NotifySystemOps(ex);
		base.Server.ClearError();
	}

	protected string GetMainPage()
	{
		return VirtualPathUtility.ToAbsolute("~/MainPage.aspx");
	}
}
