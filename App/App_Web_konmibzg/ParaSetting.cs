using System;
using System.IO;
using System.Reflection;
using System.Text;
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

public class ParaSetting : Page, IRequiresSessionState
{
	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlInputHidden pl;

	protected Image Image2;

	protected Label lblTitle;

	protected Label lblCorres;

	protected LinkButton LinkButton1;

	protected Panel Panel1;

	protected FileUpload updMap;

	protected Button btnMap;

	protected Label lblCons;

	protected RegularExpressionValidator RegularExpressionValidator1;

	protected Panel Panel2;

	protected View View1;

	protected LinkButton LinkButton2;

	protected Label lblUpload;

	protected Panel Panel3;

	protected FileUpload updWeather;

	protected Button btnWeather;

	protected Label lblLimit;

	protected RegularExpressionValidator RegularExpressionValidator2;

	protected Panel Panel4;

	protected View View2;

	protected MultiView Multiview1;

	protected HiddenField csrftoken;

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

	protected void Page_Load(object sender, EventArgs e)
	{
		csrftoken.Value = base.Request.Cookies["__AntiXsrfToken"].Value.ToString();
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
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

	protected void showMsg(string AlertMessage)
	{
		Literal literal = new Literal();
		literal.Text = "<script>alert('" + AlertMessage + "')</script><br>";
		Page.Header.Controls.AddAt(0, literal);
	}

	protected string _GetResourceName(string pResource, out string pError)
	{
		pError = "";
		string result = "";
		try
		{
			result = GetLocalResourceObject(pResource).ToString();
		}
		catch (Exception ex)
		{
			pError = MethodBase.GetCurrentMethod().Name + "--" + ex.Message;
		}
		return result;
	}

	protected bool _DataValidation(string Status)
	{
		string pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		string value = _GetResourceName("_DataValidation_WLMSG", out pError);
		string value2 = _GetResourceName("_DataValidation_Map", out pError);
		if (!(Status == "Map"))
		{
			if (Status == "Weather" && updWeather.FileName == "")
			{
				stringBuilder.Append(value);
			}
		}
		else if (updMap.FileName == "")
		{
			stringBuilder.Append(value2);
		}
		if (stringBuilder.Length > 0)
		{
			showMsg(stringBuilder.ToString());
			return false;
		}
		return true;
	}

	protected void btnMap_Click(object sender, EventArgs e)
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("APPath", out pError);
		string alertMessage = _GetResourceName("btnMap_Click_Success", out pError);
		string text = "MappingTable_IN.csv";
		string text2 = webConfigSetting + text;
		if (!_DataValidation("Map"))
		{
			return;
		}
		try
		{
			if (!Directory.Exists(webConfigSetting))
			{
				Directory.CreateDirectory(webConfigSetting);
			}
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
			updMap.SaveAs(text2);
			showMsg(alertMessage);
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			showMsg(ex.Message);
		}
	}

	protected void btnWeather_Click(object sender, EventArgs e)
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("APPath", out pError);
		string alertMessage = _GetResourceName("btnMap_Click_Success", out pError);
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		if (!_DataValidation("Weather"))
		{
			return;
		}
		try
		{
			if (!Directory.Exists(webConfigSetting))
			{
				Directory.CreateDirectory(webConfigSetting);
			}
			string text2 = "WeatherLocation_IN" + text + ".csv";
			string text3 = webConfigSetting + text2;
			if (File.Exists(text3))
			{
				File.Delete(text3);
			}
			updWeather.SaveAs(text3);
			showMsg(alertMessage);
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			showMsg(ex.Message);
		}
	}
}
