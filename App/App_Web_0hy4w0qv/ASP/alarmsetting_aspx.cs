using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class alarmsetting_aspx : AlarmSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public alarmsetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/AlarmSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AlarmSetting.aspx", "~/AlarmSetting.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/syssetting" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/syssetting" }));
		__w.Write("\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            var vObj = GetPriv(location.pathname);\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                if (document.getElementById('btnEmail') != null)\r\n                    document.getElementById('btnEmail').style.display = '';\r\n                if (document.getElementById('btnSMS') != null)\r\n                    document.getElementById('btnSMS').style.display = '';\r\n                if (document.getElementById('btnSMSYL') != null)\r\n                    document.getElementById('btnSMSYL').style.display = '';\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n                if (document.getElementById('btnEmail') != null)\r\n                    document.getElementById('btnEmail').style.display = 'none';\r\n                if (document.getElementById('btnSMS') != null)\r\n                    document.getElementById('btnSMS').style.display = 'none';\r\n                if (document.getElementById('btnSMSYL') != null)\r\n                    document.getElementById('btnSMSYL').style.display = 'none';\r\n            } else { //不允許\r\n                location.replace('Mainpage.aspx');\r\n            }\r\n        });\r\n    </script>\r\n");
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
	private Label __BuildControllangLblMail()
	{
		Label label = (langLblMail = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblMail";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMS()
	{
		LinkButton linkButton = (langLbtSMS = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMS";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View2";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMSYL()
	{
		LinkButton linkButton = (langLbtSMSYL = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMSYL";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View3";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMSGSM1()
	{
		LinkButton linkButton = (langLbtSMSGSM1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMSGSM1";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "ViewGTM";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Label obj = __BuildControllangLblMail();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        <!--"));
		LinkButton obj2 = __BuildControllangLbtSMS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                       <!-- "));
		LinkButton obj3 = __BuildControllangLbtSMSYL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                        "));
		LinkButton obj4 = __BuildControllangLbtSMSGSM1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblEmailRTimes()
	{
		Label label = (langLblEmailRTimes = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblEmailRTimes";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtEmailRTimes()
	{
		TextBox textBox = (txtEmailRTimes = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtEmailRTimes";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator1()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator1 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator1";
		regularExpressionValidator.ControlToValidate = "txtEmailRTimes";
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = "^([1-9][\\d]*)|(0)$";
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblEmailRMins()
	{
		Label label = (langLblEmailRMins = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblEmailRMins";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtEmailRMins()
	{
		TextBox textBox = (txtEmailRMins = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtEmailRMins";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator2()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator2 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator2";
		regularExpressionValidator.ControlToValidate = "txtEmailRMins";
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = "^([1-9][\\d]*)|(0)$";
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblAlarmReport()
	{
		Label label = (langLblAlarmReport = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblAlarmReport";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control5()
	{
		return new ListItem
		{
			Value = "1",
			Text = "Y"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control6()
	{
		return new ListItem
		{
			Value = "0",
			Text = "N"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control4(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control5();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control6();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlAlarmReport()
	{
		DropDownList dropDownList = (ddlAlarmReport = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlAlarmReport";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control4(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblEmailMessage()
	{
		Label label = (lblEmailMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblEmailMessage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnEmail()
	{
		Button button = (btnEmail = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnEmail";
		button.Font.Names = new string[1] { "微軟正黑體" };
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.CssClass = "langbtnEmail";
		button.Click += base.btnEmail_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel2()
	{
		Panel panel = (Panel2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel2";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        <table style=\"width: 100%;\">\r\n                            <tr>\r\n                                <td class=\"style1\">\r\n                                    "));
		Label obj = __BuildControllangLblEmailRTimes();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj2 = __BuildControltxtEmailRTimes();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		RegularExpressionValidator obj3 = __BuildControlRegularExpressionValidator1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style1\">\r\n                                    "));
		Label obj4 = __BuildControllangLblEmailRMins();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj5 = __BuildControltxtEmailRMins();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		RegularExpressionValidator obj6 = __BuildControlRegularExpressionValidator2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style1\">\r\n                                    "));
		Label obj7 = __BuildControllangLblAlarmReport();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		DropDownList obj8 = __BuildControlddlAlarmReport();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style1\">\r\n                                    "));
		Label obj9 = __BuildControllblEmailMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		Button obj10 = __BuildControlbtnEmail();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView1()
	{
		View view = (View1 = new View());
		view.ID = "View1";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Panel obj2 = __BuildControlPanel2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtMailS()
	{
		LinkButton linkButton = (langLbtMailS = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtMailS";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View1";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMSS()
	{
		LinkButton linkButton = (langLbtSMSS = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMSS";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View3";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMS()
	{
		Label label = (langLblSMS = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMS";
		label.Text = "簡訊設定";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel3()
	{
		Panel panel = (Panel3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel3";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		LinkButton obj = __BuildControllangLbtMailS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		LinkButton obj2 = __BuildControllangLbtSMSS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Label obj3 = __BuildControllangLblSMS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSRTimes()
	{
		Label label = (langLblSMSRTimes = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSRTimes";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMSRTimes()
	{
		TextBox textBox = (txtSMSRTimes = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMSRTimes";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator3()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator3 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator3";
		regularExpressionValidator.ControlToValidate = "txtSMSRTimes";
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = "^([1-9][\\d]*)|(0)$";
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSRMins()
	{
		Label label = (langLblSMSRMins = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSRMins";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMSRMins()
	{
		TextBox textBox = (txtSMSRMins = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMSRMins";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator4()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator4 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator4";
		regularExpressionValidator.ControlToValidate = "txtSMSRMins";
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = "^([1-9][\\d]*)|(0)$";
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSMSMessage()
	{
		Label label = (lblSMSMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSMSMessage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSMS()
	{
		Button button = (btnSMS = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSMS";
		button.Font.Names = new string[1] { "微軟正黑體" };
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.Click += base.btnSMS_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel4()
	{
		Panel panel = (Panel4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel4";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        <table style=\"width: 100%;\">\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj = __BuildControllangLblSMSRTimes();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj2 = __BuildControltxtSMSRTimes();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		RegularExpressionValidator obj3 = __BuildControlRegularExpressionValidator3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj4 = __BuildControllangLblSMSRMins();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj5 = __BuildControltxtSMSRMins();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		RegularExpressionValidator obj6 = __BuildControlRegularExpressionValidator4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj7 = __BuildControllblSMSMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		Button obj8 = __BuildControlbtnSMS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView2()
	{
		View view = (View2 = new View());
		view.ID = "View2";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Panel obj = __BuildControlPanel3();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Panel obj2 = __BuildControlPanel4();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtMailY()
	{
		LinkButton linkButton = (langLbtMailY = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtMailY";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View1";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMSY()
	{
		LinkButton linkButton = (langLbtSMSY = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMSY";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View2";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSYL()
	{
		Label label = (langLblSMSYL = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSYL";
		label.Text = "簡訊設定";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMSGSM2()
	{
		LinkButton linkButton = (langLbtSMSGSM2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMSGSM2";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "ViewGTM";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel5()
	{
		Panel panel = (Panel5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel5";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		LinkButton obj = __BuildControllangLbtMailY();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            <!--"));
		LinkButton obj2 = __BuildControllangLbtSMSY();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                        "));
		Label obj3 = __BuildControllangLblSMSYL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		LinkButton obj4 = __BuildControllangLbtSMSGSM2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSservIP()
	{
		Label label = (langLblSMSservIP = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSservIP";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMSservIP()
	{
		TextBox textBox = (txtSMSservIP = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMSservIP";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSservPort()
	{
		Label label = (langLblSMSservPort = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSservPort";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMSservPort()
	{
		TextBox textBox = (txtSMSservPort = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMSservPort";
		return textBox;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator5()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator5 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator5";
		regularExpressionValidator.ControlToValidate = "txtSMSservPort";
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = "^([1-9][\\d]*)|(0)$";
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSTunnel()
	{
		Label label = (langLblSMSTunnel = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSTunnel";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSMSTunnel()
	{
		TextBox textBox = (txtSMSTunnel = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSMSTunnel";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel4()
	{
		Label label = (Label4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label4";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSMSYL()
	{
		Button button = (btnSMSYL = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSMSYL";
		button.Font.Names = new string[1] { "微軟正黑體" };
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.Click += base.btnSMSYL_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel6()
	{
		Panel panel = (Panel6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel6";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        <table style=\"width: 100%;\">\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj = __BuildControllangLblSMSservIP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj2 = __BuildControltxtSMSservIP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj3 = __BuildControllangLblSMSservPort();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj4 = __BuildControltxtSMSservPort();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		RegularExpressionValidator obj5 = __BuildControlRegularExpressionValidator5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj6 = __BuildControllangLblSMSTunnel();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj7 = __BuildControltxtSMSTunnel();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj8 = __BuildControlLabel4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		Button obj9 = __BuildControlbtnSMSYL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView3()
	{
		View view = (View3 = new View());
		view.ID = "View3";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl(" <!-- 裕隆 -->\r\n                    "));
		Panel obj = __BuildControlPanel5();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Panel obj2 = __BuildControlPanel6();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtMailG()
	{
		LinkButton linkButton = (langLbtMailG = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtMailG";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View1";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllangLbtSMSG()
	{
		LinkButton linkButton = (langLbtSMSG = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "langLbtSMSG";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View3";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSMSGSM()
	{
		Label label = (langLblSMSGSM = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSMSGSM";
		label.Text = "簡訊機設定";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel7()
	{
		Panel panel = (Panel7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel7";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		LinkButton obj = __BuildControllangLbtMailG();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                     <!--   "));
		LinkButton obj2 = __BuildControllangLbtSMSG();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                        "));
		Label obj3 = __BuildControllangLblSMSGSM();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLbGSMEnable()
	{
		Label label = (langLbGSMEnable = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLbGSMEnable";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control8()
	{
		return new ListItem
		{
			Text = "N"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control9()
	{
		return new ListItem
		{
			Text = "Y"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control7(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control8();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control9();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlGSMEnable()
	{
		DropDownList dropDownList = (ddlGSMEnable = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlGSMEnable";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control7(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLbComPort()
	{
		Label label = (langLbComPort = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLbComPort";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddComPort()
	{
		DropDownList dropDownList = (ddComPort = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddComPort";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLbSIMPin()
	{
		Label label = (langLbSIMPin = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLbSIMPin";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSIMPin()
	{
		TextBox textBox = (txtSIMPin = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSIMPin";
		((IAttributeAccessor)textBox).SetAttribute("MinLength", "4");
		textBox.MaxLength = 8;
		return textBox;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlregexSIMPassword()
	{
		RegularExpressionValidator regularExpressionValidator = (regexSIMPassword = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "regexSIMPassword";
		regularExpressionValidator.ControlToValidate = "txtSIMPin";
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = "^([0-9][\\d]*)$";
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblGSMMessage()
	{
		Label label = (lblGSMMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblGSMMessage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSMSGSM()
	{
		Button button = (btnSMSGSM = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSMSGSM";
		button.Font.Names = new string[1] { "微軟正黑體" };
		((IAttributeAccessor)button).SetAttribute("Style", "margin-left: 49px");
		button.Click += base.btnSMSGSM_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel8()
	{
		Panel panel = (Panel8 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel8";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        <table style=\"width: 100%;\">\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj = __BuildControllangLbGSMEnable();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		DropDownList obj2 = __BuildControlddlGSMEnable();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj3 = __BuildControllangLbComPort();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		DropDownList obj4 = __BuildControlddComPort();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj5 = __BuildControllangLbSIMPin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		TextBox obj6 = __BuildControltxtSIMPin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		RegularExpressionValidator obj7 = __BuildControlregexSIMPassword();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td class=\"style2\">\r\n                                    "));
		Label obj8 = __BuildControllblGSMMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    "));
		Button obj9 = __BuildControlbtnSMSGSM();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td>\r\n                                    &nbsp;\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlViewGTM()
	{
		View view = (ViewGTM = new View());
		view.ID = "ViewGTM";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl(" <!-- 簡訊機設定 -->\r\n                    "));
		Panel obj = __BuildControlPanel7();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Panel obj2 = __BuildControlPanel8();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlMultiView1()
	{
		MultiView multiView = (MultiView1 = new MultiView());
		multiView.ID = "MultiView1";
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		View obj = __BuildControlView1();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		View obj2 = __BuildControlView2();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj2);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		View obj3 = __BuildControlView3();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj3);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		View obj4 = __BuildControlViewGTM();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj4);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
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
	private HiddenField __BuildControlhidFieldFail()
	{
		HiddenField hiddenField = (hidFieldFail = new HiddenField());
		hiddenField.ID = "hidFieldFail";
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        <div>\r\n            "));
		System.Web.UI.WebControls.Image obj2 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n            "));
		Label obj3 = __BuildControllangLblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		MultiView obj4 = __BuildControlMultiView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        </div>\r\n            "));
		HiddenField obj5 = __BuildControlhidFieldSuccess();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		HiddenField obj6 = __BuildControlhidFieldFail();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(alarmsetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"maincontainer\">\r\n        "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n</body>\r\n</html>\r\n"));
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
		return -1784243961;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
