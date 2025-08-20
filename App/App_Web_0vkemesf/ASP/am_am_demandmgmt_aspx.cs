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

public class am_am_demandmgmt_aspx : AM_DemandMgmt, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_demandmgmt_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_DemandMgmt.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_DemandMgmt.aspx", "~/AM/AM_DemandMgmt.aspx.cs" });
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
		((ScriptManager)(object)val).ScriptMode = ScriptMode.Release;
		((ScriptManager)(object)val).AsyncPostBackError += base.scrMgr_AsyncPostBackError;
		return val;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblDmd()
	{
		Label label = (lblDmd = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblDmd";
		label.CssClass = "langLblDmd";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control8()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblDmd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControl__control14()
	{
		Label label = new Label();
		label.ApplyStyleSheetSkin(this);
		label.CssClass = "langLblKid";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control13()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell3";
		tableCell.Visible = false;
		Label obj = __BuildControl__control14();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControl__control16()
	{
		Label label = new Label();
		label.ApplyStyleSheetSkin(this);
		label.CssClass = "langLblHier";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control15()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell4";
		Label obj = __BuildControl__control16();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControl__control18()
	{
		Label label = new Label();
		label.ApplyStyleSheetSkin(this);
		label.CssClass = "langLblTag";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control17()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell5";
		Label obj = __BuildControl__control18();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control12(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control13();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control15();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control17();
		__ctrl.Add(cell3);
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
	private TableCell __BuildControl__control21()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		DropDownList obj = __BuildControlddlKid();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtHier()
	{
		HtmlInputText htmlInputText = (txtHier = new HtmlInputText());
		htmlInputText.TemplateControl = this;
		htmlInputText.ID = "txtHier";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.MaxLength = 80;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control23(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divHier\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj = __BuildControltxtHier();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        \t<input type=\"hidden\" id=\"parent_key\" />\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control25()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control24(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control25();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control27()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control26(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control27();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control29()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control28(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control29();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpHier()
	{
		UpdatePanel updatePanel = (updpHier = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control23);
		updatePanel.ID = "updpHier";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control24(updatePanel.Triggers);
		__BuildControl__control26(updatePanel.Triggers);
		__BuildControl__control28(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control22()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlDtag()
	{
		DropDownList dropDownList = (ddlDtag = new DropDownList());
		dropDownList.TemplateControl = this;
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlDtag";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlDtag_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetDmdTag()
	{
		Button button = (btnGetDmdTag = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetDmdTag";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetDmdTag_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control31(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		DropDownList obj = __BuildControlddlDtag();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Button obj2 = __BuildControlbtnGetDmdTag();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control33()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control32(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control33();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control35()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control34(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control35();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control37()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control36(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control37();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpTag()
	{
		UpdatePanel updatePanel = (updpTag = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control31);
		updatePanel.ID = "updpTag";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control32(updatePanel.Triggers);
		__BuildControl__control34(updatePanel.Triggers);
		__BuildControl__control36(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control30()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpTag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control20(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control21();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control22();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control30();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control19()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control20(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control11();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control19();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblCond()
	{
		Table table = (tblCond = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblCond";
		table.CssClass = "partition";
		__BuildControl__control10(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control9()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblCond();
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
	private Table __BuildControltblDmd()
	{
		Table table = (tblDmd = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblDmd";
		table.CssClass = "partition";
		__BuildControl__control5(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblData()
	{
		Label label = (lblData = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblData";
		label.CssClass = "langLblData";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control41()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblData();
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
	private TableCell __BuildControl__control46()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control49()
	{
		return new ListItem
		{
			Value = "L15M",
			Selected = true,
			Text = "<span class='langSpan15m'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control50()
	{
		return new ListItem
		{
			Value = "L1H",
			Text = "<span class='langSpanH'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control48(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control49();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control50();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPrd()
	{
		RadioButtonList radioButtonList = (rblPrd = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPrd";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control48(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control47()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control45(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control46();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control47();
		__ctrl.Add(cell2);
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
	private void __BuildControl__control43(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control44();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblData()
	{
		Table table = (tblData = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblData";
		__BuildControl__control43(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control42()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblData();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control40(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control41();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control42();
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
	private void __BuildControl__control38(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control39();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart1()
	{
		Table table = (tblPart1 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart1";
		table.CssClass = "partition";
		__BuildControl__control38(table.Rows);
		return table;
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
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.OnClientClick = "ExportChart(); return false;";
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
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.OnClientClick = "ExportXls(); return false;";
		button.CssClass = "langBtnExl";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control55(Control __ctrl)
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
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control57()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control56(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control57();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control59()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDTag",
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
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control60(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control61();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpQry()
	{
		UpdatePanel updatePanel = (updpQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control55);
		updatePanel.ID = "updpQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control56(updatePanel.Triggers);
		__BuildControl__control58(updatePanel.Triggers);
		__BuildControl__control60(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control54()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpQry();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control53(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control54();
		__ctrl.Add(cell);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control52()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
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
	private Table __BuildControltblBtns()
	{
		Table table = (tblBtns = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBtns";
		__BuildControl__control51(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Timer __BuildControltimerT()
	{
		Timer timer = (timerT = new Timer());
		timer.ID = "timerT";
		timer.Interval = 60000;
		timer.Enabled = false;
		timer.Tick += base.timerT_Tick;
		return timer;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPred()
	{
		Label label = (lblPred = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPred";
		label.CssClass = "page-title langLblPred";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control66()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblPred();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPval()
	{
		Label label = (lblPval = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPval";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control67()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblPval();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl(" kW&nbsp;&nbsp;&nbsp;&nbsp;\r\n                            "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCont()
	{
		Label label = (lblCont = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCont";
		label.CssClass = "page-title langLblCont";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control68()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblCont();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCval()
	{
		Label label = (lblCval = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCval";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control69()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblCval();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl(" kW\r\n                            "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control65(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control66();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control67();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control68();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control69();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control64()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control65(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control64();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPred()
	{
		Table table = (tblPred = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPred";
		__BuildControl__control63(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCritV1()
	{
		Label label = (lblCritV1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCritV1";
		label.CssClass = "active-critical langLblCrit";
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtWarnV1()
	{
		LinkButton linkButton = (lbtWarnV1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtWarnV1";
		linkButton.CommandArgument = "vwWarn";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "inactive-warn langLblWarn";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtSafeV1()
	{
		LinkButton linkButton = (lbtSafeV1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtSafeV1";
		linkButton.CommandArgument = "vwSafe";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "inactive-safe langLblSafe";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpCrit1()
	{
		Panel panel = (pCrit1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pCrit1";
		panel.CssClass = "tab-container";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj = __BuildControllblCritV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		LinkButton obj2 = __BuildControllbtWarnV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		LinkButton obj3 = __BuildControllbtSafeV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control71()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "eqnm";
		boundField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvEq";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control72()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "action1";
		boundField.ItemStyle.Width = new Unit(35.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvAct1";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control73()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "action2";
		boundField.ItemStyle.Width = new Unit(35.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvAct2";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control74()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "status";
		boundField.ItemStyle.Width = new Unit(15.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvStatus";
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control70(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control71();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control72();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control73();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control74();
		__ctrl.Add(field4);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvCrit()
	{
		GridView gridView = (grvCrit = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvCrit";
		gridView.BackColor = Color.LightGoldenrodYellow;
		gridView.BorderColor = Color.Tan;
		gridView.BorderWidth = new Unit(1.0, UnitType.Pixel);
		gridView.CellPadding = 2;
		gridView.ForeColor = Color.Black;
		gridView.GridLines = GridLines.Both;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control70(gridView.Columns);
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpCrit2()
	{
		Panel panel = (pCrit2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pCrit2";
		panel.CssClass = "tab-container";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		GridView obj = __BuildControlgrvCrit();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwCrit()
	{
		View view = (vwCrit = new View());
		view.ID = "vwCrit";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpCrit1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj2 = __BuildControlpCrit2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtCritV2()
	{
		LinkButton linkButton = (lbtCritV2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtCritV2";
		linkButton.CommandArgument = "vwCrit";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "inactive-critical langLblCrit";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblWarnV2()
	{
		Label label = (lblWarnV2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblWarnV2";
		label.CssClass = "active-warn langLblWarn";
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtSafeV2()
	{
		LinkButton linkButton = (lbtSafeV2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtSafeV2";
		linkButton.CommandArgument = "vwSafe";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "inactive-safe langLblSafe";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpWarn1()
	{
		Panel panel = (pWarn1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pWarn1";
		panel.CssClass = "tab-container";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		LinkButton obj = __BuildControllbtCritV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj2 = __BuildControllblWarnV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		LinkButton obj3 = __BuildControllbtSafeV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control76()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "eqnm";
		boundField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvEq";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control77()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "action1";
		boundField.ItemStyle.Width = new Unit(35.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvAct1";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control78()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "action2";
		boundField.ItemStyle.Width = new Unit(35.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvAct2";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control79()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "status";
		boundField.ItemStyle.Width = new Unit(15.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvStatus";
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control75(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control76();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control77();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control78();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control79();
		__ctrl.Add(field4);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvWarn()
	{
		GridView gridView = (grvWarn = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvWarn";
		gridView.BackColor = Color.LightGoldenrodYellow;
		gridView.BorderColor = Color.Tan;
		gridView.BorderWidth = new Unit(1.0, UnitType.Pixel);
		gridView.CellPadding = 2;
		gridView.ForeColor = Color.Black;
		gridView.GridLines = GridLines.Both;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control75(gridView.Columns);
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpWarn2()
	{
		Panel panel = (pWarn2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pWarn2";
		panel.CssClass = "tab-container";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		GridView obj = __BuildControlgrvWarn();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwWarn()
	{
		View view = (vwWarn = new View());
		view.ID = "vwWarn";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpWarn1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj2 = __BuildControlpWarn2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtCritV3()
	{
		LinkButton linkButton = (lbtCritV3 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtCritV3";
		linkButton.CommandArgument = "vwCrit";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "inactive-critical langLblCrit";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtWarnV3()
	{
		LinkButton linkButton = (lbtWarnV3 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtWarnV3";
		linkButton.CommandArgument = "vwWarn";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "inactive-warn langLblWarn";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblSafeV3()
	{
		Label label = (lblSafeV3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblSafeV3";
		label.CssClass = "active-safe langLblSafe";
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpSafe1()
	{
		Panel panel = (pSafe1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pSafe1";
		panel.CssClass = "tab-container";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		LinkButton obj = __BuildControllbtCritV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		LinkButton obj2 = __BuildControllbtWarnV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		Label obj3 = __BuildControllblSafeV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control81()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "eqnm";
		boundField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvEq";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control82()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "action1";
		boundField.ItemStyle.Width = new Unit(35.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvAct1";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control83()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "action2";
		boundField.ItemStyle.Width = new Unit(35.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvAct2";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control84()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "status";
		boundField.ItemStyle.Width = new Unit(15.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langGrvStatus";
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control80(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control81();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control82();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control83();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control84();
		__ctrl.Add(field4);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvSafe()
	{
		GridView gridView = (grvSafe = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvSafe";
		gridView.BackColor = Color.LightGoldenrodYellow;
		gridView.BorderColor = Color.Tan;
		gridView.BorderWidth = new Unit(1.0, UnitType.Pixel);
		gridView.CellPadding = 2;
		gridView.ForeColor = Color.Black;
		gridView.GridLines = GridLines.Both;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control80(gridView.Columns);
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpSafe2()
	{
		Panel panel = (pSafe2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pSafe2";
		panel.CssClass = "tab-container";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
		GridView obj = __BuildControlgrvSafe();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwSafe()
	{
		View view = (vwSafe = new View());
		view.ID = "vwSafe";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj = __BuildControlpSafe1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Panel obj2 = __BuildControlpSafe2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlmvMain()
	{
		MultiView multiView = (mvMain = new MultiView());
		multiView.ID = "mvMain";
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		View obj = __BuildControlvwCrit();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		View obj2 = __BuildControlvwWarn();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj2);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
		View obj3 = __BuildControlvwSafe();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj3);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpanelInfo()
	{
		Panel panel = (panelInfo = new Panel());
		panel.TemplateControl = this;
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "panelInfo";
		panel.CssClass = "tab-container";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <hr />\r\n                    "));
		Table obj = __BuildControltblPred();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <br />\r\n                    "));
		MultiView obj2 = __BuildControlmvMain();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control62(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            <div id=\"divLoad\"></div>\r\n            <div id=\"divMView\">\r\n                "));
		Panel obj = __BuildControlpanelInfo();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            </div>\r\n        "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control86()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control85(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control86();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control88()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "timerT"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control87(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control88();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpMulti()
	{
		UpdatePanel updatePanel = (updpMulti = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control62);
		updatePanel.ID = "updpMulti";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control85(updatePanel.Triggers);
		__BuildControl__control87(updatePanel.Triggers);
		return updatePanel;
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
	private void __BuildControl__control89(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		Literal obj = __BuildControlltChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n        "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control91()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control90(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control91();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpCht()
	{
		UpdatePanel updatePanel = (updpCht = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control89);
		updatePanel.ID = "updpCht";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control90(updatePanel.Triggers);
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
		Table obj = __BuildControltblDmd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    <hr class=\"style2\">\r\n    "));
		Table obj2 = __BuildControltblPart1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    <hr class=\"style2\">\r\n    <div align=\"right\">\r\n        "));
		Table obj3 = __BuildControltblBtns();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    "));
		Timer obj4 = __BuildControltimerT();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		UpdatePanel obj5 = __BuildControlupdpMulti();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		UpdatePanel obj6 = __BuildControlupdpCht();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return panel;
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
	private HiddenField __BuildControlHidTagList()
	{
		HiddenField hiddenField = (HidTagList = new HiddenField());
		hiddenField.ID = "HidTagList";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidContract()
	{
		HiddenField hiddenField = (hidContract = new HiddenField());
		hiddenField.ID = "hidContract";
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
	private HiddenField __BuildControlhidDemand()
	{
		HiddenField hiddenField = (hidDemand = new HiddenField());
		hiddenField.ID = "hidDemand";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidUnloadMsg()
	{
		HiddenField hiddenField = (hidUnloadMsg = new HiddenField());
		hiddenField.ID = "hidUnloadMsg";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidLoadMsg()
	{
		HiddenField hiddenField = (hidLoadMsg = new HiddenField());
		hiddenField.ID = "hidLoadMsg";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidGenChart()
	{
		HiddenField hiddenField = (hidGenChart = new HiddenField());
		hiddenField.ID = "hidGenChart";
		hiddenField.Value = "N";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidKid()
	{
		HiddenField hiddenField = (hidKid = new HiddenField());
		hiddenField.ID = "hidKid";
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj4 = __BuildControlwindow_width();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj5 = __BuildControlwindow_height();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj6 = __BuildControlHidTagList();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj7 = __BuildControlhidContract();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj8 = __BuildControlhidTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj9 = __BuildControlhidDemand();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj10 = __BuildControlhidUnloadMsg();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj11 = __BuildControlhidLoadMsg();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj12 = __BuildControlhidGenChart();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlhidKid();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n"));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_demandmgmt_aspx __ctrl)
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
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>\r\n\r\n"));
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
		return -44758741;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
