using System;
using System.Web;
using System.Web.Helpers;
using System.Web.Profile;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;
using DiaConst;
using Lib.Domain;

public class Logout : Page, IRequiresSessionState
{
	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected Button LogoutButton;

	protected HtmlForm form1;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Init(object sender, EventArgs e)
	{
		HttpCookie httpCookie = base.Request.Cookies["__AntiXsrfToken"];
		if (httpCookie != null && Guid.TryParse(httpCookie.Value, out var _))
		{
			_antiXsrfTokenValue = httpCookie.Value;
			Page.ViewStateUserKey = _antiXsrfTokenValue;
		}
		else
		{
			_antiXsrfTokenValue = Guid.NewGuid().ToString("N");
			Page.ViewStateUserKey = _antiXsrfTokenValue;
			HttpCookie httpCookie2 = new HttpCookie("__AntiXsrfToken")
			{
				HttpOnly = true,
				Value = _antiXsrfTokenValue
			};
			if (FormsAuthentication.RequireSSL && base.Request.IsSecureConnection)
			{
				httpCookie2.Secure = true;
			}
			base.Response.Cookies.Set(httpCookie2);
		}
		Page.PreLoad += master_Page_PreLoad;
	}

	protected void master_Page_PreLoad(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			ViewState["__AntiXsrfToken"] = Page.ViewStateUserKey;
			ViewState["__AntiXsrfUserName"] = Context.User.Identity.Name ?? string.Empty;
		}
		else if ((string)ViewState["__AntiXsrfToken"] != _antiXsrfTokenValue || (string)ViewState["__AntiXsrfUserName"] != (Context.User.Identity.Name ?? string.Empty))
		{
			throw new InvalidOperationException("Validation of Anti - XSRF token failed.");
		}
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	public static string getAntiForgeryToken()
	{
		string text = default(string);
		string text2 = default(string);
		AntiForgery.GetTokens((string)null, ref text, ref text2);
		return text + ":" + text2;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
		}
		LogoutButton_Click(LogoutButton, e);
	}

	protected void LogoutButton_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_slog val = new DIAE_slog();
		if (Session["LoginUser"] != null)
		{
			val.msg = Session["LoginUser"].ToString() + "-LogOut";
			val.kid = DaoConst.KidValue;
			val.ts = DateTime.Now;
			val.tp = 1;
			DIAE_slogSQLRepository.Create(val);
		}
		clearAll();
	}

	private void clearAll()
	{
		FormsAuthentication.SignOut();
		Session.RemoveAll();
		HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, "");
		httpCookie.Expires = DateTime.Now.AddYears(-1);
		base.Response.Cookies.Add(httpCookie);
		HttpCookie httpCookie2 = new HttpCookie("ASP.NET_SessionId", "");
		httpCookie2.Path = "/; SameSite=lax";
		httpCookie2.Expires = DateTime.Now.AddYears(-1);
		base.Response.Cookies.Add(httpCookie2);
		HttpCookie httpCookie3 = new HttpCookie("token", "");
		httpCookie3.Expires = DateTime.Now.AddYears(-1);
		httpCookie3.Path = "/; SameSite=lax";
		base.Response.Cookies.Add(httpCookie3);
		base.ClientScript.RegisterStartupScript(typeof(Page), "body", "<script>location.href='Login.aspx'</script>");
	}
}
