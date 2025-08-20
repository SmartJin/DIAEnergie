using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class login_aspx : Login, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public login_aspx()
	{
		base.AppRelativeVirtualPath = "~/Login.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/Login.aspx", "~/Login.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControltitle()
	{
		HtmlTitle htmlTitle = (title = new HtmlTitle());
		htmlTitle.ID = "title";
		((IParserAccessor)htmlTitle).AddParsedSubObject((object)new LiteralControl("DIAEnergie"));
		return htmlTitle;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control2()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "content-type");
		htmlMeta.Content = "text/html; charset=utf-8";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlTitle obj = __BuildControltitle();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlMeta obj2 = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlMeta obj3 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		htmlHead.SetRenderMethodDelegate(__RenderHead1);
		return htmlHead;
	}

	private void __RenderHead1(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/login" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/login" })));
		__w.Write("\r\n        <!--[if IE]>\r\n        <script src=\"js/html5.js\"></script>\r\n        <![endif]-->\r\n    ");
	}

	[DebuggerNonUserCode]
	private Label __BuildControlCompany()
	{
		Label label = (Company = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Company";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControl__control5()
	{
		Label label = new Label();
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "WebTitle";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControl__control6()
	{
		TextBox textBox = new TextBox();
		textBox.TemplateControl = this;
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "UserName";
		textBox.CssClass = "login-input";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RequiredFieldValidator __BuildControl__control7()
	{
		RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
		requiredFieldValidator.TemplateControl = this;
		requiredFieldValidator.ApplyStyleSheetSkin(this);
		requiredFieldValidator.ID = "UserNameRequired";
		((IAttributeAccessor)requiredFieldValidator).SetAttribute("type", "aspxValidator");
		requiredFieldValidator.ControlToValidate = "UserName";
		requiredFieldValidator.ErrorMessage = "必須提供使用者名稱。";
		requiredFieldValidator.ToolTip = "必須提供使用者名稱。";
		requiredFieldValidator.ValidationGroup = "Login1";
		requiredFieldValidator.CssClass = "validationMsg";
		((IParserAccessor)requiredFieldValidator).AddParsedSubObject((object)new LiteralControl("*"));
		return requiredFieldValidator;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControl__control8()
	{
		TextBox textBox = new TextBox();
		textBox.TemplateControl = this;
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "Password";
		textBox.TextMode = TextBoxMode.Password;
		textBox.CssClass = "login-input";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RequiredFieldValidator __BuildControl__control9()
	{
		RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
		requiredFieldValidator.TemplateControl = this;
		requiredFieldValidator.ApplyStyleSheetSkin(this);
		requiredFieldValidator.ID = "PasswordRequired";
		((IAttributeAccessor)requiredFieldValidator).SetAttribute("type", "aspxValidator");
		requiredFieldValidator.ControlToValidate = "Password";
		requiredFieldValidator.ErrorMessage = "必須提供密碼。";
		requiredFieldValidator.ToolTip = "必須提供密碼。";
		requiredFieldValidator.ValidationGroup = "Login1";
		requiredFieldValidator.CssClass = "validationMsg";
		((IParserAccessor)requiredFieldValidator).AddParsedSubObject((object)new LiteralControl("*"));
		return requiredFieldValidator;
	}

	[DebuggerNonUserCode]
	private CheckBox __BuildControl__control10()
	{
		CheckBox checkBox = new CheckBox();
		checkBox.TemplateControl = this;
		checkBox.ApplyStyleSheetSkin(this);
		checkBox.ID = "usekeypad";
		checkBox.Text = "使用螢幕小鍵盤";
		return checkBox;
	}

	[DebuggerNonUserCode]
	private CheckBox __BuildControl__control11()
	{
		CheckBox checkBox = new CheckBox();
		checkBox.TemplateControl = this;
		checkBox.ApplyStyleSheetSkin(this);
		checkBox.ID = "RememberMe";
		checkBox.Text = "記憶密碼供下次使用。";
		checkBox.Visible = false;
		return checkBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control12()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "LoginButton";
		button.CommandName = "Login";
		button.Text = "登入";
		button.CssClass = "LoginBtn";
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControl__control13()
	{
		Label label = new Label();
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "UserInfo";
		label.CssClass = "RedMsg";
		return label;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control4(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            <div id=\"login-title\">\r\n                                "));
		Label obj = __BuildControl__control5();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            </div>\r\n                            <div id=\"username-div\" class=\"login-content-input-row\">\r\n                                <div class=\"input-icon UserName\"></div>\r\n                                "));
		TextBox obj2 = __BuildControl__control6();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		RequiredFieldValidator obj3 = __BuildControl__control7();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            </div>\r\n                            <div id=\"password-div\" class=\"login-content-input-row\">\r\n                                <div class=\"input-icon Password\"></div>\r\n                                "));
		TextBox obj4 = __BuildControl__control8();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj4);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		RequiredFieldValidator obj5 = __BuildControl__control9();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj5);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            </div>\r\n                            <div class=\"login-content-text-row\">\r\n                                "));
		CheckBox obj6 = __BuildControl__control10();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj6);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            </div>\r\n                            <div class=\"login-content-text-row\">\r\n                                "));
		CheckBox obj7 = __BuildControl__control11();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj7);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            </div>\r\n                            <div class=\"set-list login-content-text-row\">\r\n                                <p id=\"lblLogin_Trans\">語系切換:</p>\r\n                                <select id=\"selLan\">\r\n                                </select>\r\n                            </div>\r\n                            <div id=\"LoginButtonAf\" class=\"LoginButtonAf\">\r\n                                "));
		Button obj8 = __BuildControl__control12();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj8);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            </div>\r\n                            "));
		Label obj9 = __BuildControl__control13();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj9);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Login __BuildControlLoginWindow()
	{
		System.Web.UI.WebControls.Login login = (LoginWindow = new System.Web.UI.WebControls.Login());
		login.ApplyStyleSheetSkin(this);
		login.LayoutTemplate = new CompiledTemplateBuilder(__BuildControl__control4);
		login.ID = "LoginWindow";
		login.Authenticate += base.LoginWindow_Authenticate;
		return login;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IAttributeAccessor)htmlForm).SetAttribute("autocomplete", "off");
		htmlForm.Method = "post";
		System.Web.UI.WebControls.Login obj = __BuildControlLoginWindow();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		htmlForm.SetRenderMethodDelegate(__Renderform1);
		return htmlForm;
	}

	private void __Renderform1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n                    ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n                    ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n                ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(login_aspx __ctrl)
	{
		__ctrl.EnableViewStateMac = true;
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n    "));
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <body>\r\n        <div id=\"header\">\r\n            <h1>"));
		Label obj2 = __BuildControlCompany();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("</h1>\r\n        </div>\r\n        <div id=\"content\">\r\n            <div id=\"login\">\r\n                "));
		HtmlForm obj3 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            </div>\r\n        </div>\r\n        <div id=\"footer\"><span id=\"lblLoginFooter\">本網站最佳解析度為 1280 x 1024 dpi，建議使用</span> <a href=\"http://www.google.com/intl/zh-TW/chrome/\">Chrome</a> <span id=\"lblLoginFooter_b\">瀏覽</span></div>\r\n        <div id=\"footererror\"><span id=\"BrowserError\"></span></div>\r\n    </body>\r\n\r\n</html>\r\n"));
	}

	[DebuggerNonUserCode]
	protected override void FrameworkInitialize()
	{
		base.FrameworkInitialize();
		__BuildControlTree(this);
		AddWrappedFileDependencies(__fileDependencies);
		base.Request.ValidateInput();
	}

	[DebuggerNonUserCode]
	public override int GetTypeHashCode()
	{
		return 1314940650;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
