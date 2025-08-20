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

public class Mapping : Page, IRequiresSessionState
{
	protected HtmlInputHidden csrftoken;

	protected HtmlInputText LogUser;

	protected HtmlInputHidden pl;

	protected Label ref_L1;

	protected Label ref_L1N;

	protected Label ref_L1P;

	protected Label ref_L2N;

	protected Label ref_PGID;

	protected Label ref_HIREID;

	protected Label ref_Pg;

	protected Label ref_FC;

	protected Label ref_MD;

	private string v_login_user;

	private string v_org_type;

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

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
		string text = default(string);
		string text2 = default(string);
		AntiForgery.GetTokens((string)null, ref text, ref text2);
		csrftoken.Value = text + ":" + text2;
		v_org_type = base.Request.QueryString["OrgType"];
		v_login_user = (string)Session["LoginUser"];
		Session.Add("Lang", "1");
		Session.Add("pl", "6");
		pl.Value = (string)Session["pl"];
		string text3 = "";
		string text4 = (string)Session["Lang"];
		text3 = (string.IsNullOrEmpty(text4) ? "0" : text4) switch
		{
			"2" => "用户登入逾时，请重新登入系统！", 
			"1" => "用戶登入逾時，請重新登入系統!", 
			"0" => "Connection timeout! Please, login again!", 
			_ => "Connection timeout! Please, login again!", 
		};
		if (string.IsNullOrEmpty(v_login_user))
		{
			showMsg(text3);
			base.Response.Redirect("Login.aspx");
		}
		if (!base.IsPostBack)
		{
			LogUser.Value = v_login_user;
		}
		string text5 = base.Request.Form["ref_L1"] ?? string.Empty;
		string text6 = base.Request.Form["ref_L1N"] ?? string.Empty;
		string text7 = base.Request.Form["ref_L1P"] ?? string.Empty;
		string text8 = base.Request.Form["ref_pgid"] ?? string.Empty;
		string text9 = base.Request.Form["ref_hierid"] ?? string.Empty;
		ref_L1.Text = text5;
		ref_L1N.Text = text6;
		ref_L1P.Text = text7;
		ref_PGID.Text = text8;
		ref_HIREID.Text = text9;
	}

	protected void showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}
}
