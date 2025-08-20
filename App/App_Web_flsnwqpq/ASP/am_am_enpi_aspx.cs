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

public class am_am_enpi_aspx : AM_EnPI, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_enpi_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_EnPI.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_EnPI.aspx", "~/AM/AM_EnPI.aspx.cs" });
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
	private Label __BuildControllblTxt()
	{
		Label label = (lblTxt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTxt";
		label.CssClass = "langLblPart1";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control8()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblTxt();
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
	private Label __BuildControllblPart4()
	{
		Label label = (lblPart4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPart4";
		label.CssClass = "langLblPart4";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control26()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblPart4();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control29()
	{
		return new ListItem
		{
			Value = "Line",
			Selected = true,
			Text = "<span class='langSpanLine'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control30()
	{
		return new ListItem
		{
			Value = "Columns",
			Text = "<span class='langSpanHist'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control28(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control29();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control30();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblChart()
	{
		RadioButtonList radioButtonList = (rblChart = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblChart";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control28(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control27()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblChart();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control25(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control26();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control27();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control24()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control25(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control11();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control15();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control24();
		__ctrl.Add(row3);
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
	private Label __BuildControllblBase()
	{
		Label label = (lblBase = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblBase";
		label.CssClass = "langLblPart2";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control34()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblBase();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblKind()
	{
		Label label = (lblKind = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblKind";
		label.CssClass = "langLblKind";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control40()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell3";
		Label obj = __BuildControllblKind();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblHier()
	{
		Label label = (lblHier = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblHier";
		label.CssClass = "langLblHier";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control41()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblBline()
	{
		Label label = (lblBline = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblBline";
		label.CssClass = "langLblBline";
		return label;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetBiiInfo()
	{
		Button button = (btnGetBiiInfo = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetBiiInfo";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetBiiInfo_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control42()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblBline();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                            "));
		Button obj2 = __BuildControlbtnGetBiiInfo();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblValue()
	{
		Label label = (lblValue = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblValue";
		label.CssClass = "langLblValue";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control43()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		Label obj = __BuildControllblValue();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control39(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control40();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control41();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control42();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control43();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control38()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control39(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control48()
	{
		return new ListItem
		{
			Value = "REAL"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control49()
	{
		return new ListItem
		{
			Value = "CALC"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control47(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control48();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control49();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlKind()
	{
		DropDownList dropDownList = (ddlKind = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlKind";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		__BuildControl__control47(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.ddlKind_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control46()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlKind();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtBiiHier()
	{
		HtmlInputText htmlInputText = (txtBiiHier = new HtmlInputText());
		htmlInputText.ID = "txtBiiHier";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.MaxLength = 80;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control50()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divBiiHier\" class=\"iltable\">\r\n\t\t\t\t\t    \t    "));
		HtmlInputText obj = __BuildControltxtBiiHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t    \t    <input type=\"hidden\" id=\"parentBii_key\" />\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divBiiHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlBline()
	{
		DropDownList dropDownList = (ddlBline = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlBline";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.SelectedIndexChanged += base.ddlBline_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control51()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlBline();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtValue()
	{
		TextBox textBox = (txtValue = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtValue";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control52()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		TextBox obj = __BuildControltxtValue();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control45(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control46();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control50();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control51();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control52();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control44()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control45(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control37(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control38();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control44();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblBase()
	{
		Table table = (tblBase = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBase";
		__BuildControl__control37(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control36(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Table obj = __BuildControltblBase();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control54()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetBiiInfo",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control53(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control54();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control56()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnOK",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control55(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control56();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control58()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKind",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control57(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control58();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control60()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBline",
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
	private UpdatePanel __BuildControlupanBase()
	{
		UpdatePanel updatePanel = (upanBase = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control36);
		updatePanel.ID = "upanBase";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control53(updatePanel.Triggers);
		__BuildControl__control55(updatePanel.Triggers);
		__BuildControl__control57(updatePanel.Triggers);
		__BuildControl__control59(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMach()
	{
		Label label = (lblMach = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMach";
		label.CssClass = "langLblMach";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control64()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Width = new Unit(5.0, UnitType.Percentage);
		tableCell.Visible = false;
		Label obj = __BuildControllblMach();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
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
	private TableCell __BuildControl__control65()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblName()
	{
		Label label = (lblName = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblName";
		label.CssClass = "langLblName";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control66()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblName();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control64();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control65();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control66();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control62()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control63(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlKs()
	{
		DropDownList dropDownList = (ddlKs = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlKs";
		dropDownList.AutoPostBack = true;
		dropDownList.DataTextField = "nm";
		dropDownList.DataValueField = "kid";
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlKs_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control69()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		DropDownList obj = __BuildControlddlKs();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlBiiType()
	{
		DropDownList dropDownList = (ddlBiiType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlBiiType";
		dropDownList.AutoPostBack = true;
		dropDownList.DataTextField = "name";
		dropDownList.DataValueField = "bii_id";
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlBiiType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control70()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlBiiType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlItem()
	{
		DropDownList dropDownList = (ddlItem = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlItem";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.DataTextField = "name";
		dropDownList.DataValueField = "unit";
		dropDownList.SelectedIndexChanged += base.ddlItem_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control71()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlItem();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control68(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control69();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control70();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control71();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control67()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.Visible = false;
		__BuildControl__control68(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control61(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control62();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control67();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblIndex()
	{
		Table table = (tblIndex = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblIndex";
		table.Visible = false;
		table.CssClass = "partition";
		__BuildControl__control61(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control35()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupanBase();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Table obj2 = __BuildControltblIndex();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control33(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control34();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control35();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control32()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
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
	private Table __BuildControltblPart2()
	{
		Table table = (tblPart2 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart2";
		table.CssClass = "partition";
		__BuildControl__control31(table.Rows);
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
	private TableCell __BuildControl__control75()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblPart3();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPrd()
	{
		Label label = (lblPrd = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPrd";
		label.CssClass = "langLblPrd";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control80()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control83()
	{
		return new ListItem
		{
			Value = "D",
			Selected = true,
			Text = "<span class='langSpanDay'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control84()
	{
		return new ListItem
		{
			Value = "M",
			Text = "<span class='langSpanMonth'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control82(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control83();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control84();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPrd()
	{
		RadioButtonList radioButtonList = (rblPrd = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPrd";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control82(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control81()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control79(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control80();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control81();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control78()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control79(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSt()
	{
		Label label = (lblSt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSt";
		label.CssClass = "langLblSt";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control87()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblSt();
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
	private TableCell __BuildControl__control88()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		TextBox obj = __BuildControltxtSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		CalendarExtender obj2 = __BuildControlcalextSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control86(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control87();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control88();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control85()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control86(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblEnd()
	{
		Label label = (lblEnd = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblEnd";
		label.CssClass = "langLblEnd";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control91()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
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
	private TableCell __BuildControl__control92()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		TextBox obj = __BuildControltxtEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		CalendarExtender obj2 = __BuildControlcalextEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control90(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control91();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control92();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control89()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control90(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control77(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control78();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control85();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control89();
		__ctrl.Add(row3);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPeriod()
	{
		Table table = (tblPeriod = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPeriod";
		__BuildControl__control77(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control76()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblPeriod();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control74(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control75();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control76();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control73()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control74(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control72(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control73();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart3()
	{
		Table table = (tblPart3 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart3";
		table.CssClass = "partition";
		__BuildControl__control72(table.Rows);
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
	private void __BuildControl__control97(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj = __BuildControlbtnQry();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj2 = __BuildControlbtnExpCht();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		Button obj3 = __BuildControlbtnExpExcel();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control99()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBline",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control98(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control99();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control101()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnOK",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control100(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control101();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control103()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnCancel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control102(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control103();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpQry()
	{
		UpdatePanel updatePanel = (updpQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control97);
		updatePanel.ID = "updpQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control98(updatePanel.Triggers);
		__BuildControl__control100(updatePanel.Triggers);
		__BuildControl__control102(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control96()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpQry();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control95(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control96();
		__ctrl.Add(cell);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control94()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control95(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control93(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control94();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblBtns()
	{
		Table table = (tblBtns = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBtns";
		__BuildControl__control93(table.Rows);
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
	private void __BuildControl__control104(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <div id=\"divLoad\"></div>\r\n                <div id=\"divView\">\r\n                    "));
		Literal obj = __BuildControlltChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </div>\r\n            "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control106()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control105(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control106();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpCht()
	{
		UpdatePanel updatePanel = (updpCht = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control104);
		updatePanel.ID = "updpCht";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control105(updatePanel.Triggers);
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
	private ListItem __BuildControl__control109()
	{
		return new ListItem
		{
			Value = "Man",
			Selected = true,
			Text = "<span class='langSpanMan'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control110()
	{
		return new ListItem
		{
			Value = "Fav",
			Text = "<span class='langSpanFav'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control108(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control109();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control110();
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
		__BuildControl__control108(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblSrc_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control114()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcM'></span>";
		tableHeaderCell.Width = new Unit(100.0, UnitType.Pixel);
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control115()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcT'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control116()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcHier'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control117()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcN'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control118()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcU'></span>";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control119()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Text = "<span class='langSpanThcE'></span>";
		tableHeaderCell.Visible = false;
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control120()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control113(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control114();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control115();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control116();
		__ctrl.Add(cell3);
		TableHeaderCell cell4 = __BuildControl__control117();
		__ctrl.Add(cell4);
		TableHeaderCell cell5 = __BuildControl__control118();
		__ctrl.Add(cell5);
		TableHeaderCell cell6 = __BuildControl__control119();
		__ctrl.Add(cell6);
		TableHeaderCell cell7 = __BuildControl__control120();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control112()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control113(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlKid()
	{
		DropDownList dropDownList = (ddlKid = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlKid";
		dropDownList.Width = new Unit(95.0, UnitType.Pixel);
		dropDownList.DataTextField = "nm";
		dropDownList.DataValueField = "kid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlKid_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control123()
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
	private ListItem __BuildControl__control126()
	{
		return new ListItem
		{
			Value = "TAG"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control127()
	{
		return new ListItem
		{
			Value = "FB"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control125(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control126();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control127();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlType()
	{
		DropDownList dropDownList = (ddlType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlType";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		__BuildControl__control125(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.ddlType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control124()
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
	private TableCell __BuildControl__control128()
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
	private TableCell __BuildControl__control129()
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
	private TableCell __BuildControl__control130()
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
	private TableCell __BuildControl__control131()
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
	private TableCell __BuildControl__control132()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnAdd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control122(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control123();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control124();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control128();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control129();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control130();
		__ctrl.Add(cell5);
		TableCell cell6 = __BuildControl__control131();
		__ctrl.Add(cell6);
		TableCell cell7 = __BuildControl__control132();
		__ctrl.Add(cell7);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control121()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control122(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control111(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control112();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control121();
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
		__BuildControl__control111(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control136()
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
	private TableHeaderCell __BuildControl__control137()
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
	private TableHeaderCell __BuildControl__control138()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnDel();
		((IParserAccessor)tableHeaderCell).AddParsedSubObject((object)obj);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control135(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control136();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control137();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control138();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control134()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control135(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control133(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control134();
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
		__BuildControl__control133(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control139(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control140(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control141(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(247, 246, 243);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control142(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Bold = true;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control143(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control144(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control145(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private CommandField __BuildControl__control147()
	{
		return new CommandField
		{
			ShowDeleteButton = true,
			ButtonType = ButtonType.Image,
			DeleteImageUrl = "~/img/icon20_signerror.png"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control148()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control150(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvKind";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control149()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		__BuildControl__control150(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control152(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvHier";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control151()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		__BuildControl__control152(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control154(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvName";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control153()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		__BuildControl__control154(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control156(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvTag";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control155()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		__BuildControl__control156(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control146(DataControlFieldCollection __ctrl)
	{
		CommandField field = __BuildControl__control147();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control148();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control149();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control151();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control153();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control155();
		__ctrl.Add(field6);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control157(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control158(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control159(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control160(TableItemStyle __ctrl)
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
		gridView.AutoGenerateColumns = false;
		__BuildControl__control139(gridView.EditRowStyle);
		__BuildControl__control140(gridView.FooterStyle);
		__BuildControl__control141(gridView.RowStyle);
		__BuildControl__control142(gridView.SelectedRowStyle);
		__BuildControl__control143(gridView.PagerStyle);
		__BuildControl__control144(gridView.HeaderStyle);
		__BuildControl__control145(gridView.AlternatingRowStyle);
		__BuildControl__control146(gridView.Columns);
		__BuildControl__control157(gridView.SortedAscendingCellStyle);
		__BuildControl__control158(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control159(gridView.SortedDescendingCellStyle);
		__BuildControl__control160(gridView.SortedDescendingHeaderStyle);
		gridView.RowDeleting += base.grvRecord_RowDeleting;
		return gridView;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control161(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(153, 153, 153);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control162(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control163(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(247, 246, 243);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control164(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(226, 222, 214);
		__ctrl.ForeColor = Color.FromArgb(51, 51, 51);
		__ctrl.Font.Bold = true;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control165(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control166(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control167(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control169()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control171(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvKind";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control170()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		__BuildControl__control171(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control173(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvHier";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control172()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		__BuildControl__control173(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control175(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvName";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control174()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		__BuildControl__control175(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control177(TableItemStyle __ctrl)
	{
		__ctrl.CssClass = "langGrvTag";
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control176()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		__BuildControl__control177(boundField.HeaderStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control168(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control169();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control170();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control172();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control174();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control176();
		__ctrl.Add(field5);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control178(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(233, 231, 226);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control179(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(80, 108, 140);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control180(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(255, 253, 248);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control181(TableItemStyle __ctrl)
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
		gridView.AutoGenerateColumns = false;
		__BuildControl__control161(gridView.EditRowStyle);
		__BuildControl__control162(gridView.FooterStyle);
		__BuildControl__control163(gridView.RowStyle);
		__BuildControl__control164(gridView.SelectedRowStyle);
		__BuildControl__control165(gridView.PagerStyle);
		__BuildControl__control166(gridView.HeaderStyle);
		__BuildControl__control167(gridView.AlternatingRowStyle);
		__BuildControl__control168(gridView.Columns);
		__BuildControl__control178(gridView.SortedAscendingCellStyle);
		__BuildControl__control179(gridView.SortedAscendingHeaderStyle);
		__BuildControl__control180(gridView.SortedDescendingCellStyle);
		__BuildControl__control181(gridView.SortedDescendingHeaderStyle);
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
	private void __BuildControl__control107(Control __ctrl)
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
	private AsyncPostBackTrigger __BuildControl__control183()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control184()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control185()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control186()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control187()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control188()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control189()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control190()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control191()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control192()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control193()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control194()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control182(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control183();
		__ctrl.Add(item);
		AsyncPostBackTrigger item2 = __BuildControl__control184();
		__ctrl.Add(item2);
		AsyncPostBackTrigger item3 = __BuildControl__control185();
		__ctrl.Add(item3);
		AsyncPostBackTrigger item4 = __BuildControl__control186();
		__ctrl.Add(item4);
		AsyncPostBackTrigger item5 = __BuildControl__control187();
		__ctrl.Add(item5);
		AsyncPostBackTrigger item6 = __BuildControl__control188();
		__ctrl.Add(item6);
		AsyncPostBackTrigger item7 = __BuildControl__control189();
		__ctrl.Add(item7);
		AsyncPostBackTrigger item8 = __BuildControl__control190();
		__ctrl.Add(item8);
		AsyncPostBackTrigger item9 = __BuildControl__control191();
		__ctrl.Add(item9);
		AsyncPostBackTrigger item10 = __BuildControl__control192();
		__ctrl.Add(item10);
		AsyncPostBackTrigger item11 = __BuildControl__control193();
		__ctrl.Add(item11);
		AsyncPostBackTrigger item12 = __BuildControl__control194();
		__ctrl.Add(item12);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control196()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control195(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control196();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control198()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control197(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control198();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control200()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFb",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control199(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control200();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control202()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlGrp",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control201(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control202();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control204()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control203(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control204();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control206()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control205(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control206();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control208()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control207(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control208();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control210()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control209(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control210();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control212()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control211(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control212();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control214()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control213(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control214();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control216()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "grvRecord",
			EventName = "RowDeleting"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control215(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control216();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupanQry()
	{
		UpdatePanel updatePanel = (upanQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control107);
		updatePanel.ID = "upanQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control182(updatePanel.Triggers);
		__BuildControl__control195(updatePanel.Triggers);
		__BuildControl__control197(updatePanel.Triggers);
		__BuildControl__control199(updatePanel.Triggers);
		__BuildControl__control201(updatePanel.Triggers);
		__BuildControl__control203(updatePanel.Triggers);
		__BuildControl__control205(updatePanel.Triggers);
		__BuildControl__control207(updatePanel.Triggers);
		__BuildControl__control209(updatePanel.Triggers);
		__BuildControl__control211(updatePanel.Triggers);
		__BuildControl__control213(updatePanel.Triggers);
		__BuildControl__control215(updatePanel.Triggers);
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
	private HiddenField __BuildControlhidBiiList()
	{
		HiddenField hiddenField = (hidBiiList = new HiddenField());
		hiddenField.ID = "hidBiiList";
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
	private HiddenField __BuildControlhidErrMsg1()
	{
		HiddenField hiddenField = (hidErrMsg1 = new HiddenField());
		hiddenField.ID = "hidErrMsg1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidErrMsg2()
	{
		HiddenField hiddenField = (hidErrMsg2 = new HiddenField());
		hiddenField.ID = "hidErrMsg2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidErrMsg3()
	{
		HiddenField hiddenField = (hidErrMsg3 = new HiddenField());
		hiddenField.ID = "hidErrMsg3";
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
	private HiddenField __BuildControlhidEgyLoop()
	{
		HiddenField hiddenField = (hidEgyLoop = new HiddenField());
		hiddenField.ID = "hidEgyLoop";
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
		HiddenField obj11 = __BuildControlhidBiiList();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj12 = __BuildControlHidPrivLevel();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlhidErrMsg1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj14 = __BuildControlhidErrMsg2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj15 = __BuildControlhidErrMsg3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj16 = __BuildControlhidInfoMsg1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj16);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj17 = __BuildControlhidInfoMsg2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj17);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj18 = __BuildControlhidInfoMsg10();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj18);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj19 = __BuildControlhidInfoMsg11();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj19);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj20 = __BuildControlhidInfoMsg12();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj20);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj21 = __BuildControlhidInfoMsg13();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj21);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj22 = __BuildControlhidCalTAG();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj22);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj23 = __BuildControlhidEquTAG();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj23);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj24 = __BuildControlhidEgyLoop();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj24);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj25 = __BuildControlhidTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj25);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj26 = __BuildControlhidComp();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj26);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n"));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_enpi_aspx __ctrl)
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
		return -1012000836;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
