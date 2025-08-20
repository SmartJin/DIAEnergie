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

public class am_am_multipledataanalysis_aspx : AM_MultipleDataAnalysis, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_multipledataanalysis_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_MultipleDataAnalysis.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_MultipleDataAnalysis.aspx", "~/AM/AM_MultipleDataAnalysis.aspx.cs" });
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
		dataBoundLiteralControl.SetDataBoundString(1, Convert.ToString(Scripts.Render(new string[1] { "~/bundles/js/query" }), CultureInfo.CurrentCulture));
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
	private void __BuildControl__control20(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj = __BuildControllblSel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control22()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnOK",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control21(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control22();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control24()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnCancel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control23(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control24();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControl__control19()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control20);
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control21(updatePanel.Triggers);
		__BuildControl__control23(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control18()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControl__control19();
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
	private Table __BuildControltblTitle()
	{
		Table table = (tblTitle = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblTitle";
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
	private TableCell __BuildControl__control28()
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
	private TableCell __BuildControl__control34()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control37()
	{
		return new ListItem
		{
			Value = "D",
			Selected = true,
			Text = "<span class='langSpanDay'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control38()
	{
		return new ListItem
		{
			Value = "W",
			Text = "<span class='langSpanWeek'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control39()
	{
		return new ListItem
		{
			Value = "M",
			Text = "<span class='langSpanMonth'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control40()
	{
		return new ListItem
		{
			Value = "Q",
			Text = "<span class='langSpanQtr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control41()
	{
		return new ListItem
		{
			Value = "Y",
			Text = "<span class='langSpanYear'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control36(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control37();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control38();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control39();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control40();
		__ctrl.Add(item4);
		ListItem item5 = __BuildControl__control41();
		__ctrl.Add(item5);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPrd()
	{
		RadioButtonList radioButtonList = (rblPrd = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPrd";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control36(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblPrd_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control35()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		RadioButtonList obj = __BuildControlrblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTcnt()
	{
		Label label = (lblTcnt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTcnt";
		label.CssClass = "langLblTcnt";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control42()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTcnt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTcnt()
	{
		DropDownList dropDownList = (ddlTcnt = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTcnt";
		dropDownList.CssClass = "ddldate";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlTcnt_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control43()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		DropDownList obj = __BuildControlddlTcnt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control33(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control34();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control35();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control42();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control43();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control32()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control33(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control31(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control32();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblDtp()
	{
		Table table = (tblDtp = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblDtp";
		__BuildControl__control31(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control30(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Table obj = __BuildControltblDtp();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control45()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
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
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control30);
		updatePanel.ID = "updPart2";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control44(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime1()
	{
		Label label = (lblTime1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime1";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control51()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate1()
	{
		TextBox textBox = (txtDate1 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate1";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt1()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt1 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt1";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate1";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD1()
	{
		Panel panel = (pnlD1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD1";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY1()
	{
		DropDownList dropDownList = (ddlWY1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY1";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW1()
	{
		DropDownList dropDownList = (ddlWW1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW1";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW1()
	{
		Panel panel = (pnlW1 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW1";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlWY1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control53(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control55()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY1",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control54(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control55();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW1()
	{
		UpdatePanel updatePanel = (updW1 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control53);
		updatePanel.ID = "updW1";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control54(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY1()
	{
		DropDownList dropDownList = (ddlMY1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY1";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM1()
	{
		DropDownList dropDownList = (ddlMM1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM1";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM1()
	{
		Panel panel = (pnlM1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM1";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY1()
	{
		DropDownList dropDownList = (ddlQY1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY1";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ1()
	{
		DropDownList dropDownList = (ddlQQ1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ1";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ1()
	{
		Panel panel = (pnlQ1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ1";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY1()
	{
		DropDownList dropDownList = (ddlYY1 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY1";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY1()
	{
		Panel panel = (pnlY1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY1";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control52()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY1();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime2()
	{
		Label label = (lblTime2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime2";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control56()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate2()
	{
		TextBox textBox = (txtDate2 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate2";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt2()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt2 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt2";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate2";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD2()
	{
		Panel panel = (pnlD2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD2";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY2()
	{
		DropDownList dropDownList = (ddlWY2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY2";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW2()
	{
		DropDownList dropDownList = (ddlWW2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW2";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW2()
	{
		Panel panel = (pnlW2 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW2";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlWY2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control58(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control60()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY2",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control59(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control60();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW2()
	{
		UpdatePanel updatePanel = (updW2 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control58);
		updatePanel.ID = "updW2";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control59(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY2()
	{
		DropDownList dropDownList = (ddlMY2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY2";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM2()
	{
		DropDownList dropDownList = (ddlMM2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM2";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM2()
	{
		Panel panel = (pnlM2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM2";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY2()
	{
		DropDownList dropDownList = (ddlQY2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY2";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ2()
	{
		DropDownList dropDownList = (ddlQQ2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ2";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ2()
	{
		Panel panel = (pnlQ2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ2";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY2()
	{
		DropDownList dropDownList = (ddlYY2 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY2";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY2()
	{
		Panel panel = (pnlY2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY2";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control57()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control50(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control51();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control52();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control56();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control57();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control49()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control50(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime3()
	{
		Label label = (lblTime3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime3";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control63()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate3()
	{
		TextBox textBox = (txtDate3 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate3";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt3()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt3 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt3";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate3";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD3()
	{
		Panel panel = (pnlD3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD3";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY3()
	{
		DropDownList dropDownList = (ddlWY3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY3";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW3()
	{
		DropDownList dropDownList = (ddlWW3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW3";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW3()
	{
		Panel panel = (pnlW3 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW3";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlWY3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control65(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW3();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control67()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY3",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control66(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control67();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW3()
	{
		UpdatePanel updatePanel = (updW3 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control65);
		updatePanel.ID = "updW3";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control66(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY3()
	{
		DropDownList dropDownList = (ddlMY3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY3";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM3()
	{
		DropDownList dropDownList = (ddlMM3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM3";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM3()
	{
		Panel panel = (pnlM3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM3";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY3()
	{
		DropDownList dropDownList = (ddlQY3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY3";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ3()
	{
		DropDownList dropDownList = (ddlQQ3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ3";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ3()
	{
		Panel panel = (pnlQ3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ3";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY3()
	{
		DropDownList dropDownList = (ddlYY3 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY3";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY3()
	{
		Panel panel = (pnlY3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY3";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control64()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime4()
	{
		Label label = (lblTime4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime4";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control68()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate4()
	{
		TextBox textBox = (txtDate4 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate4";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt4()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt4 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt4";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate4";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD4()
	{
		Panel panel = (pnlD4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD4";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY4()
	{
		DropDownList dropDownList = (ddlWY4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY4";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW4()
	{
		DropDownList dropDownList = (ddlWW4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW4";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW4()
	{
		Panel panel = (pnlW4 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW4";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t    "));
		DropDownList obj = __BuildControlddlWY4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control70(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW4();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control72()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY4",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control71(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control72();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW4()
	{
		UpdatePanel updatePanel = (updW4 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control70);
		updatePanel.ID = "updW4";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control71(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY4()
	{
		DropDownList dropDownList = (ddlMY4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY4";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM4()
	{
		DropDownList dropDownList = (ddlMM4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM4";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM4()
	{
		Panel panel = (pnlM4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM4";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY4()
	{
		DropDownList dropDownList = (ddlQY4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY4";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ4()
	{
		DropDownList dropDownList = (ddlQQ4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ4";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ4()
	{
		Panel panel = (pnlQ4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ4";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY4()
	{
		DropDownList dropDownList = (ddlYY4 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY4";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY4()
	{
		Panel panel = (pnlY4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY4";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control69()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control62(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control63();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control64();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control68();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control69();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control61()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control62(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime5()
	{
		Label label = (lblTime5 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime5";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control75()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate5()
	{
		TextBox textBox = (txtDate5 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate5";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt5()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt5 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt5";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate5";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD5()
	{
		Panel panel = (pnlD5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD5";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY5()
	{
		DropDownList dropDownList = (ddlWY5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY5";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW5()
	{
		DropDownList dropDownList = (ddlWW5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW5";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW5()
	{
		Panel panel = (pnlW5 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW5";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t    "));
		DropDownList obj = __BuildControlddlWY5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control77(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW5();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control79()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY5",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control78(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control79();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW5()
	{
		UpdatePanel updatePanel = (updW5 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control77);
		updatePanel.ID = "updW5";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control78(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY5()
	{
		DropDownList dropDownList = (ddlMY5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY5";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM5()
	{
		DropDownList dropDownList = (ddlMM5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM5";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM5()
	{
		Panel panel = (pnlM5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM5";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY5()
	{
		DropDownList dropDownList = (ddlQY5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY5";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ5()
	{
		DropDownList dropDownList = (ddlQQ5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ5";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ5()
	{
		Panel panel = (pnlQ5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ5";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY5()
	{
		DropDownList dropDownList = (ddlYY5 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY5";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY5()
	{
		Panel panel = (pnlY5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY5";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control76()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY5();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime6()
	{
		Label label = (lblTime6 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime6";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control80()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate6()
	{
		TextBox textBox = (txtDate6 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate6";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt6()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt6 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt6";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate6";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD6()
	{
		Panel panel = (pnlD6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD6";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY6()
	{
		DropDownList dropDownList = (ddlWY6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY6";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW6()
	{
		DropDownList dropDownList = (ddlWW6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW6";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW6()
	{
		Panel panel = (pnlW6 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW6";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t    "));
		DropDownList obj = __BuildControlddlWY6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control82(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW6();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control84()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY6",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control83(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control84();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW6()
	{
		UpdatePanel updatePanel = (updW6 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control82);
		updatePanel.ID = "updW6";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control83(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY6()
	{
		DropDownList dropDownList = (ddlMY6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY6";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM6()
	{
		DropDownList dropDownList = (ddlMM6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM6";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM6()
	{
		Panel panel = (pnlM6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM6";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY6()
	{
		DropDownList dropDownList = (ddlQY6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY6";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ6()
	{
		DropDownList dropDownList = (ddlQQ6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ6";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ6()
	{
		Panel panel = (pnlQ6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ6";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY6()
	{
		DropDownList dropDownList = (ddlYY6 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY6";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY6()
	{
		Panel panel = (pnlY6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY6";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control81()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY6();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control74(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control75();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control76();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control80();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control81();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control73()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control74(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTime7()
	{
		Label label = (lblTime7 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime7";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control87()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTime7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtDate7()
	{
		TextBox textBox = (txtDate7 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtDate7";
		return textBox;
	}

	[DebuggerNonUserCode]
	private CalendarExtender __BuildControlcalExt7()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarExtender val = (calExt7 = new CalendarExtender());
		((Control)(object)val).ApplyStyleSheetSkin((Page)this);
		((Control)(object)val).ID = "calExt7";
		val.Format = "yyyy-MM-dd";
		((ExtenderControl)(object)val).TargetControlID = "txtDate7";
		((ExtenderControlBase)val).Enabled = true;
		val.OnClientShown = "OnCalendarShown";
		return val;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlD7()
	{
		Panel panel = (pnlD7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlD7";
		panel.Visible = true;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		TextBox obj = __BuildControltxtDate7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		CalendarExtender obj2 = __BuildControlcalExt7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWY7()
	{
		DropDownList dropDownList = (ddlWY7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWY7";
		dropDownList.AutoPostBack = true;
		dropDownList.SelectedIndexChanged += base.ddlWY_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlWW7()
	{
		DropDownList dropDownList = (ddlWW7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlWW7";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlW7()
	{
		Panel panel = (pnlW7 = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlW7";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlWY7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlWW7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control89(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpnlW7();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control91()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlWY7",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control90(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control91();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdW7()
	{
		UpdatePanel updatePanel = (updW7 = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control89);
		updatePanel.ID = "updW7";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control90(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMY7()
	{
		DropDownList dropDownList = (ddlMY7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMY7";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlMM7()
	{
		DropDownList dropDownList = (ddlMM7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlMM7";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlM7()
	{
		Panel panel = (pnlM7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlM7";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlMY7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj2 = __BuildControlddlMM7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQY7()
	{
		DropDownList dropDownList = (ddlQY7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQY7";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlQQ7()
	{
		DropDownList dropDownList = (ddlQQ7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlQQ7";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlQ7()
	{
		Panel panel = (pnlQ7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlQ7";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj = __BuildControlddlQY7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t\t\t\t"));
		DropDownList obj2 = __BuildControlddlQQ7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlYY7()
	{
		DropDownList dropDownList = (ddlYY7 = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlYY7";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpnlY7()
	{
		Panel panel = (pnlY7 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pnlY7";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		DropDownList obj = __BuildControlddlYY7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control88()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		Panel obj = __BuildControlpnlD7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControlupdW7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlpnlM7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Panel obj4 = __BuildControlpnlQ7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlpnlY7();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control92()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control93()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblvalue";
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control86(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control87();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control88();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control92();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control93();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control85()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.Height = new Unit(32.0, UnitType.Pixel);
		tableRow.BorderWidth = new Unit(0.0, UnitType.Pixel);
		tableRow.VerticalAlign = VerticalAlign.Middle;
		__BuildControl__control86(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control48(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control49();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control61();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control73();
		__ctrl.Add(row3);
		TableRow row4 = __BuildControl__control85();
		__ctrl.Add(row4);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblTimes()
	{
		Table table = (tblTimes = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblTimes";
		__BuildControl__control48(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control47(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Table obj = __BuildControltblTimes();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control95()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control94(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control95();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control97()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTcnt",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control96(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control97();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControl__control46()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control47);
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control94(updatePanel.Triggers);
		__BuildControl__control96(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control29()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdPart2();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		UpdatePanel obj2 = __BuildControl__control46();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control27(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control28();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control29();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control26()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control27(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control25(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control26();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart2()
	{
		Table table = (tblPart2 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart2";
		table.CssClass = "partition";
		__BuildControl__control25(table.Rows);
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
	private TableCell __BuildControl__control101()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblPart3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control106()
	{
		return new ListItem
		{
			Value = "Line",
			Selected = true,
			Text = "<span class='langSpanLine'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control107()
	{
		return new ListItem
		{
			Value = "Columns",
			Text = "<span class='langSpanHist'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control108()
	{
		return new ListItem
		{
			Value = "Pie",
			Text = "<span class='langSpanPie'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control109()
	{
		return new ListItem
		{
			Value = "Stack",
			Text = "<span class='langSpanStack'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control105(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control106();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control107();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control108();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control109();
		__ctrl.Add(item4);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblChart()
	{
		RadioButtonList radioButtonList = (rblChart = new RadioButtonList());
		radioButtonList.TemplateControl = this;
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblChart";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control105(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control104(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		RadioButtonList obj = __BuildControlrblChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control111()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblChart",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control110(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control111();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControl__control103()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control104);
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control110(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control102()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControl__control103();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control100(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control101();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control102();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control99()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control100(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control98(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control99();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart3()
	{
		Table table = (tblPart3 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart3";
		table.CssClass = "partition";
		__BuildControl__control98(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnQry()
	{
		Button button = (btnQry = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnQry";
		button.OnClientClick = "ShowLoading();";
		button.Enabled = false;
		button.BackColor = Color.Gray;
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
		button.OnClientClick = "ExportChart(); return false;";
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
		button.OnClientClick = "ExportXls(); return false;";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.CssClass = "langBtnExl";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control116(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Button obj = __BuildControlbtnQry();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Button obj2 = __BuildControlbtnExpCht();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Button obj3 = __BuildControlbtnExpExcel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control118()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control119()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnOK",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control120()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnCancel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control121()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control122()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblChart",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control117(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control118();
		__ctrl.Add(item);
		AsyncPostBackTrigger item2 = __BuildControl__control119();
		__ctrl.Add(item2);
		AsyncPostBackTrigger item3 = __BuildControl__control120();
		__ctrl.Add(item3);
		AsyncPostBackTrigger item4 = __BuildControl__control121();
		__ctrl.Add(item4);
		AsyncPostBackTrigger item5 = __BuildControl__control122();
		__ctrl.Add(item5);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpQry()
	{
		UpdatePanel updatePanel = (updpQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control116);
		updatePanel.ID = "updpQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control117(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control115()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpQry();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control114(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control115();
		__ctrl.Add(cell);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control113()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control114(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control112(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control113();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblBtns()
	{
		Table table = (tblBtns = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBtns";
		__BuildControl__control112(table.Rows);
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
	private void __BuildControl__control124(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            <div id=\"divLoad\"></div>\r\n            <div id=\"divView\">\r\n                "));
		Literal obj = __BuildControlltChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            </div>\r\n        "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control126()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control125(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control126();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControl__control123()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control124);
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control125(updatePanel.Triggers);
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
		Table obj = __BuildControltblTitle();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\">\r\n    "));
		Table obj2 = __BuildControltblPart2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\">\r\n    "));
		Table obj3 = __BuildControltblPart3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\">\r\n    <div align=\"right\">\r\n    "));
		Table obj4 = __BuildControltblBtns();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</div><div align=\"center\">\r\n        "));
		UpdatePanel obj5 = __BuildControl__control123();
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
		button.ForeColor = Color.White;
		button.BackColor = Color.FromArgb(0, 173, 239);
		button.Click += base.btnCancel_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLegend()
	{
		Label label = (Legend = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "Legend";
		label.CssClass = "langLblLeg";
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control130()
	{
		return new ListItem
		{
			Value = "Man",
			Selected = true,
			Text = "<span class='langSpanMan'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control131()
	{
		return new ListItem
		{
			Value = "Fav",
			Text = "<span class='langSpanFav'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control129(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control130();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control131();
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
		__BuildControl__control129(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblSrc_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control135()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcM'></span>";
		tableHeaderCell.Width = new Unit(100.0, UnitType.Pixel);
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control136()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcT'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control137()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcHier'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control138()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcN'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control139()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcU'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control140()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcE'></span>";
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control141()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control134(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control135();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control136();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control137();
		__ctrl.Add(cell3);
		TableHeaderCell cell4 = __BuildControl__control138();
		__ctrl.Add(cell4);
		TableHeaderCell cell5 = __BuildControl__control139();
		__ctrl.Add(cell5);
		TableHeaderCell cell6 = __BuildControl__control140();
		__ctrl.Add(cell6);
		TableHeaderCell cell7 = __BuildControl__control141();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control133()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control134(tableHeaderRow.Cells);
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
	private TableCell __BuildControl__control144()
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
	private ListItem __BuildControl__control147()
	{
		return new ListItem
		{
			Value = "TAG"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control148()
	{
		return new ListItem
		{
			Value = "FB"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control149()
	{
		return new ListItem
		{
			Value = "HIER"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control146(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control147();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control148();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control149();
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
		__BuildControl__control146(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.ddlType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control145()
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
	private TableCell __BuildControl__control150()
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
	private TableCell __BuildControl__control151()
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
	private TableCell __BuildControl__control152()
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
	private TableCell __BuildControl__control153()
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
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n                                <div id=\"divEgHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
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
	private TableCell __BuildControl__control154()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnAdd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control143(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control144();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control145();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control150();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control151();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control152();
		__ctrl.Add(cell5);
		TableCell cell6 = __BuildControl__control153();
		__ctrl.Add(cell6);
		TableCell cell7 = __BuildControl__control154();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control142()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control143(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control132(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control133();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control142();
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
		__BuildControl__control132(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control158()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcFav'></span>";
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
	private TableHeaderCell __BuildControl__control159()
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
	private TableHeaderCell __BuildControl__control160()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnDel();
		((IParserAccessor)tableHeaderCell).AddParsedSubObject((object)obj);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control157(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control158();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control159();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control160();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control156()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control157(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control155(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control156();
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
		__BuildControl__control155(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control164()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcM'></span>";
		tableHeaderCell.Width = new Unit(100.0, UnitType.Pixel);
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control165()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcT'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control166()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcHier'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control167()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcN'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control168()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcU'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control169()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcE'></span>";
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control170()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control163(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control164();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control165();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control166();
		__ctrl.Add(cell3);
		TableHeaderCell cell4 = __BuildControl__control167();
		__ctrl.Add(cell4);
		TableHeaderCell cell5 = __BuildControl__control168();
		__ctrl.Add(cell5);
		TableHeaderCell cell6 = __BuildControl__control169();
		__ctrl.Add(cell6);
		TableHeaderCell cell7 = __BuildControl__control170();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control162()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control163(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlKidFav()
	{
		DropDownList dropDownList = (ddlKidFav = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlKidFav";
		dropDownList.DataTextField = "nm";
		dropDownList.DataValueField = "kid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlKidFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control173()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Visible = false;
		DropDownList obj = __BuildControlddlKidFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control176()
	{
		return new ListItem
		{
			Value = "TAG"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control177()
	{
		return new ListItem
		{
			Value = "FB"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control178()
	{
		return new ListItem
		{
			Value = "HIER"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control175(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control176();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control177();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control178();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTypeFav()
	{
		DropDownList dropDownList = (ddlTypeFav = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTypeFav";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		__BuildControl__control175(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.ddlTypeFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control174()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlTypeFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtHierFav()
	{
		HtmlInputText htmlInputText = (txtHierFav = new HtmlInputText());
		htmlInputText.ID = "txtHierFav";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.Size = 20;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlparent_keyFav()
	{
		HtmlInputHidden htmlInputHidden = (parent_keyFav = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "parent_keyFav";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control179()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divHierFav\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj = __BuildControltxtHierFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		HtmlInputHidden obj2 = __BuildControlparent_keyFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divHstFav\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlEqFav()
	{
		DropDownList dropDownList = (ddlEqFav = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEqFav";
		dropDownList.DataTextField = "eqnm";
		dropDownList.DataValueField = "eid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "filterable";
		dropDownList.SelectedIndexChanged += base.ddlEqFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetEqFav()
	{
		Button button = (btnGetEqFav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetEqFav";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetEqFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlFbFav()
	{
		DropDownList dropDownList = (ddlFbFav = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlFbFav";
		dropDownList.DataTextField = "fnm";
		dropDownList.DataValueField = "fid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.Visible = false;
		dropDownList.SelectedIndexChanged += base.ddlOthersFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control180()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlEqFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetEqFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		DropDownList obj3 = __BuildControlddlFbFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTagFav()
	{
		DropDownList dropDownList = (ddlTagFav = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTagFav";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "filterable";
		dropDownList.SelectedIndexChanged += base.ddlOthersFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetCtagFav()
	{
		Button button = (btnGetCtagFav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetCtagFav";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetCtagFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control181()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlTagFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetCtagFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnRefreshFav()
	{
		Button button = (btnRefreshFav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnRefreshFav";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnRefreshFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtEgHierFav()
	{
		HtmlInputText htmlInputText = (txtEgHierFav = new HtmlInputText());
		htmlInputText.ID = "txtEgHierFav";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.Size = 20;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlparent_eg_keyFav()
	{
		HtmlInputHidden htmlInputHidden = (parent_eg_keyFav = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "parent_eg_keyFav";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control182()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		Button obj = __BuildControlbtnRefreshFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divEgHierFav\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj2 = __BuildControltxtEgHierFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		HtmlInputHidden obj3 = __BuildControlparent_eg_keyFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n                                <div id=\"divEgHstFav\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnAddFav()
	{
		Button button = (btnAddFav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnAddFav";
		button.Text = "+";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.Click += base.btnAddFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control183()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnAddFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control172(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control173();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control174();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control179();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control180();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control181();
		__ctrl.Add(cell5);
		TableCell cell6 = __BuildControl__control182();
		__ctrl.Add(cell6);
		TableCell cell7 = __BuildControl__control183();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control171()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control172(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control161(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control162();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control171();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblFavCond()
	{
		Table table = (tblFavCond = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblFavCond";
		table.CssClass = "condtable-in-modal";
		table.Visible = false;
		__BuildControl__control161(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control184(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control185(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control186(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(247, 246, 243);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control187(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Bold = true;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control188(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control189(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control190(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private CommandField __BuildControl__control192()
	{
		return new CommandField
		{
			ShowDeleteButton = true,
			ButtonType = ButtonType.Image,
			DeleteImageUrl = "~/img/icon20_signerror.png"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control193()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control195(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvKind";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control194()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		__BuildControl__control195(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control197(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvHier";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control196()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		__BuildControl__control197(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control199(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvName";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control198()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		__BuildControl__control199(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control201(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvTag";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control200()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		__BuildControl__control201(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control191(DataControlFieldCollection __ctrl)
	{
		CommandField field = __BuildControl__control192();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control193();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control194();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control196();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control198();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control200();
		__ctrl.Add(field6);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control202(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control203(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control204(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control205(TableItemStyle __ctrl)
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
		gridView.GridLines = GridLines.Both;
		gridView.Font.Size = FontUnit.Medium;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control184(gridView.EditRowStyle);
		__BuildControl__control185(gridView.FooterStyle);
		__BuildControl__control186(gridView.RowStyle);
		__BuildControl__control187(gridView.SelectedRowStyle);
		__BuildControl__control188(gridView.PagerStyle);
		__BuildControl__control189(gridView.HeaderStyle);
		__BuildControl__control190(gridView.AlternatingRowStyle);
		__BuildControl__control191(gridView.Columns);
		__BuildControl__control202(gridView.SortedAscendingCellStyle);
		__BuildControl__control203(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control204(gridView.SortedDescendingCellStyle);
		__BuildControl__control205(gridView.SortedDescendingHeaderStyle);
		gridView.RowDeleting += base.grvRecord_RowDeleting;
		return gridView;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control206(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control207(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control208(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(247, 246, 243);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control209(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Bold = true;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control210(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control211(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control212(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private CommandField __BuildControl__control214()
	{
		return new CommandField
		{
			ShowDeleteButton = true,
			ButtonType = ButtonType.Image,
			DeleteImageUrl = "~/img/icon20_signerror.png"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control215()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control217(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvKind";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control216()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		__BuildControl__control217(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control219(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvHier";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control218()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		__BuildControl__control219(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control221(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvName";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control220()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		__BuildControl__control221(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control223(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvTag";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control222()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		__BuildControl__control223(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control213(DataControlFieldCollection __ctrl)
	{
		CommandField field = __BuildControl__control214();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control215();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control216();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control218();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control220();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control222();
		__ctrl.Add(field6);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control224(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control225(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control226(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control227(TableItemStyle __ctrl)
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
		gridView.GridLines = GridLines.Both;
		gridView.Font.Size = FontUnit.Medium;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control206(gridView.EditRowStyle);
		__BuildControl__control207(gridView.FooterStyle);
		__BuildControl__control208(gridView.RowStyle);
		__BuildControl__control209(gridView.SelectedRowStyle);
		__BuildControl__control210(gridView.PagerStyle);
		__BuildControl__control211(gridView.HeaderStyle);
		__BuildControl__control212(gridView.AlternatingRowStyle);
		__BuildControl__control213(gridView.Columns);
		__BuildControl__control224(gridView.SortedAscendingCellStyle);
		__BuildControl__control225(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control226(gridView.SortedDescendingCellStyle);
		__BuildControl__control227(gridView.SortedDescendingHeaderStyle);
		gridView.RowDeleting += base.grvFav_RowDeleting;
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
	private HiddenField __BuildControlhidFavId()
	{
		HiddenField hiddenField = (hidFavId = new HiddenField());
		hiddenField.TemplateControl = this;
		hiddenField.ID = "hidFavId";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtFavEdit()
	{
		TextBox textBox = (txtFavEdit = new TextBox());
		textBox.TemplateControl = this;
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtFavEdit";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnEditFav()
	{
		Button button = (btnEditFav = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnEditFav";
		button.OnClientClick = "return CheckEditFavButton();";
		button.Visible = false;
		button.CssClass = "langBtnFavUpdate";
		button.Click += base.btnEditFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control128(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n        <div class=\"dlgclosed\">\r\n            "));
		Button obj = __BuildControlbtnClose();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n        </div>\r\n        <div class=\"panel-content\">\r\n            <fieldset>\r\n                <legend id=\"legend1\">\r\n                    "));
		Label obj2 = __BuildControlLegend();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </legend>\r\n                "));
		RadioButtonList obj3 = __BuildControlrblSrc();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <br />\r\n                "));
		Table obj4 = __BuildControltblCond();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj4);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Table obj5 = __BuildControltblFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj5);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Table obj6 = __BuildControltblFavCond();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj6);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("<br />"));
		GridView obj7 = __BuildControlgrvRecord();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj7);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		GridView obj8 = __BuildControlgrvFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj8);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <hr />\r\n                <div>\r\n                    <div class=\"align-left classEdit\">\r\n                        "));
		TextBox obj9 = __BuildControltxtFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj9);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj10 = __BuildControlbtnFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj10);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj11 = __BuildControlbtnUpdFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj11);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj12 = __BuildControlbtnMpeShow();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj12);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj13 = __BuildControlbtnMpeHide();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj13);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    </div>\r\n                    <div class=\"align-right\">\r\n                        "));
		Button obj14 = __BuildControlbtnOK();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj14);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj15 = __BuildControlbtnCancel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj15);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    </div>\r\n                </div>\r\n                <div>\r\n                    <div class=\"align-left classEdit\">\r\n                        "));
		HiddenField obj16 = __BuildControlhidFavId();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj16);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		TextBox obj17 = __BuildControltxtFavEdit();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj17);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj18 = __BuildControlbtnEditFav();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj18);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    </div>\r\n                    <div class=\"align-right\">\r\n                        \r\n                    </div>\r\n                </div>\r\n            </fieldset>\r\n          </div>"));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control229()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control230()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control231()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control232()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control233()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control234()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control235()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control236()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control237()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control238()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control239()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control240()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control241()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvFav",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control242()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKidFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control243()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTypeFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control244()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEqFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control245()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFbFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control246()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTagFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control247()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAddFav",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control248()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEqFav",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control249()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtagFav",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control228(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control229();
		__ctrl.Add(item);
		AsyncPostBackTrigger item2 = __BuildControl__control230();
		__ctrl.Add(item2);
		AsyncPostBackTrigger item3 = __BuildControl__control231();
		__ctrl.Add(item3);
		AsyncPostBackTrigger item4 = __BuildControl__control232();
		__ctrl.Add(item4);
		AsyncPostBackTrigger item5 = __BuildControl__control233();
		__ctrl.Add(item5);
		AsyncPostBackTrigger item6 = __BuildControl__control234();
		__ctrl.Add(item6);
		AsyncPostBackTrigger item7 = __BuildControl__control235();
		__ctrl.Add(item7);
		AsyncPostBackTrigger item8 = __BuildControl__control236();
		__ctrl.Add(item8);
		AsyncPostBackTrigger item9 = __BuildControl__control237();
		__ctrl.Add(item9);
		AsyncPostBackTrigger item10 = __BuildControl__control238();
		__ctrl.Add(item10);
		AsyncPostBackTrigger item11 = __BuildControl__control239();
		__ctrl.Add(item11);
		AsyncPostBackTrigger item12 = __BuildControl__control240();
		__ctrl.Add(item12);
		AsyncPostBackTrigger item13 = __BuildControl__control241();
		__ctrl.Add(item13);
		AsyncPostBackTrigger item14 = __BuildControl__control242();
		__ctrl.Add(item14);
		AsyncPostBackTrigger item15 = __BuildControl__control243();
		__ctrl.Add(item15);
		AsyncPostBackTrigger item16 = __BuildControl__control244();
		__ctrl.Add(item16);
		AsyncPostBackTrigger item17 = __BuildControl__control245();
		__ctrl.Add(item17);
		AsyncPostBackTrigger item18 = __BuildControl__control246();
		__ctrl.Add(item18);
		AsyncPostBackTrigger item19 = __BuildControl__control247();
		__ctrl.Add(item19);
		AsyncPostBackTrigger item20 = __BuildControl__control248();
		__ctrl.Add(item20);
		AsyncPostBackTrigger item21 = __BuildControl__control249();
		__ctrl.Add(item21);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control251()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control250(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control251();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control253()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control252(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control253();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control255()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control254(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control255();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control257()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control256(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control257();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control259()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control258(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control259();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control261()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control260(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control261();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control263()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control262(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control263();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control265()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control264(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control265();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control267()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control266(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control267();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control269()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control268(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control269();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control271()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control270(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control271();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control273()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvFav",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control272(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control273();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control275()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKidFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control274(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control275();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control277()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTypeFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control276(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control277();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control279()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEqFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control278(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control279();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control281()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFbFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control280(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control281();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control283()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTagFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control282(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control283();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control285()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAddFav",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control284(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control285();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control287()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEqFav",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control286(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control287();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control289()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtagFav",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control288(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control289();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControl__control127()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control128);
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control228(updatePanel.Triggers);
		__BuildControl__control250(updatePanel.Triggers);
		__BuildControl__control252(updatePanel.Triggers);
		__BuildControl__control254(updatePanel.Triggers);
		__BuildControl__control256(updatePanel.Triggers);
		__BuildControl__control258(updatePanel.Triggers);
		__BuildControl__control260(updatePanel.Triggers);
		__BuildControl__control262(updatePanel.Triggers);
		__BuildControl__control264(updatePanel.Triggers);
		__BuildControl__control266(updatePanel.Triggers);
		__BuildControl__control268(updatePanel.Triggers);
		__BuildControl__control270(updatePanel.Triggers);
		__BuildControl__control272(updatePanel.Triggers);
		__BuildControl__control274(updatePanel.Triggers);
		__BuildControl__control276(updatePanel.Triggers);
		__BuildControl__control278(updatePanel.Triggers);
		__BuildControl__control280(updatePanel.Triggers);
		__BuildControl__control282(updatePanel.Triggers);
		__BuildControl__control284(updatePanel.Triggers);
		__BuildControl__control286(updatePanel.Triggers);
		__BuildControl__control288(updatePanel.Triggers);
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
		UpdatePanel obj = __BuildControl__control127();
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
	private HiddenField __BuildControlhidT()
	{
		HiddenField hiddenField = (hidT = new HiddenField());
		hiddenField.ID = "hidT";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD1()
	{
		HiddenField hiddenField = (hidWD1 = new HiddenField());
		hiddenField.ID = "hidWD1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD2()
	{
		HiddenField hiddenField = (hidWD2 = new HiddenField());
		hiddenField.ID = "hidWD2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD3()
	{
		HiddenField hiddenField = (hidWD3 = new HiddenField());
		hiddenField.ID = "hidWD3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD4()
	{
		HiddenField hiddenField = (hidWD4 = new HiddenField());
		hiddenField.ID = "hidWD4";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD5()
	{
		HiddenField hiddenField = (hidWD5 = new HiddenField());
		hiddenField.ID = "hidWD5";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD6()
	{
		HiddenField hiddenField = (hidWD6 = new HiddenField());
		hiddenField.ID = "hidWD6";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidWD7()
	{
		HiddenField hiddenField = (hidWD7 = new HiddenField());
		hiddenField.ID = "hidWD7";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidQM1()
	{
		HiddenField hiddenField = (hidQM1 = new HiddenField());
		hiddenField.ID = "hidQM1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidQM2()
	{
		HiddenField hiddenField = (hidQM2 = new HiddenField());
		hiddenField.ID = "hidQM2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidQM3()
	{
		HiddenField hiddenField = (hidQM3 = new HiddenField());
		hiddenField.ID = "hidQM3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidMsg1()
	{
		HiddenField hiddenField = (hidMsg1 = new HiddenField());
		hiddenField.ID = "hidMsg1";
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
	private HiddenField __BuildControlhidEquTAGFav()
	{
		HiddenField hiddenField = (hidEquTAGFav = new HiddenField());
		hiddenField.ID = "hidEquTAGFav";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidCalTAGFav()
	{
		HiddenField hiddenField = (hidCalTAGFav = new HiddenField());
		hiddenField.ID = "hidCalTAGFav";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidHIERFav()
	{
		HiddenField hiddenField = (hidHIERFav = new HiddenField());
		hiddenField.ID = "hidHIERFav";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlHidListFav()
	{
		HiddenField hiddenField = (HidListFav = new HiddenField());
		hiddenField.ID = "HidListFav";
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
		HiddenField obj12 = __BuildControlhidT();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlhidWD1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj14 = __BuildControlhidWD2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj15 = __BuildControlhidWD3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj16 = __BuildControlhidWD4();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj16);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj17 = __BuildControlhidWD5();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj17);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj18 = __BuildControlhidWD6();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj18);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj19 = __BuildControlhidWD7();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj19);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj20 = __BuildControlhidQM1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj20);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj21 = __BuildControlhidQM2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj21);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj22 = __BuildControlhidQM3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj22);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj23 = __BuildControlhidMsg1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj23);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj24 = __BuildControlhidInfoMsg10();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj24);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj25 = __BuildControlhidInfoMsg11();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj25);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj26 = __BuildControlhidInfoMsg12();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj26);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj27 = __BuildControlhidInfoMsg13();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj27);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj28 = __BuildControlhidInfoMsg14();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj28);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj29 = __BuildControlhidCalTAG();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj29);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj30 = __BuildControlhidEquTAG();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj30);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj31 = __BuildControlhidEquTAGFav();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj31);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj32 = __BuildControlhidCalTAGFav();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj32);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj33 = __BuildControlhidHIERFav();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj33);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj34 = __BuildControlHidListFav();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj34);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj35 = __BuildControlhidHIER();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj35);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj36 = __BuildControlhidNoTag();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj36);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n"));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_multipledataanalysis_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n"));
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
		return -1979577731;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
