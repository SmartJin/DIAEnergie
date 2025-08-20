using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class modifypassword_aspx : ModifyPassword, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public modifypassword_aspx()
	{
		base.AppRelativeVirtualPath = "~/ModifyPassword.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ModifyPassword.aspx", "~/ModifyPassword.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control2()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlTitle obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlHead).AddParsedSubObject((object)new LiteralControl("\r\n    <style type=\"text/css\">\r\n        body, html {\r\n            background: #EEE;\r\n            border: 0;\r\n            margin: 0;\r\n            overflow: hidden;\r\n            width: 100%;\r\n        }\r\n\r\n        fieldset {\r\n            background: #EEE;\r\n            border: 0;\r\n            margin: 0;\r\n            margin-bottom: 10px;\r\n            padding: 10px;\r\n            position: relative;\r\n            width: 100%;\r\n        }\r\n\r\n        .title {\r\n            background-color: #00adef;\r\n            color: #FFF;\r\n            font-family: monospace;\r\n            font-family: Microsoft JhengHei, arial, helvetica, sans-serif;\r\n            font-size: 16px;\r\n            font-weight: bold;\r\n            left: 0px;\r\n            padding: 5px 10px;\r\n            position: absolute;\r\n            top: 0px;\r\n            width: 100%;\r\n        }\r\n\r\n        legend {\r\n            color: #FFF;\r\n            text-shadow: 0px 1px #336699;\r\n        }\r\n\r\n        .bottom-panel {\r\n            border-top: #999 solid 1px;\r\n            margin: 10px 0;\r\n        }\r\n\r\n        .formbutton {\r\n            background: rgb(0, 173, 239);\r\n            border: 1px solid rgb(14, 75, 130);\r\n            border-radius: 3px;\r\n            color: rgb(238, 238, 238);\r\n            float: right;\r\n            font-weight: normal;\r\n            padding: 5px 15px 7px 15px;\r\n            position: relative;\r\n            right: 20px;\r\n            top: 10px;\r\n        }\r\n\r\n        input[type=\"button\"], input[type=\"submit\"] {\r\n            background: #00adef;\r\n            border: 1px solid rgb(12, 106, 166);\r\n            border-radius: 3px;\r\n            box-shadow: inset 0px -2px 0px rgba(30%, 30%, 30%, 0.3);\r\n            color: rgb(255, 255, 255);\r\n            cursor: pointer;\r\n            font-family: \"Helvetica Neue\", Helvetica, \"Heiti TC\", \"微軟正黑體\", \"Microsoft Sans Serif\", Helvetica, Geneva, sans-serif;\r\n            font-size: 15px;\r\n            font-weight: normal;\r\n            height: 28px;\r\n            padding: 2px 8px 3px 8px;\r\n        }\r\n\r\n        #btnModify {\r\n            float: right;\r\n            position: relative;\r\n            right: 5px;\r\n            top: 8px;\r\n        }\r\n\r\n    </style>\r\n\r\n"));
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_login_name()
	{
		Label label = (lbl_login_name = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_login_name";
		((IAttributeAccessor)label).SetAttribute("class", "lang-account");
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLogin_Id()
	{
		Label label = (Login_Id = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Login_Id";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_bu_name()
	{
		Label label = (lbl_bu_name = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_bu_name";
		((IAttributeAccessor)label).SetAttribute("class", "lang-company");
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLogin_Name()
	{
		Label label = (Login_Name = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Login_Name";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_org_password0()
	{
		Label label = (lbl_org_password0 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_org_password0";
		((IAttributeAccessor)label).SetAttribute("class", "lang-email");
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtEmail()
	{
		TextBox textBox = (txtEmail = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtEmail";
		textBox.Width = new Unit(258.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_org_password()
	{
		Label label = (lbl_org_password = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_org_password";
		((IAttributeAccessor)label).SetAttribute("class", "lang-old-pw");
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlOrg_Password()
	{
		TextBox textBox = (Org_Password = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "Org_Password";
		textBox.TextMode = TextBoxMode.Password;
		textBox.Width = new Unit(100.0, UnitType.Pixel);
		textBox.AutoCompleteType = AutoCompleteType.Disabled;
		textBox.MaxLength = 10;
		textBox.CssClass = "validate[required]";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_new_password()
	{
		Label label = (lbl_new_password = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_new_password";
		((IAttributeAccessor)label).SetAttribute("class", "lang-new-pw");
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlNew_Password()
	{
		TextBox textBox = (New_Password = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "New_Password";
		textBox.TextMode = TextBoxMode.Password;
		textBox.Width = new Unit(100.0, UnitType.Pixel);
		textBox.AutoCompleteType = AutoCompleteType.Disabled;
		textBox.MaxLength = 10;
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_fin_passowrd()
	{
		Label label = (lbl_fin_passowrd = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_fin_passowrd";
		((IAttributeAccessor)label).SetAttribute("class", "lang-confirm-pw");
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlFin_Password()
	{
		TextBox textBox = (Fin_Password = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "Fin_Password";
		textBox.TextMode = TextBoxMode.Password;
		textBox.Width = new Unit(100.0, UnitType.Pixel);
		textBox.AutoCompleteType = AutoCompleteType.Disabled;
		textBox.MaxLength = 10;
		return textBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnModify()
	{
		Button button = (btnModify = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnModify";
		((IAttributeAccessor)button).SetAttribute("class", "lang-update");
		button.Click += base.btnModify_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		Label obj = __BuildControllbl_login_name();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		Label obj2 = __BuildControlLogin_Id();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		Label obj3 = __BuildControllbl_bu_name();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControlLogin_Name();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		Label obj5 = __BuildControllbl_org_password0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		TextBox obj6 = __BuildControltxtEmail();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		Label obj7 = __BuildControllbl_org_password();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		TextBox obj8 = __BuildControlOrg_Password();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		Label obj9 = __BuildControllbl_new_password();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		TextBox obj10 = __BuildControlNew_Password();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		Label obj11 = __BuildControllbl_fin_passowrd();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		TextBox obj12 = __BuildControlFin_Password();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		Button obj13 = __BuildControlbtnModify();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		htmlForm.SetRenderMethodDelegate(__Renderform1);
		return htmlForm;
	}

	private void __Renderform1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n     ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n    <div>\r\n        <fieldset style=\"width: 95%\">\r\n            <div class=\"title\">\r\n                <legend>\r\n                    <b><span class=\"lang-change-pw\"></span><b>\r\n                </legend>\r\n            </div>\r\n            <table>\r\n                <tr>\r\n                    <td colspan=\"2\">&nbsp;</td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[4].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[5].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[6].RenderControl(__w);
		__w.Write("\r\n                        <strong><span style=\"color: #ff0000; font-size: 14pt;\">*</span></strong>\r\n                    </td>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[7].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[8].RenderControl(__w);
		__w.Write("\r\n                        <strong><span style=\"color: #ff0000; font-size: 14pt;\">*</span></strong>\r\n                    </td>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[9].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[10].RenderControl(__w);
		__w.Write("\r\n                        <strong><span style=\"color: #ff0000; font-size: 14pt;\">*</span></strong>\r\n                    </td>\r\n                    <td>\r\n                        ");
		parameterContainer.Controls[11].RenderControl(__w);
		__w.Write("\r\n                    </td>\r\n                </tr>\r\n\r\n            </table>\r\n            <div class=\"bottom-panel\">\r\n                ");
		parameterContainer.Controls[12].RenderControl(__w);
		__w.Write("\r\n            </div>\r\n        </fieldset>\r\n    </div>\r\n");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(modifypassword_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n"));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<script type=\"text/javascript\" src=\"js/jquery-1.8.3.min.js\"></script>\r\n<script type=\"text/javascript\" src=\"js/jquery.cookie.js\"></script>\r\n<script type=\"text/javascript\" src=\"js/jss/GetResource.js\"></script>\r\n\r\n<script>\r\n    $(function () {\r\n        var page = 'ModifyPassword.aspx';\r\n        var lang = getEnvLanguage();\r\n        updateI18nStringAsync(page, lang);\r\n        getI18nStringAsync(page, lang, 'lang-change-pw')\r\n        .then(function(res){\r\n            $('title').text(res);\r\n        })\r\n        .done();\r\n    });\r\n</script>\r\n</body>\r\n</html>"));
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
		return -1334968050;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
