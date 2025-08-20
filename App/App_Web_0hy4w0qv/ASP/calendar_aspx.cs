using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class calendar_aspx : Calendar, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public calendar_aspx()
	{
		base.AppRelativeVirtualPath = "~/Calendar.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/Calendar.aspx", "~/Calendar.aspx.cs" });
			__initialized = true;
		}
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
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlLink obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/calendar" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/calendar" }));
		__w.Write("\r\n     <script language=\"javascript\" type=\"text/javascript\">\r\n          var showSuccess = function () {\r\n            $('#hdsetting1').hide();\r\n        };\r\n     </script>\r\n");
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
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
	private HtmlInputHidden __BuildControluid()
	{
		HtmlInputHidden htmlInputHidden = (uid = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "uid";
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
	private Label __BuildControllbl_Cale_Name()
	{
		Label label = (lbl_Cale_Name = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_Cale_Name";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLbl_Cale_Name";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlCale_Name()
	{
		DropDownList dropDownList = (Cale_Name = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "Cale_Name";
		dropDownList.AutoPostBack = true;
		dropDownList.DataTextField = "Text";
		dropDownList.DataValueField = "Value";
		dropDownList.SelectedIndexChanged += base.Cale_Name_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtCale_Name()
	{
		TextBox textBox = (txtCale_Name = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtCale_Name";
		textBox.AutoPostBack = false;
		textBox.Visible = false;
		return textBox;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidCaleID()
	{
		HiddenField hiddenField = (hidCaleID = new HiddenField());
		hiddenField.ID = "hidCaleID";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private ImageButton __BuildControlCale_Edit()
	{
		ImageButton imageButton = (Cale_Edit = new ImageButton());
		imageButton.ApplyStyleSheetSkin(this);
		imageButton.ID = "Cale_Edit";
		imageButton.ImageUrl = "~/img/dev_edit.png";
		((IAttributeAccessor)imageButton).SetAttribute("AutoPostBack", "false");
		return imageButton;
	}

	[DebuggerNonUserCode]
	private ImageButton __BuildControlCale_Delete()
	{
		ImageButton imageButton = (Cale_Delete = new ImageButton());
		imageButton.ApplyStyleSheetSkin(this);
		imageButton.ID = "Cale_Delete";
		imageButton.ImageUrl = "~/img/dev_delete.png";
		((IAttributeAccessor)imageButton).SetAttribute("AutoPostBack", "false");
		return imageButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_Cale_Desc()
	{
		Label label = (lbl_Cale_Desc = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_Cale_Desc";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLbl_Cale_Desc";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlCale_Desc()
	{
		TextBox textBox = (Cale_Desc = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "Cale_Desc";
		textBox.AutoPostBack = false;
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_Cale_Def()
	{
		Label label = (lbl_Cale_Def = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_Cale_Def";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLbl_Cale_Def";
		return label;
	}

	[DebuggerNonUserCode]
	private CheckBox __BuildControlCale_Def()
	{
		CheckBox checkBox = (Cale_Def = new CheckBox());
		checkBox.ApplyStyleSheetSkin(this);
		checkBox.ID = "Cale_Def";
		checkBox.AutoPostBack = false;
		return checkBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbl_Cale_WO()
	{
		Label label = (lbl_Cale_WO = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbl_Cale_WO";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLbl_Cale_WO";
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control6()
	{
		ListItem listItem = new ListItem();
		listItem.Value = "2";
		listItem.Text = "";
		((IAttributeAccessor)listItem).SetAttribute("class", "langWO2");
		return listItem;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control7()
	{
		ListItem listItem = new ListItem();
		listItem.Value = "1";
		listItem.Text = "";
		((IAttributeAccessor)listItem).SetAttribute("class", "langWO1");
		return listItem;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control8()
	{
		ListItem listItem = new ListItem();
		listItem.Value = "0";
		listItem.Text = "";
		((IAttributeAccessor)listItem).SetAttribute("class", "langWO0");
		return listItem;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control5(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control6();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control7();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control8();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlCale_WO()
	{
		DropDownList dropDownList = (Cale_WO = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "Cale_WO";
		dropDownList.AutoPostBack = false;
		__BuildControl__control5(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnCreate()
	{
		Button button = (btnCreate = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnCreate";
		button.CssClass = "langBtnCreate";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "false");
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnAdd()
	{
		Button button = (btnAdd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnAdd";
		button.CssClass = "langBtnAdd";
		button.Visible = false;
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "false");
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnUpd()
	{
		Button button = (btnUpd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnUpd";
		button.CssClass = "langBtnUpd";
		button.Visible = false;
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "false");
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnBatch()
	{
		Button button = (btnBatch = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnBatch";
		button.CssClass = "langBtnBatch";
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t            <table id=\"treetable\" class=\"tb-border\" style=\"width:100%\">\r\n                            <tr>\r\n                                <td width=\"25%\">\r\n                                    "));
		Label obj = __BuildControllbl_Cale_Name();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		DropDownList obj2 = __BuildControlCale_Name();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    <!--"));
		TextBox obj3 = __BuildControltxtCale_Name();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		HiddenField obj4 = __BuildControlhidCaleID();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                                    <img src=\"/img/dev_edit.png\" id=\"Cale_Edit\" alt=\"\"/>\r\n                                    <img src=\"/img/dev_delete.png\" id=\"Cale_Delete\" alt=\"\"/>\r\n                                    <!--"));
		ImageButton obj5 = __BuildControlCale_Edit();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		ImageButton obj6 = __BuildControlCale_Delete();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                                </td>\r\n                                <td width=\"25%\">\r\n                                    "));
		Label obj7 = __BuildControllbl_Cale_Desc();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		TextBox obj8 = __BuildControlCale_Desc();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td width=\"15%\">\r\n                                    "));
		Label obj9 = __BuildControllbl_Cale_Def();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		CheckBox obj10 = __BuildControlCale_Def();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td width=\"15%\">\r\n                                    "));
		Label obj11 = __BuildControllbl_Cale_WO();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		DropDownList obj12 = __BuildControlCale_WO();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                </td>\r\n                                <td width=\"20%\" align=\"right\">\r\n                                    <input type=\"button\" id=\"btnCreate\" class=\"langBtnCreate\"/>\r\n                                    <input type=\"button\" id=\"btnBatch\" class=\"langBtnBatch\"/>\r\n                                   <!--"));
		Button obj13 = __BuildControlbtnCreate();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                                   <!--"));
		Button obj14 = __BuildControlbtnAdd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                   "));
		Button obj15 = __BuildControlbtnUpd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                                     <!--"));
		Button obj16 = __BuildControlbtnBatch();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("-->\r\n                                </td>\r\n                            </tr>\r\n\t\t\t            </table>\r\n                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblYear()
	{
		Label label = (lblYear = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblYear";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblYear";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYear()
	{
		DropDownList dropDownList = (ddlYear = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYear";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlYear_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnOpen()
	{
		Button button = (btnOpen = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnOpen";
		button.CssClass = "langBtnOpen";
		button.Click += base.btnOpen_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control9(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control11(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control12(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control13(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control14(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar1()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar1 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar1";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control9(calendar.NextPrevStyle);
		__BuildControl__control10(calendar.SelectedDayStyle);
		__BuildControl__control11(calendar.DayHeaderStyle);
		__BuildControl__control12(calendar.OtherMonthDayStyle);
		__BuildControl__control13(calendar.TitleStyle);
		__BuildControl__control14(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control15(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control16(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control17(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control18(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control19(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control20(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar2()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar2 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar2";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control15(calendar.NextPrevStyle);
		__BuildControl__control16(calendar.SelectedDayStyle);
		__BuildControl__control17(calendar.DayHeaderStyle);
		__BuildControl__control18(calendar.OtherMonthDayStyle);
		__BuildControl__control19(calendar.TitleStyle);
		__BuildControl__control20(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control21(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control22(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control23(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control24(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control25(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control26(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar3()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar3 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar3";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control21(calendar.NextPrevStyle);
		__BuildControl__control22(calendar.SelectedDayStyle);
		__BuildControl__control23(calendar.DayHeaderStyle);
		__BuildControl__control24(calendar.OtherMonthDayStyle);
		__BuildControl__control25(calendar.TitleStyle);
		__BuildControl__control26(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control27(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control28(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control29(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control30(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control31(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control32(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar4()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar4 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar4";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control27(calendar.NextPrevStyle);
		__BuildControl__control28(calendar.SelectedDayStyle);
		__BuildControl__control29(calendar.DayHeaderStyle);
		__BuildControl__control30(calendar.OtherMonthDayStyle);
		__BuildControl__control31(calendar.TitleStyle);
		__BuildControl__control32(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control33(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control34(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control35(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control36(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control37(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control38(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar5()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar5 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar5";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control33(calendar.NextPrevStyle);
		__BuildControl__control34(calendar.SelectedDayStyle);
		__BuildControl__control35(calendar.DayHeaderStyle);
		__BuildControl__control36(calendar.OtherMonthDayStyle);
		__BuildControl__control37(calendar.TitleStyle);
		__BuildControl__control38(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control39(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control40(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control41(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control42(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control43(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control44(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar6()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar6 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar6";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control39(calendar.NextPrevStyle);
		__BuildControl__control40(calendar.SelectedDayStyle);
		__BuildControl__control41(calendar.DayHeaderStyle);
		__BuildControl__control42(calendar.OtherMonthDayStyle);
		__BuildControl__control43(calendar.TitleStyle);
		__BuildControl__control44(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control45(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control46(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control47(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control48(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control49(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control50(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar7()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar7 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar7";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control45(calendar.NextPrevStyle);
		__BuildControl__control46(calendar.SelectedDayStyle);
		__BuildControl__control47(calendar.DayHeaderStyle);
		__BuildControl__control48(calendar.OtherMonthDayStyle);
		__BuildControl__control49(calendar.TitleStyle);
		__BuildControl__control50(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control51(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control52(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control53(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control54(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control55(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control56(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar8()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar8 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar8";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control51(calendar.NextPrevStyle);
		__BuildControl__control52(calendar.SelectedDayStyle);
		__BuildControl__control53(calendar.DayHeaderStyle);
		__BuildControl__control54(calendar.OtherMonthDayStyle);
		__BuildControl__control55(calendar.TitleStyle);
		__BuildControl__control56(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control57(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control58(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control59(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control60(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control61(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control62(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar9()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar9 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar9";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control57(calendar.NextPrevStyle);
		__BuildControl__control58(calendar.SelectedDayStyle);
		__BuildControl__control59(calendar.DayHeaderStyle);
		__BuildControl__control60(calendar.OtherMonthDayStyle);
		__BuildControl__control61(calendar.TitleStyle);
		__BuildControl__control62(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control64(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control65(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control66(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control67(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control68(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar10()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar10 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar10";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control63(calendar.NextPrevStyle);
		__BuildControl__control64(calendar.SelectedDayStyle);
		__BuildControl__control65(calendar.DayHeaderStyle);
		__BuildControl__control66(calendar.OtherMonthDayStyle);
		__BuildControl__control67(calendar.TitleStyle);
		__BuildControl__control68(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control69(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control70(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control71(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control72(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control73(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control74(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar11()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar11 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar11";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control69(calendar.NextPrevStyle);
		__BuildControl__control70(calendar.SelectedDayStyle);
		__BuildControl__control71(calendar.DayHeaderStyle);
		__BuildControl__control72(calendar.OtherMonthDayStyle);
		__BuildControl__control73(calendar.TitleStyle);
		__BuildControl__control74(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control75(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.Silver;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control76(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(167, 214, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control77(TableItemStyle __ctrl)
	{
		__ctrl.Height = new Unit(1.0, UnitType.Pixel);
		__ctrl.BackColor = Color.FromArgb(238, 243, 250);
		__ctrl.ForeColor = Color.FromArgb(51, 102, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control78(TableItemStyle __ctrl)
	{
		__ctrl.ForeColor = Color.FromArgb(204, 204, 204);
		__ctrl.BackColor = Color.FromArgb(238, 238, 238);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control79(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.FromArgb(238, 255, 255);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control80(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 153);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Calendar __BuildControlCalendar12()
	{
		System.Web.UI.WebControls.Calendar calendar = (Calendar12 = new System.Web.UI.WebControls.Calendar());
		calendar.ApplyStyleSheetSkin(this);
		calendar.ID = "Calendar12";
		calendar.ShowNextPrevMonth = false;
		calendar.SelectedDayStyle.BackColor = Color.Green;
		calendar.BackColor = Color.White;
		calendar.DayNameFormat = DayNameFormat.Shortest;
		__BuildControl__control75(calendar.NextPrevStyle);
		__BuildControl__control76(calendar.SelectedDayStyle);
		__BuildControl__control77(calendar.DayHeaderStyle);
		__BuildControl__control78(calendar.OtherMonthDayStyle);
		__BuildControl__control79(calendar.TitleStyle);
		__BuildControl__control80(calendar.TodayDayStyle);
		calendar.DayRender += base.Calendar1_DayRender;
		return calendar;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSet()
	{
		Label label = (lblSet = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSet";
		label.CssClass = "langLblSet";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlCalendar_Date()
	{
		Label label = (Calendar_Date = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Calendar_Date";
		label.CssClass = "langCalDate";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlHDDT()
	{
		TextBox textBox = (HDDT = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "HDDT";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlCalendar_explain()
	{
		Label label = (Calendar_explain = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Calendar_explain";
		label.CssClass = "langCalExp";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlHDCM()
	{
		TextBox textBox = (HDCM = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "HDCM";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlCalendar_type()
	{
		Label label = (Calendar_type = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Calendar_type";
		label.CssClass = "langCalType";
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control82()
	{
		return new ListItem
		{
			Value = "1",
			Text = "<span class='langSpanHd'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control83()
	{
		return new ListItem
		{
			Value = "2",
			Text = "<span class='langSpanNhd'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control84()
	{
		return new ListItem
		{
			Value = "0",
			Text = "<span class='langSpanWd'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control81(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control82();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control83();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control84();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlHDGP()
	{
		RadioButtonList radioButtonList = (HDGP = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "HDGP";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control81(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnF()
	{
		Button button = (btnF = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnF";
		button.CssClass = "langBtnF";
		button.Click += base.btnF_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnC()
	{
		Button button = (btnC = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnC";
		button.CssClass = "langBtnC";
		return button;
	}

	[DebuggerNonUserCode]
	private HtmlGenericControl __BuildControlhdsetting1()
	{
		HtmlGenericControl htmlGenericControl = (hdsetting1 = new HtmlGenericControl("div"));
		htmlGenericControl.ID = "hdsetting1";
		((IAttributeAccessor)htmlGenericControl).SetAttribute("style", "display: none");
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n            <span class=\"title\">"));
		Label obj = __BuildControllblSet();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("</span>\r\n            <a href=\"#\" class=\"ui-dialog-titlebar-close ui-icon\" onclick=\"hidDiv();\"></a>\r\n            <br/>\r\n            "));
		Label obj2 = __BuildControlCalendar_Date();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		TextBox obj3 = __BuildControlHDDT();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n            <br/>\r\n            "));
		Label obj4 = __BuildControlCalendar_explain();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		TextBox obj5 = __BuildControlHDCM();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n            <br/>\r\n            "));
		Label obj6 = __BuildControlCalendar_type();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		RadioButtonList obj7 = __BuildControlHDGP();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n             <hr/>\r\n            "));
		Button obj8 = __BuildControlbtnF();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl(" &nbsp;\r\n            "));
		Button obj9 = __BuildControlbtnC();
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlGenericControl).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return htmlGenericControl;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlformCal()
	{
		HtmlForm htmlForm = (formCal = new HtmlForm());
		htmlForm.ID = "formCal";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HtmlInputHidden obj2 = __BuildControlpl();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HtmlInputHidden obj3 = __BuildControluid();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        <table style=\"width: 100%;\">\r\n            <tr>\r\n                <td class=\"style35\">\r\n                    &nbsp;"));
		System.Web.UI.WebControls.Image obj4 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                    &nbsp;"));
		Label obj5 = __BuildControllblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td colspan=\"4\">\r\n                    "));
		Panel obj6 = __BuildControlPanel1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <table style=\"width: 100%;\" id=\"tblYear\">\r\n            <tr>\r\n                <td class=\"style1\">\r\n                    "));
		Label obj7 = __BuildControllblYear();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		DropDownList obj8 = __BuildControlddlYear();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Button obj9 = __BuildControlbtnOpen();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td class=\"style1\">\r\n                    &nbsp;\r\n                </td>\r\n                <td class=\"style1\">\r\n                </td>\r\n                <td class=\"style1\">\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj10 = __BuildControlCalendar1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj11 = __BuildControlCalendar2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj12 = __BuildControlCalendar3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj13 = __BuildControlCalendar4();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj14 = __BuildControlCalendar5();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj15 = __BuildControlCalendar6();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj16 = __BuildControlCalendar7();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj16);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj17 = __BuildControlCalendar8();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj17);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj18 = __BuildControlCalendar9();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj18);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj19 = __BuildControlCalendar10();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj19);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj20 = __BuildControlCalendar11();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj20);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n                <td>\r\n                    "));
		System.Web.UI.WebControls.Calendar obj21 = __BuildControlCalendar12();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj21);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        "));
		HtmlGenericControl obj22 = __BuildControlhdsetting1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj22);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(calendar_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"maincontainer\">\r\n        "));
		HtmlForm obj2 = __BuildControlformCal();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    <div id=\"dlgDelConfirm\" style=\"display:none\"></div>\r\n    <div id=\"diasetCalendar\" style=\"display:none\">\r\n        <form id=\"formCalendar\" class=\"formular\" method=\"post\">\r\n            <div class=\"dialogui_table\">\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1 langLbl_Cale_Name\">名稱</div>\r\n                     <div class=\"dialogui_td2\"><input type=\"text\" id=\"txtCaleName\" class=\"validate[required]\" /></div>\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td1 langLbl_Cale_Desc\">描述</div>\r\n                     <div class=\"dialogui_td2\"><input type=\"text\" id=\"txtCaleDesc\" class=\"validate[required]\" /></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1 langLbl_Cale_Def\">預設</div>\r\n                     <div class=\"dialogui_td2\"><input type=\"checkbox\" id=\"chkCaleDef\"/></div>\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td1 langLbl_Cale_WO\">周休制度</div>\r\n                     <div class=\"dialogui_td2\"><select id=\"selCaleWO\"><option class=\"langWO2\" value=\"2\"></option><option class=\"langWO1\" value=\"1\"></option><option class=\"langWO0\" value=\"0\"></option></select></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1 langLblYear\">年度</div>\r\n                     <div class=\"dialogui_td2\"><select id=\"selCaleYear\" class=\"validate[required]\"></select></div>\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n            </div>\r\n        </form>\r\n    </div>\r\n    <div id=\"diasetBatch\"  style=\"display:none\">\r\n        <form id=\"formBatch\" class=\"formular\" method=\"post\">\r\n            <div class=\"dialogui_table\">\r\n                 <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1 langExcel\"></div>\r\n                     <div class=\"dialogui_td2\"><input type=\"file\" id=\"file-upload-input\" name=\"file-upload-input\"\r\n                    class=\"validate[required,checkFileType[xlsx|XLSX|xls|XLS]\"/></div>\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td1 langExcelLimit\"></div>\r\n                     <div class=\"dialogui_td2\">xls,xlsx</div>\r\n                </div>\r\n                <div class=\"dialogui_vspace\"></div>\r\n                <hr />\r\n                <div class=\"dialogui_vspace\"></div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td2\"></div>\r\n                     <div class=\"dialogui_td1\"></div>\r\n                     <div class=\"dialogui_td1\"><!--<input type=\"button\" class=\"langExport\" id=\"btnExport\"/>--></div>\r\n                     <div class=\"dialogui_td2\"><!--<input type=\"button\" class=\"langImport\" id=\"btnImport\"/>--></div>\r\n                </div>\r\n            </div>\r\n        </form>\r\n    </div>\r\n\r\n</body>\r\n    <script language=\"javascript\" type=\"text/javascript\">\r\n        var gethd = function (strdate, isselect, cm) {\r\n            $('#hdsetting1').show();\r\n            $('#HDDT').val(strdate);\r\n            var WEEKEND_DEFAULT_STR = 'WE;';\r\n            var NATIONALDAY_DEFAULT_STR = 'ND;';\r\n\r\n            if (isselect === '1') {\r\n                if (cm.indexOf(WEEKEND_DEFAULT_STR) > -1) {\r\n                    cm = cm.replace(WEEKEND_DEFAULT_STR, '');\r\n                }\r\n            } else if (isselect === '2') {\r\n                cm = cm.replace(NATIONALDAY_DEFAULT_STR, '');\r\n            }\r\n            $('#HDCM').val(cm);\r\n            $(\"input[name=HDGP][value=\" + isselect + \"]\").prop('checked', true);\r\n        };\r\n        var hidDiv = function () {\r\n            $('#hdsetting1').hide();\r\n        };\r\n        var changeblock = function () {\r\n            $.blockUI({ message: '<img src=\"img/loading3.gif\" />' });\r\n        };\r\n       \r\n    </script>\r\n</html>\r\n"));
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
		return 1493848497;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
