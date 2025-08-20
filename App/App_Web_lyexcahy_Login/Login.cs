using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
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
using System.Xml;
using ASP;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;

public class Login : Page, IRequiresSessionState
{
	private readonly string[] _LTYPES_ = new string[2] { "DW", "URL" };

	private string ConnectionStr = DaoConst.ConnString;

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlHead Head1;

	protected System.Web.UI.WebControls.Login LoginWindow;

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
				Path = "/; SameSite=strict",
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
		string value = base.Request.QueryString["CSRF"] ?? string.Empty;
		if (Page.PreviousPage != null)
		{
			if (Page.PreviousPage.IsValid && base.IsPostBack)
			{
				AntiForgery.Validate();
			}
		}
		else if (base.IsPostBack)
		{
			if (string.IsNullOrEmpty(value))
			{
				AntiForgery.Validate();
			}
		}
		else if (FindControl("Password") is TextBox textBox)
		{
			textBox.Attributes.Add("autocomplete", "off");
		}
		string text = base.Request.QueryString["Mode"];
		if (text != null)
		{
			if (text.ToUpper() != "DW")
			{
				return;
			}
			string text2 = base.Request.QueryString["LANG"] ?? "zh-tw";
			string text3 = base.Request.QueryString["ID"];
			text3 = text3.Trim();
			string text4 = base.Request.QueryString["PW"];
			text4 = text4.Trim();
			string text5 = base.Request.QueryString["PGID"] ?? "";
			text5 = text5.Trim();
			string text6 = base.Request.QueryString["UKEY"] ?? "";
			text6 = text6.Trim();
			int result = 0;
			if ((text5 != "" && !int.TryParse(text5, out result)) || (text3 != "" && !new Regex("^.*(?=.{3,30})(?=.*\\d)|(?=.*[a-zA-Z]).*$").IsMatch(text3)) || (text4 != "" && !new Regex("^.*(?=.{3,30})(?=.*\\d)(?=.*[a-zA-Z]).*$").IsMatch(text4)))
			{
				return;
			}
			List<string> list = new List<string>(_LTYPES_);
			if (DiaDbgUtil.ASRT_RETURN(text3 != null && text4 != null && list.IndexOf(text.ToUpper()) > -1))
			{
				return;
			}
			string cookie = DiaCommUtil.GetCookie("_lang");
			if (text.ToUpper() != "VT" && string.Compare(cookie, text2, ignoreCase: true) != 0)
			{
				DiaCommUtil.SetLanguageInCookie(text2);
			}
			if ("DW" == text.ToUpper() && text5.Length > 0)
			{
				text6 = "EXEP";
			}
			if ("VT" == text.ToUpper() && text5.Length > 0 && text2.Length > 0)
			{
				text6 = "EXEPAGE";
			}
			if (DiaDbgUtil.ASRT_RETURN(_DoDWFormAuth(text3, DiaCommUtil.DoDecode(text4), text6, text5, text2)))
			{
				return;
			}
		}
		LoginWindow.FindControl("LoginButton").Visible = true;
		DiaXmlParser diaXmlParser = new DiaXmlParser("DIAEnergie.xml");
		if (diaXmlParser.Valid)
		{
			diaXmlParser.SetCategory("DIAOEE_Demo");
			XmlNode xmlNode = diaXmlParser.GetNodeList()[0];
			if (xmlNode != null)
			{
				XmlAttribute xmlAttribute = xmlNode.Attributes["Value"];
				if (xmlAttribute != null && xmlAttribute.Value == "1")
				{
					HttpCookie cookie2 = new HttpCookie("OEEDemo")
					{
						Value = "true",
						HttpOnly = true,
						Path = "/; SameSite=lax",
						Expires = DateTime.Now.AddDays(90.0)
					};
					base.Response.Cookies.Add(cookie2);
				}
			}
		}
		((Label)LoginWindow.FindControl("WebTitle")).Text = "DIAEnergie";
	}

	private bool _DoDWFormAuth(string id, string password, string ukey, string pgid, string lang)
	{
		bool result = false;
		try
		{
			string text = "";
			Label label = (Label)LoginWindow.FindControl("UserInfo");
			if (result = ValidateUser(id, password, ukey, pgid, lang).IsCompleted)
			{
				if (!(ukey == "VT"))
				{
					Session.Add("PGID", pgid);
				}
				LoginWindow.Visible = false;
			}
			else
			{
				label.Visible = true;
				label.ControlStyle.ForeColor = Color.Red;
				text = "<script>$( '#content' ).effect( 'shake' );</script>";
				base.ClientScript.RegisterStartupScript(typeof(Page), "body", text);
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
		return result;
	}

	private MessageModel ValidateUser(string pUser, string pPassword, string ukey = "", string pgid = "", string lang = "en-us")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		bool flag = false;
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = "";
		string text2 = "";
		string text3 = "";
		MessageModel val2 = DataHandlerDBCommon.checkDBConnection();
		if (!val2.IsCompleted)
		{
			val.IsCompleted = true;
			val.MessagesDesc = val2.MessagesDesc;
			return val;
		}
		DIAE_usMultiModel val3 = DIAE_usSQLRepository.ValidateUser(pUser, FormsAuthentication.HashPasswordForStoringInConfigFile(pPassword, "md5"));
		if (val3.DIAE_usMap != null)
		{
			_ = val3.DIAE_usMap.cnm;
			if (val3.DIAE_usMap.log_pg != 0 && text3 == "")
			{
				text3 = DIAE_privfuncSQLRepository.GetObject(val3.DIAE_usMap.log_pg, DaoConst.KidValue, base.Request.Cookies["_lang"].Value).func_page;
			}
			text3 = ((text3 == "") ? "MainPage.aspx" : text3);
			Session.Add("LoginUser", pUser);
			Session.Timeout = 600;
			string value = FormsAuthentication.Encrypt(new FormsAuthenticationTicket(1, pUser, DateTime.Now, DateTime.Now.AddMinutes(20.0), isPersistent: true, string.Empty, FormsAuthentication.FormsCookiePath));
			HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName)
			{
				Value = value,
				Path = "/; SameSite=strict",
				HttpOnly = true,
				Expires = DateTime.Now.AddDays(90.0)
			};
			base.Response.Cookies.Add(cookie);
			if (Session["LoginUser"] == null)
			{
				flag = false;
			}
			else
			{
				string text4 = new JwtAuthUtil().GenerateToken(pUser, 7);
				HttpCookie cookie2 = new HttpCookie("token")
				{
					Value = text4,
					Path = "/; SameSite=lax",
					Expires = DateTime.Now.AddDays(7.0)
				};
				if (ukey != "VT")
				{
					base.Response.Cookies.Add(cookie2);
				}
				text2 = "<script>$('#LoginButtonAf').hide();</script>";
				base.ClientScript.RegisterStartupScript(base.ClientScript.GetType(), "jscript", text2);
				text = DataHandlerDBCommon._GetPMTValue("SYSINIT", DaoConst.KidValue);
				if (!(text == "0"))
				{
					if (!(text == "1"))
					{
						text3 = "MainPage.aspx";
					}
					else if (ukey.Length != 0)
					{
						DiaXmlParser diaXmlParser = new DiaXmlParser("DIAEnergie.xml");
						if (diaXmlParser.Valid)
						{
							diaXmlParser.SetCategory("UrlLogin/Link");
							foreach (XmlNode node in diaXmlParser.GetNodeList())
							{
								if (DiaDbgUtil.ASRT_CONTINUE(2 == node.Attributes.Count))
								{
									continue;
								}
								XmlAttribute xmlAttribute = node.Attributes[0];
								if (!("KEY" != xmlAttribute.Name.ToUpper()) && !(xmlAttribute.Value.ToUpper().Trim() != ukey.ToUpper()))
								{
									xmlAttribute = node.Attributes[1];
									if (!("VALUE" != xmlAttribute.Name.ToUpper()))
									{
										text3 = xmlAttribute.Value;
										break;
									}
								}
							}
						}
						if ("EXEP" == ukey.ToUpper() && pgid.Length > 0)
						{
							text3 += $"#{pgid}";
						}
						if ("EXEPAGE" == ukey.ToUpper() && pgid.Length > 0)
						{
							text3 += $"?pgid={pgid}&token={text4}&lang={lang}";
						}
					}
				}
				else
				{
					text3 = "InitialSetting.aspx";
				}
				text2 = "<script>$('#header').hide();$('#content').hide();location.href='" + text3 + "'</script>";
				LoginWindow.DestinationPageUrl = text3;
				flag = true;
				base.ClientScript.RegisterStartupScript(typeof(Page), "body", text2);
			}
		}
		else
		{
			flag = false;
		}
		val.IsCompleted = flag;
		return val;
	}

	protected void LoginWindow_Authenticate(object sender, AuthenticateEventArgs e)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		Label label = (Label)LoginWindow.FindControl("UserInfo");
		string text = ((TextBox)LoginWindow.FindControl("UserName")).Text;
		string text2 = ((TextBox)LoginWindow.FindControl("Password")).Text;
		label.Visible = false;
		label.Text = "";
		if (!DataHandlerDBCommon.checkDBConnection().IsCompleted)
		{
			label.Visible = true;
			label.ControlStyle.ForeColor = Color.Red;
			string text3 = DataHandlerCommon._GetXMLNode("Login.aspx.xml", "LoginConnectionFail", DiaCommUtil.GetCookie("_lang"));
			label.Text = text3;
		}
		else if (ValidateUser(text, text2).IsCompleted)
		{
			DIAE_slogSQLRepository.Create(new DIAE_slog
			{
				msg = text + "-Login-IP:" + DataHandlerCommon.GetIP4Address(),
				kid = DaoConst.KidValue,
				ts = DateTime.Now,
				tp = 1
			});
			LoginWindow.Visible = false;
			label.Visible = true;
		}
		else
		{
			label.Visible = true;
			label.ControlStyle.ForeColor = Color.Red;
			base.ClientScript.RegisterStartupScript(typeof(Page), "body", "<script>$( '#content' ).effect( 'shake' );</script>");
		}
	}
}
