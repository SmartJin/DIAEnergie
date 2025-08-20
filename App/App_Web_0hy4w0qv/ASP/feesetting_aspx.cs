using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using AjaxControlToolkit;

namespace ASP;

public class feesetting_aspx : FeeSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public feesetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/FeeSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/FeeSetting.aspx", "~/FeeSetting.aspx.cs" });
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
		htmlLink.Href = "css/system.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control5()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/setting.css";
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
		HtmlLink obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlHead).AddParsedSubObject((object)new LiteralControl("\r\n    <script type=\"text/javascript\" src=\"js/jquery-1.8.3.min.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jquery.cookie.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/priset.js\"></script>\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            var vObj = GetPriv(location.pathname);\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                if (document.getElementById('btnPowerSave') != null)\r\n                    document.getElementById('btnPowerSave').style.display = '';\r\n                if (document.getElementById('btnPowerSave0') != null)\r\n                    document.getElementById('btnPowerSave0').style.display = '';\r\n                if (document.getElementById('btnAssignAdd') != null)\r\n                    document.getElementById('btnAssignAdd').style.display = '';\r\n                if (document.getElementById('btnTimeAdd0') != null)\r\n                    document.getElementById('btnTimeAdd0').style.display = '';\r\n                if (document.getElementById('btnTimeAdd1') != null)\r\n                    document.getElementById('btnTimeAdd1').style.display = '';\r\n                if (document.getElementById('btnTimeAdd2') != null)\r\n                    document.getElementById('btnTimeAdd2').style.display = '';\r\n                if (document.getElementById('btnTimeAdd3') != null)\r\n                    document.getElementById('btnTimeAdd3').style.display = '';\r\n                if (document.getElementById('btnTimeAdd4') != null)\r\n                    document.getElementById('btnTimeAdd4').style.display = '';\r\n                if (document.getElementById('btnTimeAdd5') != null)\r\n                    document.getElementById('btnTimeAdd5').style.display = '';\r\n                if (document.getElementById('btnTimeAdd6') != null)\r\n                    document.getElementById('btnTimeAdd6').style.display = '';\r\n                if (document.getElementById('btnTimeAdd7') != null)\r\n                    document.getElementById('btnTimeAdd7').style.display = '';\r\n                if (document.getElementById('btnTimeAdd8') != null)\r\n                    document.getElementById('btnTimeAdd8').style.display = '';\r\n\r\n                if (document.getElementById('btnTimeAdd101') != null)\r\n                    document.getElementById('btnTimeAdd101').style.display = '';\r\n                if (document.getElementById('btnTimeAdd14') != null)\r\n                    document.getElementById('btnTimeAdd14').style.display = '';\r\n                if (document.getElementById('btnTimeAdd12') != null)\r\n                    document.getElementById('btnTimeAdd12').style.display = '';\r\n                if (document.getElementById('btnTimeAdd11') != null)\r\n                    document.getElementById('btnTimeAdd11').style.display = '';\r\n                if (document.getElementById('btnTimeAdd111') != null)\r\n                    document.getElementById('btnTimeAdd111').style.display = '';\r\n                if (document.getElementById('btnTimeAdd10') != null)\r\n                    document.getElementById('btnTimeAdd10').style.display = '';\r\n                if (document.getElementById('btnTimeAdd121') != null)\r\n                    document.getElementById('btnTimeAdd121').style.display = '';\r\n                if (document.getElementById('btnTimeAdd141') != null)\r\n                    document.getElementById('btnTimeAdd141').style.display = '';\r\n                if (document.getElementById('btnTimeAdd81') != null)\r\n                    document.getElementById('btnTimeAdd81').style.display = '';\r\n\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n\r\n                if (document.getElementById('btnPowerSave') != null)\r\n                    document.getElementById('btnPowerSave').style.display = 'none';\r\n                if (document.getElementById('btnPowerSave0') != null)\r\n                    document.getElementById('btnPowerSave0').style.display = 'none';\r\n                if (document.getElementById('btnAssignAdd') != null)\r\n                    document.getElementById('btnAssignAdd').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd0') != null)\r\n                    document.getElementById('btnTimeAdd0').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd1') != null)\r\n                    document.getElementById('btnTimeAdd1').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd2') != null)\r\n                    document.getElementById('btnTimeAdd2').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd3') != null)\r\n                    document.getElementById('btnTimeAdd3').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd4') != null)\r\n                    document.getElementById('btnTimeAdd4').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd5') != null)\r\n                    document.getElementById('btnTimeAdd5').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd6') != null)\r\n                    document.getElementById('btnTimeAdd6').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd7') != null)\r\n                    document.getElementById('btnTimeAdd7').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd8') != null)\r\n                    document.getElementById('btnTimeAdd8').style.display = 'none';\r\n\r\n                if (document.getElementById('btnTimeAdd101') != null)\r\n                    document.getElementById('btnTimeAdd101').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd14') != null)\r\n                    document.getElementById('btnTimeAdd14').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd12') != null)\r\n                    document.getElementById('btnTimeAdd12').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd11') != null)\r\n                    document.getElementById('btnTimeAdd11').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd111') != null)\r\n                    document.getElementById('btnTimeAdd111').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd10') != null)\r\n                    document.getElementById('btnTimeAdd10').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd121') != null)\r\n                    document.getElementById('btnTimeAdd121').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd141') != null)\r\n                    document.getElementById('btnTimeAdd141').style.display = 'none';\r\n                if (document.getElementById('btnTimeAdd81') != null)\r\n                    document.getElementById('btnTimeAdd81').style.display = 'none';\r\n            } else { //不允許\r\n                location.replace('Mainpage.aspx');\r\n            }\r\n        });\r\n    </script>\r\n    <style type='text/css'>\r\n\tspan ,label,select\r\n{\r\n    font-size: 14px;\r\n    font-family:Microsoft JhengHei;\r\n}\r\n        .auto-style1 {\r\n            height: 121px;\r\n        }\r\n    </style>\r\n"));
		return htmlHead;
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
	private Label __BuildControlLabel7()
	{
		Label label = (Label7 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label7";
		label.Text = "台灣電費設定";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = Convert.ToString(GetLocalResourceObject("Label7Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel10()
	{
		Panel panel = (Panel10 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel10";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n"));
		Label obj = __BuildControlLabel7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n"));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel167()
	{
		Label label = (Label167 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label167";
		label.Text = "分 類";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "tablegrid20p";
		label.ToolTip = Convert.ToString(GetLocalResourceObject("Label167Resource1.ToolTip"), CultureInfo.CurrentCulture);
		label.Text = Convert.ToString(GetLocalResourceObject("Label167Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlType()
	{
		DropDownList dropDownList = (ddlType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlType";
		dropDownList.AutoPostBack = true;
		dropDownList.DataTextField = "Text";
		dropDownList.DataValueField = "Value";
		dropDownList.CssClass = "tablegrid20p";
		dropDownList.SelectedIndexChanged += base.ddlType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSubType()
	{
		DropDownList dropDownList = (ddlSubType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSubType";
		dropDownList.AutoPostBack = true;
		dropDownList.DataTextField = "Text";
		dropDownList.DataValueField = "Value";
		dropDownList.CssClass = "tablegrid20p";
		dropDownList.SelectedIndexChanged += base.ddlSubType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnPowerSave()
	{
		Button button = (btnPowerSave = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnPowerSave";
		button.Text = "儲存";
		button.Text = Convert.ToString(GetLocalResourceObject("btnPowerSaveResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnPowerSave_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSummerAssign()
	{
		Button button = (btnSummerAssign = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSummerAssign";
		button.Text = "夏日指定時間設定";
		((IAttributeAccessor)button).SetAttribute("Text1", Convert.ToString(GetLocalResourceObject("btnSummerAssignResource1.Text1"), CultureInfo.CurrentCulture));
		button.Text = Convert.ToString(GetLocalResourceObject("btnSummerAssignResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnSummerAssign_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnOffPeakDate()
	{
		Button button = (btnOffPeakDate = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnOffPeakDate";
		button.Text = "離峰日期設定";
		button.Visible = false;
		button.Click += base.btnOffPeakDate_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMAPID()
	{
		Label label = (lblMAPID = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMAPID";
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFeeMessage()
	{
		Label label = (lblFeeMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFeeMessage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel40()
	{
		Panel panel = (Panel40 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel40";
		panel.Width = new Unit(700.0, UnitType.Pixel);
		panel.Direction = ContentDirection.LeftToRight;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Label obj = __BuildControlLabel167();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		DropDownList obj2 = __BuildControlddlType();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		DropDownList obj3 = __BuildControlddlSubType();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Button obj4 = __BuildControlbtnPowerSave();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Button obj5 = __BuildControlbtnSummerAssign();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Button obj6 = __BuildControlbtnOffPeakDate();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Label obj7 = __BuildControllblMAPID();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Label obj8 = __BuildControllblFeeMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel262()
	{
		Label label = (Label262 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label262";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "夏月日期";
		label.CssClass = "tablegrid20p";
		label.ToolTip = Convert.ToString(GetLocalResourceObject("Label262Resource1.ToolTip"), CultureInfo.CurrentCulture);
		label.Text = Convert.ToString(GetLocalResourceObject("Label262Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSummerSDate()
	{
		TextBox textBox = (txtSummerSDate = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSummerSDate";
		textBox.Height = new Unit(16.0, UnitType.Pixel);
		textBox.Width = new Unit(57.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlCalendarExtender2()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (CalendarExtender2 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "CalendarExtender2";
		((ExtenderControlBase)val).Enabled = true;
		val.Format = "MM/dd";
		((ExtenderControl)(object)val).TargetControlID = "txtSummerSDate";
		return val;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSummerEDate()
	{
		TextBox textBox = (txtSummerEDate = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSummerEDate";
		textBox.Height = new Unit(16.0, UnitType.Pixel);
		textBox.Width = new Unit(52.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlCalendarExtender3()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (CalendarExtender3 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "CalendarExtender3";
		((ExtenderControlBase)val).Enabled = true;
		val.Format = "MM/dd";
		((ExtenderControl)(object)val).TargetControlID = "txtSummerEDate";
		return val;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel269()
	{
		Label label = (Label269 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label269";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "功因調整費基準";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label269Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPFBasic()
	{
		TextBox textBox = (txtPFBasic = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPFBasic";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel263()
	{
		Label label = (Label263 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label263";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "契約容量";
		label.CssClass = "tablegrid20p";
		label.ToolTip = Convert.ToString(GetLocalResourceObject("Label263Resource1.ToolTip"), CultureInfo.CurrentCulture);
		label.Text = Convert.ToString(GetLocalResourceObject("Label263Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtCapacity()
	{
		TextBox textBox = (txtCapacity = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtCapacity";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel268()
	{
		Label label = (Label268 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label268";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "夏月指定日期";
		label.Text = Convert.ToString(GetLocalResourceObject("Label268Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtAssignDateS()
	{
		TextBox textBox = (txtAssignDateS = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtAssignDateS";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlCalendarExtender4()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (CalendarExtender4 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "CalendarExtender4";
		val.Format = "MM/dd";
		((ExtenderControl)(object)val).TargetControlID = "txtAssignDateS";
		((ExtenderControlBase)val).Enabled = true;
		return val;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtAssignDateE()
	{
		TextBox textBox = (txtAssignDateE = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtAssignDateE";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlCalendarExtender5()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (CalendarExtender5 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "CalendarExtender5";
		val.Format = "MM/dd";
		((ExtenderControl)(object)val).TargetControlID = "txtAssignDateE";
		((ExtenderControlBase)val).Enabled = true;
		return val;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnAssignAdd()
	{
		Button button = (btnAssignAdd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnAssignAdd";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnAssignAdd_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control6(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control8()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "DeleteDate";
		buttonField.Text = "刪除";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableItemStyle __ctrl)
	{
		__ctrl.Font.Names = new string[1] { "微軟正黑體" };
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control11(TableItemStyle __ctrl)
	{
		__ctrl.Font.Names = new string[1] { "微軟正黑體" };
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control9()
	{
		BoundField boundField = new BoundField();
		boundField.HeaderText = "日期";
		boundField.DataField = "DateAssign";
		__BuildControl__control10(boundField.HeaderStyle);
		__BuildControl__control11(boundField.ItemStyle);
		boundField.HeaderText = Convert.ToString(GetLocalResourceObject("BoundFieldResource0.HeaderText"), CultureInfo.CurrentCulture);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control7(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control8();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control9();
		__ctrl.Add(field2);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control12(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control13(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 255);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control14(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 255);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control15(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control16(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(247, 246, 243);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Size = new FontUnit(new Unit(12.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control17(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control18(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control19(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control20(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control21(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(111, 141, 174);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView1()
	{
		GridView gridView = (GridView1 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView1";
		gridView.AutoGenerateColumns = false;
		gridView.CellPadding = 4;
		gridView.ForeColor = Color.FromArgb(51, 51, 51);
		gridView.GridLines = GridLines.None;
		gridView.Width = new Unit(180.0, UnitType.Pixel);
		gridView.Font.Size = new FontUnit(new Unit(12.0, UnitType.Point));
		__BuildControl__control6(gridView.AlternatingRowStyle);
		__BuildControl__control7(gridView.Columns);
		__BuildControl__control12(gridView.EditRowStyle);
		__BuildControl__control13(gridView.FooterStyle);
		__BuildControl__control14(gridView.HeaderStyle);
		__BuildControl__control15(gridView.PagerStyle);
		__BuildControl__control16(gridView.RowStyle);
		__BuildControl__control17(gridView.SelectedRowStyle);
		__BuildControl__control18(gridView.SortedAscendingCellStyle);
		__BuildControl__control19(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control20(gridView.SortedDescendingCellStyle);
		__BuildControl__control21(gridView.SortedDescendingHeaderStyle);
		gridView.RowCommand += base.GridView1_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel27()
	{
		Panel panel = (Panel27 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel27";
		panel.Height = new Unit(200.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Direction = ContentDirection.LeftToRight;
		panel.Wrap = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj = __BuildControlLabel268();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                            "));
		TextBox obj2 = __BuildControltxtAssignDateS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		CalendarExtender obj3 = __BuildControlCalendarExtender4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            <span>~</span>\r\n                                            "));
		TextBox obj4 = __BuildControltxtAssignDateE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		CalendarExtender obj5 = __BuildControlCalendarExtender5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj6 = __BuildControlbtnAssignAdd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		GridView obj7 = __BuildControlGridView1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel270()
	{
		Label label = (Label270 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label270";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "功因調整基準超過費率";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label270Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPFH()
	{
		TextBox textBox = (txtPFH = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPFH";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel264()
	{
		Label label = (Label264 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label264";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "非夏月契約容量";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label264Resource1.Text"), CultureInfo.CurrentCulture);
		((IAttributeAccessor)label).SetAttribute("ToolTip1", Convert.ToString(GetLocalResourceObject("Label264Resource1.ToolTip1"), CultureInfo.CurrentCulture));
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel267()
	{
		Label label = (Label267 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label267";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Visible = false;
		label.Text = "非夏月契約容量";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label264Resource1.Text"), CultureInfo.CurrentCulture);
		((IAttributeAccessor)label).SetAttribute("ToolTip1", Convert.ToString(GetLocalResourceObject("Label264Resource1.ToolTip1"), CultureInfo.CurrentCulture));
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtCapacity0()
	{
		TextBox textBox = (txtCapacity0 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtCapacity0";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel93()
	{
		Label label = (Label93 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label93";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "離峰日期";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtOffPeakDateS()
	{
		TextBox textBox = (txtOffPeakDateS = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtOffPeakDateS";
		textBox.Width = new Unit(41.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlCalendarExtender1()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (CalendarExtender1 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "CalendarExtender1";
		val.Format = "MM/dd";
		((ExtenderControl)(object)val).TargetControlID = "txtOffPeakDateS";
		((ExtenderControlBase)val).Enabled = true;
		return val;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtOffPeakDateE()
	{
		TextBox textBox = (txtOffPeakDateE = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtOffPeakDateE";
		textBox.Width = new Unit(49.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlCalendarExtender6()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (CalendarExtender6 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "CalendarExtender6";
		val.Format = "MM/dd";
		((ExtenderControl)(object)val).TargetControlID = "txtOffPeakDateE";
		((ExtenderControlBase)val).Enabled = true;
		return val;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnOffPeakDateAdd()
	{
		Button button = (btnOffPeakDateAdd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnOffPeakDateAdd";
		button.Text = "新增";
		button.Click += base.btnOffPeakDateAdd_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control22(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control24()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "DeleteDate";
		buttonField.Text = "刪除";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control26(TableItemStyle __ctrl)
	{
		__ctrl.Font.Names = new string[1] { "微軟正黑體" };
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control27(TableItemStyle __ctrl)
	{
		__ctrl.Font.Names = new string[1] { "微軟正黑體" };
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control25()
	{
		BoundField boundField = new BoundField();
		boundField.HeaderText = "日期";
		boundField.DataField = "DateAssign";
		__BuildControl__control26(boundField.HeaderStyle);
		__BuildControl__control27(boundField.ItemStyle);
		boundField.HeaderText = Convert.ToString(GetLocalResourceObject("BoundFieldResource0.HeaderText"), CultureInfo.CurrentCulture);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control23(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control24();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control25();
		__ctrl.Add(field2);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control28(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control29(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 255);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control30(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 204, 255);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control31(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control32(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(247, 246, 243);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Size = new FontUnit(new Unit(12.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control33(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control34(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control35(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control36(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control37(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(111, 141, 174);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView27()
	{
		GridView gridView = (GridView27 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView27";
		gridView.AutoGenerateColumns = false;
		gridView.CellPadding = 4;
		gridView.ForeColor = Color.FromArgb(51, 51, 51);
		gridView.GridLines = GridLines.None;
		gridView.Width = new Unit(180.0, UnitType.Pixel);
		gridView.Font.Size = new FontUnit(new Unit(12.0, UnitType.Point));
		__BuildControl__control22(gridView.AlternatingRowStyle);
		__BuildControl__control23(gridView.Columns);
		__BuildControl__control28(gridView.EditRowStyle);
		__BuildControl__control29(gridView.FooterStyle);
		__BuildControl__control30(gridView.HeaderStyle);
		__BuildControl__control31(gridView.PagerStyle);
		__BuildControl__control32(gridView.RowStyle);
		__BuildControl__control33(gridView.SelectedRowStyle);
		__BuildControl__control34(gridView.SortedAscendingCellStyle);
		__BuildControl__control35(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control36(gridView.SortedDescendingCellStyle);
		__BuildControl__control37(gridView.SortedDescendingHeaderStyle);
		gridView.RowCommand += base.GridView27_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel41()
	{
		Panel panel = (Panel41 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel41";
		panel.Width = new Unit(200.0, UnitType.Pixel);
		panel.Height = new Unit(100.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Direction = ContentDirection.LeftToRight;
		panel.Wrap = false;
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj = __BuildControlLabel93();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                            "));
		TextBox obj2 = __BuildControltxtOffPeakDateS();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		CalendarExtender obj3 = __BuildControlCalendarExtender1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            <span>~</span>\r\n                                            "));
		TextBox obj4 = __BuildControltxtOffPeakDateE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		CalendarExtender obj5 = __BuildControlCalendarExtender6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj6 = __BuildControlbtnOffPeakDateAdd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		GridView obj7 = __BuildControlGridView27();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel271()
	{
		Label label = (Label271 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label271";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "功因調整基準不足費率";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label271Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPFL()
	{
		TextBox textBox = (txtPFL = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPFL";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel265()
	{
		Label label = (Label265 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label265";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "週六半尖峰契約容量";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label265Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtCapacity1()
	{
		TextBox textBox = (txtCapacity1 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtCapacity1";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFeeMessage0()
	{
		Label label = (lblFeeMessage0 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFeeMessage0";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel19()
	{
		Label label = (Label19 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label19";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "功因調整優惠上限";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label2711Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPFfree()
	{
		TextBox textBox = (txtPFfree = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPFfree";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel266()
	{
		Label label = (Label266 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label266";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Text = "離峰契約容量";
		label.CssClass = "tablegrid20p";
		label.Text = Convert.ToString(GetLocalResourceObject("Label266Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtCapacity2()
	{
		TextBox textBox = (txtCapacity2 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtCapacity2";
		textBox.CssClass = "tablegrid20p";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnPowerSave0()
	{
		Button button = (btnPowerSave0 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnPowerSave0";
		button.Text = "儲存";
		button.Text = Convert.ToString(GetLocalResourceObject("btnPowerSaveResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnPowerSave0_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel18()
	{
		Panel panel = (Panel18 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel18";
		panel.Width = new Unit(1024.0, UnitType.Pixel);
		panel.BorderColor = Color.FromArgb(51, 102, 153);
		panel.BorderStyle = BorderStyle.Groove;
		panel.BorderWidth = new Unit(5.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj = __BuildControlLabel262();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj2 = __BuildControltxtSummerSDate();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		CalendarExtender obj3 = __BuildControlCalendarExtender2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            ~"));
		TextBox obj4 = __BuildControltxtSummerEDate();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		CalendarExtender obj5 = __BuildControlCalendarExtender3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            \r\n                                            <br/>\r\n                                            "));
		Label obj6 = __BuildControlLabel269();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj7 = __BuildControltxtPFBasic();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                           \r\n                                            "));
		Label obj8 = __BuildControlLabel263();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj9 = __BuildControltxtCapacity();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                       \r\n                                            "));
		Panel obj10 = __BuildControlPanel27();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            \r\n                                            <br />\r\n                                            "));
		Label obj11 = __BuildControlLabel270();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj12 = __BuildControltxtPFH();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj13 = __BuildControlLabel264();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj14 = __BuildControlLabel267();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj15 = __BuildControltxtCapacity0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                             "));
		Panel obj16 = __BuildControlPanel41();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            <br />\r\n                                            "));
		Label obj17 = __BuildControlLabel271();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj18 = __BuildControltxtPFL();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj19 = __BuildControlLabel265();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj20 = __BuildControltxtCapacity1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Label obj21 = __BuildControllblFeeMessage0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                             "));
		Label obj22 = __BuildControlLabel19();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj23 = __BuildControltxtPFfree();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            \r\n                                            "));
		Label obj24 = __BuildControlLabel266();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		TextBox obj25 = __BuildControltxtCapacity2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj26 = __BuildControlbtnPowerSave0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            <br/>\r\n                                            \r\n                                        "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel272()
	{
		Label label = (Label272 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label272";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel273()
	{
		Label label = (Label273 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label273";
		label.Text = "尖 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label137Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayPeakSHour()
	{
		DropDownList dropDownList = (ddl15DayPeakSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayPeakSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayPeakSMin()
	{
		DropDownList dropDownList = (ddl15DayPeakSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayPeakSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayPeakEHour()
	{
		DropDownList dropDownList = (ddl15DayPeakEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayPeakEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayPeakEMin()
	{
		DropDownList dropDownList = (ddl15DayPeakEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayPeakEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd5()
	{
		Button button = (btnTimeAdd5 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd5";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd5_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control43()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control42(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control43();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control44(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control45(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView2()
	{
		GridView gridView = (GridView2 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView2";
		gridView.CssClass = "eletable";
		__BuildControl__control42(gridView.Columns);
		__BuildControl__control44(gridView.HeaderStyle);
		__BuildControl__control45(gridView.RowStyle);
		gridView.RowCommand += base.GridView2_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Direction = ContentDirection.LeftToRight;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		panel.BorderColor = Color.FromArgb(51, 153, 255);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel272();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel273();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddl15DayPeakSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15DayPeakSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15DayPeakEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15DayPeakEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                \r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control41()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--三段式週 一 到週五 尖峰 夏月-->\r\n                                                   "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel274()
	{
		Label label = (Label274 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label274";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel275()
	{
		Label label = (Label275 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label275";
		label.Text = "半尖峰時間(夏月) ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label13Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfSHour()
	{
		DropDownList dropDownList = (ddl15DayHalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfSMin()
	{
		DropDownList dropDownList = (ddl15DayHalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfEHour()
	{
		DropDownList dropDownList = (ddl15DayHalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfEMin()
	{
		DropDownList dropDownList = (ddl15DayHalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd3()
	{
		Button button = (btnTimeAdd3 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd3";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd3_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control48()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control47(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control48();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control49(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control50(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView3()
	{
		GridView gridView = (GridView3 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView3";
		gridView.CssClass = "eletable";
		__BuildControl__control47(gridView.Columns);
		__BuildControl__control49(gridView.HeaderStyle);
		__BuildControl__control50(gridView.RowStyle);
		gridView.RowCommand += base.GridView3_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel2()
	{
		Panel panel = (Panel2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel2";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel274();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel275();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddl15DayHalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15DayHalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15DayHalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15DayHalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control46()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--三段式週 一 到週五 半尖峰 夏月-->\r\n                                                    "));
		Panel obj = __BuildControlPanel2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control40(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control41();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control46();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control39()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control40(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel82()
	{
		Label label = (Label82 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label82";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel83()
	{
		Label label = (Label83 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label83";
		label.Text = "半尖峰時間 (非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label21Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayHalfSHour()
	{
		DropDownList dropDownList = (ddlNon15DayHalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayHalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayHalfSMin()
	{
		DropDownList dropDownList = (ddlNon15DayHalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayHalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayHalfEHour()
	{
		DropDownList dropDownList = (ddlNon15DayHalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayHalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayHalfEMin()
	{
		DropDownList dropDownList = (ddlNon15DayHalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayHalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd31()
	{
		Button button = (btnTimeAdd31 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd31";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd31_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control55()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control54(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control55();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control56(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control57(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView23()
	{
		GridView gridView = (GridView23 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView23";
		gridView.CssClass = "eletable";
		__BuildControl__control54(gridView.Columns);
		__BuildControl__control56(gridView.HeaderStyle);
		__BuildControl__control57(gridView.RowStyle);
		gridView.RowCommand += base.GridView23_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel36()
	{
		Panel panel = (Panel36 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel36";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel82();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel83();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNon15DayHalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNon15DayHalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNon15DayHalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNon15DayHalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView23();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel75()
	{
		Label label = (Label75 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label75";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel81()
	{
		Label label = (Label81 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label81";
		label.Text = "尖 峰 時 間(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label81Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayPeakSHour()
	{
		DropDownList dropDownList = (ddlNon15DayPeakSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayPeakSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayPeakSMin()
	{
		DropDownList dropDownList = (ddlNon15DayPeakSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayPeakSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayPeakEHour()
	{
		DropDownList dropDownList = (ddlNon15DayPeakEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayPeakEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayPeakEMin()
	{
		DropDownList dropDownList = (ddlNon15DayPeakEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayPeakEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd51()
	{
		Button button = (btnTimeAdd51 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd51";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd51_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control59()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control58(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control59();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control60(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control61(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView22()
	{
		GridView gridView = (GridView22 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView22";
		gridView.CssClass = "eletable";
		__BuildControl__control58(gridView.Columns);
		__BuildControl__control60(gridView.HeaderStyle);
		__BuildControl__control61(gridView.RowStyle);
		gridView.RowCommand += base.GridView22_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel35()
	{
		Panel panel = (Panel35 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel35";
		panel.CssClass = "eletimepnm";
		panel.Direction = ContentDirection.LeftToRight;
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.HorizontalAlign = HorizontalAlign.Left;
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		Label obj = __BuildControlLabel75();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		Label obj2 = __BuildControlLabel81();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		DropDownList obj3 = __BuildControlddlNon15DayPeakSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		DropDownList obj4 = __BuildControlddlNon15DayPeakSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		DropDownList obj5 = __BuildControlddlNon15DayPeakEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		DropDownList obj6 = __BuildControlddlNon15DayPeakEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		Button obj7 = __BuildControlbtnTimeAdd51();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    "));
		GridView obj8 = __BuildControlGridView22();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control53()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--三段式週 一 到週五 半尖峰 非夏月-->\r\n                                                     "));
		Panel obj = __BuildControlPanel36();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Panel obj2 = __BuildControlPanel35();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel282()
	{
		Label label = (Label282 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label282";
		label.Text = "週日及離峰日";
		label.Text = Convert.ToString(GetLocalResourceObject("Label163Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel283()
	{
		Label label = (Label283 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label283";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label91Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDayOffSHour()
	{
		DropDownList dropDownList = (ddlSunDayOffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDayOffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDayOffSMin()
	{
		DropDownList dropDownList = (ddlSunDayOffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDayOffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDayOffEHour()
	{
		DropDownList dropDownList = (ddlSunDayOffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDayOffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDayOffEMin()
	{
		DropDownList dropDownList = (ddlSunDayOffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDayOffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd0()
	{
		Button button = (btnTimeAdd0 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd0";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd0_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control64()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control64();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control65(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control66(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView7()
	{
		GridView gridView = (GridView7 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView7";
		gridView.CssClass = "eletable";
		__BuildControl__control63(gridView.Columns);
		__BuildControl__control65(gridView.HeaderStyle);
		__BuildControl__control66(gridView.RowStyle);
		gridView.RowCommand += base.GridView7_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel6()
	{
		Panel panel = (Panel6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel6";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel282();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel283();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlSunDayOffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlSunDayOffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlSunDayOffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlSunDayOffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd0();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control62()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--三段式週 週日離峰日 離峰 夏月-->\r\n                                                    "));
		Panel obj = __BuildControlPanel6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control52(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control53();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control62();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control51()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control52(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel94()
	{
		Label label = (Label94 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label94";
		label.Text = "週日及離峰日(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label94Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel106()
	{
		Label label = (Label106 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label106";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label92Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDayOffSHour()
	{
		DropDownList dropDownList = (ddlNonSunDayOffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDayOffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDayOffSMin()
	{
		DropDownList dropDownList = (ddlNonSunDayOffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDayOffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDayOffEHour()
	{
		DropDownList dropDownList = (ddlNonSunDayOffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDayOffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDayOffEMin()
	{
		DropDownList dropDownList = (ddlNonSunDayOffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDayOffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd01()
	{
		Button button = (btnTimeAdd01 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd01";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd01_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control71()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control70(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control71();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control72(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control73(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView28()
	{
		GridView gridView = (GridView28 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView28";
		gridView.CssClass = "eletable";
		__BuildControl__control70(gridView.Columns);
		__BuildControl__control72(gridView.HeaderStyle);
		__BuildControl__control73(gridView.RowStyle);
		gridView.RowCommand += base.GridView28_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel42()
	{
		Panel panel = (Panel42 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel42";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel94();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel106();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNonSunDayOffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNonSunDayOffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNonSunDayOffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNonSunDayOffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd01();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView28();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control69()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                        <!--三段式週 週日離峰日 離峰 非夏月-->\r\n                                                      "));
		Panel obj = __BuildControlPanel42();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel109()
	{
		Label label = (Label109 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label109";
		label.Text = "週日及離峰日(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label94Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel110()
	{
		Label label = (Label110 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label110";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label92Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDay2OffSHour()
	{
		DropDownList dropDownList = (ddlNonSunDay2OffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDay2OffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDay2OffSMin()
	{
		DropDownList dropDownList = (ddlNonSunDay2OffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDay2OffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDay2OffEHour()
	{
		DropDownList dropDownList = (ddlNonSunDay2OffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDay2OffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSunDay2OffEMin()
	{
		DropDownList dropDownList = (ddlNonSunDay2OffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSunDay2OffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd101()
	{
		Button button = (btnTimeAdd101 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd101";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd101_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control76()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control75(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control76();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control77(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control78(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView29()
	{
		GridView gridView = (GridView29 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView29";
		gridView.CssClass = "eletable";
		__BuildControl__control75(gridView.Columns);
		__BuildControl__control77(gridView.HeaderStyle);
		__BuildControl__control78(gridView.RowStyle);
		gridView.RowCommand += base.GridView29_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel43()
	{
		Panel panel = (Panel43 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel43";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel109();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel110();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNonSunDay2OffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNonSunDay2OffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNonSunDay2OffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNonSunDay2OffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd101();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView29();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control74()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                       <!--二段式 週日離峰日 離峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel43();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control68(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control69();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control74();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control67()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control68(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel276()
	{
		Label label = (Label276 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label276";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel277()
	{
		Label label = (Label277 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label277";
		label.Text = "離 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label151Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayOffSHour()
	{
		DropDownList dropDownList = (ddl15DayOffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayOffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayOffSMin()
	{
		DropDownList dropDownList = (ddl15DayOffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayOffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayOffEHour()
	{
		DropDownList dropDownList = (ddl15DayOffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayOffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayOffEMin()
	{
		DropDownList dropDownList = (ddl15DayOffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayOffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd4()
	{
		Button button = (btnTimeAdd4 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd4";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd4_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control83()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control82(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control83();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control84(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control85(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView4()
	{
		GridView gridView = (GridView4 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView4";
		gridView.CssClass = "eletable";
		__BuildControl__control82(gridView.Columns);
		__BuildControl__control84(gridView.HeaderStyle);
		__BuildControl__control85(gridView.RowStyle);
		gridView.RowCommand += base.GridView4_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel3()
	{
		Panel panel = (Panel3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel3";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel276();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel277();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddl15DayOffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15DayOffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15DayOffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15DayOffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control81()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--三段式週 一 到週五 離峰 夏月-->\r\n                                                     "));
		Panel obj = __BuildControlPanel3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel84()
	{
		Label label = (Label84 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label84";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel85()
	{
		Label label = (Label85 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label85";
		label.Text = "離 峰 時 間(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label85Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayOffSHour()
	{
		DropDownList dropDownList = (ddlNon15DayOffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayOffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayOffSMin()
	{
		DropDownList dropDownList = (ddlNon15DayOffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayOffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayOffEHour()
	{
		DropDownList dropDownList = (ddlNon15DayOffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayOffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15DayOffEMin()
	{
		DropDownList dropDownList = (ddlNon15DayOffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15DayOffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd41()
	{
		Button button = (btnTimeAdd41 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd41";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd41_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control88()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control87(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control88();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control89(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control90(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView24()
	{
		GridView gridView = (GridView24 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView24";
		gridView.CssClass = "eletable";
		__BuildControl__control87(gridView.Columns);
		__BuildControl__control89(gridView.HeaderStyle);
		__BuildControl__control90(gridView.RowStyle);
		gridView.RowCommand += base.GridView24_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel37()
	{
		Panel panel = (Panel37 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel37";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel84();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel85();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNon15DayOffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNon15DayOffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNon15DayOffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNon15DayOffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd41();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView24();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control86()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                      <!--三段式週 一 到週五 離峰 非夏月-->\r\n                                                      "));
		Panel obj = __BuildControlPanel37();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control80(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control81();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control86();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control79()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control80(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel278()
	{
		Label label = (Label278 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label278";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel279()
	{
		Label label = (Label279 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label279";
		label.Text = "半尖峰時間 (夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label13Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayHalfSHour()
	{
		DropDownList dropDownList = (ddlSatDayHalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayHalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayHalfSMin()
	{
		DropDownList dropDownList = (ddlSatDayHalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayHalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayHalfEHour()
	{
		DropDownList dropDownList = (ddlSatDayHalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayHalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayHalfEMin()
	{
		DropDownList dropDownList = (ddlSatDayHalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayHalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd2()
	{
		Button button = (btnTimeAdd2 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd2";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd2_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control95()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control94(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control95();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control96(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control97(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView5()
	{
		GridView gridView = (GridView5 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView5";
		gridView.CssClass = "eletable";
		__BuildControl__control94(gridView.Columns);
		__BuildControl__control96(gridView.HeaderStyle);
		__BuildControl__control97(gridView.RowStyle);
		gridView.RowCommand += base.GridView5_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel4()
	{
		Panel panel = (Panel4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel4";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel278();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel279();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlSatDayHalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlSatDayHalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlSatDayHalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlSatDayHalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control93()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                      <!--三段式週 週六 半尖峰 夏月-->\r\n                                                      "));
		Panel obj = __BuildControlPanel4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel86()
	{
		Label label = (Label86 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label86";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel87()
	{
		Label label = (Label87 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label87";
		label.Text = "半尖峰時間 (非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label21Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayHalfSHour()
	{
		DropDownList dropDownList = (ddlNonSatDayHalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayHalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayHalfSMin()
	{
		DropDownList dropDownList = (ddlNonSatDayHalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayHalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayHalfEHour()
	{
		DropDownList dropDownList = (ddlNonSatDayHalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayHalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayHalfEMin()
	{
		DropDownList dropDownList = (ddlNonSatDayHalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayHalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd21()
	{
		Button button = (btnTimeAdd21 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd21";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd21_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control100()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control99(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control100();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control101(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control102(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView25()
	{
		GridView gridView = (GridView25 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView25";
		gridView.CssClass = "eletable";
		__BuildControl__control99(gridView.Columns);
		__BuildControl__control101(gridView.HeaderStyle);
		__BuildControl__control102(gridView.RowStyle);
		gridView.RowCommand += base.GridView25_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel38()
	{
		Panel panel = (Panel38 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel38";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel86();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel87();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNonSatDayHalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNonSatDayHalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNonSatDayHalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNonSatDayHalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView25();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control98()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--三段式週 週六 半尖峰 非夏月-->\r\n                                                     "));
		Panel obj = __BuildControlPanel38();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control92(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control93();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control98();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control91()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control92(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel280()
	{
		Label label = (Label280 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label280";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel281()
	{
		Label label = (Label281 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label281";
		label.Text = "離 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label151Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayOffSHour()
	{
		DropDownList dropDownList = (ddlSatDayOffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayOffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayOffSMin()
	{
		DropDownList dropDownList = (ddlSatDayOffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayOffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayOffEHour()
	{
		DropDownList dropDownList = (ddlSatDayOffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayOffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDayOffEMin()
	{
		DropDownList dropDownList = (ddlSatDayOffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDayOffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd1()
	{
		Button button = (btnTimeAdd1 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd1";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd1_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control107()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control106(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control107();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control108(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control109(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView6()
	{
		GridView gridView = (GridView6 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView6";
		gridView.CssClass = "eletable";
		__BuildControl__control106(gridView.Columns);
		__BuildControl__control108(gridView.HeaderStyle);
		__BuildControl__control109(gridView.RowStyle);
		gridView.RowCommand += base.GridView6_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel5()
	{
		Panel panel = (Panel5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel5";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel280();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel281();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlSatDayOffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlSatDayOffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlSatDayOffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlSatDayOffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control105()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--三段式週 週六 離峰 夏月-->\r\n                                                    "));
		Panel obj = __BuildControlPanel5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel88()
	{
		Label label = (Label88 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label88";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel89()
	{
		Label label = (Label89 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label89";
		label.Text = "離 峰 時 間(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label85Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayOffSHour()
	{
		DropDownList dropDownList = (ddlNonSatDayOffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayOffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayOffSMin()
	{
		DropDownList dropDownList = (ddlNonSatDayOffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayOffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayOffEHour()
	{
		DropDownList dropDownList = (ddlNonSatDayOffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayOffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDayOffEMin()
	{
		DropDownList dropDownList = (ddlNonSatDayOffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDayOffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd1111()
	{
		Button button = (btnTimeAdd1111 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd1111";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd1111_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control112()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control111(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control112();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control113(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control114(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView26()
	{
		GridView gridView = (GridView26 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView26";
		gridView.CssClass = "eletable";
		__BuildControl__control111(gridView.Columns);
		__BuildControl__control113(gridView.HeaderStyle);
		__BuildControl__control114(gridView.RowStyle);
		gridView.RowCommand += base.GridView26_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel39()
	{
		Panel panel = (Panel39 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel39";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel88();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel89();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNonSatDayOffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNonSatDayOffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNonSatDayOffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNonSatDayOffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd1111();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView26();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control110()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--三段式週 週六 離峰 非夏月-->\r\n                                                    "));
		Panel obj = __BuildControlPanel39();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control104(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control105();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control110();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control103()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control104(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel284()
	{
		Label label = (Label284 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label284";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel285()
	{
		Label label = (Label285 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label285";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel286()
	{
		Label label = (Label286 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label286";
		label.Text = "夏月(指定以外日期)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label79Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfSHourE()
	{
		DropDownList dropDownList = (ddl15DayHalfSHourE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfSHourE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfSMinE()
	{
		DropDownList dropDownList = (ddl15DayHalfSMinE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfSMinE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfEHourE()
	{
		DropDownList dropDownList = (ddl15DayHalfEHourE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfEHourE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfEMinE()
	{
		DropDownList dropDownList = (ddl15DayHalfEMinE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfEMinE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd6()
	{
		Button button = (btnTimeAdd6 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd6";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd6_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control119()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control118(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control119();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control120(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control121(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView8()
	{
		GridView gridView = (GridView8 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView8";
		gridView.CssClass = "eletable";
		__BuildControl__control118(gridView.Columns);
		__BuildControl__control120(gridView.HeaderStyle);
		__BuildControl__control121(gridView.RowStyle);
		gridView.RowCommand += base.GridView8_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel7()
	{
		Panel panel = (Panel7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel7";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel284();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel285();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControlLabel286();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15DayHalfSHourE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15DayHalfSMinE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15DayHalfEHourE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj7 = __BuildControlddl15DayHalfEMinE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj8 = __BuildControlbtnTimeAdd6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj9 = __BuildControlGridView8();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control117()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--三段式可變動 周一到週五  半尖峰 夏月(指定以外日期)-->\r\n                                            "));
		Panel obj = __BuildControlPanel7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel287()
	{
		Label label = (Label287 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label287";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel288()
	{
		Label label = (Label288 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label288";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel289()
	{
		Label label = (Label289 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label289";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label289Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfSHourN()
	{
		DropDownList dropDownList = (ddl15DayHalfSHourN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfSHourN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfSMinN()
	{
		DropDownList dropDownList = (ddl15DayHalfSMinN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfSMinN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfEHourN()
	{
		DropDownList dropDownList = (ddl15DayHalfEHourN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfEHourN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15DayHalfEMinN()
	{
		DropDownList dropDownList = (ddl15DayHalfEMinN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15DayHalfEMinN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd7()
	{
		Button button = (btnTimeAdd7 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd7";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd7_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control124()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control123(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control124();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control125(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control126(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView9()
	{
		GridView gridView = (GridView9 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView9";
		gridView.CssClass = "eletable";
		__BuildControl__control123(gridView.Columns);
		__BuildControl__control125(gridView.HeaderStyle);
		__BuildControl__control126(gridView.RowStyle);
		gridView.RowCommand += base.GridView9_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel8()
	{
		Panel panel = (Panel8 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel8";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel287();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel288();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControlLabel289();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15DayHalfSHourN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15DayHalfSMinN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15DayHalfEHourN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj7 = __BuildControlddl15DayHalfEMinN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj8 = __BuildControlbtnTimeAdd7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj9 = __BuildControlGridView9();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control122()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--三段式可變動 周一到週五  半尖峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel8();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control116(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control117();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control122();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control115()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control116(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel290()
	{
		Label label = (Label290 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label290";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel292()
	{
		Label label = (Label292 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label292";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel291()
	{
		Label label = (Label291 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label291";
		label.Text = "尖 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label137Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2PeakSHour()
	{
		DropDownList dropDownList = (ddl15Day2PeakSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2PeakSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2PeakSMin()
	{
		DropDownList dropDownList = (ddl15Day2PeakSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2PeakSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2PeakEHour()
	{
		DropDownList dropDownList = (ddl15Day2PeakEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2PeakEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2PeakEMin()
	{
		DropDownList dropDownList = (ddl15Day2PeakEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2PeakEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd8()
	{
		Button button = (btnTimeAdd8 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd8";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd8_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control131()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control130(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control131();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control132(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control133(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView10()
	{
		GridView gridView = (GridView10 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView10";
		gridView.CssClass = "eletable";
		__BuildControl__control130(gridView.Columns);
		__BuildControl__control132(gridView.HeaderStyle);
		__BuildControl__control133(gridView.RowStyle);
		gridView.RowCommand += base.GridView10_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel9()
	{
		Panel panel = (Panel9 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel9";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel290();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel292();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControlLabel291();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15Day2PeakSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15Day2PeakSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15Day2PeakEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj7 = __BuildControlddl15Day2PeakEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj8 = __BuildControlbtnTimeAdd8();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj9 = __BuildControlGridView10();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control129()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--二段式 周一到週五  尖峰 夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel9();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel55()
	{
		Label label = (Label55 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label55";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel56()
	{
		Label label = (Label56 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label56";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel74()
	{
		Label label = (Label74 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label74";
		label.Text = "尖 峰 時 間(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label81Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2PeakSHour()
	{
		DropDownList dropDownList = (ddlNon15Day2PeakSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2PeakSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2PeakSMin()
	{
		DropDownList dropDownList = (ddlNon15Day2PeakSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2PeakSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2PeakEHour()
	{
		DropDownList dropDownList = (ddlNon15Day2PeakEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2PeakEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2PeakEMin()
	{
		DropDownList dropDownList = (ddlNon15Day2PeakEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2PeakEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd81()
	{
		Button button = (btnTimeAdd81 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd81";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd81_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control136()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control135(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control136();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control137(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control138(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView21()
	{
		GridView gridView = (GridView21 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView21";
		gridView.CssClass = "eletable";
		__BuildControl__control135(gridView.Columns);
		__BuildControl__control137(gridView.HeaderStyle);
		__BuildControl__control138(gridView.RowStyle);
		gridView.RowCommand += base.GridView21_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel34()
	{
		Panel panel = (Panel34 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel34";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel55();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel56();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControlLabel74();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNon15Day2PeakSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNon15Day2PeakSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNon15Day2PeakEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj7 = __BuildControlddlNon15Day2PeakEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj8 = __BuildControlbtnTimeAdd81();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj9 = __BuildControlGridView21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control134()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周一到週五  尖峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel34();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control128(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control129();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control134();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control127()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control128(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel16()
	{
		Label label = (Label16 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label16";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel17()
	{
		Label label = (Label17 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label17";
		label.Text = "半尖峰時間(夏月) ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfSHour()
	{
		DropDownList dropDownList = (ddl15Day2HalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfSMin()
	{
		DropDownList dropDownList = (ddl15Day2HalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfEHour()
	{
		DropDownList dropDownList = (ddl15Day2HalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfEMin()
	{
		DropDownList dropDownList = (ddl15Day2HalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd13()
	{
		Button button = (btnTimeAdd13 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd13";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd13_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control143()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control142(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control143();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control144(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control145(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView17()
	{
		GridView gridView = (GridView17 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView17";
		gridView.CssClass = "eletable";
		__BuildControl__control142(gridView.Columns);
		__BuildControl__control144(gridView.HeaderStyle);
		__BuildControl__control145(gridView.RowStyle);
		gridView.RowCommand += base.GridView17_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel30()
	{
		Panel panel = (Panel30 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel30";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel16();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel17();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddl15Day2HalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15Day2HalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15Day2HalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15Day2HalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView17();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control141()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周一到週五  半尖峰 夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel30();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel1()
	{
		Label label = (Label1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label1";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel2()
	{
		Label label = (Label2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label2";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel3()
	{
		Label label = (Label3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label3";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfSHourN()
	{
		DropDownList dropDownList = (ddl15Day2HalfSHourN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfSHourN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfSMinN()
	{
		DropDownList dropDownList = (ddl15Day2HalfSMinN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfSMinN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfEHourN()
	{
		DropDownList dropDownList = (ddl15Day2HalfEHourN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfEHourN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfEMinN()
	{
		DropDownList dropDownList = (ddl15Day2HalfEMinN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfEMinN";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd17()
	{
		Button button = (btnTimeAdd17 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd17";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd17_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control148()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control147(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control148();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control149(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control150(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView11()
	{
		GridView gridView = (GridView11 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView11";
		gridView.CssClass = "eletable";
		__BuildControl__control147(gridView.Columns);
		__BuildControl__control149(gridView.HeaderStyle);
		__BuildControl__control150(gridView.RowStyle);
		gridView.RowCommand += base.GridView11_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel12()
	{
		Panel panel = (Panel12 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel12";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControlLabel3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15Day2HalfSHourN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15Day2HalfSMinN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15Day2HalfEHourN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj7 = __BuildControlddl15Day2HalfEMinN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj8 = __BuildControlbtnTimeAdd17();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj9 = __BuildControlGridView11();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control146()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周一到週五  半尖峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel12();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control140(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control141();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control146();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control139()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control140(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel14()
	{
		Label label = (Label14 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label14";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel15()
	{
		Label label = (Label15 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label15";
		label.Text = "離 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label151Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2OffSHour()
	{
		DropDownList dropDownList = (ddl15Day2OffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2OffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2OffSMin()
	{
		DropDownList dropDownList = (ddl15Day2OffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2OffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2OffEHour()
	{
		DropDownList dropDownList = (ddl15Day2OffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2OffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2OffEMin()
	{
		DropDownList dropDownList = (ddl15Day2OffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2OffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd14()
	{
		Button button = (btnTimeAdd14 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd14";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd14_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control155()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control154(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control155();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control156(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control157(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView16()
	{
		GridView gridView = (GridView16 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView16";
		gridView.CssClass = "eletable";
		__BuildControl__control154(gridView.Columns);
		__BuildControl__control156(gridView.HeaderStyle);
		__BuildControl__control157(gridView.RowStyle);
		gridView.RowCommand += base.GridView16_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel29()
	{
		Panel panel = (Panel29 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel29";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel14();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel15();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddl15Day2OffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15Day2OffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15Day2OffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15Day2OffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd14();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView16();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control153()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                      <!--二段式 周一到週五  離峰 夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel29();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel24()
	{
		Label label = (Label24 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label24";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel26()
	{
		Label label = (Label26 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label26";
		label.Text = "離 峰 時 間(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label85Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2OffSHour()
	{
		DropDownList dropDownList = (ddlNon15Day2OffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2OffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2OffSMin()
	{
		DropDownList dropDownList = (ddlNon15Day2OffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2OffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2OffEHour()
	{
		DropDownList dropDownList = (ddlNon15Day2OffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2OffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNon15Day2OffEMin()
	{
		DropDownList dropDownList = (ddlNon15Day2OffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNon15Day2OffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd141()
	{
		Button button = (btnTimeAdd141 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd141";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd141_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control160()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control159(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control160();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control161(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control162(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView20()
	{
		GridView gridView = (GridView20 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView20";
		gridView.CssClass = "eletable";
		__BuildControl__control159(gridView.Columns);
		__BuildControl__control161(gridView.HeaderStyle);
		__BuildControl__control162(gridView.RowStyle);
		gridView.RowCommand += base.GridView20_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel33()
	{
		Panel panel = (Panel33 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel33";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel24();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel26();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNon15Day2OffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNon15Day2OffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNon15Day2OffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNon15Day2OffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd141();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control158()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周一到週五  離峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel33();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control152(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control153();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control158();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control151()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control152(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel12()
	{
		Label label = (Label12 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label12";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel13()
	{
		Label label = (Label13 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label13";
		label.Text = "半尖峰時間 (夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label13Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2HalfSHour()
	{
		DropDownList dropDownList = (ddlSatDay2HalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2HalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2HalfSMin()
	{
		DropDownList dropDownList = (ddlSatDay2HalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2HalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2HalfEHour()
	{
		DropDownList dropDownList = (ddlSatDay2HalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2HalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2HalfEMin()
	{
		DropDownList dropDownList = (ddlSatDay2HalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2HalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd12()
	{
		Button button = (btnTimeAdd12 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd12";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd12_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control167()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control166(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control167();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control168(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control169(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView15()
	{
		GridView gridView = (GridView15 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView15";
		gridView.CssClass = "eletable";
		__BuildControl__control166(gridView.Columns);
		__BuildControl__control168(gridView.HeaderStyle);
		__BuildControl__control169(gridView.RowStyle);
		gridView.RowCommand += base.GridView15_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel17()
	{
		Panel panel = (Panel17 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel17";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel12();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlSatDay2HalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlSatDay2HalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlSatDay2HalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlSatDay2HalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd12();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView15();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control165()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周六  半尖峰 夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel17();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel20()
	{
		Label label = (Label20 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label20";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel21()
	{
		Label label = (Label21 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label21";
		label.Text = "半尖峰時間(非夏月) ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label21Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2HalfSHour()
	{
		DropDownList dropDownList = (ddlNonSatDay2HalfSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2HalfSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2HalfSMin()
	{
		DropDownList dropDownList = (ddlNonSatDay2HalfSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2HalfSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2HalfEHour()
	{
		DropDownList dropDownList = (ddlNonSatDay2HalfEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2HalfEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2HalfEMin()
	{
		DropDownList dropDownList = (ddlNonSatDay2HalfEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2HalfEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd121()
	{
		Button button = (btnTimeAdd121 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd121";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd121_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control172()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control171(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control172();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control173(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control174(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView18()
	{
		GridView gridView = (GridView18 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView18";
		gridView.CssClass = "eletable";
		__BuildControl__control171(gridView.Columns);
		__BuildControl__control173(gridView.HeaderStyle);
		__BuildControl__control174(gridView.RowStyle);
		gridView.RowCommand += base.GridView18_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel31()
	{
		Panel panel = (Panel31 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel31";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNonSatDay2HalfSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNonSatDay2HalfSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNonSatDay2HalfEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNonSatDay2HalfEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd121();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView18();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control170()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周六  半尖峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel31();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control164(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control165();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control170();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control163()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control164(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel10()
	{
		Label label = (Label10 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label10";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel11()
	{
		Label label = (Label11 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label11";
		label.Text = "離 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label91Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2OffSHour()
	{
		DropDownList dropDownList = (ddlSatDay2OffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2OffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2OffSMin()
	{
		DropDownList dropDownList = (ddlSatDay2OffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2OffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2OffEHour()
	{
		DropDownList dropDownList = (ddlSatDay2OffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2OffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSatDay2OffEMin()
	{
		DropDownList dropDownList = (ddlSatDay2OffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSatDay2OffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd11()
	{
		Button button = (btnTimeAdd11 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd11";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd11_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control179()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control178(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control179();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control180(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control181(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView14()
	{
		GridView gridView = (GridView14 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView14";
		gridView.CssClass = "eletable";
		__BuildControl__control178(gridView.Columns);
		__BuildControl__control180(gridView.HeaderStyle);
		__BuildControl__control181(gridView.RowStyle);
		gridView.RowCommand += base.GridView14_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel16()
	{
		Panel panel = (Panel16 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel16";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel10();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel11();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlSatDay2OffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlSatDay2OffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlSatDay2OffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlSatDay2OffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd11();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView14();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control177()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周六  離峰 夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel16();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel22()
	{
		Label label = (Label22 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label22";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel23()
	{
		Label label = (Label23 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label23";
		label.Text = "離 峰 時 間(非夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label85Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2OffSHour()
	{
		DropDownList dropDownList = (ddlNonSatDay2OffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2OffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2OffSMin()
	{
		DropDownList dropDownList = (ddlNonSatDay2OffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2OffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2OffEHour()
	{
		DropDownList dropDownList = (ddlNonSatDay2OffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2OffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNonSatDay2OffEMin()
	{
		DropDownList dropDownList = (ddlNonSatDay2OffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNonSatDay2OffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd111()
	{
		Button button = (btnTimeAdd111 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd111";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd111_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control184()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control183(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control184();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control185(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control186(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView19()
	{
		GridView gridView = (GridView19 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView19";
		gridView.CssClass = "eletable";
		__BuildControl__control183(gridView.Columns);
		__BuildControl__control185(gridView.HeaderStyle);
		__BuildControl__control186(gridView.RowStyle);
		gridView.RowCommand += base.GridView19_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel32()
	{
		Panel panel = (Panel32 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel32";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel22();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel23();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlNonSatDay2OffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlNonSatDay2OffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlNonSatDay2OffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlNonSatDay2OffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd111();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView19();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control182()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--二段式 周六  離峰 非夏月-->\r\n                                            "));
		Panel obj = __BuildControlPanel32();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control176(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control177();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control182();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control175()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control176(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel4()
	{
		Label label = (Label4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label4";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel5()
	{
		Label label = (Label5 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label5";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel6()
	{
		Label label = (Label6 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label6";
		label.Text = "夏月(指定以外日期)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label79Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfSHourE()
	{
		DropDownList dropDownList = (ddl15Day2HalfSHourE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfSHourE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfSMinE()
	{
		DropDownList dropDownList = (ddl15Day2HalfSMinE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfSMinE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfEHourE()
	{
		DropDownList dropDownList = (ddl15Day2HalfEHourE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfEHourE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddl15Day2HalfEMinE()
	{
		DropDownList dropDownList = (ddl15Day2HalfEMinE = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddl15Day2HalfEMinE";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd16()
	{
		Button button = (btnTimeAdd16 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd16";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd16_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control191()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control190(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control191();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control192(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control193(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView12()
	{
		GridView gridView = (GridView12 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView12";
		gridView.CssClass = "eletable";
		__BuildControl__control190(gridView.Columns);
		__BuildControl__control192(gridView.HeaderStyle);
		__BuildControl__control193(gridView.RowStyle);
		gridView.RowCommand += base.GridView12_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel14()
	{
		Panel panel = (Panel14 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel14";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj3 = __BuildControlLabel6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddl15Day2HalfSHourE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddl15Day2HalfSMinE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddl15Day2HalfEHourE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj7 = __BuildControlddl15Day2HalfEMinE();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj8 = __BuildControlbtnTimeAdd16();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj9 = __BuildControlGridView12();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control189()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                     <!--三段式可變動 周一到週五  半尖峰 夏月(指定以外日期)-->\r\n                                            "));
		Panel obj = __BuildControlPanel14();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel8()
	{
		Label label = (Label8 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label8";
		label.Text = "週日及離峰日";
		label.Text = Convert.ToString(GetLocalResourceObject("Label163Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel9()
	{
		Label label = (Label9 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label9";
		label.Text = "離 峰 時 間(夏月)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label91Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDay2OffSHour()
	{
		DropDownList dropDownList = (ddlSunDay2OffSHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDay2OffSHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDay2OffSMin()
	{
		DropDownList dropDownList = (ddlSunDay2OffSMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDay2OffSMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDay2OffEHour()
	{
		DropDownList dropDownList = (ddlSunDay2OffEHour = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDay2OffEHour";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlSunDay2OffEMin()
	{
		DropDownList dropDownList = (ddlSunDay2OffEMin = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlSunDay2OffEMin";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnTimeAdd10()
	{
		Button button = (btnTimeAdd10 = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnTimeAdd10";
		button.Text = "新增";
		button.Text = Convert.ToString(GetLocalResourceObject("btnAssignAddResource1.Text"), CultureInfo.CurrentCulture);
		button.Click += base.btnTimeAdd10_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control196()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.CommandName = "Del";
		buttonField.Text = "Delete";
		buttonField.HeaderText = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.HeaderText"), CultureInfo.CurrentCulture);
		buttonField.Text = Convert.ToString(GetLocalResourceObject("ButtonFieldResource1.Text"), CultureInfo.CurrentCulture);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control195(DataControlFieldCollection __ctrl)
	{
		ButtonField field = __BuildControl__control196();
		__ctrl.Add(field);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control197(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 204, 238);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control198(TableItemStyle __ctrl)
	{
		__ctrl.Font.Size = new FontUnit(new Unit(10.0, UnitType.Point));
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView13()
	{
		GridView gridView = (GridView13 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView13";
		gridView.CssClass = "eletable";
		__BuildControl__control195(gridView.Columns);
		__BuildControl__control197(gridView.HeaderStyle);
		__BuildControl__control198(gridView.RowStyle);
		gridView.RowCommand += base.GridView13_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel15()
	{
		Panel panel = (Panel15 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel15";
		panel.CssClass = "eletimepnm";
		panel.Height = new Unit(80.0, UnitType.Pixel);
		panel.ScrollBars = ScrollBars.Vertical;
		panel.Width = new Unit(500.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj = __BuildControlLabel8();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Label obj2 = __BuildControlLabel9();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj3 = __BuildControlddlSunDay2OffSHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj4 = __BuildControlddlSunDay2OffSMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj5 = __BuildControlddlSunDay2OffEHour();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		DropDownList obj6 = __BuildControlddlSunDay2OffEMin();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		Button obj7 = __BuildControlbtnTimeAdd10();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                "));
		GridView obj8 = __BuildControlGridView13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control194()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <!--二段式 週日離峰日 離峰 -->\r\n                                            "));
		Panel obj = __BuildControlPanel15();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control188(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control189();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control194();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control187()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control188(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control38(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control39();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control51();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control67();
		__ctrl.Add(row3);
		TableRow row4 = __BuildControl__control79();
		__ctrl.Add(row4);
		TableRow row5 = __BuildControl__control91();
		__ctrl.Add(row5);
		TableRow row6 = __BuildControl__control103();
		__ctrl.Add(row6);
		TableRow row7 = __BuildControl__control115();
		__ctrl.Add(row7);
		TableRow row8 = __BuildControl__control127();
		__ctrl.Add(row8);
		TableRow row9 = __BuildControl__control139();
		__ctrl.Add(row9);
		TableRow row10 = __BuildControl__control151();
		__ctrl.Add(row10);
		TableRow row11 = __BuildControl__control163();
		__ctrl.Add(row11);
		TableRow row12 = __BuildControl__control175();
		__ctrl.Add(row12);
		TableRow row13 = __BuildControl__control187();
		__ctrl.Add(row13);
	}

	[DebuggerNonUserCode]
	private Table __BuildControlTable1()
	{
		Table table = (Table1 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "Table1";
		table.Width = new Unit(1080.0, UnitType.Pixel);
		table.BorderWidth = new Unit(5.0, UnitType.Pixel);
		table.BorderColor = Color.FromArgb(51, 102, 153);
		table.BorderStyle = BorderStyle.Groove;
		table.Font.Overline = false;
		__BuildControl__control38(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel28()
	{
		Panel panel = (Panel28 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel28";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                            \r\n                    \r\n\r\n                                           \r\n                                           \r\n                                          \r\n                                           \r\n                                           \r\n                                           \r\n                                           \r\n                                            \r\n                                            \r\n                                            \r\n                                        "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel13()
	{
		Panel panel = (Panel13 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel13";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Panel obj = __BuildControlPanel40();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        \r\n                                        <br/>\r\n                                        "));
		Panel obj2 = __BuildControlPanel18();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Table obj3 = __BuildControlTable1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
		Panel obj4 = __BuildControlPanel28();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel31()
	{
		Label label = (Label31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label31";
		label.Text = "分 類";
		label.Text = Convert.ToString(GetLocalResourceObject("Label31Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel30()
	{
		Label label = (Label30 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label30";
		label.Text = "高壓供電";
		label.Text = Convert.ToString(GetLocalResourceObject("Label30Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel28()
	{
		Label label = (Label28 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label28";
		label.Text = "夏\r\n            月 (6月1日至9月30日)";
		label.Width = new Unit(60.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label28Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel29()
	{
		Label label = (Label29 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label29";
		label.Text = "非夏月(夏月以外時間) ";
		label.Width = new Unit(60.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label100Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel32()
	{
		Label label = (Label32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label32";
		label.Text = "三段式(尖峰時間可變動) ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label32Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel33()
	{
		Label label = (Label33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label33";
		label.Text = "基本電費";
		label.Text = Convert.ToString(GetLocalResourceObject("Label33Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel35()
	{
		Label label = (Label35 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label35";
		label.Text = "經 常 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label54Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel39()
	{
		Label label = (Label39 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label39";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox1()
	{
		TextBox textBox = (TextBox1 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox1";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox13()
	{
		TextBox textBox = (TextBox13 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox13";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel36()
	{
		Label label = (Label36 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label36";
		label.Text = "非 夏 月 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label36Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel40()
	{
		Label label = (Label40 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label40";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox2()
	{
		TextBox textBox = (TextBox2 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox2";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox14()
	{
		TextBox textBox = (TextBox14 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox14";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel37()
	{
		Label label = (Label37 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label37";
		label.Text = "週\r\n            六 半 尖 峰 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label37Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel41()
	{
		Label label = (Label41 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label41";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox3()
	{
		TextBox textBox = (TextBox3 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox3";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox15()
	{
		TextBox textBox = (TextBox15 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox15";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel38()
	{
		Label label = (Label38 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label38";
		label.Text = "離 峰 契 約 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label38Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel42()
	{
		Label label = (Label42 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label42";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox4()
	{
		TextBox textBox = (TextBox4 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox4";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox16()
	{
		TextBox textBox = (TextBox16 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox16";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel34()
	{
		Label label = (Label34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label34";
		label.Text = "流動電費";
		label.Text = Convert.ToString(GetLocalResourceObject("Label34Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel57()
	{
		Label label = (Label57 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label57";
		label.Text = "週 一 到週五";
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel58()
	{
		Label label = (Label58 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label58";
		label.Text = "尖 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label311Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel77()
	{
		Label label = (Label77 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label77";
		label.Text = "夏月(指定30天)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label77Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak31()
	{
		Label label = (Summer15_Peak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak32()
	{
		Label label = (Summer15_Peak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak33()
	{
		Label label = (Summer15_Peak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak34()
	{
		Label label = (Summer15_Peak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel43()
	{
		Label label = (Label43 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label43";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox5()
	{
		TextBox textBox = (TextBox5 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox5";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox17()
	{
		TextBox textBox = (TextBox17 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox17";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel61()
	{
		Label label = (Label61 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label61";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel78()
	{
		Label label = (Label78 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label78";
		label.Text = "夏月(指定30天)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label77Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak31()
	{
		Label label = (Summer15_HalfPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak32()
	{
		Label label = (Summer15_HalfPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak33()
	{
		Label label = (Summer15_HalfPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak34()
	{
		Label label = (Summer15_HalfPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel44()
	{
		Label label = (Label44 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label44";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox6()
	{
		TextBox textBox = (TextBox6 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox6";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox18()
	{
		TextBox textBox = (TextBox18 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox18";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel79()
	{
		Label label = (Label79 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label79";
		label.Text = "夏月(指定以外日期)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label79Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeakE1()
	{
		Label label = (Summer15_HalfPeakE1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeakE1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeakE2()
	{
		Label label = (Summer15_HalfPeakE2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeakE2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeakE3()
	{
		Label label = (Summer15_HalfPeakE3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeakE3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeakE4()
	{
		Label label = (Summer15_HalfPeakE4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeakE4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel45()
	{
		Label label = (Label45 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label45";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox7()
	{
		TextBox textBox = (TextBox7 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox7";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox19()
	{
		TextBox textBox = (TextBox19 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox19";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel80()
	{
		Label label = (Label80 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label80";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak31()
	{
		Label label = (NonSummer15_HalfPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak32()
	{
		Label label = (NonSummer15_HalfPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak33()
	{
		Label label = (NonSummer15_HalfPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak34()
	{
		Label label = (NonSummer15_HalfPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel46()
	{
		Label label = (Label46 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label46";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox8()
	{
		TextBox textBox = (TextBox8 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox8";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox20()
	{
		TextBox textBox = (TextBox20 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox20";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel66()
	{
		Label label = (Label66 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label66";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel294()
	{
		Label label = (Label294 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label294";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak331()
	{
		Label label = (Summer15_OffPeak331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak331";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak332()
	{
		Label label = (Summer15_OffPeak332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak332";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak333()
	{
		Label label = (Summer15_OffPeak333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak333";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak334()
	{
		Label label = (Summer15_OffPeak334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak334";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel47()
	{
		Label label = (Label47 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label47";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox9()
	{
		TextBox textBox = (TextBox9 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox9";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox21()
	{
		TextBox textBox = (TextBox21 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox21";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel293()
	{
		Label label = (Label293 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label293";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak3331()
	{
		Label label = (NonSummer15_OffPeak3331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak3331";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak3332()
	{
		Label label = (NonSummer15_OffPeak3332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak3332";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak3333()
	{
		Label label = (NonSummer15_OffPeak3333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak3333";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak3334()
	{
		Label label = (NonSummer15_OffPeak3334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak3334";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel300()
	{
		Label label = (Label300 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label300";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox116()
	{
		TextBox textBox = (TextBox116 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox116";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox117()
	{
		TextBox textBox = (TextBox117 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox117";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel71()
	{
		Label label = (Label71 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label71";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel76()
	{
		Label label = (Label76 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label76";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel295()
	{
		Label label = (Label295 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label295";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak331()
	{
		Label label = (Summer6_HalfPeak331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak331";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak332()
	{
		Label label = (Summer6_HalfPeak332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak332";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak333()
	{
		Label label = (Summer6_HalfPeak333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak333";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak334()
	{
		Label label = (Summer6_HalfPeak334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak334";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel48()
	{
		Label label = (Label48 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label48";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox10()
	{
		TextBox textBox = (TextBox10 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox10";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox22()
	{
		TextBox textBox = (TextBox22 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox22";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel298()
	{
		Label label = (Label298 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label298";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak3331()
	{
		Label label = (NonSummer6_HalfPeak3331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak3331";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak3332()
	{
		Label label = (NonSummer6_HalfPeak3332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak3332";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak3333()
	{
		Label label = (NonSummer6_HalfPeak3333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak3333";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak3334()
	{
		Label label = (NonSummer6_HalfPeak3334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak3334";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel299()
	{
		Label label = (Label299 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label299";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox118()
	{
		TextBox textBox = (TextBox118 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox118";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox119()
	{
		TextBox textBox = (TextBox119 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox119";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel69()
	{
		Label label = (Label69 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label69";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel297()
	{
		Label label = (Label297 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label297";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak331()
	{
		Label label = (Summer6_OffPeak331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak331";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak332()
	{
		Label label = (Summer6_OffPeak332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak332";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak333()
	{
		Label label = (Summer6_OffPeak333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak333";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak334()
	{
		Label label = (Summer6_OffPeak334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak334";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel49()
	{
		Label label = (Label49 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label49";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox11()
	{
		TextBox textBox = (TextBox11 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox11";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox23()
	{
		TextBox textBox = (TextBox23 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox23";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel296()
	{
		Label label = (Label296 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label296";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak3331()
	{
		Label label = (NonSummer6_OffPeak3331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak3331";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak3332()
	{
		Label label = (NonSummer6_OffPeak3332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak3332";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak3333()
	{
		Label label = (NonSummer6_OffPeak3333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak3333";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak3334()
	{
		Label label = (NonSummer6_OffPeak3334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak3334";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel301()
	{
		Label label = (Label301 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label301";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox120()
	{
		TextBox textBox = (TextBox120 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox120";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox121()
	{
		TextBox textBox = (TextBox121 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox121";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel73()
	{
		Label label = (Label73 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label73";
		label.Text = "週日及離峰日";
		label.Text = Convert.ToString(GetLocalResourceObject("Label163Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel70()
	{
		Label label = (Label70 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label70";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel324()
	{
		Label label = (Label324 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label324";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak331()
	{
		Label label = (Summer7_OffPeak331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak331";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak332()
	{
		Label label = (Summer7_OffPeak332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak332";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak333()
	{
		Label label = (Summer7_OffPeak333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak333";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak334()
	{
		Label label = (Summer7_OffPeak334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak334";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel67()
	{
		Label label = (Label67 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label67";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox12()
	{
		TextBox textBox = (TextBox12 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox12";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel325()
	{
		Label label = (Label325 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label325";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak331()
	{
		Label label = (NonSummer7_OffPeak331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak331";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak332()
	{
		Label label = (NonSummer7_OffPeak332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak332";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak333()
	{
		Label label = (NonSummer7_OffPeak333 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak333";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak334()
	{
		Label label = (NonSummer7_OffPeak334 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak334";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel330()
	{
		Label label = (Label330 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label330";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox24()
	{
		TextBox textBox = (TextBox24 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox24";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel19()
	{
		Panel panel = (Panel19 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel19";
		panel.Direction = ContentDirection.LeftToRight;
		panel.HorizontalAlign = HorizontalAlign.Left;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <table class=\"PCMtable\">\r\n                                                        <tr>\r\n                                                            <td colspan=\"7\" rowspan=\"2\">\r\n                                                                "));
		Label obj = __BuildControlLabel31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td colspan=\"2\">\r\n                                                                "));
		Label obj2 = __BuildControlLabel30();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj3 = __BuildControlLabel28();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		Label obj4 = __BuildControlLabel29();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"16\">\r\n                                                                "));
		Label obj5 = __BuildControlLabel32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td rowspan=\"4\">\r\n                                                                "));
		Label obj6 = __BuildControlLabel33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td colspan=\"4\" s>\r\n                                                                "));
		Label obj7 = __BuildControlLabel35();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj8 = __BuildControlLabel39();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj9 = __BuildControlTextBox1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj10 = __BuildControlTextBox13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td colspan=\"4\">\r\n                                                                "));
		Label obj11 = __BuildControlLabel36();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj12 = __BuildControlLabel40();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj13 = __BuildControlTextBox2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj14 = __BuildControlTextBox14();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td colspan=\"4\">\r\n                                                                "));
		Label obj15 = __BuildControlLabel37();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj16 = __BuildControlLabel41();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj17 = __BuildControlTextBox3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj18 = __BuildControlTextBox15();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td colspan=\"4\">\r\n                                                                "));
		Label obj19 = __BuildControlLabel38();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj20 = __BuildControlLabel42();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj21 = __BuildControlTextBox4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj22 = __BuildControlTextBox16();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"12\">\r\n                                                                "));
		Label obj23 = __BuildControlLabel34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td rowspan=\"6\">\r\n                                                                "));
		Label obj24 = __BuildControlLabel57();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj25 = __BuildControlLabel58();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj26 = __BuildControlLabel77();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj27 = __BuildControlSummer15_Peak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj27);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj28 = __BuildControlSummer15_Peak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj28);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj29 = __BuildControlSummer15_Peak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj29);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj30 = __BuildControlSummer15_Peak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj30);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj31 = __BuildControlLabel43();
		((IParserAccessor)panel).AddParsedSubObject((object)obj31);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj32 = __BuildControlTextBox5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj32);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj33 = __BuildControlTextBox17();
		((IParserAccessor)panel).AddParsedSubObject((object)obj33);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"3\">\r\n                                                                "));
		Label obj34 = __BuildControlLabel61();
		((IParserAccessor)panel).AddParsedSubObject((object)obj34);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj35 = __BuildControlLabel78();
		((IParserAccessor)panel).AddParsedSubObject((object)obj35);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj36 = __BuildControlSummer15_HalfPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj36);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj37 = __BuildControlSummer15_HalfPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj37);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj38 = __BuildControlSummer15_HalfPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj38);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj39 = __BuildControlSummer15_HalfPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj39);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj40 = __BuildControlLabel44();
		((IParserAccessor)panel).AddParsedSubObject((object)obj40);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj41 = __BuildControlTextBox6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj41);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj42 = __BuildControlTextBox18();
		((IParserAccessor)panel).AddParsedSubObject((object)obj42);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj43 = __BuildControlLabel79();
		((IParserAccessor)panel).AddParsedSubObject((object)obj43);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj44 = __BuildControlSummer15_HalfPeakE1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj44);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj45 = __BuildControlSummer15_HalfPeakE2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj45);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj46 = __BuildControlSummer15_HalfPeakE3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj46);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj47 = __BuildControlSummer15_HalfPeakE4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj47);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj48 = __BuildControlLabel45();
		((IParserAccessor)panel).AddParsedSubObject((object)obj48);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj49 = __BuildControlTextBox7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj49);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj50 = __BuildControlTextBox19();
		((IParserAccessor)panel).AddParsedSubObject((object)obj50);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj51 = __BuildControlLabel80();
		((IParserAccessor)panel).AddParsedSubObject((object)obj51);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj52 = __BuildControlNonSummer15_HalfPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj52);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj53 = __BuildControlNonSummer15_HalfPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj53);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj54 = __BuildControlNonSummer15_HalfPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj54);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                "));
		Label obj55 = __BuildControlNonSummer15_HalfPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj55);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj56 = __BuildControlLabel46();
		((IParserAccessor)panel).AddParsedSubObject((object)obj56);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj57 = __BuildControlTextBox8();
		((IParserAccessor)panel).AddParsedSubObject((object)obj57);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj58 = __BuildControlTextBox20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj58);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"2\">\r\n                                                                "));
		Label obj59 = __BuildControlLabel66();
		((IParserAccessor)panel).AddParsedSubObject((object)obj59);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                <br />\r\n                                                                <br />\r\n                                                                "));
		Label obj60 = __BuildControlLabel294();
		((IParserAccessor)panel).AddParsedSubObject((object)obj60);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj61 = __BuildControlSummer15_OffPeak331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj61);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj62 = __BuildControlSummer15_OffPeak332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj62);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj63 = __BuildControlSummer15_OffPeak333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj63);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj64 = __BuildControlSummer15_OffPeak334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj64);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                <br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj65 = __BuildControlLabel47();
		((IParserAccessor)panel).AddParsedSubObject((object)obj65);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj66 = __BuildControlTextBox9();
		((IParserAccessor)panel).AddParsedSubObject((object)obj66);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj67 = __BuildControlTextBox21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj67);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj68 = __BuildControlLabel293();
		((IParserAccessor)panel).AddParsedSubObject((object)obj68);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj69 = __BuildControlNonSummer15_OffPeak3331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj69);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj70 = __BuildControlNonSummer15_OffPeak3332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj70);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj71 = __BuildControlNonSummer15_OffPeak3333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj71);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj72 = __BuildControlNonSummer15_OffPeak3334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj72);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                <br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj73 = __BuildControlLabel300();
		((IParserAccessor)panel).AddParsedSubObject((object)obj73);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj74 = __BuildControlTextBox116();
		((IParserAccessor)panel).AddParsedSubObject((object)obj74);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj75 = __BuildControlTextBox117();
		((IParserAccessor)panel).AddParsedSubObject((object)obj75);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"4\">\r\n                                                                "));
		Label obj76 = __BuildControlLabel71();
		((IParserAccessor)panel).AddParsedSubObject((object)obj76);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td rowspan=\"2\">\r\n                                                                "));
		Label obj77 = __BuildControlLabel76();
		((IParserAccessor)panel).AddParsedSubObject((object)obj77);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj78 = __BuildControlLabel295();
		((IParserAccessor)panel).AddParsedSubObject((object)obj78);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                      \r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj79 = __BuildControlSummer6_HalfPeak331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj79);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj80 = __BuildControlSummer6_HalfPeak332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj80);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj81 = __BuildControlSummer6_HalfPeak333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj81);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj82 = __BuildControlSummer6_HalfPeak334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj82);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj83 = __BuildControlLabel48();
		((IParserAccessor)panel).AddParsedSubObject((object)obj83);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj84 = __BuildControlTextBox10();
		((IParserAccessor)panel).AddParsedSubObject((object)obj84);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                "));
		TextBox obj85 = __BuildControlTextBox22();
		((IParserAccessor)panel).AddParsedSubObject((object)obj85);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj86 = __BuildControlLabel298();
		((IParserAccessor)panel).AddParsedSubObject((object)obj86);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj87 = __BuildControlNonSummer6_HalfPeak3331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj87);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj88 = __BuildControlNonSummer6_HalfPeak3332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj88);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj89 = __BuildControlNonSummer6_HalfPeak3333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj89);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj90 = __BuildControlNonSummer6_HalfPeak3334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj90);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj91 = __BuildControlLabel299();
		((IParserAccessor)panel).AddParsedSubObject((object)obj91);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj92 = __BuildControlTextBox118();
		((IParserAccessor)panel).AddParsedSubObject((object)obj92);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj93 = __BuildControlTextBox119();
		((IParserAccessor)panel).AddParsedSubObject((object)obj93);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"2\">\r\n                                                                "));
		Label obj94 = __BuildControlLabel69();
		((IParserAccessor)panel).AddParsedSubObject((object)obj94);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                <br />\r\n                                                                "));
		Label obj95 = __BuildControlLabel297();
		((IParserAccessor)panel).AddParsedSubObject((object)obj95);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                <br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj96 = __BuildControlSummer6_OffPeak331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj96);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj97 = __BuildControlSummer6_OffPeak332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj97);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj98 = __BuildControlSummer6_OffPeak333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj98);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj99 = __BuildControlSummer6_OffPeak334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj99);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj100 = __BuildControlLabel49();
		((IParserAccessor)panel).AddParsedSubObject((object)obj100);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj101 = __BuildControlTextBox11();
		((IParserAccessor)panel).AddParsedSubObject((object)obj101);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td colspan=\"0\" >\r\n                                                                "));
		TextBox obj102 = __BuildControlTextBox23();
		((IParserAccessor)panel).AddParsedSubObject((object)obj102);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj103 = __BuildControlLabel296();
		((IParserAccessor)panel).AddParsedSubObject((object)obj103);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj104 = __BuildControlNonSummer6_OffPeak3331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj104);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj105 = __BuildControlNonSummer6_OffPeak3332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj105);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj106 = __BuildControlNonSummer6_OffPeak3333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj106);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj107 = __BuildControlNonSummer6_OffPeak3334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj107);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj108 = __BuildControlLabel301();
		((IParserAccessor)panel).AddParsedSubObject((object)obj108);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj109 = __BuildControlTextBox120();
		((IParserAccessor)panel).AddParsedSubObject((object)obj109);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td colspan=\"0\">\r\n                                                                "));
		TextBox obj110 = __BuildControlTextBox121();
		((IParserAccessor)panel).AddParsedSubObject((object)obj110);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td rowspan=\"2\">\r\n                                                                "));
		Label obj111 = __BuildControlLabel73();
		((IParserAccessor)panel).AddParsedSubObject((object)obj111);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td rowspan=\"2\">\r\n                                                                "));
		Label obj112 = __BuildControlLabel70();
		((IParserAccessor)panel).AddParsedSubObject((object)obj112);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td class=\"auto-style1\">\r\n                                                                <br />\r\n                                                                "));
		Label obj113 = __BuildControlLabel324();
		((IParserAccessor)panel).AddParsedSubObject((object)obj113);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                <br />\r\n                                                                <br />\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj114 = __BuildControlSummer7_OffPeak331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj114);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj115 = __BuildControlSummer7_OffPeak332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj115);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj116 = __BuildControlSummer7_OffPeak333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj116);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                "));
		Label obj117 = __BuildControlSummer7_OffPeak334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj117);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj118 = __BuildControlLabel67();
		((IParserAccessor)panel).AddParsedSubObject((object)obj118);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj119 = __BuildControlTextBox12();
		((IParserAccessor)panel).AddParsedSubObject((object)obj119);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td >\r\n                                                                &nbsp;</td>\r\n                                                        </tr>\r\n                                                        <tr>\r\n                                                            <td>\r\n                                                                "));
		Label obj120 = __BuildControlLabel325();
		((IParserAccessor)panel).AddParsedSubObject((object)obj120);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj121 = __BuildControlNonSummer7_OffPeak331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj121);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj122 = __BuildControlNonSummer7_OffPeak332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj122);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                                                                "));
		Label obj123 = __BuildControlNonSummer7_OffPeak333();
		((IParserAccessor)panel).AddParsedSubObject((object)obj123);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                                "));
		Label obj124 = __BuildControlNonSummer7_OffPeak334();
		((IParserAccessor)panel).AddParsedSubObject((object)obj124);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>\r\n                                                                "));
		Label obj125 = __BuildControlLabel330();
		((IParserAccessor)panel).AddParsedSubObject((object)obj125);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                            <td>&nbsp;</td>\r\n                                                            <td>\r\n                                                                "));
		TextBox obj126 = __BuildControlTextBox24();
		((IParserAccessor)panel).AddParsedSubObject((object)obj126);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                            </td>\r\n                                                        </tr>\r\n                                                    </table>\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel18()
	{
		Label label = (Label18 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label18";
		label.Text = "分 類";
		label.Text = Convert.ToString(GetLocalResourceObject("Label31Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel25()
	{
		Label label = (Label25 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label25";
		label.Text = "高壓供電";
		label.Text = Convert.ToString(GetLocalResourceObject("Label30Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel50()
	{
		Label label = (Label50 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label50";
		label.Text = "夏 月 (6月1日至9月30日)";
		label.Width = new Unit(60.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label28Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel51()
	{
		Label label = (Label51 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label51";
		label.Text = "非夏月(夏月以外時間) ";
		label.Width = new Unit(60.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label100Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel52()
	{
		Label label = (Label52 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label52";
		label.Text = "三段式(尖峰時間固定)\r\n            ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label52Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel53()
	{
		Label label = (Label53 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label53";
		label.Text = "基本電費";
		label.Text = Convert.ToString(GetLocalResourceObject("Label33Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel54()
	{
		Label label = (Label54 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label54";
		label.Text = "經 常 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label54Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel59()
	{
		Label label = (Label59 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label59";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox25()
	{
		TextBox textBox = (TextBox25 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox25";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox36()
	{
		TextBox textBox = (TextBox36 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox36";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel60()
	{
		Label label = (Label60 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label60";
		label.Text = "非 夏 月 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label36Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel62()
	{
		Label label = (Label62 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label62";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox26()
	{
		TextBox textBox = (TextBox26 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox26";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox37()
	{
		TextBox textBox = (TextBox37 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox37";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel63()
	{
		Label label = (Label63 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label63";
		label.Text = "週\r\n            六 半 尖 峰 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label37Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel64()
	{
		Label label = (Label64 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label64";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox27()
	{
		TextBox textBox = (TextBox27 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox27";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox38()
	{
		TextBox textBox = (TextBox38 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox38";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel65()
	{
		Label label = (Label65 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label65";
		label.Text = "離 峰 契 約 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label38Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel68()
	{
		Label label = (Label68 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label68";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox28()
	{
		TextBox textBox = (TextBox28 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox28";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox39()
	{
		TextBox textBox = (TextBox39 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox39";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel72()
	{
		Label label = (Label72 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label72";
		label.Text = "流動電費";
		label.Text = Convert.ToString(GetLocalResourceObject("Label34Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel90()
	{
		Label label = (Label90 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label90";
		label.Text = "週一到週五";
		label.Width = new Unit(90.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel91()
	{
		Label label = (Label91 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label91";
		label.Text = "尖 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label311Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel92()
	{
		Label label = (Label92 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label92";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak1()
	{
		Label label = (Summer15_Peak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak2()
	{
		Label label = (Summer15_Peak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak3()
	{
		Label label = (Summer15_Peak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_Peak4()
	{
		Label label = (Summer15_Peak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_Peak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel95()
	{
		Label label = (Label95 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label95";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox29()
	{
		TextBox textBox = (TextBox29 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox29";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox40()
	{
		TextBox textBox = (TextBox40 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox40";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel96()
	{
		Label label = (Label96 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label96";
		label.Text = "半尖峰時間\r\n            ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel102()
	{
		Label label = (Label102 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label102";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak1()
	{
		Label label = (Summer15_HalfPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak2()
	{
		Label label = (Summer15_HalfPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak3()
	{
		Label label = (Summer15_HalfPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_HalfPeak4()
	{
		Label label = (Summer15_HalfPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_HalfPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel104()
	{
		Label label = (Label104 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label104";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox30()
	{
		TextBox textBox = (TextBox30 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox30";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox41()
	{
		TextBox textBox = (TextBox41 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox41";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel105()
	{
		Label label = (Label105 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label105";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak1()
	{
		Label label = (NonSummer15_HalfPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak2()
	{
		Label label = (NonSummer15_HalfPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak3()
	{
		Label label = (NonSummer15_HalfPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_HalfPeak4()
	{
		Label label = (NonSummer15_HalfPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_HalfPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel107()
	{
		Label label = (Label107 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label107";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox31()
	{
		TextBox textBox = (TextBox31 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox31";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox42()
	{
		TextBox textBox = (TextBox42 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox42";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel108()
	{
		Label label = (Label108 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label108";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel302()
	{
		Label label = (Label302 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label302";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak31()
	{
		Label label = (Summer15_OffPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak32()
	{
		Label label = (Summer15_OffPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak33()
	{
		Label label = (Summer15_OffPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_OffPeak34()
	{
		Label label = (Summer15_OffPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_OffPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel111()
	{
		Label label = (Label111 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label111";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox32()
	{
		TextBox textBox = (TextBox32 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox32";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox43()
	{
		TextBox textBox = (TextBox43 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox43";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel304()
	{
		Label label = (Label304 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label304";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak31()
	{
		Label label = (NonSummer15_OffPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak32()
	{
		Label label = (NonSummer15_OffPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak33()
	{
		Label label = (NonSummer15_OffPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_OffPeak34()
	{
		Label label = (NonSummer15_OffPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_OffPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel308()
	{
		Label label = (Label308 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label308";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox122()
	{
		TextBox textBox = (TextBox122 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox122";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox123()
	{
		TextBox textBox = (TextBox123 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox123";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel112()
	{
		Label label = (Label112 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label112";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel113()
	{
		Label label = (Label113 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label113";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel303()
	{
		Label label = (Label303 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label303";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak31()
	{
		Label label = (Summer6_HalfPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak32()
	{
		Label label = (Summer6_HalfPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak33()
	{
		Label label = (Summer6_HalfPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_HalfPeak34()
	{
		Label label = (Summer6_HalfPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_HalfPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel115()
	{
		Label label = (Label115 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label115";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox33()
	{
		TextBox textBox = (TextBox33 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox33";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox44()
	{
		TextBox textBox = (TextBox44 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox44";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel305()
	{
		Label label = (Label305 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label305";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak31()
	{
		Label label = (NonSummer6_HalfPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak32()
	{
		Label label = (NonSummer6_HalfPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak33()
	{
		Label label = (NonSummer6_HalfPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_HalfPeak34()
	{
		Label label = (NonSummer6_HalfPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_HalfPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel309()
	{
		Label label = (Label309 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label309";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox124()
	{
		TextBox textBox = (TextBox124 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox124";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox125()
	{
		TextBox textBox = (TextBox125 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox125";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel116()
	{
		Label label = (Label116 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label116";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel307()
	{
		Label label = (Label307 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label307";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak31()
	{
		Label label = (Summer6_OffPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak32()
	{
		Label label = (Summer6_OffPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak33()
	{
		Label label = (Summer6_OffPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_OffPeak34()
	{
		Label label = (Summer6_OffPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_OffPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel119()
	{
		Label label = (Label119 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label119";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox34()
	{
		TextBox textBox = (TextBox34 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox34";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox45()
	{
		TextBox textBox = (TextBox45 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox45";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel306()
	{
		Label label = (Label306 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label306";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak31()
	{
		Label label = (NonSummer6_OffPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak31";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak32()
	{
		Label label = (NonSummer6_OffPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak32";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak33()
	{
		Label label = (NonSummer6_OffPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak33";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_OffPeak34()
	{
		Label label = (NonSummer6_OffPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_OffPeak34";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel310()
	{
		Label label = (Label310 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label310";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox126()
	{
		TextBox textBox = (TextBox126 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox126";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox127()
	{
		TextBox textBox = (TextBox127 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox127";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel120()
	{
		Label label = (Label120 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label120";
		label.Text = "週日及離峰日";
		label.Width = new Unit(90.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label163Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel121()
	{
		Label label = (Label121 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label121";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel326()
	{
		Label label = (Label326 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label326";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak31()
	{
		Label label = (Summer7_OffPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak31";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak32()
	{
		Label label = (Summer7_OffPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak32";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak33()
	{
		Label label = (Summer7_OffPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak33";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_OffPeak34()
	{
		Label label = (Summer7_OffPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_OffPeak34";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel123()
	{
		Label label = (Label123 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label123";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox35()
	{
		TextBox textBox = (TextBox35 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox35";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel327()
	{
		Label label = (Label327 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label327";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak31()
	{
		Label label = (NonSummer7_OffPeak31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak31";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak32()
	{
		Label label = (NonSummer7_OffPeak32 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak32";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak33()
	{
		Label label = (NonSummer7_OffPeak33 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak33";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_OffPeak34()
	{
		Label label = (NonSummer7_OffPeak34 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_OffPeak34";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel331()
	{
		Label label = (Label331 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label331";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox46()
	{
		TextBox textBox = (TextBox46 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox46";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel20()
	{
		Panel panel = (Panel20 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel20";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"7\" rowspan=\"2\">\r\n                                                    "));
		Label obj = __BuildControlLabel18();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                </td>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj2 = __BuildControlLabel25();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj3 = __BuildControlLabel50();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj4 = __BuildControlLabel51();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"15\">\r\n                                                    "));
		Label obj5 = __BuildControlLabel52();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"4\">\r\n                                                    "));
		Label obj6 = __BuildControlLabel53();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj7 = __BuildControlLabel54();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj8 = __BuildControlLabel59();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj9 = __BuildControlTextBox25();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj10 = __BuildControlTextBox36();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj11 = __BuildControlLabel60();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj12 = __BuildControlLabel62();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj13 = __BuildControlTextBox26();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj14 = __BuildControlTextBox37();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj15 = __BuildControlLabel63();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj16 = __BuildControlLabel64();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj17 = __BuildControlTextBox27();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj18 = __BuildControlTextBox38();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj19 = __BuildControlLabel65();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj20 = __BuildControlLabel68();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj21 = __BuildControlTextBox28();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj22 = __BuildControlTextBox39();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"11\">\r\n                                                    "));
		Label obj23 = __BuildControlLabel72();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"5\">\r\n                                                    "));
		Label obj24 = __BuildControlLabel90();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj25 = __BuildControlLabel91();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj26 = __BuildControlLabel92();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj27 = __BuildControlSummer15_Peak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj27);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj28 = __BuildControlSummer15_Peak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj28);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj29 = __BuildControlSummer15_Peak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj29);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj30 = __BuildControlSummer15_Peak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj30);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj31 = __BuildControlLabel95();
		((IParserAccessor)panel).AddParsedSubObject((object)obj31);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj32 = __BuildControlTextBox29();
		((IParserAccessor)panel).AddParsedSubObject((object)obj32);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj33 = __BuildControlTextBox40();
		((IParserAccessor)panel).AddParsedSubObject((object)obj33);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj34 = __BuildControlLabel96();
		((IParserAccessor)panel).AddParsedSubObject((object)obj34);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj35 = __BuildControlLabel102();
		((IParserAccessor)panel).AddParsedSubObject((object)obj35);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj36 = __BuildControlSummer15_HalfPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj36);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj37 = __BuildControlSummer15_HalfPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj37);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj38 = __BuildControlSummer15_HalfPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj38);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj39 = __BuildControlSummer15_HalfPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj39);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj40 = __BuildControlLabel104();
		((IParserAccessor)panel).AddParsedSubObject((object)obj40);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj41 = __BuildControlTextBox30();
		((IParserAccessor)panel).AddParsedSubObject((object)obj41);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj42 = __BuildControlTextBox41();
		((IParserAccessor)panel).AddParsedSubObject((object)obj42);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj43 = __BuildControlLabel105();
		((IParserAccessor)panel).AddParsedSubObject((object)obj43);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj44 = __BuildControlNonSummer15_HalfPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj44);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj45 = __BuildControlNonSummer15_HalfPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj45);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj46 = __BuildControlNonSummer15_HalfPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj46);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj47 = __BuildControlNonSummer15_HalfPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj47);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj48 = __BuildControlLabel107();
		((IParserAccessor)panel).AddParsedSubObject((object)obj48);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj49 = __BuildControlTextBox31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj49);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj50 = __BuildControlTextBox42();
		((IParserAccessor)panel).AddParsedSubObject((object)obj50);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj51 = __BuildControlLabel108();
		((IParserAccessor)panel).AddParsedSubObject((object)obj51);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj52 = __BuildControlLabel302();
		((IParserAccessor)panel).AddParsedSubObject((object)obj52);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj53 = __BuildControlSummer15_OffPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj53);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj54 = __BuildControlSummer15_OffPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj54);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj55 = __BuildControlSummer15_OffPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj55);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj56 = __BuildControlSummer15_OffPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj56);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj57 = __BuildControlLabel111();
		((IParserAccessor)panel).AddParsedSubObject((object)obj57);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj58 = __BuildControlTextBox32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj58);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj59 = __BuildControlTextBox43();
		((IParserAccessor)panel).AddParsedSubObject((object)obj59);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj60 = __BuildControlLabel304();
		((IParserAccessor)panel).AddParsedSubObject((object)obj60);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj61 = __BuildControlNonSummer15_OffPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj61);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj62 = __BuildControlNonSummer15_OffPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj62);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj63 = __BuildControlNonSummer15_OffPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj63);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj64 = __BuildControlNonSummer15_OffPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj64);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj65 = __BuildControlLabel308();
		((IParserAccessor)panel).AddParsedSubObject((object)obj65);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj66 = __BuildControlTextBox122();
		((IParserAccessor)panel).AddParsedSubObject((object)obj66);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj67 = __BuildControlTextBox123();
		((IParserAccessor)panel).AddParsedSubObject((object)obj67);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"4\">\r\n                                                    "));
		Label obj68 = __BuildControlLabel112();
		((IParserAccessor)panel).AddParsedSubObject((object)obj68);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj69 = __BuildControlLabel113();
		((IParserAccessor)panel).AddParsedSubObject((object)obj69);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj70 = __BuildControlLabel303();
		((IParserAccessor)panel).AddParsedSubObject((object)obj70);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj71 = __BuildControlSummer6_HalfPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj71);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj72 = __BuildControlSummer6_HalfPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj72);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj73 = __BuildControlSummer6_HalfPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj73);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj74 = __BuildControlSummer6_HalfPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj74);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj75 = __BuildControlLabel115();
		((IParserAccessor)panel).AddParsedSubObject((object)obj75);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj76 = __BuildControlTextBox33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj76);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj77 = __BuildControlTextBox44();
		((IParserAccessor)panel).AddParsedSubObject((object)obj77);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj78 = __BuildControlLabel305();
		((IParserAccessor)panel).AddParsedSubObject((object)obj78);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj79 = __BuildControlNonSummer6_HalfPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj79);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj80 = __BuildControlNonSummer6_HalfPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj80);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj81 = __BuildControlNonSummer6_HalfPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj81);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj82 = __BuildControlNonSummer6_HalfPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj82);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj83 = __BuildControlLabel309();
		((IParserAccessor)panel).AddParsedSubObject((object)obj83);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj84 = __BuildControlTextBox124();
		((IParserAccessor)panel).AddParsedSubObject((object)obj84);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj85 = __BuildControlTextBox125();
		((IParserAccessor)panel).AddParsedSubObject((object)obj85);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj86 = __BuildControlLabel116();
		((IParserAccessor)panel).AddParsedSubObject((object)obj86);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj87 = __BuildControlLabel307();
		((IParserAccessor)panel).AddParsedSubObject((object)obj87);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj88 = __BuildControlSummer6_OffPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj88);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj89 = __BuildControlSummer6_OffPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj89);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj90 = __BuildControlSummer6_OffPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj90);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj91 = __BuildControlSummer6_OffPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj91);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj92 = __BuildControlLabel119();
		((IParserAccessor)panel).AddParsedSubObject((object)obj92);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj93 = __BuildControlTextBox34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj93);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj94 = __BuildControlTextBox45();
		((IParserAccessor)panel).AddParsedSubObject((object)obj94);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj95 = __BuildControlLabel306();
		((IParserAccessor)panel).AddParsedSubObject((object)obj95);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj96 = __BuildControlNonSummer6_OffPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj96);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj97 = __BuildControlNonSummer6_OffPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj97);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj98 = __BuildControlNonSummer6_OffPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj98);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj99 = __BuildControlNonSummer6_OffPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj99);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj100 = __BuildControlLabel310();
		((IParserAccessor)panel).AddParsedSubObject((object)obj100);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj101 = __BuildControlTextBox126();
		((IParserAccessor)panel).AddParsedSubObject((object)obj101);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj102 = __BuildControlTextBox127();
		((IParserAccessor)panel).AddParsedSubObject((object)obj102);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj103 = __BuildControlLabel120();
		((IParserAccessor)panel).AddParsedSubObject((object)obj103);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj104 = __BuildControlLabel121();
		((IParserAccessor)panel).AddParsedSubObject((object)obj104);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj105 = __BuildControlLabel326();
		((IParserAccessor)panel).AddParsedSubObject((object)obj105);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj106 = __BuildControlSummer7_OffPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj106);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj107 = __BuildControlSummer7_OffPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj107);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj108 = __BuildControlSummer7_OffPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj108);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj109 = __BuildControlSummer7_OffPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj109);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj110 = __BuildControlLabel123();
		((IParserAccessor)panel).AddParsedSubObject((object)obj110);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj111 = __BuildControlTextBox35();
		((IParserAccessor)panel).AddParsedSubObject((object)obj111);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    &nbsp;</td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj112 = __BuildControlLabel327();
		((IParserAccessor)panel).AddParsedSubObject((object)obj112);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj113 = __BuildControlNonSummer7_OffPeak31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj113);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj114 = __BuildControlNonSummer7_OffPeak32();
		((IParserAccessor)panel).AddParsedSubObject((object)obj114);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj115 = __BuildControlNonSummer7_OffPeak33();
		((IParserAccessor)panel).AddParsedSubObject((object)obj115);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj116 = __BuildControlNonSummer7_OffPeak34();
		((IParserAccessor)panel).AddParsedSubObject((object)obj116);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj117 = __BuildControlLabel331();
		((IParserAccessor)panel).AddParsedSubObject((object)obj117);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>&nbsp;</td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj118 = __BuildControlTextBox46();
		((IParserAccessor)panel).AddParsedSubObject((object)obj118);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel97()
	{
		Label label = (Label97 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label97";
		label.Text = "分 類";
		label.Text = Convert.ToString(GetLocalResourceObject("Label31Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel98()
	{
		Label label = (Label98 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label98";
		label.Text = "高壓供電";
		label.Text = Convert.ToString(GetLocalResourceObject("Label30Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel99()
	{
		Label label = (Label99 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label99";
		label.Text = "夏 月 (6月1日至9月30日)";
		label.Width = new Unit(60.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label28Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel100()
	{
		Label label = (Label100 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label100";
		label.Text = "非夏月(夏月以外時間) ";
		label.Width = new Unit(60.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label100Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel101()
	{
		Label label = (Label101 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label101";
		label.Text = "二段式";
		label.Text = Convert.ToString(GetLocalResourceObject("Label101Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel103()
	{
		Label label = (Label103 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label103";
		label.Text = "基本電費";
		label.Text = Convert.ToString(GetLocalResourceObject("Label33Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel127()
	{
		Label label = (Label127 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label127";
		label.Text = "經 常 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label54Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel128()
	{
		Label label = (Label128 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label128";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox47()
	{
		TextBox textBox = (TextBox47 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox47";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox56()
	{
		TextBox textBox = (TextBox56 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox56";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel129()
	{
		Label label = (Label129 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label129";
		label.Text = "非 夏 月 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label36Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel130()
	{
		Label label = (Label130 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label130";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox48()
	{
		TextBox textBox = (TextBox48 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox48";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox57()
	{
		TextBox textBox = (TextBox57 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox57";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel131()
	{
		Label label = (Label131 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label131";
		label.Text = "週\r\n            六 半 尖 峰 契 約";
		label.Text = Convert.ToString(GetLocalResourceObject("Label37Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel132()
	{
		Label label = (Label132 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label132";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox49()
	{
		TextBox textBox = (TextBox49 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox49";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox58()
	{
		TextBox textBox = (TextBox58 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox58";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel133()
	{
		Label label = (Label133 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label133";
		label.Text = "離 峰 契 約 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label38Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel134()
	{
		Label label = (Label134 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label134";
		label.Text = "每瓩每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label39Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox50()
	{
		TextBox textBox = (TextBox50 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox50";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox59()
	{
		TextBox textBox = (TextBox59 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox59";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel135()
	{
		Label label = (Label135 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label135";
		label.Text = "流動電費";
		label.Text = Convert.ToString(GetLocalResourceObject("Label34Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel136()
	{
		Label label = (Label136 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label136";
		label.Text = "週 一 到週五";
		label.Width = new Unit(90.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label136Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel137()
	{
		Label label = (Label137 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label137";
		label.Text = "尖 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label311Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel311()
	{
		Label label = (Label311 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label311";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2Peak1()
	{
		Label label = (Summer15_2Peak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2Peak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2Peak2()
	{
		Label label = (Summer15_2Peak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2Peak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2Peak3()
	{
		Label label = (Summer15_2Peak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2Peak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2Peak4()
	{
		Label label = (Summer15_2Peak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2Peak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel141()
	{
		Label label = (Label141 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label141";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox51()
	{
		TextBox textBox = (TextBox51 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox51";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox60()
	{
		TextBox textBox = (TextBox60 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox60";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel316()
	{
		Label label = (Label316 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label316";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2Peak1()
	{
		Label label = (NonSummer15_2Peak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2Peak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2Peak2()
	{
		Label label = (NonSummer15_2Peak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2Peak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2Peak3()
	{
		Label label = (NonSummer15_2Peak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2Peak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2Peak4()
	{
		Label label = (NonSummer15_2Peak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2Peak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel320()
	{
		Label label = (Label320 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label320";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox128()
	{
		TextBox textBox = (TextBox128 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox128";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox129()
	{
		TextBox textBox = (TextBox129 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox129";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel151()
	{
		Label label = (Label151 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label151";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel312()
	{
		Label label = (Label312 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label312";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2OffPeak1()
	{
		Label label = (Summer15_2OffPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2OffPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2OffPeak2()
	{
		Label label = (Summer15_2OffPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2OffPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2OffPeak3()
	{
		Label label = (Summer15_2OffPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2OffPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer15_2OffPeak4()
	{
		Label label = (Summer15_2OffPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer15_2OffPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel154()
	{
		Label label = (Label154 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label154";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox52()
	{
		TextBox textBox = (TextBox52 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox52";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox61()
	{
		TextBox textBox = (TextBox61 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox61";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel317()
	{
		Label label = (Label317 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label317";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2OffPeak1()
	{
		Label label = (NonSummer15_2OffPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2OffPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2OffPeak2()
	{
		Label label = (NonSummer15_2OffPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2OffPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2OffPeak3()
	{
		Label label = (NonSummer15_2OffPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2OffPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer15_2OffPeak4()
	{
		Label label = (NonSummer15_2OffPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer15_2OffPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel321()
	{
		Label label = (Label321 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label321";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox130()
	{
		TextBox textBox = (TextBox130 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox130";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox131()
	{
		TextBox textBox = (TextBox131 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox131";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel155()
	{
		Label label = (Label155 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label155";
		label.Text = "週六";
		label.Text = Convert.ToString(GetLocalResourceObject("Label71Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel156()
	{
		Label label = (Label156 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label156";
		label.Text = "半尖峰時間 ";
		label.Text = Convert.ToString(GetLocalResourceObject("Label61Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel313()
	{
		Label label = (Label313 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label313";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2HalfPeak1()
	{
		Label label = (Summer6_2HalfPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2HalfPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2HalfPeak2()
	{
		Label label = (Summer6_2HalfPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2HalfPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2HalfPeak3()
	{
		Label label = (Summer6_2HalfPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2HalfPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2HalfPeak4()
	{
		Label label = (Summer6_2HalfPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2HalfPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel158()
	{
		Label label = (Label158 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label158";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox53()
	{
		TextBox textBox = (TextBox53 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox53";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox62()
	{
		TextBox textBox = (TextBox62 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox62";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel318()
	{
		Label label = (Label318 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label318";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2HalfPeak1()
	{
		Label label = (NonSummer6_2HalfPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2HalfPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2HalfPeak2()
	{
		Label label = (NonSummer6_2HalfPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2HalfPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2HalfPeak3()
	{
		Label label = (NonSummer6_2HalfPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2HalfPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2HalfPeak4()
	{
		Label label = (NonSummer6_2HalfPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2HalfPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel322()
	{
		Label label = (Label322 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label322";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox132()
	{
		TextBox textBox = (TextBox132 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox132";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox133()
	{
		TextBox textBox = (TextBox133 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox133";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel159()
	{
		Label label = (Label159 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label159";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel314()
	{
		Label label = (Label314 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label314";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2OffPeak1()
	{
		Label label = (Summer6_2OffPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2OffPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2OffPeak2()
	{
		Label label = (Summer6_2OffPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2OffPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2OffPeak3()
	{
		Label label = (Summer6_2OffPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2OffPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer6_2OffPeak4()
	{
		Label label = (Summer6_2OffPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer6_2OffPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel162()
	{
		Label label = (Label162 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label162";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox54()
	{
		TextBox textBox = (TextBox54 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox54";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox63()
	{
		TextBox textBox = (TextBox63 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox63";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel319()
	{
		Label label = (Label319 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label319";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2OffPeak1()
	{
		Label label = (NonSummer6_2OffPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2OffPeak1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2OffPeak2()
	{
		Label label = (NonSummer6_2OffPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2OffPeak2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2OffPeak3()
	{
		Label label = (NonSummer6_2OffPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2OffPeak3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer6_2OffPeak4()
	{
		Label label = (NonSummer6_2OffPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer6_2OffPeak4";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel323()
	{
		Label label = (Label323 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label323";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox134()
	{
		TextBox textBox = (TextBox134 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox134";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox135()
	{
		TextBox textBox = (TextBox135 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox135";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel163()
	{
		Label label = (Label163 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label163";
		label.Text = "週日及離峰日";
		label.Width = new Unit(90.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label163Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel164()
	{
		Label label = (Label164 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label164";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel328()
	{
		Label label = (Label328 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label328";
		label.Text = "夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label102Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_2OffPeak1()
	{
		Label label = (Summer7_2OffPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_2OffPeak1";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_2OffPeak2()
	{
		Label label = (Summer7_2OffPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_2OffPeak2";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_2OffPeak3()
	{
		Label label = (Summer7_2OffPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_2OffPeak3";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlSummer7_2OffPeak4()
	{
		Label label = (Summer7_2OffPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Summer7_2OffPeak4";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel166()
	{
		Label label = (Label166 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label166";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox55()
	{
		TextBox textBox = (TextBox55 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox55";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel329()
	{
		Label label = (Label329 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label329";
		label.Text = "非夏月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label80Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_2OffPeak1()
	{
		Label label = (NonSummer7_2OffPeak1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_2OffPeak1";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_2OffPeak2()
	{
		Label label = (NonSummer7_2OffPeak2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_2OffPeak2";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_2OffPeak3()
	{
		Label label = (NonSummer7_2OffPeak3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_2OffPeak3";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlNonSummer7_2OffPeak4()
	{
		Label label = (NonSummer7_2OffPeak4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "NonSummer7_2OffPeak4";
		label.Text = Convert.ToString(GetLocalResourceObject("Label74Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel332()
	{
		Label label = (Label332 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label332";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox64()
	{
		TextBox textBox = (TextBox64 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox64";
		textBox.Width = new Unit(60.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel21()
	{
		Panel panel = (Panel21 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel21";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"7\" rowspan=\"2\">\r\n                                                    "));
		Label obj = __BuildControlLabel97();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj2 = __BuildControlLabel98();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj3 = __BuildControlLabel99();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj4 = __BuildControlLabel100();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"14\">\r\n                                                    "));
		Label obj5 = __BuildControlLabel101();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"4\">\r\n                                                    "));
		Label obj6 = __BuildControlLabel103();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj7 = __BuildControlLabel127();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj8 = __BuildControlLabel128();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj9 = __BuildControlTextBox47();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj10 = __BuildControlTextBox56();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj11 = __BuildControlLabel129();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj12 = __BuildControlLabel130();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj13 = __BuildControlTextBox48();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj14 = __BuildControlTextBox57();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj15 = __BuildControlLabel131();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj16 = __BuildControlLabel132();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj17 = __BuildControlTextBox49();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj18 = __BuildControlTextBox58();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj19 = __BuildControlLabel133();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj20 = __BuildControlLabel134();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj21 = __BuildControlTextBox50();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj22 = __BuildControlTextBox59();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"10\">\r\n                                                    "));
		Label obj23 = __BuildControlLabel135();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"4\">\r\n                                                    "));
		Label obj24 = __BuildControlLabel136();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj25 = __BuildControlLabel137();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj26 = __BuildControlLabel311();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj27 = __BuildControlSummer15_2Peak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj27);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj28 = __BuildControlSummer15_2Peak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj28);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj29 = __BuildControlSummer15_2Peak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj29);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj30 = __BuildControlSummer15_2Peak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj30);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj31 = __BuildControlLabel141();
		((IParserAccessor)panel).AddParsedSubObject((object)obj31);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj32 = __BuildControlTextBox51();
		((IParserAccessor)panel).AddParsedSubObject((object)obj32);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj33 = __BuildControlTextBox60();
		((IParserAccessor)panel).AddParsedSubObject((object)obj33);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj34 = __BuildControlLabel316();
		((IParserAccessor)panel).AddParsedSubObject((object)obj34);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj35 = __BuildControlNonSummer15_2Peak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj35);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj36 = __BuildControlNonSummer15_2Peak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj36);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj37 = __BuildControlNonSummer15_2Peak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj37);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj38 = __BuildControlNonSummer15_2Peak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj38);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj39 = __BuildControlLabel320();
		((IParserAccessor)panel).AddParsedSubObject((object)obj39);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj40 = __BuildControlTextBox128();
		((IParserAccessor)panel).AddParsedSubObject((object)obj40);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj41 = __BuildControlTextBox129();
		((IParserAccessor)panel).AddParsedSubObject((object)obj41);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj42 = __BuildControlLabel151();
		((IParserAccessor)panel).AddParsedSubObject((object)obj42);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj43 = __BuildControlLabel312();
		((IParserAccessor)panel).AddParsedSubObject((object)obj43);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj44 = __BuildControlSummer15_2OffPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj44);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj45 = __BuildControlSummer15_2OffPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj45);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj46 = __BuildControlSummer15_2OffPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj46);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj47 = __BuildControlSummer15_2OffPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj47);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj48 = __BuildControlLabel154();
		((IParserAccessor)panel).AddParsedSubObject((object)obj48);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj49 = __BuildControlTextBox52();
		((IParserAccessor)panel).AddParsedSubObject((object)obj49);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj50 = __BuildControlTextBox61();
		((IParserAccessor)panel).AddParsedSubObject((object)obj50);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj51 = __BuildControlLabel317();
		((IParserAccessor)panel).AddParsedSubObject((object)obj51);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj52 = __BuildControlNonSummer15_2OffPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj52);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj53 = __BuildControlNonSummer15_2OffPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj53);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj54 = __BuildControlNonSummer15_2OffPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj54);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj55 = __BuildControlNonSummer15_2OffPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj55);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj56 = __BuildControlLabel321();
		((IParserAccessor)panel).AddParsedSubObject((object)obj56);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj57 = __BuildControlTextBox130();
		((IParserAccessor)panel).AddParsedSubObject((object)obj57);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj58 = __BuildControlTextBox131();
		((IParserAccessor)panel).AddParsedSubObject((object)obj58);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"4\">\r\n                                                    "));
		Label obj59 = __BuildControlLabel155();
		((IParserAccessor)panel).AddParsedSubObject((object)obj59);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj60 = __BuildControlLabel156();
		((IParserAccessor)panel).AddParsedSubObject((object)obj60);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj61 = __BuildControlLabel313();
		((IParserAccessor)panel).AddParsedSubObject((object)obj61);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj62 = __BuildControlSummer6_2HalfPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj62);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj63 = __BuildControlSummer6_2HalfPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj63);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj64 = __BuildControlSummer6_2HalfPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj64);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj65 = __BuildControlSummer6_2HalfPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj65);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj66 = __BuildControlLabel158();
		((IParserAccessor)panel).AddParsedSubObject((object)obj66);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj67 = __BuildControlTextBox53();
		((IParserAccessor)panel).AddParsedSubObject((object)obj67);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj68 = __BuildControlTextBox62();
		((IParserAccessor)panel).AddParsedSubObject((object)obj68);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj69 = __BuildControlLabel318();
		((IParserAccessor)panel).AddParsedSubObject((object)obj69);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj70 = __BuildControlNonSummer6_2HalfPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj70);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj71 = __BuildControlNonSummer6_2HalfPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj71);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj72 = __BuildControlNonSummer6_2HalfPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj72);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj73 = __BuildControlNonSummer6_2HalfPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj73);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj74 = __BuildControlLabel322();
		((IParserAccessor)panel).AddParsedSubObject((object)obj74);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj75 = __BuildControlTextBox132();
		((IParserAccessor)panel).AddParsedSubObject((object)obj75);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj76 = __BuildControlTextBox133();
		((IParserAccessor)panel).AddParsedSubObject((object)obj76);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj77 = __BuildControlLabel159();
		((IParserAccessor)panel).AddParsedSubObject((object)obj77);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj78 = __BuildControlLabel314();
		((IParserAccessor)panel).AddParsedSubObject((object)obj78);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj79 = __BuildControlSummer6_2OffPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj79);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj80 = __BuildControlSummer6_2OffPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj80);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj81 = __BuildControlSummer6_2OffPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj81);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj82 = __BuildControlSummer6_2OffPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj82);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj83 = __BuildControlLabel162();
		((IParserAccessor)panel).AddParsedSubObject((object)obj83);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj84 = __BuildControlTextBox54();
		((IParserAccessor)panel).AddParsedSubObject((object)obj84);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj85 = __BuildControlTextBox63();
		((IParserAccessor)panel).AddParsedSubObject((object)obj85);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj86 = __BuildControlLabel319();
		((IParserAccessor)panel).AddParsedSubObject((object)obj86);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj87 = __BuildControlNonSummer6_2OffPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj87);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj88 = __BuildControlNonSummer6_2OffPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj88);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj89 = __BuildControlNonSummer6_2OffPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj89);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj90 = __BuildControlNonSummer6_2OffPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj90);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj91 = __BuildControlLabel323();
		((IParserAccessor)panel).AddParsedSubObject((object)obj91);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj92 = __BuildControlTextBox134();
		((IParserAccessor)panel).AddParsedSubObject((object)obj92);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj93 = __BuildControlTextBox135();
		((IParserAccessor)panel).AddParsedSubObject((object)obj93);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj94 = __BuildControlLabel163();
		((IParserAccessor)panel).AddParsedSubObject((object)obj94);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td rowspan=\"2\">\r\n                                                    "));
		Label obj95 = __BuildControlLabel164();
		((IParserAccessor)panel).AddParsedSubObject((object)obj95);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj96 = __BuildControlLabel328();
		((IParserAccessor)panel).AddParsedSubObject((object)obj96);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj97 = __BuildControlSummer7_2OffPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj97);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj98 = __BuildControlSummer7_2OffPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj98);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj99 = __BuildControlSummer7_2OffPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj99);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj100 = __BuildControlSummer7_2OffPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj100);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj101 = __BuildControlLabel166();
		((IParserAccessor)panel).AddParsedSubObject((object)obj101);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj102 = __BuildControlTextBox55();
		((IParserAccessor)panel).AddParsedSubObject((object)obj102);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    &nbsp;</td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj103 = __BuildControlLabel329();
		((IParserAccessor)panel).AddParsedSubObject((object)obj103);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj104 = __BuildControlNonSummer7_2OffPeak1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj104);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj105 = __BuildControlNonSummer7_2OffPeak2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj105);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj106 = __BuildControlNonSummer7_2OffPeak3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj106);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj107 = __BuildControlNonSummer7_2OffPeak4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj107);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj108 = __BuildControlLabel332();
		((IParserAccessor)panel).AddParsedSubObject((object)obj108);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>&nbsp;</td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj109 = __BuildControlTextBox64();
		((IParserAccessor)panel).AddParsedSubObject((object)obj109);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel211()
	{
		Label label = (Label211 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label211";
		label.Text = "(一)電燈(夜間供電電價，日夜供電者加倍計收)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label211Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel190()
	{
		Label label = (Label190 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label190";
		label.Text = "容量";
		label.Text = Convert.ToString(GetLocalResourceObject("Label190Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel191()
	{
		Label label = (Label191 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label191";
		label.Text = "單位";
		label.Text = Convert.ToString(GetLocalResourceObject("Label142Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel192()
	{
		Label label = (Label192 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label192";
		label.Text = "單價(元)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label199Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel194()
	{
		Label label = (Label194 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label194";
		label.Text = "100瓦以下部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label194Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel193()
	{
		Label label = (Label193 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label193";
		label.Text = "每燈每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label193Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox66()
	{
		TextBox textBox = (TextBox66 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox66";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel196()
	{
		Label label = (Label196 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label196";
		label.Text = "100瓦以上部分,每超出1~100瓦";
		label.Text = Convert.ToString(GetLocalResourceObject("Label196Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel195()
	{
		Label label = (Label195 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label195";
		label.Text = "每燈每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label193Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox67()
	{
		TextBox textBox = (TextBox67 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox67";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel213()
	{
		Label label = (Label213 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label213";
		label.Text = "註：容量在60瓦以下者，按100瓦以下電價40%計收。";
		label.Text = Convert.ToString(GetLocalResourceObject("Label213Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel212()
	{
		Label label = (Label212 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label212";
		label.Text = "(二)小型器具(日夜供電電價，僅於日間或夜間供電者減半";
		label.Text = Convert.ToString(GetLocalResourceObject("Label212Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel197()
	{
		Label label = (Label197 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label197";
		label.Text = "容量";
		label.Text = Convert.ToString(GetLocalResourceObject("Label190Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel198()
	{
		Label label = (Label198 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label198";
		label.Text = "單位";
		label.Text = Convert.ToString(GetLocalResourceObject("Label142Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel199()
	{
		Label label = (Label199 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label199";
		label.Text = "單價(元)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label199Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel202()
	{
		Label label = (Label202 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label202";
		label.Text = "50瓦以下部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label202Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel200()
	{
		Label label = (Label200 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label200";
		label.Text = "每具每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label200Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox68()
	{
		TextBox textBox = (TextBox68 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox68";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel203()
	{
		Label label = (Label203 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label203";
		label.Text = "50瓦以上部分,每超出1~50瓦";
		label.Text = Convert.ToString(GetLocalResourceObject("Label203Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel201()
	{
		Label label = (Label201 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label201";
		label.Text = "每具每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label200Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox69()
	{
		TextBox textBox = (TextBox69 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox69";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel214()
	{
		Label label = (Label214 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label214";
		label.Text = "(三)交通指揮燈(日夜供電電價)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label214Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel204()
	{
		Label label = (Label204 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label204";
		label.Text = "容量或組數";
		label.Text = Convert.ToString(GetLocalResourceObject("Label204Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel205()
	{
		Label label = (Label205 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label205";
		label.Text = "單位";
		label.Text = Convert.ToString(GetLocalResourceObject("Label142Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel206()
	{
		Label label = (Label206 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label206";
		label.Text = "單價(元)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label199Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel209()
	{
		Label label = (Label209 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label209";
		label.Text = "每一路口為一組";
		label.Text = Convert.ToString(GetLocalResourceObject("Label207Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel207()
	{
		Label label = (Label207 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label207";
		label.Text = "每組每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label207Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox70()
	{
		TextBox textBox = (TextBox70 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox70";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel210()
	{
		Label label = (Label210 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label210";
		label.Text = "每一路口最大入力數";
		label.Text = Convert.ToString(GetLocalResourceObject("Label210Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel208()
	{
		Label label = (Label208 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label208";
		label.Text = "每瓦每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label208Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox71()
	{
		TextBox textBox = (TextBox71 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox71";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel22()
	{
		Panel panel = (Panel22 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel22";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    "));
		Label obj = __BuildControlLabel211();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj2 = __BuildControlLabel190();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj3 = __BuildControlLabel191();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj4 = __BuildControlLabel192();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj5 = __BuildControlLabel194();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj6 = __BuildControlLabel193();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj7 = __BuildControlTextBox66();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj8 = __BuildControlLabel196();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj9 = __BuildControlLabel195();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj10 = __BuildControlTextBox67();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    "));
		Label obj11 = __BuildControlLabel213();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    "));
		Label obj12 = __BuildControlLabel212();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj13 = __BuildControlLabel197();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj14 = __BuildControlLabel198();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj15 = __BuildControlLabel199();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj16 = __BuildControlLabel202();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj17 = __BuildControlLabel200();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj18 = __BuildControlTextBox68();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj19 = __BuildControlLabel203();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj20 = __BuildControlLabel201();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj21 = __BuildControlTextBox69();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    "));
		Label obj22 = __BuildControlLabel214();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj23 = __BuildControlLabel204();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj24 = __BuildControlLabel205();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj25 = __BuildControlLabel206();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj26 = __BuildControlLabel209();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj27 = __BuildControlLabel207();
		((IParserAccessor)panel).AddParsedSubObject((object)obj27);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj28 = __BuildControlTextBox70();
		((IParserAccessor)panel).AddParsedSubObject((object)obj28);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj29 = __BuildControlLabel210();
		((IParserAccessor)panel).AddParsedSubObject((object)obj29);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj30 = __BuildControlLabel208();
		((IParserAccessor)panel).AddParsedSubObject((object)obj30);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj31 = __BuildControlTextBox71();
		((IParserAccessor)panel).AddParsedSubObject((object)obj31);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel138()
	{
		Label label = (Label138 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label138";
		label.Text = "容量";
		label.Text = Convert.ToString(GetLocalResourceObject("Label190Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel142()
	{
		Label label = (Label142 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label142";
		label.Text = "單位";
		label.Text = Convert.ToString(GetLocalResourceObject("Label142Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel143()
	{
		Label label = (Label143 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label143";
		label.Text = "單價(元)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label199Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel144()
	{
		Label label = (Label144 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label144";
		label.Text = "1瓩以下部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label144Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel145()
	{
		Label label = (Label145 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label145";
		label.Text = "每具每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label200Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox72()
	{
		TextBox textBox = (TextBox72 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox72";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel146()
	{
		Label label = (Label146 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label146";
		label.Text = "1瓩以上部分，每超出1瓩";
		label.Text = Convert.ToString(GetLocalResourceObject("Label146Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel147()
	{
		Label label = (Label147 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label147";
		label.Text = "每具每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label200Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox73()
	{
		TextBox textBox = (TextBox73 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox73";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel23()
	{
		Panel panel = (Panel23 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel23";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    &nbsp;\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj = __BuildControlLabel138();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj2 = __BuildControlLabel142();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj3 = __BuildControlLabel143();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj4 = __BuildControlLabel144();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj5 = __BuildControlLabel145();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj6 = __BuildControlTextBox72();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj7 = __BuildControlLabel146();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj8 = __BuildControlLabel147();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj9 = __BuildControlTextBox73();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel27()
	{
		Label label = (Label27 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label27";
		label.Text = "每月用電度數分段";
		label.Text = Convert.ToString(GetLocalResourceObject("Label27Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel148()
	{
		Label label = (Label148 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label148";
		label.Text = "夏 月(6月1日至9月30日)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label28Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel149()
	{
		Label label = (Label149 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label149";
		label.Text = "非夏月(夏月以外時間)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label100Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel150()
	{
		Label label = (Label150 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label150";
		label.Text = "120度以下部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label150Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox74()
	{
		TextBox textBox = (TextBox74 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox74";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox80()
	{
		TextBox textBox = (TextBox80 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox80";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel175()
	{
		Label label = (Label175 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label175";
		label.Text = "121~330度部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label175Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox75()
	{
		TextBox textBox = (TextBox75 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox75";
		textBox.Height = new Unit(19.0, UnitType.Pixel);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox81()
	{
		TextBox textBox = (TextBox81 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox81";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel215()
	{
		Label label = (Label215 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label215";
		label.Text = "331~500度部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label215Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox76()
	{
		TextBox textBox = (TextBox76 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox76";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox82()
	{
		TextBox textBox = (TextBox82 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox82";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel216()
	{
		Label label = (Label216 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label216";
		label.Text = "501~700度部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label216Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox77()
	{
		TextBox textBox = (TextBox77 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox77";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox83()
	{
		TextBox textBox = (TextBox83 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox83";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel217()
	{
		Label label = (Label217 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label217";
		label.Text = "701~1000度部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label217Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox78()
	{
		TextBox textBox = (TextBox78 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox78";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox84()
	{
		TextBox textBox = (TextBox84 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox84";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel218()
	{
		Label label = (Label218 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label218";
		label.Text = "1001度以上部分";
		label.Text = Convert.ToString(GetLocalResourceObject("Label218Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox79()
	{
		TextBox textBox = (TextBox79 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox79";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox85()
	{
		TextBox textBox = (TextBox85 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox85";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel24()
	{
		Panel panel = (Panel24 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel24";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    &nbsp;\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj = __BuildControlLabel27();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj2 = __BuildControlLabel148();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj3 = __BuildControlLabel149();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj4 = __BuildControlLabel150();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj5 = __BuildControlTextBox74();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj6 = __BuildControlTextBox80();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj7 = __BuildControlLabel175();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj8 = __BuildControlTextBox75();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj9 = __BuildControlTextBox81();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj10 = __BuildControlLabel215();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj11 = __BuildControlTextBox76();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj12 = __BuildControlTextBox82();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj13 = __BuildControlLabel216();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj14 = __BuildControlTextBox77();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj15 = __BuildControlTextBox83();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj16 = __BuildControlLabel217();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj17 = __BuildControlTextBox78();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj18 = __BuildControlTextBox84();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj19 = __BuildControlLabel218();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj20 = __BuildControlTextBox79();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj21 = __BuildControlTextBox85();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel168()
	{
		Label label = (Label168 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label168";
		label.Text = "每月用電度數分段";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel176()
	{
		Label label = (Label176 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label176";
		label.Text = "夏 月(6月1日至9月30日)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label28Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel177()
	{
		Label label = (Label177 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label177";
		label.Text = "非夏月(夏月以外時間)";
		label.Text = Convert.ToString(GetLocalResourceObject("Label100Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel219()
	{
		Label label = (Label219 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label219";
		label.Text = "330度以下部分";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox86()
	{
		TextBox textBox = (TextBox86 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox86";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox90()
	{
		TextBox textBox = (TextBox90 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox90";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel220()
	{
		Label label = (Label220 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label220";
		label.Text = "331~700度部分";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox87()
	{
		TextBox textBox = (TextBox87 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox87";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox91()
	{
		TextBox textBox = (TextBox91 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox91";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel221()
	{
		Label label = (Label221 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label221";
		label.Text = "701~1500度部分";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox88()
	{
		TextBox textBox = (TextBox88 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox88";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox92()
	{
		TextBox textBox = (TextBox92 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox92";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel222()
	{
		Label label = (Label222 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label222";
		label.Text = "1501度以上部分";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox89()
	{
		TextBox textBox = (TextBox89 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox89";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox93()
	{
		TextBox textBox = (TextBox93 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox93";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel25()
	{
		Panel panel = (Panel25 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel25";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"3\">\r\n                                                    &nbsp;\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj = __BuildControlLabel168();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj2 = __BuildControlLabel176();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj3 = __BuildControlLabel177();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj4 = __BuildControlLabel219();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj5 = __BuildControlTextBox86();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj6 = __BuildControlTextBox90();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj7 = __BuildControlLabel220();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj8 = __BuildControlTextBox87();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj9 = __BuildControlTextBox91();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj10 = __BuildControlLabel221();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj11 = __BuildControlTextBox88();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj12 = __BuildControlTextBox92();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    "));
		Label obj13 = __BuildControlLabel222();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj14 = __BuildControlTextBox89();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj15 = __BuildControlTextBox93();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel223()
	{
		Label label = (Label223 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label223";
		label.Text = "分 類";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel225()
	{
		Label label = (Label225 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label225";
		label.Text = "夏月(6月1日至9月30日)";
		label.Width = new Unit(159.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label28Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel226()
	{
		Label label = (Label226 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label226";
		label.Text = "非夏月(夏月以外時間) ";
		label.Width = new Unit(148.0, UnitType.Pixel);
		label.Text = Convert.ToString(GetLocalResourceObject("Label100Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel228()
	{
		Label label = (Label228 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label228";
		label.Text = "基本電費";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel259()
	{
		Label label = (Label259 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label259";
		label.Text = "每戶每月";
		label.Text = Convert.ToString(GetLocalResourceObject("Label33Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel260()
	{
		Label label = (Label260 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label260";
		label.Text = "單相";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel258()
	{
		Label label = (Label258 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label258";
		label.Text = "每戶每月";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox94()
	{
		TextBox textBox = (TextBox94 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox94";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox105()
	{
		TextBox textBox = (TextBox105 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox105";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel261()
	{
		Label label = (Label261 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label261";
		label.Text = "三相";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox95()
	{
		TextBox textBox = (TextBox95 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox95";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox106()
	{
		TextBox textBox = (TextBox106 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox106";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel229()
	{
		Label label = (Label229 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label229";
		label.Text = "經 常 契 約";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel232()
	{
		Label label = (Label232 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label232";
		label.Text = "每瓩每月";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox96()
	{
		TextBox textBox = (TextBox96 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox96";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox107()
	{
		TextBox textBox = (TextBox107 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox107";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel231()
	{
		Label label = (Label231 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label231";
		label.Text = "非 夏 月 契 約";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox97()
	{
		TextBox textBox = (TextBox97 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox97";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox108()
	{
		TextBox textBox = (TextBox108 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox108";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel233()
	{
		Label label = (Label233 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label233";
		label.Text = "週 六 半 尖 峰 契 約";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox98()
	{
		TextBox textBox = (TextBox98 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox98";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox109()
	{
		TextBox textBox = (TextBox109 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox109";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel235()
	{
		Label label = (Label235 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label235";
		label.Text = "離 峰 契 約 ";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox99()
	{
		TextBox textBox = (TextBox99 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox99";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox110()
	{
		TextBox textBox = (TextBox110 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox110";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel237()
	{
		Label label = (Label237 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label237";
		label.Text = "流動電費";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel238()
	{
		Label label = (Label238 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label238";
		label.Text = "週\r\n            一 到週五";
		label.Width = new Unit(90.0, UnitType.Pixel);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel239()
	{
		Label label = (Label239 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label239";
		label.Text = "尖 峰 時 間";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel241()
	{
		Label label = (Label241 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label241";
		label.Text = "07:30~22:30";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel242()
	{
		Label label = (Label242 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label242";
		label.Text = "每度";
		label.Text = Convert.ToString(GetLocalResourceObject("Label43Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox100()
	{
		TextBox textBox = (TextBox100 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox100";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox111()
	{
		TextBox textBox = (TextBox111 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox111";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel243()
	{
		Label label = (Label243 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label243";
		label.Text = "離\r\n            峰 時 間";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel244()
	{
		Label label = (Label244 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label244";
		label.Text = "00:00~07:30\r\n            ";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel245()
	{
		Label label = (Label245 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label245";
		label.Text = "22:30~24:00";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox101()
	{
		TextBox textBox = (TextBox101 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox101";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox112()
	{
		TextBox textBox = (TextBox112 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox112";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel247()
	{
		Label label = (Label247 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label247";
		label.Text = "週六";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel248()
	{
		Label label = (Label248 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label248";
		label.Text = "半尖峰時間 ";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel249()
	{
		Label label = (Label249 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label249";
		label.Text = "07:30~22:30";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox102()
	{
		TextBox textBox = (TextBox102 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox102";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox113()
	{
		TextBox textBox = (TextBox113 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox113";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel251()
	{
		Label label = (Label251 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label251";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel252()
	{
		Label label = (Label252 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label252";
		label.Text = "00:00~07:30 ";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel253()
	{
		Label label = (Label253 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label253";
		label.Text = "22:30~24:00";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox103()
	{
		TextBox textBox = (TextBox103 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox103";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox114()
	{
		TextBox textBox = (TextBox114 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox114";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel255()
	{
		Label label = (Label255 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label255";
		label.Text = "週日及離峰日";
		label.Width = new Unit(90.0, UnitType.Pixel);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel256()
	{
		Label label = (Label256 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label256";
		label.Text = "離 峰 時 間";
		label.Text = Convert.ToString(GetLocalResourceObject("Label9Resource1.Text"), CultureInfo.CurrentCulture);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel257()
	{
		Label label = (Label257 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label257";
		label.Text = "全日";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox104()
	{
		TextBox textBox = (TextBox104 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox104";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox115()
	{
		TextBox textBox = (TextBox115 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox115";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel26()
	{
		Panel panel = (Panel26 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel26";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                        <table class=\"PCMtable\">\r\n                                            <tr>\r\n                                                <td colspan=\"6\">\r\n                                                    "));
		Label obj = __BuildControlLabel223();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj2 = __BuildControlLabel225();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		Label obj3 = __BuildControlLabel226();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td class=\"style36\" rowspan=\"6\">\r\n                                                    "));
		Label obj4 = __BuildControlLabel228();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"2\" rowspan=\"2\">\r\n                                                    "));
		Label obj5 = __BuildControlLabel259();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj6 = __BuildControlLabel260();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style23\" rowspan=\"2\">\r\n                                                    "));
		Label obj7 = __BuildControlLabel258();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj8 = __BuildControlTextBox94();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj9 = __BuildControlTextBox105();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj10 = __BuildControlLabel261();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj11 = __BuildControlTextBox95();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj12 = __BuildControlTextBox106();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj13 = __BuildControlLabel229();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style23\" rowspan=\"4\">\r\n                                                    "));
		Label obj14 = __BuildControlLabel232();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj15 = __BuildControlTextBox96();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj16 = __BuildControlTextBox107();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj17 = __BuildControlLabel231();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj18 = __BuildControlTextBox97();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj19 = __BuildControlTextBox108();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj20 = __BuildControlLabel233();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj21 = __BuildControlTextBox98();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj22 = __BuildControlTextBox109();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"4\">\r\n                                                    "));
		Label obj23 = __BuildControlLabel235();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj24 = __BuildControlTextBox99();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj25 = __BuildControlTextBox110();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td rowspan=\"5\" class=\"style36\">\r\n                                                    "));
		Label obj26 = __BuildControlLabel237();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style33\" rowspan=\"2\">\r\n                                                    "));
		Label obj27 = __BuildControlLabel238();
		((IParserAccessor)panel).AddParsedSubObject((object)obj27);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style2\" colspan=\"2\">\r\n                                                    "));
		Label obj28 = __BuildControlLabel239();
		((IParserAccessor)panel).AddParsedSubObject((object)obj28);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style2\">\r\n                                                    "));
		Label obj29 = __BuildControlLabel241();
		((IParserAccessor)panel).AddParsedSubObject((object)obj29);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style23\" rowspan=\"5\">\r\n                                                    "));
		Label obj30 = __BuildControlLabel242();
		((IParserAccessor)panel).AddParsedSubObject((object)obj30);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style2\">\r\n                                                    "));
		TextBox obj31 = __BuildControlTextBox100();
		((IParserAccessor)panel).AddParsedSubObject((object)obj31);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td class=\"style2\" colspan=\"0\">\r\n                                                    "));
		TextBox obj32 = __BuildControlTextBox111();
		((IParserAccessor)panel).AddParsedSubObject((object)obj32);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj33 = __BuildControlLabel243();
		((IParserAccessor)panel).AddParsedSubObject((object)obj33);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj34 = __BuildControlLabel244();
		((IParserAccessor)panel).AddParsedSubObject((object)obj34);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj35 = __BuildControlLabel245();
		((IParserAccessor)panel).AddParsedSubObject((object)obj35);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj36 = __BuildControlTextBox101();
		((IParserAccessor)panel).AddParsedSubObject((object)obj36);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj37 = __BuildControlTextBox112();
		((IParserAccessor)panel).AddParsedSubObject((object)obj37);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td class=\"style33\" rowspan=\"2\">\r\n                                                    "));
		Label obj38 = __BuildControlLabel247();
		((IParserAccessor)panel).AddParsedSubObject((object)obj38);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj39 = __BuildControlLabel248();
		((IParserAccessor)panel).AddParsedSubObject((object)obj39);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj40 = __BuildControlLabel249();
		((IParserAccessor)panel).AddParsedSubObject((object)obj40);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj41 = __BuildControlTextBox102();
		((IParserAccessor)panel).AddParsedSubObject((object)obj41);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj42 = __BuildControlTextBox113();
		((IParserAccessor)panel).AddParsedSubObject((object)obj42);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj43 = __BuildControlLabel251();
		((IParserAccessor)panel).AddParsedSubObject((object)obj43);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj44 = __BuildControlLabel252();
		((IParserAccessor)panel).AddParsedSubObject((object)obj44);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                    <br />\r\n                                                    "));
		Label obj45 = __BuildControlLabel253();
		((IParserAccessor)panel).AddParsedSubObject((object)obj45);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj46 = __BuildControlTextBox103();
		((IParserAccessor)panel).AddParsedSubObject((object)obj46);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj47 = __BuildControlTextBox114();
		((IParserAccessor)panel).AddParsedSubObject((object)obj47);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td class=\"style33\">\r\n                                                    "));
		Label obj48 = __BuildControlLabel255();
		((IParserAccessor)panel).AddParsedSubObject((object)obj48);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"2\">\r\n                                                    "));
		Label obj49 = __BuildControlLabel256();
		((IParserAccessor)panel).AddParsedSubObject((object)obj49);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		Label obj50 = __BuildControlLabel257();
		((IParserAccessor)panel).AddParsedSubObject((object)obj50);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td>\r\n                                                    "));
		TextBox obj51 = __BuildControlTextBox104();
		((IParserAccessor)panel).AddParsedSubObject((object)obj51);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                                <td colspan=\"0\">\r\n                                                    "));
		TextBox obj52 = __BuildControlTextBox115();
		((IParserAccessor)panel).AddParsedSubObject((object)obj52);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                                </td>\r\n                                            </tr>\r\n                                        </table>\r\n                                    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel11()
	{
		Panel panel = (Panel11 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel11";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj = __BuildControlPanel13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj2 = __BuildControlPanel19();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj3 = __BuildControlPanel20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj4 = __BuildControlPanel21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj5 = __BuildControlPanel22();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj6 = __BuildControlPanel23();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj7 = __BuildControlPanel24();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj8 = __BuildControlPanel25();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Panel obj9 = __BuildControlPanel26();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                     "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView1()
	{
		View view = (View1 = new View());
		view.ID = "View1";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n "));
		Panel obj = __BuildControlPanel10();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n "));
		Panel obj2 = __BuildControlPanel11();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                                     "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlMultiView1()
	{
		MultiView multiView = (MultiView1 = new MultiView());
		multiView.ID = "MultiView1";
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n "));
		View obj = __BuildControlView1();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		ToolkitScriptManager obj = __BuildControlToolkitScriptManager1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n"));
		MultiView obj2 = __BuildControlMultiView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(feesetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>\r\n"));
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
		return -147623710;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
