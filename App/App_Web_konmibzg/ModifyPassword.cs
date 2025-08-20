using System;
using System.Drawing;
using System.Security.Cryptography;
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
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;

public class ModifyPassword : Page, IRequiresSessionState
{
	private static readonly string DBType = DaoConst.dbType;

	private static string _clientLang = "zh-tw";

	private readonly Common comm = new Common();

	private string v_login_user;

	private string v_org_type;

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlHead Head1;

	protected Label lbl_login_name;

	protected Label Login_Id;

	protected Label lbl_bu_name;

	protected Label Login_Name;

	protected Label lbl_org_password0;

	protected TextBox txtEmail;

	protected Label lbl_org_password;

	protected TextBox Org_Password;

	protected Label lbl_new_password;

	protected TextBox New_Password;

	protected Label lbl_fin_passowrd;

	protected TextBox Fin_Password;

	protected Button btnModify;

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
		string text = DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies["token"].Value);
		if (!(text == ""))
		{
			_clientLang = HttpContext.Current.Request.Cookies["_lang"].Value;
			DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(text);
			if (val != null)
			{
				Login_Id.Text = val.unm;
				Login_Name.Text = val.cnm;
				txtEmail.Text = val.em;
			}
		}
	}

	protected void showMsg(string msgCode)
	{
		Literal literal = new Literal();
		string text = DataHandlerCommon._GetXMLNode("ModifyPassword.aspx.xml", msgCode, _clientLang);
		string text2 = (string.IsNullOrEmpty(text) ? msgCode : text);
		literal.Text = "<script>alert('" + text2 + "')</script><br>";
		Page.Header.Controls.AddAt(0, literal);
	}

	protected void btnModify_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckDataFormat())
		{
			return;
		}
		string text = Org_Password.Text.Trim();
		string v_new_pwd = New_Password.Text.Trim();
		string text2 = Fin_Password.Text.Trim();
		new DIAE_usMultiModel();
		if (DIAE_usSQLRepository.ValidateUser(Login_Id.Text, FormsAuthentication.HashPasswordForStoringInConfigFile(text, "md5")) != null)
		{
			if (CheckPassword("OldNew", text, v_new_pwd, text2) && CheckPassword("New", text, v_new_pwd, text2) && CheckPassword("NewFin", text, v_new_pwd, text2))
			{
				SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
				byte[] bytes = Encoding.Default.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(text2, "md5"));
				string password = Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
				DIAE_usSQLRepository.UpdatePassword(Login_Id.Text, password);
			}
		}
		else
		{
			showMsg("lang-wrong-old-pw");
			comm.EmphasizeColumn(Org_Password);
		}
	}

	protected bool CheckDataFormat()
	{
		bool result = true;
		string value = "";
		TextBox textBox = new TextBox();
		string msgCode = string.Empty;
		for (int i = 0; i < 3; i++)
		{
			switch (i)
			{
			case 0:
				textBox = Org_Password;
				value = textBox.Text.Trim();
				msgCode = "lang-type-old-pw";
				break;
			case 1:
				textBox = New_Password;
				value = textBox.Text.Trim();
				msgCode = "lang-type-new-pw";
				break;
			case 2:
				textBox = Fin_Password;
				value = textBox.Text.Trim();
				msgCode = "lang-type-confirm-pw";
				break;
			}
			if (!string.IsNullOrEmpty(value))
			{
				textBox.BackColor = Color.White;
				continue;
			}
			showMsg(msgCode);
			comm.EmphasizeColumn(textBox);
			result = false;
			break;
		}
		return result;
	}

	private bool CheckPassword(string v_type, string v_org_pwd, string v_new_pwd, string v_fin_pwd)
	{
		bool result = true;
		string msgCode = "lang-same-pw";
		string msgCode2 = "lang-pw-too-short";
		string msgCode3 = "lang-confirm-pw-error";
		if (v_type.Equals("OldNew"))
		{
			if (v_org_pwd.Equals(v_new_pwd))
			{
				showMsg(msgCode);
				comm.EmphasizeColumn(New_Password);
				result = false;
			}
		}
		else if (v_type.Equals("New"))
		{
			if (v_new_pwd.Length < 5)
			{
				showMsg(msgCode2);
				comm.EmphasizeColumn(New_Password);
				result = false;
			}
		}
		else if (v_type.Equals("NewFin") && !v_new_pwd.Equals(v_fin_pwd))
		{
			showMsg(msgCode3);
			comm.EmphasizeColumn(Fin_Password);
			result = false;
		}
		return result;
	}
}
