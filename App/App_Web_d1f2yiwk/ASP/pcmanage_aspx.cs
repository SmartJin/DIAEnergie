using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using AjaxControlToolkit;

namespace ASP;

public class pcmanage_aspx : PCManage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public pcmanage_aspx()
	{
		base.AppRelativeVirtualPath = "~/PCManage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/PCManage.aspx", "~/PCManage.aspx.cs" });
			__initialized = true;
		}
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
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control4()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/system.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control5()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control6()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/setting.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control7()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		htmlLink.Href = "css/jquery_notification.css";
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlMeta obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlLink obj3 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlLink obj4 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		HtmlLink obj5 = __BuildControl__control6();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlHead).AddParsedSubObject((object)new LiteralControl("\r\n    <script type=\"text/javascript\" src=\"js/jquery-1.8.3.min.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jquery-ui.js\"></script>\r\n    "));
		HtmlLink obj6 = __BuildControl__control7();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlHead).AddParsedSubObject((object)new LiteralControl("\r\n    <script type=\"text/javascript\" src=\"js/jquery_notification_v.1.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jquery.cookie.js\"></script>\r\n     <script type=\"text/javascript\" src=\"js/jss/diae.inq.common.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/priset.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/GetResource.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/lanset.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/PCManage.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/diae.notification.js\"></script>\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            var vObj = GetPriv(location.pathname);\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                if (document.getElementById('btnLanguage') != null)\r\n                    document.getElementById('btnLanguage').style.display = '';\r\n                if (document.getElementById('btnSMTP') != null)\r\n                    document.getElementById('btnSMTP').style.display = '';\r\n                if (document.getElementById('btnUpd') != null)\r\n                    document.getElementById('btnUpd').style.display = '';\r\n                if (document.getElementById('btnSav') != null)\r\n                    document.getElementById('btnSav').style.display = '';\r\n                if (document.getElementById('btnSure') != null)\r\n                    document.getElementById('btnSure').style.display = '';\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n                if (document.getElementById('btnLanguage') != null)\r\n                    document.getElementById('btnLanguage').style.display = 'none';\r\n                if (document.getElementById('btnSMTP') != null)\r\n                    document.getElementById('btnSMTP').style.display = 'none';\r\n                if (document.getElementById('btnUpd') != null)\r\n                    document.getElementById('btnUpd').style.display = 'none';\r\n                if (document.getElementById('btnSav') != null)\r\n                    document.getElementById('btnSav').style.display = 'none';\r\n                if (document.getElementById('btnSure') != null)\r\n                    document.getElementById('btnSure').style.display = 'none';\r\n            } else { //不允許\r\n                location.replace('Mainpage.aspx');\r\n            }\r\n        });\r\n        function padLeft(str, pad, count) {\r\n            while (str.length < count)\r\n                str = pad + str;\r\n            return str;\r\n        };\r\n    </script>\r\n    <style type=\"text/css\">\r\n        .style1\r\n        {\r\n            width: 268435456px;\r\n        }\r\n    </style>\r\n"));
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlpl()
	{
		HtmlInputHidden htmlInputHidden = (pl = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "pl";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private ToolkitScriptManager __BuildControlToolkitScriptManager1()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ToolkitScriptManager val = (ToolkitScriptManager1 = new ToolkitScriptManager());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((ScriptManager)(object)val).EnableScriptGlobalization = true;
		((Control)(object)val).ID = "ToolkitScriptManager1";
		val.CombineScripts = true;
		return val;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Image __BuildControlImage2()
	{
		System.Web.UI.WebControls.Image image = (Image2 = new System.Web.UI.WebControls.Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "Image2";
		image.ImageUrl = "~/img/icon16b_square.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblTitle()
	{
		Label label = (langLblTitle = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblTitle";
		label.Font.Bold = true;
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Font.Size = FontUnit.Large;
		label.ForeColor = Color.FromArgb(51, 102, 153);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblLang()
	{
		Label label = (langLblLang = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblLang";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMTPL()
	{
		LinkButton linkButton = (langLbtSMTPL = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMTPL";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View5";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtURL()
	{
		LinkButton linkButton = (langLbtURL = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtURL";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View6";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtCLEARL()
	{
		LinkButton linkButton = (langLbtCLEARL = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtCLEARL";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View7";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel3()
	{
		Panel panel = (Panel3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel3";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Label obj = __BuildControllangLblLang();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj2 = __BuildControllangLbtSMTPL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj3 = __BuildControllangLbtURL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj4 = __BuildControllangLbtCLEARL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblddlLanguage()
	{
		Label label = (langLblddlLanguage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblddlLanguage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control9()
	{
		return new ListItem
		{
			Value = "zh-tw"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control10()
	{
		return new ListItem
		{
			Value = "zh-cn"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control11()
	{
		return new ListItem
		{
			Value = "en-us"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control8(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control9();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control10();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control11();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlLanguage()
	{
		DropDownList dropDownList = (ddlLanguage = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlLanguage";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control8(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnLanguage()
	{
		Button button = (btnLanguage = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnLanguage";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.Click += base.btnLanguage_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMessage_Lan()
	{
		Label label = (lblMessage_Lan = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMessage_Lan";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel7()
	{
		Panel panel = (Panel7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel7";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    <table style=\"width: 100%;\">\r\n                                        <tr>\r\n                                            <td class=\"style8\">\r\n                                                "));
		Label obj = __BuildControllangLblddlLanguage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		DropDownList obj2 = __BuildControlddlLanguage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		Button obj3 = __BuildControlbtnLanguage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style8\">\r\n                                                &nbsp;\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		Label obj4 = __BuildControllblMessage_Lan();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                    </table>\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView3()
	{
		View view = (View3 = new View());
		view.ID = "View3";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj = __BuildControlPanel3();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj2 = __BuildControlPanel7();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtLangS()
	{
		LinkButton linkButton = (langLbtLangS = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtLangS";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View3";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMTP()
	{
		Label label = (langLblSMTP = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMTP";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtURS()
	{
		LinkButton linkButton = (langLbtURS = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtURS";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View6";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtCLEARS()
	{
		LinkButton linkButton = (langLbtCLEARS = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtCLEARS";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View7";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel10()
	{
		Panel panel = (Panel10 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel10";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj = __BuildControllangLbtLangS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Label obj2 = __BuildControllangLblSMTP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj3 = __BuildControllangLbtURS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                     "));
		LinkButton obj4 = __BuildControllangLbtCLEARS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel20()
	{
		Label label = (Label20 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label20";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMTPServer()
	{
		Label label = (lblSMTPServer = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMTPServer";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMTPServer()
	{
		TextBox textBox = (txtSMTPServer = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMTPServer";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMTPAccount()
	{
		Label label = (lblSMTPAccount = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMTPAccount";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMTPAccount()
	{
		TextBox textBox = (txtSMTPAccount = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMTPAccount";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMTPPassword()
	{
		Label label = (lblSMTPPassword = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMTPPassword";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMTPPassword()
	{
		TextBox textBox = (txtSMTPPassword = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMTPPassword";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		textBox.TextMode = TextBoxMode.Password;
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMTPProt()
	{
		Label label = (lblSMTPProt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMTPProt";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMTPProt()
	{
		TextBox textBox = (txtSMTPProt = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMTPProt";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSendMail()
	{
		Label label = (lblSendMail = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSendMail";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSendMail()
	{
		TextBox textBox = (txtSendMail = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSendMail";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSSLSMTPEnable()
	{
		Label label = (lblSSLSMTPEnable = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSSLSMTPEnable";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control13()
	{
		return new ListItem
		{
			Text = "N"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control14()
	{
		return new ListItem
		{
			Text = "Y"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control12(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control13();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control14();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSSLSMTPEnable()
	{
		DropDownList dropDownList = (ddlSSLSMTPEnable = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSSLSMTPEnable";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control12(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMTPEnable()
	{
		Label label = (lblSMTPEnable = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMTPEnable";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control16()
	{
		return new ListItem
		{
			Text = "N"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control17()
	{
		return new ListItem
		{
			Text = "Y"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control15(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control16();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control17();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlEnable()
	{
		DropDownList dropDownList = (ddlEnable = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEnable";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control15(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMTP()
	{
		Label label = (lblSMTP = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMTP";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSMTP()
	{
		Button button = (btnSMTP = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSMTP";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.OnClientClick = "return CheckSMTPButton();";
		button.Click += base.btnSMTP_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel9()
	{
		Panel panel = (Panel9 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel9";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    <table style=\"width: 100%;\">\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj = __BuildControlLabel20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style10\">\r\n                                                "));
		Label obj2 = __BuildControllblSMTPServer();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		TextBox obj3 = __BuildControltxtSMTPServer();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj4 = __BuildControllblSMTPAccount();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		TextBox obj5 = __BuildControltxtSMTPAccount();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj6 = __BuildControllblSMTPPassword();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		TextBox obj7 = __BuildControltxtSMTPPassword();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj8 = __BuildControllblSMTPProt();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		TextBox obj9 = __BuildControltxtSMTPProt();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj10 = __BuildControllblSendMail();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		TextBox obj11 = __BuildControltxtSendMail();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj12 = __BuildControllblSSLSMTPEnable();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		DropDownList obj13 = __BuildControlddlSSLSMTPEnable();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                "));
		Label obj14 = __BuildControllblSMTPEnable();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		DropDownList obj15 = __BuildControlddlEnable();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td class=\"style9\">\r\n                                                &nbsp;\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		Label obj16 = __BuildControllblSMTP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                 "));
		Button obj17 = __BuildControlbtnSMTP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                               &nbsp;\r\n                                            </td>\r\n                                        </tr>\r\n                                    </table>\r\n                                    <br />\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView5()
	{
		View view = (View5 = new View());
		view.ID = "View5";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj = __BuildControlPanel10();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj2 = __BuildControlPanel9();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtLangU()
	{
		LinkButton linkButton = (langLbtLangU = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtLangU";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View3";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMTPU()
	{
		LinkButton linkButton = (langLbtSMTPU = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMTPU";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View5";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblUR()
	{
		Label label = (langLblUR = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblUR";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtCLEARU()
	{
		LinkButton linkButton = (langLbtCLEARU = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtCLEARU";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View7";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel11()
	{
		Panel panel = (Panel11 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel11";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj = __BuildControllangLbtLangU();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj2 = __BuildControllangLbtSMTPU();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Label obj3 = __BuildControllangLblUR();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj4 = __BuildControllangLbtCLEARU();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblUpd0()
	{
		Label label = (langLblUpd0 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblUpd0";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Width = new Unit(140.0, UnitType.Pixel);
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control19()
	{
		return new ListItem
		{
			Text = "1"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control20()
	{
		return new ListItem
		{
			Text = "2"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control21()
	{
		return new ListItem
		{
			Text = "3"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control22()
	{
		return new ListItem
		{
			Text = "5"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control23()
	{
		return new ListItem
		{
			Text = "10"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control24()
	{
		return new ListItem
		{
			Text = "15"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control25()
	{
		return new ListItem
		{
			Text = "20"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control26()
	{
		return new ListItem
		{
			Text = "30"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control27()
	{
		return new ListItem
		{
			Text = "60"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control28()
	{
		return new ListItem
		{
			Text = "120"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control29()
	{
		return new ListItem
		{
			Text = "180"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control30()
	{
		return new ListItem
		{
			Text = "240"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control31()
	{
		return new ListItem
		{
			Text = "300"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control32()
	{
		return new ListItem
		{
			Text = "360"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control33()
	{
		return new ListItem
		{
			Text = "420"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control34()
	{
		return new ListItem
		{
			Text = "480"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control35()
	{
		return new ListItem
		{
			Text = "540"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control36()
	{
		return new ListItem
		{
			Text = "600"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control18(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control19();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control20();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control21();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control22();
		__ctrl.Add(item4);
		ListItem item5 = __BuildControl__control23();
		__ctrl.Add(item5);
		ListItem item6 = __BuildControl__control24();
		__ctrl.Add(item6);
		ListItem item7 = __BuildControl__control25();
		__ctrl.Add(item7);
		ListItem item8 = __BuildControl__control26();
		__ctrl.Add(item8);
		ListItem item9 = __BuildControl__control27();
		__ctrl.Add(item9);
		ListItem item10 = __BuildControl__control28();
		__ctrl.Add(item10);
		ListItem item11 = __BuildControl__control29();
		__ctrl.Add(item11);
		ListItem item12 = __BuildControl__control30();
		__ctrl.Add(item12);
		ListItem item13 = __BuildControl__control31();
		__ctrl.Add(item13);
		ListItem item14 = __BuildControl__control32();
		__ctrl.Add(item14);
		ListItem item15 = __BuildControl__control33();
		__ctrl.Add(item15);
		ListItem item16 = __BuildControl__control34();
		__ctrl.Add(item16);
		ListItem item17 = __BuildControl__control35();
		__ctrl.Add(item17);
		ListItem item18 = __BuildControl__control36();
		__ctrl.Add(item18);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlU()
	{
		DropDownList dropDownList = (ddlU = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlU";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control18(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblUpd1()
	{
		Label label = (langLblUpd1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblUpd1";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblUpd2()
	{
		Label label = (langLblUpd2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblUpd2";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnUpd()
	{
		Button button = (btnUpd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnUpd";
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.Text = "設置";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.Click += base.btnUpd_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSav0()
	{
		Label label = (langLblSav0 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSav0";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Width = new Unit(140.0, UnitType.Pixel);
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control38()
	{
		return new ListItem
		{
			Value = "60",
			Text = "1"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control39()
	{
		return new ListItem
		{
			Value = "120",
			Text = "2"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control40()
	{
		return new ListItem
		{
			Value = "180",
			Text = "3"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control41()
	{
		return new ListItem
		{
			Value = "240",
			Text = "4"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control42()
	{
		return new ListItem
		{
			Value = "300",
			Text = "5"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control43()
	{
		return new ListItem
		{
			Value = "600",
			Text = "10"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control44()
	{
		return new ListItem
		{
			Value = "900",
			Text = "15"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control45()
	{
		return new ListItem
		{
			Value = "1200",
			Text = "20"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control46()
	{
		return new ListItem
		{
			Value = "1800",
			Text = "30"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control47()
	{
		return new ListItem
		{
			Value = "3600",
			Text = "60"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control37(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control38();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control39();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control40();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control41();
		__ctrl.Add(item4);
		ListItem item5 = __BuildControl__control42();
		__ctrl.Add(item5);
		ListItem item6 = __BuildControl__control43();
		__ctrl.Add(item6);
		ListItem item7 = __BuildControl__control44();
		__ctrl.Add(item7);
		ListItem item8 = __BuildControl__control45();
		__ctrl.Add(item8);
		ListItem item9 = __BuildControl__control46();
		__ctrl.Add(item9);
		ListItem item10 = __BuildControl__control47();
		__ctrl.Add(item10);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlS()
	{
		DropDownList dropDownList = (ddlS = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlS";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control37(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSav1()
	{
		Label label = (langLblSav1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSav1";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSav2()
	{
		Label label = (langLblSav2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSav2";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSav()
	{
		Button button = (btnSav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSav";
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.Click += base.btnSav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblRateMessage()
	{
		Label label = (lblRateMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblRateMessage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel12()
	{
		Panel panel = (Panel12 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel12";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    <table style=\"width: 100%;\">\r\n                                        <tr style=\"width: 700px\">\r\n                                            <td class=\"style31\">\r\n                                                "));
		Label obj = __BuildControllangLblUpd0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td class=\"style32\">\r\n                                                "));
		DropDownList obj2 = __BuildControlddlU();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControllangLblUpd1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td class=\"style30\">\r\n                                                "));
		Label obj4 = __BuildControllangLblUpd2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		Button obj5 = __BuildControlbtnUpd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr style=\"width: 700px\">\r\n                                            <td class=\"style31\">\r\n                                                "));
		Label obj6 = __BuildControllangLblSav0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td class=\"style32\">\r\n                                                "));
		DropDownList obj7 = __BuildControlddlS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj8 = __BuildControllangLblSav1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td class=\"style30\">\r\n                                                "));
		Label obj9 = __BuildControllangLblSav2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		Button obj10 = __BuildControlbtnSav();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr style=\"width: 700px\">\r\n                                            <td class=\"style31\">\r\n                                                &nbsp;\r\n                                            </td>\r\n                                            <td class=\"style32\">\r\n                                                &nbsp;\r\n                                            </td>\r\n                                            <td class=\"style30\">\r\n                                                &nbsp;\r\n                                            </td>\r\n                                            <td>\r\n                                                "));
		Label obj11 = __BuildControllblRateMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                        </tr>\r\n                                    </table>\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView6()
	{
		View view = (View6 = new View());
		view.ID = "View6";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj = __BuildControlPanel11();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj2 = __BuildControlPanel12();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                <br />\r\n                            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtLangC()
	{
		LinkButton linkButton = (langLbtLangC = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtLangC";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View3";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMTPC()
	{
		LinkButton linkButton = (langLbtSMTPC = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMTPC";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View5";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtURC()
	{
		LinkButton linkButton = (langLbtURC = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtURC";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View6";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblCLEAR()
	{
		Label label = (langLblCLEAR = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblCLEAR";
		label.CssClass = "TabItemActive";
		((IAttributeAccessor)label).SetAttribute("ont-Names", "微軟正黑體");
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                      "));
		LinkButton obj = __BuildControllangLbtLangC();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj2 = __BuildControllangLbtSMTPC();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		LinkButton obj3 = __BuildControllangLbtURC();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Label obj4 = __BuildControllangLblCLEAR();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblExecute()
	{
		Label label = (lblExecute = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblExecute";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control49()
	{
		return new ListItem();
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control50()
	{
		return new ListItem
		{
			Text = "Y"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control51()
	{
		return new ListItem
		{
			Text = "N"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control48(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control49();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control50();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control51();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlselClear()
	{
		DropDownList dropDownList = (selClear = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "selClear";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		dropDownList.AutoPostBack = true;
		__BuildControl__control48(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.selClear_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblClear()
	{
		Label label = (lblClear = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblClear";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlselYear()
	{
		DropDownList dropDownList = (selYear = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "selYear";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		dropDownList.Visible = false;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblYear0()
	{
		Label label = (lblYear0 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblYear0";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control53()
	{
		return new ListItem
		{
			Text = "0"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control54()
	{
		return new ListItem
		{
			Text = "1"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control55()
	{
		return new ListItem
		{
			Text = "2"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control56()
	{
		return new ListItem
		{
			Text = "3"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control57()
	{
		return new ListItem
		{
			Text = "4"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control58()
	{
		return new ListItem
		{
			Text = "5"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control59()
	{
		return new ListItem
		{
			Text = "6"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control60()
	{
		return new ListItem
		{
			Text = "7"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control61()
	{
		return new ListItem
		{
			Text = "8"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control62()
	{
		return new ListItem
		{
			Text = "9"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control63()
	{
		return new ListItem
		{
			Text = "10"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control64()
	{
		return new ListItem
		{
			Text = "11"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control52(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control53();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control54();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control55();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control56();
		__ctrl.Add(item4);
		ListItem item5 = __BuildControl__control57();
		__ctrl.Add(item5);
		ListItem item6 = __BuildControl__control58();
		__ctrl.Add(item6);
		ListItem item7 = __BuildControl__control59();
		__ctrl.Add(item7);
		ListItem item8 = __BuildControl__control60();
		__ctrl.Add(item8);
		ListItem item9 = __BuildControl__control61();
		__ctrl.Add(item9);
		ListItem item10 = __BuildControl__control62();
		__ctrl.Add(item10);
		ListItem item11 = __BuildControl__control63();
		__ctrl.Add(item11);
		ListItem item12 = __BuildControl__control64();
		__ctrl.Add(item12);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlselMonth()
	{
		DropDownList dropDownList = (selMonth = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "selMonth";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		dropDownList.Visible = false;
		__BuildControl__control52(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMonth0()
	{
		Label label = (lblMonth0 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMonth0";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSure()
	{
		Button button = (btnSure = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSure";
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.OnClientClick = "return CheckSureButton();";
		button.Click += base.btnSure_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtMin()
	{
		TextBox textBox = (txtMin = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtMin";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		textBox.MaxLength = 5;
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtHour()
	{
		TextBox textBox = (txtHour = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtHour";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		textBox.MaxLength = 5;
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDay()
	{
		TextBox textBox = (txtDay = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDay";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		textBox.MaxLength = 5;
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtMonth()
	{
		TextBox textBox = (txtMonth = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtMonth";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		textBox.MaxLength = 5;
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtYear()
	{
		TextBox textBox = (txtYear = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtYear";
		textBox.Font.Names = new string[1] { "微軟正黑體" };
		textBox.MaxLength = 5;
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel2()
	{
		Panel panel = (Panel2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel2";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    <table style=\"width: 100%;\">\r\n                                        <tr>\r\n                                            <td>"));
		Label obj = __BuildControllblExecute();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td> "));
		DropDownList obj2 = __BuildControlselClear();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td></td>\r\n                                            <td>"));
		Label obj3 = __BuildControllblClear();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td>"));
		DropDownList obj4 = __BuildControlselYear();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj5 = __BuildControllblYear0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td><td>\r\n                                                "));
		DropDownList obj6 = __BuildControlselMonth();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj7 = __BuildControllblMonth0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            </td>\r\n                                            <td></td><td></td><td>"));
		Button obj8 = __BuildControlbtnSure();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td></td><td></td><td><span id=\"lblMin\"></span></td><td>"));
		TextBox obj9 = __BuildControltxtMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td></td><td></td><td></td><td></td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td></td><td></td><td><span id=\"lblHour\"></span></td><td>"));
		TextBox obj10 = __BuildControltxtHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td></td><td></td><td></td><td></td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td></td><td></td><td><span id=\"lblDay\"></span></td><td>"));
		TextBox obj11 = __BuildControltxtDay();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td></td><td></td><td></td><td></td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td></td><td></td><td><span id=\"lblMonth\"></span></td><td>"));
		TextBox obj12 = __BuildControltxtMonth();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td></td><td></td><td></td><td></td>\r\n                                        </tr>\r\n                                        <tr>\r\n                                            <td></td><td></td><td><span id=\"lblYear\"></span></td><td>"));
		TextBox obj13 = __BuildControltxtYear();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td></td><td></td><td></td><td></td>\r\n                                        </tr>\r\n                                    </table>\r\n                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView7()
	{
		View view = (View7 = new View());
		view.ID = "View7";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Panel obj2 = __BuildControlPanel2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlMultiView1()
	{
		MultiView multiView = (MultiView1 = new MultiView());
		multiView.ID = "MultiView1";
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            <div>\r\n                <table style=\"width: 100%;\" cellspacing=\"0px\">\r\n                    <tr>\r\n                        <td class=\"style33\">\r\n                            "));
		View obj = __BuildControlView3();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		View obj2 = __BuildControlView5();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj2);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		View obj3 = __BuildControlView6();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj3);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		View obj4 = __BuildControlView7();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj4);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n\r\n        </td> </tr>\r\n        <tr>\r\n            <td>\r\n                &nbsp;\r\n            </td>\r\n        </tr>\r\n        </table> &nbsp;</div>\r\n        "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidFieldSuccess()
	{
		HiddenField hiddenField = (hidFieldSuccess = new HiddenField());
		hiddenField.ID = "hidFieldSuccess";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidYear()
	{
		HiddenField hiddenField = (hidYear = new HiddenField());
		hiddenField.ID = "hidYear";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidExecute()
	{
		HiddenField hiddenField = (hidExecute = new HiddenField());
		hiddenField.ID = "hidExecute";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidEmail()
	{
		HiddenField hiddenField = (hidEmail = new HiddenField());
		hiddenField.ID = "hidEmail";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidAccount()
	{
		HiddenField hiddenField = (hidAccount = new HiddenField());
		hiddenField.ID = "hidAccount";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidPassword()
	{
		HiddenField hiddenField = (hidPassword = new HiddenField());
		hiddenField.ID = "hidPassword";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidPort()
	{
		HiddenField hiddenField = (hidPort = new HiddenField());
		hiddenField.ID = "hidPort";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidServer()
	{
		HiddenField hiddenField = (hidServer = new HiddenField());
		hiddenField.ID = "hidServer";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidFieldFail()
	{
		HiddenField hiddenField = (hidFieldFail = new HiddenField());
		hiddenField.ID = "hidFieldFail";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidClearAll()
	{
		HiddenField hiddenField = (hidClearAll = new HiddenField());
		hiddenField.ID = "hidClearAll";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlerrMsgClear1()
	{
		HiddenField hiddenField = (errMsgClear1 = new HiddenField());
		hiddenField.ID = "errMsgClear1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlerrMsgClear2()
	{
		HiddenField hiddenField = (errMsgClear2 = new HiddenField());
		hiddenField.ID = "errMsgClear2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlerrMsgClear3()
	{
		HiddenField hiddenField = (errMsgClear3 = new HiddenField());
		hiddenField.ID = "errMsgClear3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidClearDisabled()
	{
		HiddenField hiddenField = (hidClearDisabled = new HiddenField());
		hiddenField.ID = "hidClearDisabled";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidCheckTime()
	{
		HiddenField hiddenField = (hidCheckTime = new HiddenField());
		hiddenField.ID = "hidCheckTime";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HtmlInputHidden obj = __BuildControlpl();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		ToolkitScriptManager obj2 = __BuildControlToolkitScriptManager1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		System.Web.UI.WebControls.Image obj3 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        &nbsp;"));
		Label obj4 = __BuildControllangLblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		MultiView obj5 = __BuildControlMultiView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj6 = __BuildControlhidFieldSuccess();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj7 = __BuildControlhidYear();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj8 = __BuildControlhidExecute();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj9 = __BuildControlhidEmail();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("    \r\n        "));
		HiddenField obj10 = __BuildControlhidAccount();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj11 = __BuildControlhidPassword();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj12 = __BuildControlhidPort();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj13 = __BuildControlhidServer();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj14 = __BuildControlhidFieldFail();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj15 = __BuildControlhidClearAll();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj16 = __BuildControlerrMsgClear1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj16);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj17 = __BuildControlerrMsgClear2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj17);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj18 = __BuildControlerrMsgClear3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj18);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj19 = __BuildControlhidClearDisabled();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj19);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj20 = __BuildControlhidCheckTime();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj20);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj21 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj21);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(pcmanage_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"maincontainer\">\r\n        "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl(" </div>\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            if ($('#hidClearDisabled').val() === '1') {\r\n                $('#lblMin').hide();\r\n                $('#lblHour').hide();\r\n                $('#lblDay').hide();\r\n                $('#lblMonth').hide();\r\n                $('#lblYear').hide();\r\n            } else {\r\n                $('#lblMin').show();\r\n                $('#lblHour').show();\r\n                $('#lblDay').show();\r\n                $('#lblMonth').show();\r\n                $('#lblYear').show();\r\n            }\r\n        });\r\n    </script>\r\n</body>\r\n</html>\r\n"));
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
		return -191776967;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
