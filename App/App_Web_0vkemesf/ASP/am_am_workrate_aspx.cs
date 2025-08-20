using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using AjaxControlToolkit;

namespace ASP;

public class am_am_workrate_aspx : AM_WorkRate, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_workrate_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_WorkRate.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_WorkRate.aspx", "~/AM/AM_WorkRate.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control2()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private DataBoundLiteralControl __BuildControl__control4()
	{
		DataBoundLiteralControl dataBoundLiteralControl = new DataBoundLiteralControl(2, 2);
		dataBoundLiteralControl.DataBinding += __DataBind__control4;
		return dataBoundLiteralControl;
	}

	public void __DataBind__control4(object sender, EventArgs e)
	{
		DataBoundLiteralControl dataBoundLiteralControl = (DataBoundLiteralControl)sender;
		_ = (Page)dataBoundLiteralControl.BindingContainer;
		dataBoundLiteralControl.SetDataBoundString(0, Convert.ToString(Styles.Render(new string[1] { "~/bundles/css/query" }), CultureInfo.CurrentCulture));
		dataBoundLiteralControl.SetDataBoundString(1, Convert.ToString(Scripts.Render(new string[1] { "~/bundles/js/workrate" }), CultureInfo.CurrentCulture));
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlTitle obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlMeta obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		DataBoundLiteralControl obj3 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Image __BuildControlimgTitle()
	{
		System.Web.UI.WebControls.Image image = (imgTitle = new System.Web.UI.WebControls.Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "imgTitle";
		image.ImageUrl = "~/img/icon16b_square.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTitle()
	{
		Label label = (lblTitle = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTitle";
		label.CssClass = "page-title langLblTitle";
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanTitle()
	{
		Panel panel = (PanTitle = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "PanTitle";
		panel.CssClass = "page-header";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		System.Web.UI.WebControls.Image obj = __BuildControlimgTitle();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n        "));
		Label obj2 = __BuildControllblTitle();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private ToolkitScriptManager __BuildControlscrMgr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ToolkitScriptManager val = (scrMgr = new ToolkitScriptManager());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "scrMgr";
		((ScriptManager)(object)val).EnableScriptGlobalization = true;
		((ScriptManager)(object)val).ScriptMode = ScriptMode.Release;
		((ScriptManager)(object)val).AsyncPostBackError += base.scrMgr_AsyncPostBackError;
		return val;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPart1()
	{
		Label label = (lblPart1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPart1";
		label.CssClass = "langLblPart1";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control8()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblPart1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSrc()
	{
		Label label = (lblSrc = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSrc";
		label.CssClass = "langLblSrc";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control13()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblSrc();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSed()
	{
		Label label = (lblSed = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSed";
		label.CssClass = "langLblSed";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control14()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblSed();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control12(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control13();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control14();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control11()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control12(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnPopup()
	{
		Button button = (btnPopup = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnPopup";
		button.CssClass = "langBtnPopup";
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control17()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnPopup();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSel()
	{
		Label label = (lblSel = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSel";
		return label;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control19(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj = __BuildControllblSel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control21()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnOK",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control20(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control21();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control23()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnCancel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control22(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control23();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpSrc()
	{
		UpdatePanel updatePanel = (updpSrc = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control19);
		updatePanel.ID = "updpSrc";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control20(updatePanel.Triggers);
		__BuildControl__control22(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control18()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpSrc();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control16(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control17();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control18();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control15()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control16(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control11();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control15();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblSrc()
	{
		Table table = (tblSrc = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblSrc";
		__BuildControl__control10(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control9()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblSrc();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control7(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control8();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control9();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control6()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control7(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control5(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control6();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart1()
	{
		Table table = (tblPart1 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart1";
		table.CssClass = "partition";
		__BuildControl__control5(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPart2()
	{
		Label label = (lblPart2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPart2";
		label.CssClass = "langLblPart2";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control27()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblPart2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblType()
	{
		Label label = (lblType = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblType";
		label.CssClass = "langLblType";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control32()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control36()
	{
		return new ListItem
		{
			Value = "H",
			Text = "<span class='langSpanPastHr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control37()
	{
		return new ListItem
		{
			Value = "D",
			Selected = true,
			Text = "<span class='langSpanPastDay'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control38()
	{
		return new ListItem
		{
			Value = "W",
			Text = "<span class='langSpanPastWeek'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control39()
	{
		return new ListItem
		{
			Value = "M",
			Text = "<span class='langSpanPastMonth'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control40()
	{
		return new ListItem
		{
			Value = "Q",
			Text = "<span class='langSpanPastQtr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control41()
	{
		return new ListItem
		{
			Value = "Y",
			Text = "<span class='langSpanPastYr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control35(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control36();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control37();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control38();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control39();
		__ctrl.Add(item4);
		ListItem item5 = __BuildControl__control40();
		__ctrl.Add(item5);
		ListItem item6 = __BuildControl__control41();
		__ctrl.Add(item6);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPrd()
	{
		RadioButtonList radioButtonList = (rblPrd = new RadioButtonList());
		radioButtonList.TemplateControl = this;
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPrd";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control35(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rbl_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control34(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		RadioButtonList obj = __BuildControlrblPrd();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control43()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control42(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control43();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control45()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblDef",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control44(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control45();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdPart2()
	{
		UpdatePanel updatePanel = (updPart2 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control34);
		updatePanel.ID = "updPart2";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control42(updatePanel.Triggers);
		__BuildControl__control44(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control33()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdPart2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control31(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control32();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control33();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control30()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control31(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblStart()
	{
		Label label = (lblStart = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblStart";
		label.CssClass = "langLblStart";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control48()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblStart();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control56()
	{
		return new ListItem
		{
			Value = ""
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control55(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control56();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblDef()
	{
		RadioButtonList radioButtonList = (rblDef = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblDef";
		radioButtonList.AutoPostBack = true;
		radioButtonList.CssClass = "rbldef";
		__BuildControl__control55(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rbl_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control54()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblDef();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtSt()
	{
		TextBox textBox = (txtSt = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtSt";
		textBox.CssClass = "calendar";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalextSt()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calextSt = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calextSt";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtSt";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlStH()
	{
		DropDownList dropDownList = (ddlStH = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlStH";
		dropDownList.CssClass = "ddldate";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSt()
	{
		Label label = (lblSt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSt";
		label.Text = " : ";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlStM()
	{
		DropDownList dropDownList = (ddlStM = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlStM";
		dropDownList.CssClass = "ddldate";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTo()
	{
		Label label = (lblTo = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTo";
		label.CssClass = "langLblTo";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtEnd()
	{
		TextBox textBox = (txtEnd = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtEnd";
		textBox.CssClass = "calendar";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalextEnd()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calextEnd = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calextEnd";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtEnd";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlEndH()
	{
		DropDownList dropDownList = (ddlEndH = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEndH";
		dropDownList.CssClass = "ddldate";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblEt()
	{
		Label label = (lblEt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblEt";
		label.Text = " : ";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlEndM()
	{
		DropDownList dropDownList = (ddlEndM = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEndM";
		dropDownList.CssClass = "ddldate";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control57()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		TextBox obj = __BuildControltxtSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		CalendarExtender obj2 = __BuildControlcalextSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n                                    "));
		DropDownList obj3 = __BuildControlddlStH();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControllblSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		DropDownList obj5 = __BuildControlddlStM();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		Label obj6 = __BuildControllblTo();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj6);
		TextBox obj7 = __BuildControltxtEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj7);
		CalendarExtender obj8 = __BuildControlcalextEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj8);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n                                    "));
		DropDownList obj9 = __BuildControlddlEndH();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj9);
		Label obj10 = __BuildControllblEt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj10);
		DropDownList obj11 = __BuildControlddlEndM();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj11);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control53(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control54();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control57();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control52()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control53(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control51(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control52();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblRange()
	{
		Table table = (tblRange = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblRange";
		__BuildControl__control51(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control50(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Table obj = __BuildControltblRange();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control59()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control58(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control59();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control61()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblDef",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control60(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control61();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpSt()
	{
		UpdatePanel updatePanel = (updpSt = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control50);
		updatePanel.ID = "updpSt";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control58(updatePanel.Triggers);
		__BuildControl__control60(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control49()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control47(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control48();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control49();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control46()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control47(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPart4()
	{
		Label label = (lblPart4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPart4";
		label.CssClass = "langLblPart4";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control64()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblPart4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control68()
	{
		return new ListItem
		{
			Value = "Mt",
			Text = "<span class='langSpanMt'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control69()
	{
		return new ListItem
		{
			Value = "Hr",
			Text = "<span class='langSpanHr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control70()
	{
		return new ListItem
		{
			Value = "D",
			Text = "<span class='langSpanDay'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control71()
	{
		return new ListItem
		{
			Value = "W",
			Text = "<span class='langSpanWeek'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control72()
	{
		return new ListItem
		{
			Value = "M",
			Text = "<span class='langSpanMonth'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control73()
	{
		return new ListItem
		{
			Value = "Q",
			Text = "<span class='langSpanQtr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control67(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control68();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control69();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control70();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control71();
		__ctrl.Add(item4);
		ListItem item5 = __BuildControl__control72();
		__ctrl.Add(item5);
		ListItem item6 = __BuildControl__control73();
		__ctrl.Add(item6);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblData()
	{
		RadioButtonList radioButtonList = (rblData = new RadioButtonList());
		radioButtonList.TemplateControl = this;
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblData";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control67(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control66(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		RadioButtonList obj = __BuildControlrblData();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control75()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control74(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control75();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control77()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblDef",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control76(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control77();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupPart4()
	{
		UpdatePanel updatePanel = (upPart4 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control66);
		updatePanel.ID = "upPart4";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control74(updatePanel.Triggers);
		__BuildControl__control76(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control65()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupPart4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control64();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control65();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control62()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control63(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control29(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control30();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control46();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control62();
		__ctrl.Add(row3);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPrd()
	{
		Table table = (tblPrd = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPrd";
		__BuildControl__control29(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control28()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control26(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control27();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control28();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control25()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control26(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control24(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control25();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart2()
	{
		Table table = (tblPart2 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart2";
		table.CssClass = "partition";
		__BuildControl__control24(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPart3()
	{
		Label label = (lblPart3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPart3";
		label.CssClass = "langLblPart3";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control81()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblPart3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control85()
	{
		return new ListItem
		{
			Value = "1"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control86()
	{
		return new ListItem
		{
			Value = "2"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control84(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control85();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control86();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlselColumn()
	{
		DropDownList dropDownList = (selColumn = new DropDownList());
		dropDownList.TemplateControl = this;
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "selColumn";
		__BuildControl__control84(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control83(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		DropDownList obj = __BuildControlselColumn();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupPart3()
	{
		UpdatePanel updatePanel = (upPart3 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control83);
		updatePanel.ID = "upPart3";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control82()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupPart3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control80(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control81();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control82();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control79()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control80(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblChkSum()
	{
		Label label = (lblChkSum = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblChkSum";
		label.CssClass = "langlblChkSum";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control89()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblChkSum();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private CheckBox __BuildControlchkSummary()
	{
		CheckBox checkBox = (chkSummary = new CheckBox());
		checkBox.TemplateControl = this;
		checkBox.ApplyStyleSheetSkin(this);
		checkBox.ID = "chkSummary";
		return checkBox;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control91(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		CheckBox obj = __BuildControlchkSummary();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlUpdatePanel1()
	{
		UpdatePanel updatePanel = (UpdatePanel1 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control91);
		updatePanel.ID = "UpdatePanel1";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control90()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlUpdatePanel1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control88(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control89();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control90();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control87()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control88(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control78(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control79();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control87();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart3()
	{
		Table table = (tblPart3 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart3";
		table.CssClass = "partition";
		__BuildControl__control78(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblWrkClr()
	{
		Label label = (lblWrkClr = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblWrkClr";
		label.BackColor = Color.FromArgb(124, 181, 236);
		label.Width = new Unit(50.0, UnitType.Pixel);
		label.Visible = false;
		label.Text = "\u00a0";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblWrk()
	{
		Label label = (lblWrk = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblWrk";
		label.Text = "";
		label.Visible = false;
		label.CssClass = "langlblWrk";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblNonWrkClr()
	{
		Label label = (lblNonWrkClr = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblNonWrkClr";
		label.BackColor = Color.FromArgb(67, 67, 72);
		label.Width = new Unit(50.0, UnitType.Pixel);
		label.Visible = false;
		label.Text = "\u00a0";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblNonWrk()
	{
		Label label = (lblNonWrk = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblNonWrk";
		label.Text = "";
		label.Visible = false;
		label.CssClass = "langlblNonWrk";
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnQry()
	{
		Button button = (btnQry = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnQry";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.OnClientClick = "return CheckQueryButton();";
		button.CssClass = "langBtnQry";
		button.Click += base.btnQry_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnExpCht()
	{
		Button button = (btnExpCht = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnExpCht";
		button.OnClientClick = "ExportMultiChart('updpCht'); return false;";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.CssClass = "langBtnCht";
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnExpExcel()
	{
		Button button = (btnExpExcel = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnExpExcel";
		button.OnClientClick = "ExportMultiXls('updpCht'); return false;";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.CssClass = "langBtnExl";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control96(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Label obj = __BuildControllblWrkClr();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		Label obj2 = __BuildControllblWrk();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Label obj3 = __BuildControllblNonWrkClr();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControllblNonWrk();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj4);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj5 = __BuildControlbtnQry();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj5);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj6 = __BuildControlbtnExpCht();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj6);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj7 = __BuildControlbtnExpExcel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj7);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control98()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnOK",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control97(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control98();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control100()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnCancel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control99(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control100();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpQry()
	{
		UpdatePanel updatePanel = (updpQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control96);
		updatePanel.ID = "updpQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control97(updatePanel.Triggers);
		__BuildControl__control99(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control95()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpQry();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control94(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control95();
		__ctrl.Add(cell);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control93()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control94(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control92(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control93();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblBtns()
	{
		Table table = (tblBtns = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBtns";
		__BuildControl__control92(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Literal __BuildControlltChart()
	{
		Literal literal = (ltChart = new Literal());
		literal.TemplateControl = this;
		literal.ID = "ltChart";
		return literal;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control101(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <div id=\"divLoad\"></div>\r\n                <div id=\"divView\">\r\n                    "));
		Literal obj = __BuildControlltChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </div>\r\n            "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control103()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control102(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control103();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpCht()
	{
		UpdatePanel updatePanel = (updpCht = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control101);
		updatePanel.ID = "updpCht";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control102(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanCont()
	{
		Panel panel = (PanCont = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "PanCont";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		Table obj = __BuildControltblPart1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\">\r\n    "));
		Table obj2 = __BuildControltblPart2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\">\r\n    "));
		Table obj3 = __BuildControltblPart3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\">\r\n    <div align=\"right\">\r\n        "));
		Table obj4 = __BuildControltblBtns();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</div><div align=\"center\">\r\n        "));
		UpdatePanel obj5 = __BuildControlupdpCht();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnClose()
	{
		Button button = (btnClose = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnClose";
		button.Text = "X";
		button.BackColor = Color.Gray;
		button.Click += base.btnCancel_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblLeg()
	{
		Label label = (lblLeg = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblLeg";
		label.CssClass = "langLblLeg";
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control106()
	{
		return new ListItem
		{
			Value = "Man",
			Selected = true,
			Text = "<span class='langSpanMan'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control107()
	{
		return new ListItem
		{
			Value = "Fav",
			Text = "<span class='langSpanFav'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control105(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control106();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control107();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblSrc()
	{
		RadioButtonList radioButtonList = (rblSrc = new RadioButtonList());
		radioButtonList.TemplateControl = this;
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblSrc";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control105(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblSrc_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control111()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcM'></span>";
		tableHeaderCell.Width = new Unit(100.0, UnitType.Pixel);
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control112()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcT'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control113()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcHier'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control114()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcN'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control115()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcU'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control116()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcE'></span>";
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control117()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control110(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control111();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control112();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control113();
		__ctrl.Add(cell3);
		TableHeaderCell cell4 = __BuildControl__control114();
		__ctrl.Add(cell4);
		TableHeaderCell cell5 = __BuildControl__control115();
		__ctrl.Add(cell5);
		TableHeaderCell cell6 = __BuildControl__control116();
		__ctrl.Add(cell6);
		TableHeaderCell cell7 = __BuildControl__control117();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control109()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control110(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlKid()
	{
		DropDownList dropDownList = (ddlKid = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlKid";
		dropDownList.DataTextField = "nm";
		dropDownList.DataValueField = "kid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlKid_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control120()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Visible = false;
		DropDownList obj = __BuildControlddlKid();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control123()
	{
		return new ListItem
		{
			Value = "TAG"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control124()
	{
		return new ListItem
		{
			Value = "FB"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control125()
	{
		return new ListItem
		{
			Value = "HIER"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control122(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control123();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control124();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control125();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlType()
	{
		DropDownList dropDownList = (ddlType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlType";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		__BuildControl__control122(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.ddlType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control121()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtHier()
	{
		HtmlInputText htmlInputText = (txtHier = new HtmlInputText());
		htmlInputText.ID = "txtHier";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.Size = 20;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlparent_key()
	{
		HtmlInputHidden htmlInputHidden = (parent_key = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "parent_key";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control126()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divHier\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj = __BuildControltxtHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		HtmlInputHidden obj2 = __BuildControlparent_key();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlEq()
	{
		DropDownList dropDownList = (ddlEq = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEq";
		dropDownList.DataTextField = "eqnm";
		dropDownList.DataValueField = "eid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "filterable";
		dropDownList.SelectedIndexChanged += base.ddlEq_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetEq()
	{
		Button button = (btnGetEq = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetEq";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetEq_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlFb()
	{
		DropDownList dropDownList = (ddlFb = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlFb";
		dropDownList.DataTextField = "fnm";
		dropDownList.DataValueField = "fid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.Visible = false;
		dropDownList.SelectedIndexChanged += base.ddlOthers_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlGrp()
	{
		DropDownList dropDownList = (ddlGrp = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlGrp";
		dropDownList.DataTextField = "gpnm";
		dropDownList.DataValueField = "gpid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.Visible = false;
		dropDownList.SelectedIndexChanged += base.ddlOthers_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control127()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlEq();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetEq();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		DropDownList obj3 = __BuildControlddlFb();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		DropDownList obj4 = __BuildControlddlGrp();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTag()
	{
		DropDownList dropDownList = (ddlTag = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTag";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "filterable";
		dropDownList.SelectedIndexChanged += base.ddlOthers_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetCtag()
	{
		Button button = (btnGetCtag = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetCtag";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetCtag_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control128()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlTag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetCtag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnRefresh()
	{
		Button button = (btnRefresh = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnRefresh";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnRefresh_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtEgHier()
	{
		HtmlInputText htmlInputText = (txtEgHier = new HtmlInputText());
		htmlInputText.ID = "txtEgHier";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.Size = 20;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlparent_eg_key()
	{
		HtmlInputHidden htmlInputHidden = (parent_eg_key = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "parent_eg_key";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control129()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		Button obj = __BuildControlbtnRefresh();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divEgHier\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj2 = __BuildControltxtEgHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		HtmlInputHidden obj3 = __BuildControlparent_eg_key();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divEgHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnAdd()
	{
		Button button = (btnAdd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnAdd";
		button.Text = "+";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.Click += base.btnAdd_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control130()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnAdd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control119(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control120();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control121();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control126();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control127();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control128();
		__ctrl.Add(cell5);
		TableCell cell6 = __BuildControl__control129();
		__ctrl.Add(cell6);
		TableCell cell7 = __BuildControl__control130();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control118()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control119(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control108(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control109();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control118();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblCond()
	{
		Table table = (tblCond = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblCond";
		table.CssClass = "condtable-in-modal";
		__BuildControl__control108(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control134()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class=langSpanThcFav></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlFav()
	{
		DropDownList dropDownList = (ddlFav = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlFav";
		dropDownList.DataTextField = "fnm";
		dropDownList.DataValueField = "ftid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "ddl-styleFav";
		dropDownList.SelectedIndexChanged += base.ddlFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control135()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlFav();
		((IParserAccessor)tableHeaderCell).AddParsedSubObject((object)obj);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnDel()
	{
		Button button = (btnDel = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnDel";
		button.Text = "-";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.OnClientClick = "return CheckDeleteButton();";
		button.Click += base.btnDel_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control136()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnDel();
		((IParserAccessor)tableHeaderCell).AddParsedSubObject((object)obj);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control133(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control134();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control135();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control136();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control132()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control133(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control131(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control132();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblFav()
	{
		Table table = (tblFav = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblFav";
		table.CssClass = "favtable-in-modal";
		table.Visible = false;
		__BuildControl__control131(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control137(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control138(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control139(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control140(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Bold = true;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control141(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control142(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control143(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private CommandField __BuildControl__control145()
	{
		return new CommandField
		{
			ShowDeleteButton = true,
			ButtonType = ButtonType.Image,
			DeleteImageUrl = "~/img/icon16k_trashcan1.png"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control146()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control148(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvKind";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control147()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		__BuildControl__control148(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control150(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvHier";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control149()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		__BuildControl__control150(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control152(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvName";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control151()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		__BuildControl__control152(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control154(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvTag";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control153()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		__BuildControl__control154(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control144(DataControlFieldCollection __ctrl)
	{
		CommandField field = __BuildControl__control145();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control146();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control147();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control149();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control151();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control153();
		__ctrl.Add(field6);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control155(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control156(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control157(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control158(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(111, 141, 174);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvRecord()
	{
		GridView gridView = (grvRecord = new GridView());
		gridView.TemplateControl = this;
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvRecord";
		gridView.CellPadding = 4;
		gridView.ForeColor = Color.FromArgb(51, 51, 51);
		gridView.GridLines = GridLines.None;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control137(gridView.EditRowStyle);
		__BuildControl__control138(gridView.FooterStyle);
		__BuildControl__control139(gridView.RowStyle);
		__BuildControl__control140(gridView.SelectedRowStyle);
		__BuildControl__control141(gridView.PagerStyle);
		__BuildControl__control142(gridView.HeaderStyle);
		__BuildControl__control143(gridView.AlternatingRowStyle);
		__BuildControl__control144(gridView.Columns);
		__BuildControl__control155(gridView.SortedAscendingCellStyle);
		__BuildControl__control156(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control157(gridView.SortedDescendingCellStyle);
		__BuildControl__control158(gridView.SortedDescendingHeaderStyle);
		gridView.RowDeleting += base.grvRecord_RowDeleting;
		return gridView;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control159(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control160(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control161(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control162(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Bold = true;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control163(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control164(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control165(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control167()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control169(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvKind";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control168()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		__BuildControl__control169(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control171(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvHier";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control170()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		__BuildControl__control171(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control173(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvName";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control172()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		__BuildControl__control173(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control175(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvTag";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control174()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		__BuildControl__control175(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control166(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control167();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control168();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control170();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control172();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control174();
		__ctrl.Add(field5);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control176(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control177(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control178(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control179(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(111, 141, 174);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvFav()
	{
		GridView gridView = (grvFav = new GridView());
		gridView.TemplateControl = this;
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvFav";
		gridView.CellPadding = 4;
		gridView.ForeColor = Color.FromArgb(51, 51, 51);
		gridView.GridLines = GridLines.None;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control159(gridView.EditRowStyle);
		__BuildControl__control160(gridView.FooterStyle);
		__BuildControl__control161(gridView.RowStyle);
		__BuildControl__control162(gridView.SelectedRowStyle);
		__BuildControl__control163(gridView.PagerStyle);
		__BuildControl__control164(gridView.HeaderStyle);
		__BuildControl__control165(gridView.AlternatingRowStyle);
		__BuildControl__control166(gridView.Columns);
		__BuildControl__control176(gridView.SortedAscendingCellStyle);
		__BuildControl__control177(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control178(gridView.SortedDescendingCellStyle);
		__BuildControl__control179(gridView.SortedDescendingHeaderStyle);
		return gridView;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtFav()
	{
		TextBox textBox = (txtFav = new TextBox());
		textBox.TemplateControl = this;
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtFav";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnFav()
	{
		Button button = (btnFav = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnFav";
		button.OnClientClick = "return CheckAddFavButton();";
		button.Visible = false;
		button.CssClass = "langBtnFav";
		button.Click += base.btnFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnUpdFav()
	{
		Button button = (btnUpdFav = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnUpdFav";
		button.CssClass = "invisible";
		button.Click += base.btnUpdFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnMpeShow()
	{
		Button button = (btnMpeShow = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnMpeShow";
		button.CssClass = "invisible";
		button.Click += base.btnMpeShow_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnMpeHide()
	{
		Button button = (btnMpeHide = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnMpeHide";
		button.CssClass = "invisible";
		button.Click += base.btnMpeHide_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnOK()
	{
		Button button = (btnOK = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnOK";
		button.CssClass = "langBtnOK";
		button.Click += base.btnOK_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnCancel()
	{
		Button button = (btnCancel = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnCancel";
		button.CssClass = "langBtnCancel";
		button.Click += base.btnCancel_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control104(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            <div class=\"dlgclosed\">\r\n                "));
		Button obj = __BuildControlbtnClose();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            </div>\r\n            <div class=\"panel-content\">\r\n            <fieldset>\r\n                <legend id=\"legend\">\r\n                    "));
		Label obj2 = __BuildControllblLeg();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </legend>\r\n                "));
		RadioButtonList obj3 = __BuildControlrblSrc();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <br />\r\n                "));
		Table obj4 = __BuildControltblCond();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj4);
		Table obj5 = __BuildControltblFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj5);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("<br />"));
		GridView obj6 = __BuildControlgrvRecord();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj6);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		GridView obj7 = __BuildControlgrvFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj7);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <hr />\r\n                <div>\r\n                    <div class=\"align-left\">\r\n                        "));
		TextBox obj8 = __BuildControltxtFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj8);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj9 = __BuildControlbtnFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj9);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj10 = __BuildControlbtnUpdFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj10);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj11 = __BuildControlbtnMpeShow();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj11);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj12 = __BuildControlbtnMpeHide();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj12);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    </div>\r\n                    <div class=\"align-right\">\r\n                        "));
		Button obj13 = __BuildControlbtnOK();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj13);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj14 = __BuildControlbtnCancel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj14);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    </div>\r\n                </div>\r\n            </fieldset>\r\n              </div>"));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control181()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control182()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control183()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control184()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control185()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control186()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control187()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control188()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control189()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control190()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control191()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control192()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnRefresh",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control193()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control194()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control195()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control196()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control197()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control198()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control199()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control200()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control201()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control202()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control203()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control204()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnRefresh",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control205()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control180(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control181();
		__ctrl.Add(item);
		AsyncPostBackTrigger item2 = __BuildControl__control182();
		__ctrl.Add(item2);
		AsyncPostBackTrigger item3 = __BuildControl__control183();
		__ctrl.Add(item3);
		AsyncPostBackTrigger item4 = __BuildControl__control184();
		__ctrl.Add(item4);
		AsyncPostBackTrigger item5 = __BuildControl__control185();
		__ctrl.Add(item5);
		AsyncPostBackTrigger item6 = __BuildControl__control186();
		__ctrl.Add(item6);
		AsyncPostBackTrigger item7 = __BuildControl__control187();
		__ctrl.Add(item7);
		AsyncPostBackTrigger item8 = __BuildControl__control188();
		__ctrl.Add(item8);
		AsyncPostBackTrigger item9 = __BuildControl__control189();
		__ctrl.Add(item9);
		AsyncPostBackTrigger item10 = __BuildControl__control190();
		__ctrl.Add(item10);
		AsyncPostBackTrigger item11 = __BuildControl__control191();
		__ctrl.Add(item11);
		AsyncPostBackTrigger item12 = __BuildControl__control192();
		__ctrl.Add(item12);
		AsyncPostBackTrigger item13 = __BuildControl__control193();
		__ctrl.Add(item13);
		AsyncPostBackTrigger item14 = __BuildControl__control194();
		__ctrl.Add(item14);
		AsyncPostBackTrigger item15 = __BuildControl__control195();
		__ctrl.Add(item15);
		AsyncPostBackTrigger item16 = __BuildControl__control196();
		__ctrl.Add(item16);
		AsyncPostBackTrigger item17 = __BuildControl__control197();
		__ctrl.Add(item17);
		AsyncPostBackTrigger item18 = __BuildControl__control198();
		__ctrl.Add(item18);
		AsyncPostBackTrigger item19 = __BuildControl__control199();
		__ctrl.Add(item19);
		AsyncPostBackTrigger item20 = __BuildControl__control200();
		__ctrl.Add(item20);
		AsyncPostBackTrigger item21 = __BuildControl__control201();
		__ctrl.Add(item21);
		AsyncPostBackTrigger item22 = __BuildControl__control202();
		__ctrl.Add(item22);
		AsyncPostBackTrigger item23 = __BuildControl__control203();
		__ctrl.Add(item23);
		AsyncPostBackTrigger item24 = __BuildControl__control204();
		__ctrl.Add(item24);
		AsyncPostBackTrigger item25 = __BuildControl__control205();
		__ctrl.Add(item25);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control207()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control206(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control207();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control209()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control208(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control209();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control211()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control210(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control211();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control213()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control212(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control213();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control215()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control214(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control215();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control217()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control216(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control217();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control219()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control218(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control219();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control221()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control220(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control221();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control223()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control222(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control223();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control225()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control224(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control225();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control227()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnRefresh",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control226(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control227();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control229()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control228(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control229();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupanQry()
	{
		UpdatePanel updatePanel = (upanQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control104);
		updatePanel.ID = "upanQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control180(updatePanel.Triggers);
		__BuildControl__control206(updatePanel.Triggers);
		__BuildControl__control208(updatePanel.Triggers);
		__BuildControl__control210(updatePanel.Triggers);
		__BuildControl__control212(updatePanel.Triggers);
		__BuildControl__control214(updatePanel.Triggers);
		__BuildControl__control216(updatePanel.Triggers);
		__BuildControl__control218(updatePanel.Triggers);
		__BuildControl__control220(updatePanel.Triggers);
		__BuildControl__control222(updatePanel.Triggers);
		__BuildControl__control224(updatePanel.Triggers);
		__BuildControl__control226(updatePanel.Triggers);
		__BuildControl__control228(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpanDialog()
	{
		Panel panel = (panDialog = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "panDialog";
		panel.CssClass = "panel-in-modal";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		UpdatePanel obj = __BuildControlupanQry();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return panel;
	}

	[DebuggerNonUserCode]
	private ModalPopupExtender __BuildControlmpeDlg()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ModalPopupExtender val = (mpeDlg = new ModalPopupExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "mpeDlg";
		((ExtenderControl)(object)val).TargetControlID = "btnPopup";
		val.PopupControlID = "panDialog";
		val.BackgroundCssClass = "modalBackground";
		val.DropShadow = true;
		return val;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlwindow_width()
	{
		HiddenField hiddenField = (window_width = new HiddenField());
		hiddenField.ID = "window_width";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlwindow_height()
	{
		HiddenField hiddenField = (window_height = new HiddenField());
		hiddenField.ID = "window_height";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidSrc()
	{
		HiddenField hiddenField = (hidSrc = new HiddenField());
		hiddenField.ID = "hidSrc";
		hiddenField.Value = "0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidEditing()
	{
		HiddenField hiddenField = (hidEditing = new HiddenField());
		hiddenField.ID = "hidEditing";
		hiddenField.Value = "0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlHidList()
	{
		HiddenField hiddenField = (HidList = new HiddenField());
		hiddenField.ID = "HidList";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlHidPrivLevel()
	{
		HiddenField hiddenField = (HidPrivLevel = new HiddenField());
		hiddenField.ID = "HidPrivLevel";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg1()
	{
		HiddenField hiddenField = (hidInfoMsg1 = new HiddenField());
		hiddenField.ID = "hidInfoMsg1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg2()
	{
		HiddenField hiddenField = (hidInfoMsg2 = new HiddenField());
		hiddenField.ID = "hidInfoMsg2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg3()
	{
		HiddenField hiddenField = (hidInfoMsg3 = new HiddenField());
		hiddenField.ID = "hidInfoMsg3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg4()
	{
		HiddenField hiddenField = (hidInfoMsg4 = new HiddenField());
		hiddenField.ID = "hidInfoMsg4";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg5()
	{
		HiddenField hiddenField = (hidInfoMsg5 = new HiddenField());
		hiddenField.ID = "hidInfoMsg5";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg6()
	{
		HiddenField hiddenField = (hidInfoMsg6 = new HiddenField());
		hiddenField.ID = "hidInfoMsg6";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg7()
	{
		HiddenField hiddenField = (hidInfoMsg7 = new HiddenField());
		hiddenField.ID = "hidInfoMsg7";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg8()
	{
		HiddenField hiddenField = (hidInfoMsg8 = new HiddenField());
		hiddenField.ID = "hidInfoMsg8";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg9()
	{
		HiddenField hiddenField = (hidInfoMsg9 = new HiddenField());
		hiddenField.ID = "hidInfoMsg9";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg10()
	{
		HiddenField hiddenField = (hidInfoMsg10 = new HiddenField());
		hiddenField.ID = "hidInfoMsg10";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg11()
	{
		HiddenField hiddenField = (hidInfoMsg11 = new HiddenField());
		hiddenField.ID = "hidInfoMsg11";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg12()
	{
		HiddenField hiddenField = (hidInfoMsg12 = new HiddenField());
		hiddenField.ID = "hidInfoMsg12";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg13()
	{
		HiddenField hiddenField = (hidInfoMsg13 = new HiddenField());
		hiddenField.ID = "hidInfoMsg13";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg14()
	{
		HiddenField hiddenField = (hidInfoMsg14 = new HiddenField());
		hiddenField.ID = "hidInfoMsg14";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg15()
	{
		HiddenField hiddenField = (hidInfoMsg15 = new HiddenField());
		hiddenField.ID = "hidInfoMsg15";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidInfoMsg16()
	{
		HiddenField hiddenField = (hidInfoMsg16 = new HiddenField());
		hiddenField.ID = "hidInfoMsg16";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidCalTAG()
	{
		HiddenField hiddenField = (hidCalTAG = new HiddenField());
		hiddenField.ID = "hidCalTAG";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidEquTAG()
	{
		HiddenField hiddenField = (hidEquTAG = new HiddenField());
		hiddenField.ID = "hidEquTAG";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidHIER()
	{
		HiddenField hiddenField = (hidHIER = new HiddenField());
		hiddenField.ID = "hidHIER";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidTitle()
	{
		HiddenField hiddenField = (hidTitle = new HiddenField());
		hiddenField.ID = "hidTitle";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidComp()
	{
		HiddenField hiddenField = (hidComp = new HiddenField());
		hiddenField.ID = "hidComp";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWorkRate()
	{
		HiddenField hiddenField = (hidWorkRate = new HiddenField());
		hiddenField.ID = "hidWorkRate";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidNonWorkRate()
	{
		HiddenField hiddenField = (hidNonWorkRate = new HiddenField());
		hiddenField.ID = "hidNonWorkRate";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidNoTag()
	{
		HiddenField hiddenField = (hidNoTag = new HiddenField());
		hiddenField.ID = "hidNoTag";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		Panel obj = __BuildControlPanTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		ToolkitScriptManager obj2 = __BuildControlscrMgr();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		Panel obj3 = __BuildControlPanCont();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    <!-- Panel Modal Dialog -->\r\n    "));
		Panel obj4 = __BuildControlpanDialog();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n\t"));
		ModalPopupExtender obj5 = __BuildControlmpeDlg();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj6 = __BuildControlwindow_width();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj7 = __BuildControlwindow_height();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj8 = __BuildControlhidSrc();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj9 = __BuildControlhidEditing();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj10 = __BuildControlHidList();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj11 = __BuildControlHidPrivLevel();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj12 = __BuildControlhidInfoMsg1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlhidInfoMsg2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj14 = __BuildControlhidInfoMsg3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj15 = __BuildControlhidInfoMsg4();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj16 = __BuildControlhidInfoMsg5();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj16);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj17 = __BuildControlhidInfoMsg6();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj17);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj18 = __BuildControlhidInfoMsg7();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj18);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj19 = __BuildControlhidInfoMsg8();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj19);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj20 = __BuildControlhidInfoMsg9();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj20);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj21 = __BuildControlhidInfoMsg10();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj21);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj22 = __BuildControlhidInfoMsg11();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj22);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj23 = __BuildControlhidInfoMsg12();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj23);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj24 = __BuildControlhidInfoMsg13();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj24);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj25 = __BuildControlhidInfoMsg14();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj25);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj26 = __BuildControlhidInfoMsg15();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj26);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj27 = __BuildControlhidInfoMsg16();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj27);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj28 = __BuildControlhidCalTAG();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj28);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj29 = __BuildControlhidEquTAG();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj29);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj30 = __BuildControlhidHIER();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj30);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj31 = __BuildControlhidTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj31);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj32 = __BuildControlhidComp();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj32);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj33 = __BuildControlhidWorkRate();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj33);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj34 = __BuildControlhidNonWorkRate();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj34);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj35 = __BuildControlhidNoTag();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj35);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n"));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_workrate_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html>\r\n"));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n"));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>"));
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
		return -372717054;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
