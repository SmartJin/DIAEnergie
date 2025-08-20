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

public class Configuration : Page, IRequiresSessionState
{
	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlInputHidden csrftoken;

	protected HtmlInputHidden pl;

	protected Label ref_page;

	protected Label ref_pagename;

	protected Label ref_pagecontent;

	protected Label ref_count;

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
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
		}
		string value = (string)Session["LoginUser"];
		string text3 = "";
		text3 = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value) switch
		{
			"zh-cn" => "用户登入逾时，请重新登入系统！", 
			"zh-tw" => "用戶登入逾時，請重新登入系統!", 
			"en-us" => "Connection timeout! Please, login again!", 
			_ => "用戶登入逾時，請重新登入系統!", 
		};
		if (string.IsNullOrEmpty(value))
		{
			showMsg(text3);
			base.Response.Redirect("Login.aspx");
		}
		string text4 = base.Request.Form["ref_page"] ?? string.Empty;
		ref_page.Text = text4;
	}

	protected void showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}
}
