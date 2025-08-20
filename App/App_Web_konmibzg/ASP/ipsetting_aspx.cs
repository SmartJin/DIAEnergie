using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class ipsetting_aspx : IPSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public ipsetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/IPSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/IPSetting.aspx", "~/IPSetting.aspx.cs" });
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
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlMeta obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__RenderHead1);
		return htmlHead;
	}

	private void __RenderHead1(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/ipsetting" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/ipsetting" }));
		__w.Write("\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            \r\n            var vObj = GetPriv(location.pathname.split(/(\\\\|\\/)/g).pop());\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                if (document.getElementById('btnPxy') != null)\r\n                    document.getElementById('btnPxy').style.display = '';\r\n                if (document.getElementById('btnPxyTest') != null)\r\n                    document.getElementById('btnPxyTest').style.display = '';\r\n                if (document.getElementById('btnModBus') != null)\r\n                    document.getElementById('btnModBus').style.display = '';\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n                if (document.getElementById('btnPxy') != null)\r\n                    document.getElementById('btnPxy').style.display = 'none';\r\n                if (document.getElementById('btnPxyTest') != null)\r\n                    document.getElementById('btnPxyTest').style.display = 'none';\r\n                if (document.getElementById('btnModBus') != null)\r\n                    document.getElementById('btnModBus').style.display = 'none';\r\n            } else { //不允許\r\n                location.replace('Mainpage.aspx');\r\n            }\r\n        });\r\n    </script>\r\n     <style type=\"text/css\">\r\n         .style1\r\n         {\r\n             width: 406px;\r\n         }\r\n         .style2\r\n         {\r\n             width: 197px;\r\n         }\r\n     </style>\r\n");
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
	private Label __BuildControllblTitle()
	{
		Label label = (lblTitle = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTitle";
		label.Font.Bold = true;
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Font.Size = FontUnit.Large;
		label.ForeColor = Color.FromArgb(51, 102, 153);
		label.CssClass = "langLblTitle";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblNet1()
	{
		Label label = (lblNet1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblNet1";
		label.CssClass = "TabItemActive langLblNet";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtProxy1()
	{
		LinkButton linkButton = (lbtProxy1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtProxy1";
		linkButton.CommandArgument = "View2";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langBtnProxy";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Click += base.View_Click;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtModbus1()
	{
		LinkButton linkButton = (lbtModbus1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtModbus1";
		linkButton.CommandArgument = "View3";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langBtnModBus";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Click += base.View_Click;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                   "));
		Label obj = __BuildControllblNet1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                   "));
		LinkButton obj2 = __BuildControllbtProxy1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                   "));
		LinkButton obj3 = __BuildControllbtModbus1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblEcard()
	{
		Label label = (lblEcard = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblEcard";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblEcard";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNetCard()
	{
		DropDownList dropDownList = (ddlNetCard = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNetCard";
		dropDownList.AutoPostBack = true;
		dropDownList.DataTextField = "cbText";
		dropDownList.DataValueField = "cbValue";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		dropDownList.SelectedIndexChanged += base.ddlNetCard_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control5()
	{
		return new ListItem
		{
			Value = "1",
			Text = "<span class='langSpanDhcp'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control6()
	{
		return new ListItem
		{
			Value = "2",
			Text = "<span class='langSpanMan'></span>"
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
	private RadioButtonList __BuildControlrblIP()
	{
		RadioButtonList radioButtonList = (rblIP = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblIP";
		radioButtonList.Font.Names = new string[1] { "微軟正黑體" };
		radioButtonList.AutoPostBack = true;
		__BuildControl__control4(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblIP_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblIpAdd()
	{
		Label label = (lblIpAdd = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblIpAdd";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblIpAdd";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtIP()
	{
		TextBox textBox = (txtIP = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtIP";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMask()
	{
		Label label = (lblMask = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMask";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblMask";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtMask()
	{
		TextBox textBox = (txtMask = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtMask";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblGw()
	{
		Label label = (lblGw = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblGw";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblGw";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtGate()
	{
		TextBox textBox = (txtGate = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtGate";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblDns1()
	{
		Label label = (lblDns1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblDns1";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblDns1";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDNS1()
	{
		TextBox textBox = (txtDNS1 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDNS1";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblDns2()
	{
		Label label = (lblDns2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblDns2";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblDns2";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDNS2()
	{
		TextBox textBox = (txtDNS2 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDNS2";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnNetCard()
	{
		Button button = (btnNetCard = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnNetCard";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.CssClass = "langBtnSet";
		button.Click += base.btnNetCard_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblNet()
	{
		Label label = (lblNet = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblNet";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblNet";
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel2()
	{
		Panel panel = (Panel2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel2";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <table style=\"width: 100%;\">\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj = __BuildControllblEcard();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;\r\n                                "));
		DropDownList obj2 = __BuildControlddlNetCard();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                &nbsp;\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;\r\n                                "));
		RadioButtonList obj3 = __BuildControlrblIP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj4 = __BuildControllblIpAdd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj5 = __BuildControltxtIP();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj6 = __BuildControllblMask();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj7 = __BuildControltxtMask();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj8 = __BuildControllblGw();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj9 = __BuildControltxtGate();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj10 = __BuildControllblDns1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj11 = __BuildControltxtDNS1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj12 = __BuildControllblDns2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj13 = __BuildControltxtDNS2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                "));
		Button obj14 = __BuildControlbtnNetCard();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj15 = __BuildControllblNet();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                    </table>\r\n\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView1()
	{
		View view = (View1 = new View());
		view.ID = "View1";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlPanel2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                <br />\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtNet2()
	{
		LinkButton linkButton = (lbtNet2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtNet2";
		linkButton.CommandArgument = "View1";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langBtnNet";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Visible = false;
		linkButton.Click += base.View_Click;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPxy2()
	{
		Label label = (lblPxy2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPxy2";
		label.CssClass = "TabItemActive langLblProxy";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtModbus2()
	{
		LinkButton linkButton = (lbtModbus2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtModbus2";
		linkButton.CommandArgument = "View3";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langLblModbus";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Click += base.View_Click;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel3()
	{
		Panel panel = (Panel3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel3";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj = __BuildControllbtNet2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj2 = __BuildControllblPxy2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj3 = __BuildControllbtModbus2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblEnabled()
	{
		Label label = (lblEnabled = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblEnabled";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblEnabled";
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control8()
	{
		return new ListItem
		{
			Value = "1",
			Text = "<span class='langSpanYes'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control9()
	{
		return new ListItem
		{
			Value = "0",
			Selected = true,
			Text = "<span class='langSpanNo'></span>"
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
	private RadioButtonList __BuildControlrdbStart()
	{
		RadioButtonList radioButtonList = (rdbStart = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rdbStart";
		radioButtonList.Font.Names = new string[1] { "微軟正黑體" };
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control7(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rdbStart_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPxyIp()
	{
		Label label = (lblPxyIp = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPxyIp";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblIp";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPxyServer()
	{
		TextBox textBox = (txtPxyServer = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPxyServer";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPn()
	{
		Label label = (lblPn = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPn";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblPn";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPxyPort()
	{
		TextBox textBox = (txtPxyPort = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPxyPort";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblAccount()
	{
		Label label = (lblAccount = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblAccount";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblAccount";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPxyAccount()
	{
		TextBox textBox = (txtPxyAccount = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPxyAccount";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPw()
	{
		Label label = (lblPw = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPw";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblPw";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPxyPassword()
	{
		TextBox textBox = (txtPxyPassword = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPxyPassword";
		textBox.TextMode = TextBoxMode.Password;
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblDns()
	{
		Label label = (lblDns = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblDns";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblDns";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPxyLan()
	{
		TextBox textBox = (txtPxyLan = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPxyLan";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnPxy()
	{
		Button button = (btnPxy = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnPxy";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.CssClass = "langBtnSet";
		button.Click += base.btnPxy_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnPxyTest()
	{
		Button button = (btnPxyTest = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnPxyTest";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.CssClass = "langBtnTest";
		button.Click += base.btnPxyTest_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPxy()
	{
		Label label = (lblPxy = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPxy";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel4()
	{
		Panel panel = (Panel4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel4";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <table style=\"width: 100%;\">\r\n                        <tr>\r\n                            <td>\r\n                                "));
		Label obj = __BuildControllblEnabled();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		RadioButtonList obj2 = __BuildControlrdbStart();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                "));
		Label obj3 = __BuildControllblPxyIp();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj4 = __BuildControltxtPxyServer();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                "));
		Label obj5 = __BuildControllblPn();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj6 = __BuildControltxtPxyPort();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                "));
		Label obj7 = __BuildControllblAccount();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj8 = __BuildControltxtPxyAccount();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                "));
		Label obj9 = __BuildControllblPw();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj10 = __BuildControltxtPxyPassword();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                "));
		Label obj11 = __BuildControllblDns();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                "));
		TextBox obj12 = __BuildControltxtPxyLan();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                "));
		Button obj13 = __BuildControlbtnPxy();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Button obj14 = __BuildControlbtnPxyTest();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj15 = __BuildControllblPxy();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                            <td>\r\n                                &nbsp;</td>\r\n                        </tr>\r\n                    </table>\r\n\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView2()
	{
		View view = (View2 = new View());
		view.ID = "View2";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlPanel3();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlPanel4();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                <br />\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControlLinkButton1()
	{
		LinkButton linkButton = (LinkButton1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "LinkButton1";
		linkButton.CommandArgument = "View1";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Visible = false;
		linkButton.Click += base.View_Click;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControlLinkButton2()
	{
		LinkButton linkButton = (LinkButton2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "LinkButton2";
		linkButton.CommandArgument = "View2";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langLblProxy";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Click += base.View_Click;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel2()
	{
		Label label = (Label2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label2";
		label.CssClass = "TabItemActive langLblModbus";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel5()
	{
		Panel panel = (Panel5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel5";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj = __BuildControlLinkButton1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj2 = __BuildControlLinkButton2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj3 = __BuildControlLabel2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPortNumber()
	{
		Label label = (lblPortNumber = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPortNumber";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPort()
	{
		Label label = (lblPort = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPort";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblPort";
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control11()
	{
		return new ListItem
		{
			Value = "1",
			Text = "<span class='langSpanOn'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control12()
	{
		return new ListItem
		{
			Value = "0",
			Text = "<span class='langSpanOff'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control11();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control12();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblOnOff()
	{
		RadioButtonList radioButtonList = (rblOnOff = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblOnOff";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		radioButtonList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control10(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnModBus()
	{
		Button button = (btnModBus = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnModBus";
		button.Font.Names = new string[1] { "微軟正黑體" };
		button.CssClass = "langBtnSet";
		button.Click += base.btnModBus_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel6()
	{
		Panel panel = (Panel6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel6";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                <table style=\"width: 100%;\">\r\n                <tr>\r\n                    <td class=\"style2\">\r\n                        "));
		Label obj = __BuildControllblPortNumber();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Label obj2 = __BuildControllblPort();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    </td>\r\n                <td>  \r\n                    "));
		RadioButtonList obj3 = __BuildControlrblOnOff();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                "));
		Button obj4 = __BuildControlbtnModBus();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                </tr>\r\n                </table>\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView3()
	{
		View view = (View3 = new View());
		view.ID = "View3";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlPanel5();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlPanel6();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlMultiView1()
	{
		MultiView multiView = (MultiView1 = new MultiView());
		multiView.ID = "MultiView1";
		multiView.ActiveViewIndex = 1;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj = __BuildControlView1();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj2 = __BuildControlView2();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj2);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj3 = __BuildControlView3();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj3);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidSuccess()
	{
		HiddenField hiddenField = (hidSuccess = new HiddenField());
		hiddenField.ID = "hidSuccess";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidFailed()
	{
		HiddenField hiddenField = (hidFailed = new HiddenField());
		hiddenField.ID = "hidFailed";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidConfig()
	{
		HiddenField hiddenField = (hidConfig = new HiddenField());
		hiddenField.ID = "hidConfig";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidDataValidation_Main()
	{
		HiddenField hiddenField = (hidDataValidation_Main = new HiddenField());
		hiddenField.ID = "hidDataValidation_Main";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidDataValidation_Account()
	{
		HiddenField hiddenField = (hidDataValidation_Account = new HiddenField());
		hiddenField.ID = "hidDataValidation_Account";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidDataValidation_Password()
	{
		HiddenField hiddenField = (hidDataValidation_Password = new HiddenField());
		hiddenField.ID = "hidDataValidation_Password";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidDataValidation_Port()
	{
		HiddenField hiddenField = (hidDataValidation_Port = new HiddenField());
		hiddenField.ID = "hidDataValidation_Port";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidDataValidation_Name()
	{
		HiddenField hiddenField = (hidDataValidation_Name = new HiddenField());
		hiddenField.ID = "hidDataValidation_Name";
		return hiddenField;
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HtmlInputHidden obj = __BuildControlpl();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    <div>\r\n        "));
		System.Web.UI.WebControls.Image obj2 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n        "));
		Label obj3 = __BuildControllblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		MultiView obj4 = __BuildControlMultiView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    "));
		HiddenField obj5 = __BuildControlhidSuccess();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj6 = __BuildControlhidFailed();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj7 = __BuildControlhidConfig();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj8 = __BuildControlhidDataValidation_Main();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj9 = __BuildControlhidDataValidation_Account();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj10 = __BuildControlhidDataValidation_Password();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj11 = __BuildControlhidDataValidation_Port();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj12 = __BuildControlhidDataValidation_Name();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlhidFieldSuccess();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj14 = __BuildControlhidFieldFail();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj15 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(ipsetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n<div class=\"maincontainer\">\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</div>\r\n   \r\n</body>\r\n</html>\r\n"));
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
		return -1447320052;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
