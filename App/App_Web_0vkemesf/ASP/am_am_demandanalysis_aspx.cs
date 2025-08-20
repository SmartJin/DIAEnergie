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

public class am_am_demandanalysis_aspx : AM_DemandAnalysis, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_demandanalysis_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_DemandAnalysis.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_DemandAnalysis.aspx", "~/AM/AM_DemandAnalysis.aspx.cs" });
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
	private Label __BuildControllblOpen()
	{
		Label label = (lblOpen = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblOpen";
		label.Font.Bold = true;
		label.CssClass = "langLblOpen";
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanTitle()
	{
		Panel panel = (PanTitle = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "PanTitle";
		panel.CssClass = "page-header";
		System.Web.UI.WebControls.Image obj = __BuildControlimgTitle();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		Label obj2 = __BuildControllblTitle();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		Label obj3 = __BuildControllblOpen();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		panel.SetRenderMethodDelegate(__RenderPanTitle);
		return panel;
	}

	private void __RenderPanTitle(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n        ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("&nbsp;\r\n        ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n        <a target=\"_blank\" href=\"");
		__w.Write(ResolveUrl("~/Scripting.aspx"));
		__w.Write("\">\r\n        ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("\r\n        </a>\r\n    ");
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
	private Label __BuildControllblKid()
	{
		Label label = (lblKid = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblKid";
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
		Label obj = __BuildControllblKid();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFlt()
	{
		Label label = (lblFlt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFlt";
		label.CssClass = "langLblHier";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control14()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell4";
		Label obj = __BuildControllblFlt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblDTag()
	{
		Label label = (lblDTag = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblDTag";
		label.CssClass = "langLblTag";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control15()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell5";
		Label obj = __BuildControllblDTag();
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
		TableCell cell3 = __BuildControl__control15();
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
	private TableCell __BuildControl__control18()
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
	private void __BuildControl__control20(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divHier\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj = __BuildControltxtHier();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        \t<input type=\"hidden\" id=\"parent_key\" />\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                            "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control22()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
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
			ControlID = "ddlDTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control23(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control24();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control26()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control25(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control26();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpHier()
	{
		UpdatePanel updatePanel = (updpHier = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control20);
		updatePanel.ID = "updpHier";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control21(updatePanel.Triggers);
		__BuildControl__control23(updatePanel.Triggers);
		__BuildControl__control25(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control19()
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
	private void __BuildControl__control28(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		DropDownList obj = __BuildControlddlDtag();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                            "));
		Button obj2 = __BuildControlbtnGetDmdTag();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                        "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control30()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control29(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control30();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control32()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control31(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control32();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control34()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control33(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control34();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpTag()
	{
		UpdatePanel updatePanel = (updpTag = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control28);
		updatePanel.ID = "updpTag";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control29(updatePanel.Triggers);
		__BuildControl__control31(updatePanel.Triggers);
		__BuildControl__control33(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control27()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpTag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control17(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control18();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control19();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control27();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control16()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control17(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control11();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control16();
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
	private Label __BuildControllblTime()
	{
		Label label = (lblTime = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTime";
		label.CssClass = "langLblTime";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control38()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblTime();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFmt()
	{
		Label label = (lblFmt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFmt";
		label.CssClass = "langLblFmt";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control43()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblFmt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control46()
	{
		return new ListItem
		{
			Value = "15m",
			Text = "<span class='langSpan15m'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control47()
	{
		return new ListItem
		{
			Value = "H",
			Text = "<span class='langSpanH'></span>",
			Selected = true
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control48()
	{
		return new ListItem
		{
			Value = "D",
			Text = "<span class='langSpanD'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control49()
	{
		return new ListItem
		{
			Value = "M",
			Text = "<span class='langSpanM'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control45(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control46();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control47();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control48();
		__ctrl.Add(item3);
		ListItem item4 = __BuildControl__control49();
		__ctrl.Add(item4);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPrd()
	{
		RadioButtonList radioButtonList = (rblPrd = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPrd";
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control45(radioButtonList.Items);
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control44()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control42(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control43();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control44();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control41()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control42(tableRow.Cells);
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
	private TableCell __BuildControl__control52()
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
	private TableCell __BuildControl__control53()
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
	private void __BuildControl__control51(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control52();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control53();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control50()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control51(tableRow.Cells);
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
	private TableCell __BuildControl__control56()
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
	private TableCell __BuildControl__control57()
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
	private void __BuildControl__control55(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control56();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control57();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control54()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control55(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control40(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control41();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control50();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control54();
		__ctrl.Add(row3);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPeriod()
	{
		Table table = (tblPeriod = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPeriod";
		__BuildControl__control40(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control39()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblPeriod();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control37(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control38();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control39();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control36()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control37(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control35(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control36();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPart1()
	{
		Table table = (tblPart1 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPart1";
		table.CssClass = "partition";
		__BuildControl__control35(table.Rows);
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
		button.OnClientClick = "ShowLoading();";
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
	private void __BuildControl__control62(Control __ctrl)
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
	private AsyncPostBackTrigger __BuildControl__control64()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control64();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control66()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDTag",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control65(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control66();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control68()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control67(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control68();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpQry()
	{
		UpdatePanel updatePanel = (updpQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control62);
		updatePanel.ID = "updpQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control63(updatePanel.Triggers);
		__BuildControl__control65(updatePanel.Triggers);
		__BuildControl__control67(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control61()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpQry();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control60(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control61();
		__ctrl.Add(cell);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control59()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control60(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control58(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control59();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblBtns()
	{
		Table table = (tblBtns = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBtns";
		__BuildControl__control58(table.Rows);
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
	private void __BuildControl__control70(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <div id=\"divLoad\"></div>\r\n                <div id=\"divView\">\r\n                    "));
		Literal obj = __BuildControlltChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </div>\r\n            "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control72()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control71(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control72();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControl__control69()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control70);
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control71(updatePanel.Triggers);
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
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    <div align=\"center\">\r\n        "));
		UpdatePanel obj4 = __BuildControl__control69();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    "));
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
	private HiddenField __BuildControlhidErrMsg1()
	{
		HiddenField hiddenField = (hidErrMsg1 = new HiddenField());
		hiddenField.ID = "hidErrMsg1";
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
	private HiddenField __BuildControlhidContract()
	{
		HiddenField hiddenField = (hidContract = new HiddenField());
		hiddenField.ID = "hidContract";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidSubTitle1()
	{
		HiddenField hiddenField = (hidSubTitle1 = new HiddenField());
		hiddenField.ID = "hidSubTitle1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidSubTitle2()
	{
		HiddenField hiddenField = (hidSubTitle2 = new HiddenField());
		hiddenField.ID = "hidSubTitle2";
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n   \r\n    "));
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
		HiddenField obj7 = __BuildControlhidErrMsg1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj8 = __BuildControlhidTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj9 = __BuildControlhidDemand();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj10 = __BuildControlhidContract();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj11 = __BuildControlhidSubTitle1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj12 = __BuildControlhidSubTitle2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n"));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_demandanalysis_aspx __ctrl)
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
		return -410442216;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
