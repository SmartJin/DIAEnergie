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

public class am_am_ebillanalysis_aspx : AM_EBillAnalysis, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_ebillanalysis_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_EBillAnalysis.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_EBillAnalysis.aspx", "~/AM/AM_EBillAnalysis.aspx.cs" });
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
	private HtmlLink __BuildControl__control4()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "../css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private DataBoundLiteralControl __BuildControl__control5()
	{
		DataBoundLiteralControl dataBoundLiteralControl = new DataBoundLiteralControl(2, 2);
		dataBoundLiteralControl.DataBinding += __DataBind__control5;
		return dataBoundLiteralControl;
	}

	public void __DataBind__control5(object sender, EventArgs e)
	{
		DataBoundLiteralControl dataBoundLiteralControl = (DataBoundLiteralControl)sender;
		_ = (Page)dataBoundLiteralControl.BindingContainer;
		dataBoundLiteralControl.SetDataBoundString(0, Convert.ToString(Styles.Render(new string[1] { "~/bundles/css/ebill" }), CultureInfo.CurrentCulture));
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
		HtmlLink obj3 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		DataBoundLiteralControl obj4 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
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
		__w.Write(ResolveUrl("~/FeeSetting.aspx"));
		__w.Write("\">\r\n            ");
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
	private Button __BuildControlbtnGetPriv()
	{
		Button button = (btnGetPriv = new Button());
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetPriv";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetPriv_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCond()
	{
		Label label = (lblCond = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCond";
		label.CssClass = "langLblCond";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control11()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblCond();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control14()
	{
		return new ListItem
		{
			Value = "Man",
			Selected = true,
			Text = "<span class='langSpanMan'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control15()
	{
		return new ListItem
		{
			Value = "Fav",
			Text = "<span class='langSpanFav'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control13(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control14();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control15();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblSrc()
	{
		RadioButtonList radioButtonList = (rblSrc = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblSrc";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		radioButtonList.CssClass = "tblrow";
		__BuildControl__control13(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblSrc_SelectedIndexChanged;
		return radioButtonList;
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
	private TableCell __BuildControl__control19()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		tableCell.Visible = false;
		Label obj = __BuildControllblKid();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <!--<hr class=\"style1\">-->\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTagType()
	{
		Label label = (lblTagType = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTagType";
		label.CssClass = "langLblTagType";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control20()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblTagType();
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
	private TableCell __BuildControl__control21()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMeter()
	{
		Label label = (lblMeter = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMeter";
		label.CssClass = "langLblMeter";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control22()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblMeter();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblKwh()
	{
		Label label = (lblKwh = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblKwh";
		label.CssClass = "langLblKwh";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control23()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblKwh();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control18(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control19();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control20();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control21();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control22();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control23();
		__ctrl.Add(cell5);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control17()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control18(tableRow.Cells);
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
	private TableCell __BuildControl__control26()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.Visible = false;
		DropDownList obj = __BuildControlddlKid();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control29()
	{
		return new ListItem
		{
			Value = "TAG"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control30()
	{
		return new ListItem
		{
			Value = "FB"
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
	private DropDownList __BuildControlddlType()
	{
		DropDownList dropDownList = (ddlType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlType";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		__BuildControl__control28(dropDownList.Items);
		dropDownList.SelectedIndexChanged += base.ddlType_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control27()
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
		htmlInputText.MaxLength = 80;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control31()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divHier\" class=\"iltable\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj = __BuildControltxtHier();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        \t<input type=\"hidden\" id=\"parent_key\" />\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv\">\r\n\t\t\t\t\t            <div id=\"divHst\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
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
		dropDownList.CssClass = "autow";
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
	private TableCell __BuildControl__control32()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlEq();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetEq();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlKwh()
	{
		DropDownList dropDownList = (ddlKwh = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlKwh";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlKwh_SelectedIndexChanged;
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
	private TableCell __BuildControl__control33()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlKwh();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetCtag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control25(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control26();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control27();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control31();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control32();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control33();
		__ctrl.Add(cell5);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control24()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control25(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control16(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control17();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control24();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblCond()
	{
		Table table = (tblCond = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblCond";
		__BuildControl__control16(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblPf()
	{
		Label label = (lblPf = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblPf";
		label.CssClass = "langLblPf";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control37()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		Label obj = __BuildControllblPf();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblHierDmd()
	{
		Label label = (lblHierDmd = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblHierDmd";
		label.CssClass = "langLblHier";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControltblcelDemand3()
	{
		TableCell tableCell = (tblcelDemand3 = new TableCell());
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.ID = "tblcelDemand3";
		tableCell.CssClass = "tblcell2 cssDemand";
		Label obj = __BuildControllblHierDmd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblDmdTag()
	{
		Label label = (lblDmdTag = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblDmdTag";
		label.CssClass = "langLblDmdTag";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControltblcelDemand4()
	{
		TableCell tableCell = (tblcelDemand4 = new TableCell());
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.ID = "tblcelDemand4";
		tableCell.CssClass = "tblcell2 cssDemand";
		Label obj = __BuildControllblDmdTag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control36(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control37();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControltblcelDemand3();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControltblcelDemand4();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control35()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control36(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control42()
	{
		return new ListItem
		{
			Value = "System",
			Text = "<span class='langSpanSystem'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control43()
	{
		return new ListItem
		{
			Value = "Custom",
			Selected = true,
			Text = "<span class='langSpanCustom'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control41(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control42();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control43();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPf()
	{
		RadioButtonList radioButtonList = (rblPf = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPf";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		radioButtonList.CssClass = "tblrow";
		__BuildControl__control41(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblPf_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlPf()
	{
		DropDownList dropDownList = (ddlPf = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlPf";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.Visible = false;
		dropDownList.SelectedIndexChanged += base.ddlPf_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtPf()
	{
		TextBox textBox = (txtPf = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtPf";
		textBox.AutoPostBack = true;
		textBox.TextChanged += base.txtPf_TextChanged;
		return textBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control40()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblPf();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		DropDownList obj2 = __BuildControlddlPf();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		TextBox obj3 = __BuildControltxtPf();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControltxtHierDemand()
	{
		HtmlInputText htmlInputText = (txtHierDemand = new HtmlInputText());
		htmlInputText.ID = "txtHierDemand";
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.MaxLength = 80;
		((IAttributeAccessor)htmlInputText).SetAttribute("readonly", "readonly");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControltblcelDemand1()
	{
		TableCell tableCell = (tblcelDemand1 = new TableCell());
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.ID = "tblcelDemand1";
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        <div id=\"divHierDemand\" class=\"iltable cssDemand\">\r\n\t\t\t\t\t        \t"));
		HtmlInputText obj = __BuildControltxtHierDemand();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t\t\t        \t<input type=\"hidden\" id=\"parent_keyDemand\" />\r\n\t\t\t\t\t        </div>\r\n                            <div class=\"treediv cssDemand\">\r\n\t\t\t\t\t            <div id=\"divHstDemand\" class=\"treedisp\"></div>\r\n\t\t\t\t\t        </div>\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlDemand()
	{
		DropDownList dropDownList = (ddlDemand = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlDemand";
		dropDownList.DataTextField = "tagnm";
		dropDownList.DataValueField = "tid";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlDemand_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnGetDmdTag()
	{
		Button button = (btnGetDmdTag = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnGetDmdTag";
		((IAttributeAccessor)button).SetAttribute("AutoPostBack", "True");
		button.CssClass = "invisible";
		button.Click += base.btnGetDmdTag_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControltblcelDemand2()
	{
		TableCell tableCell = (tblcelDemand2 = new TableCell());
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.ID = "tblcelDemand2";
		DropDownList obj = __BuildControlddlDemand();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnGetDmdTag();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control39(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control40();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControltblcelDemand1();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControltblcelDemand2();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control38()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control39(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control34(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control35();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control38();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblMeter()
	{
		Table table = (tblMeter = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblMeter";
		__BuildControl__control34(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control47()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                        \r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control48()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                           \r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control49()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell2";
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                           \r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control46(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control47();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control48();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control49();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control45()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control46(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxtFav()
	{
		TextBox textBox = (txtFav = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txtFav";
		return textBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control52()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		TextBox obj = __BuildControltxtFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnFav()
	{
		Button button = (btnFav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnFav";
		button.OnClientClick = "return CheckAddFavButton();";
		button.CssClass = "langBtnFav invisible";
		button.Click += base.btnFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnUpdFav()
	{
		Button button = (btnUpdFav = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnUpdFav";
		button.CssClass = "invisible";
		button.Click += base.btnUpdFav_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control53()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Button obj2 = __BuildControlbtnUpdFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control54()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control51(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control52();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control53();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control54();
		__ctrl.Add(cell3);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control50()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control51(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control44(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control45();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control50();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblKeyin()
	{
		Table table = (tblKeyin = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblKeyin";
		__BuildControl__control44(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control58()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(10.0, UnitType.Percentage);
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
		dropDownList.CssClass = "autow";
		dropDownList.SelectedIndexChanged += base.ddlFav_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control59()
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
	private TableHeaderCell __BuildControl__control60()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		Button obj = __BuildControlbtnDel();
		((IParserAccessor)tableHeaderCell).AddParsedSubObject((object)obj);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control62(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(93, 123, 157);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control63(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.DarkSlateBlue;
		__ctrl.ForeColor = Color.GhostWhite;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control64(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(40, 71, 117);
		__ctrl.ForeColor = Color.White;
		__ctrl.HorizontalAlign = HorizontalAlign.Center;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control65(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.Font.Bold = true;
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control66(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.White;
		__ctrl.ForeColor = Color.FromArgb(40, 71, 117);
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control68()
	{
		return new BoundField
		{
			DataField = "Machine",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control69()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Kind";
		boundField.HeaderStyle.CssClass = "langGrvKind";
		boundField.Visible = false;
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control70()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Hierarchy";
		boundField.HeaderStyle.CssClass = "langGrvHier";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control71()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Name";
		boundField.HeaderStyle.CssClass = "langGrvName";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control72()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Tag";
		boundField.HeaderStyle.CssClass = "langGrvTag";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control73()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Pf";
		boundField.HeaderStyle.CssClass = "langGrvPf";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control74()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "DmdTag";
		boundField.HeaderStyle.CssClass = "langLblDmdTag";
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control67(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control68();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control69();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control70();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control71();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control72();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control73();
		__ctrl.Add(field6);
		BoundField field7 = __BuildControl__control74();
		__ctrl.Add(field7);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvFav()
	{
		GridView gridView = (grvFav = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvFav";
		gridView.BorderWidth = new Unit(1.0, UnitType.Pixel);
		gridView.CellPadding = 1;
		gridView.ForeColor = Color.FromArgb(51, 51, 51);
		gridView.GridLines = GridLines.Both;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control62(gridView.FooterStyle);
		__BuildControl__control63(gridView.SelectedRowStyle);
		__BuildControl__control64(gridView.PagerStyle);
		__BuildControl__control65(gridView.HeaderStyle);
		__BuildControl__control66(gridView.AlternatingRowStyle);
		__BuildControl__control67(gridView.Columns);
		return gridView;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control61()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.CssClass = "tblcell6";
		GridView obj = __BuildControlgrvFav();
		((IParserAccessor)tableHeaderCell).AddParsedSubObject((object)obj);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control57(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control58();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control59();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control60();
		__ctrl.Add(cell3);
		TableHeaderCell cell4 = __BuildControl__control61();
		__ctrl.Add(cell4);
	}

	[DebuggerNonUserCode]
	private TableHeaderRow __BuildControl__control56()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		tableHeaderRow.ApplyStyleSheetSkin(this);
		tableHeaderRow.ForeColor = Color.SeaGreen;
		__BuildControl__control57(tableHeaderRow.Cells);
		return tableHeaderRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control55(TableRowCollection __ctrl)
	{
		TableHeaderRow row = __BuildControl__control56();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblFav()
	{
		Table table = (tblFav = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblFav";
		table.BorderColor = Color.FromArgb(102, 102, 153);
		table.BorderWidth = new Unit(1.0, UnitType.Pixel);
		table.CellPadding = 1;
		table.GridLines = GridLines.Both;
		table.Visible = false;
		__BuildControl__control55(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control12()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblSrc();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		Table obj2 = __BuildControltblCond();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		Table obj3 = __BuildControltblMeter();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Table obj4 = __BuildControltblKeyin();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		Table obj5 = __BuildControltblFav();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control11();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control12();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control9()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control10(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control8(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control9();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControl__control7()
	{
		Table table = new Table();
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.CssClass = "partition";
		__BuildControl__control8(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control6(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		Button obj = __BuildControlbtnGetPriv();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		Table obj2 = __BuildControl__control7();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control76()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlType",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control75(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control76();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control78()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control77(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control78();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control80()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control79(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control80();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control82()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDemand",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control81(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control82();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control84()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKwh",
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
	private AsyncPostBackTrigger __BuildControl__control86()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlPf",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control85(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control86();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control88()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control87(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control88();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control90()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblSrc",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control89(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control90();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control92()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPf",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control91(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control92();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control94()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "txtPf",
			EventName = "TextChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control93(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control94();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control96()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control95(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control96();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control98()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnDel",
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
			ControlID = "btnGetEq",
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
	private AsyncPostBackTrigger __BuildControl__control102()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetCtag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control101(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control102();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control104()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control103(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control104();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control106()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetPriv",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control105(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control106();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpTitle()
	{
		UpdatePanel updatePanel = (updpTitle = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control6);
		updatePanel.ID = "updpTitle";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control75(updatePanel.Triggers);
		__BuildControl__control77(updatePanel.Triggers);
		__BuildControl__control79(updatePanel.Triggers);
		__BuildControl__control81(updatePanel.Triggers);
		__BuildControl__control83(updatePanel.Triggers);
		__BuildControl__control85(updatePanel.Triggers);
		__BuildControl__control87(updatePanel.Triggers);
		__BuildControl__control89(updatePanel.Triggers);
		__BuildControl__control91(updatePanel.Triggers);
		__BuildControl__control93(updatePanel.Triggers);
		__BuildControl__control95(updatePanel.Triggers);
		__BuildControl__control97(updatePanel.Triggers);
		__BuildControl__control99(updatePanel.Triggers);
		__BuildControl__control101(updatePanel.Triggers);
		__BuildControl__control103(updatePanel.Triggers);
		__BuildControl__control105(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblBill()
	{
		Label label = (lblBill = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblBill";
		label.Font.Bold = true;
		label.CssClass = "langLblBill";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control111()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblBill();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblEbType()
	{
		Label label = (lblEbType = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblEbType";
		label.CssClass = "langLblEbType";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control116()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblEbType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblVolType()
	{
		Label label = (lblVolType = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblVolType";
		label.CssClass = "langLblVolType";
		return label;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control117()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Label obj = __BuildControllblVolType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("\r\n                            <hr class=\"style1\">\r\n                        "));
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control115(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control116();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control117();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control114()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control115(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control122()
	{
		return new ListItem
		{
			Value = "3"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control123()
	{
		return new ListItem
		{
			Value = "2"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control124()
	{
		return new ListItem
		{
			Value = "1"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control121(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control122();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control123();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control124();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlEbType()
	{
		DropDownList dropDownList = (ddlEbType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEbType";
		dropDownList.CssClass = "autow";
		__BuildControl__control121(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control120()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlEbType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control127()
	{
		return new ListItem
		{
			Value = "1"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control128()
	{
		return new ListItem
		{
			Value = "2"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control126(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control127();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control128();
		__ctrl.Add(item2);
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlVolType()
	{
		DropDownList dropDownList = (ddlVolType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlVolType";
		dropDownList.CssClass = "autow";
		__BuildControl__control126(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control125()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		DropDownList obj = __BuildControlddlVolType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control119(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control120();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control125();
		__ctrl.Add(cell2);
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
	private void __BuildControl__control113(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control114();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control118();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblType()
	{
		Table table = (tblType = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblType";
		__BuildControl__control113(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control112()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		Table obj = __BuildControltblType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control110(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control111();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control112();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control109()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control110(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control108(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control109();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControl__control107()
	{
		Table table = new Table();
		table.ApplyStyleSheetSkin(this);
		table.CssClass = "partition";
		__BuildControl__control108(table.Rows);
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
	private TableCell __BuildControl__control133()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tbltitle";
		Label obj = __BuildControllblTime();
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
	private TableCell __BuildControl__control139()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.CssClass = "tblcell";
		Label obj = __BuildControllblType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control142()
	{
		return new ListItem
		{
			Value = "H",
			Selected = true,
			Text = "<span class='langSpanHr'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control143()
	{
		return new ListItem
		{
			Value = "BD",
			Text = "<span class='langSpanDay'></span>"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control144()
	{
		return new ListItem
		{
			Value = "M",
			Text = "<span class='langSpanMonth'></span>"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control141(ListItemCollection __ctrl)
	{
		ListItem item = __BuildControl__control142();
		__ctrl.Add(item);
		ListItem item2 = __BuildControl__control143();
		__ctrl.Add(item2);
		ListItem item3 = __BuildControl__control144();
		__ctrl.Add(item3);
	}

	[DebuggerNonUserCode]
	private RadioButtonList __BuildControlrblPrd()
	{
		RadioButtonList radioButtonList = (rblPrd = new RadioButtonList());
		radioButtonList.ApplyStyleSheetSkin(this);
		radioButtonList.ID = "rblPrd";
		radioButtonList.AutoPostBack = true;
		radioButtonList.RepeatDirection = RepeatDirection.Horizontal;
		__BuildControl__control141(radioButtonList.Items);
		radioButtonList.SelectedIndexChanged += base.rblPeriod_SelectedIndexChanged;
		return radioButtonList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control140()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		RadioButtonList obj = __BuildControlrblPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control138(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control139();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control140();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control137()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control138(tableRow.Cells);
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
	private TableCell __BuildControl__control147()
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
	private DropDownList __BuildControlddlStH()
	{
		DropDownList dropDownList = (ddlStH = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlStH";
		dropDownList.CssClass = "autow";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblStt()
	{
		Label label = (lblStt = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblStt";
		label.Text = " : ";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlStM()
	{
		DropDownList dropDownList = (ddlStM = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlStM";
		dropDownList.CssClass = "autow";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control148()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		TextBox obj = __BuildControltxtSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		CalendarExtender obj2 = __BuildControlcalextSt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n                            "));
		DropDownList obj3 = __BuildControlddlStH();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControllblStt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		DropDownList obj5 = __BuildControlddlStM();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control146(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control147();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control148();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control145()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control146(tableRow.Cells);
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
	private TableCell __BuildControl__control151()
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
	private DropDownList __BuildControlddlEndH()
	{
		DropDownList dropDownList = (ddlEndH = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEndH";
		dropDownList.CssClass = "autow";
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
		dropDownList.CssClass = "autow";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control152()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		TextBox obj = __BuildControltxtEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		CalendarExtender obj2 = __BuildControlcalextEnd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj2);
		((IParserAccessor)tableCell).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n                            "));
		DropDownList obj3 = __BuildControlddlEndH();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControllblEt();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj4);
		DropDownList obj5 = __BuildControlddlEndM();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj5);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control150(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control151();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control152();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control149()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control150(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control136(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control137();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control145();
		__ctrl.Add(row2);
		TableRow row3 = __BuildControl__control149();
		__ctrl.Add(row3);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblPeriod()
	{
		Table table = (tblPeriod = new Table());
		table.TemplateControl = this;
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblPeriod";
		__BuildControl__control136(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control135(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Table obj = __BuildControltblPeriod();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control154()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPrd",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control153(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control154();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdPrd()
	{
		UpdatePanel updatePanel = (updPrd = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control135);
		updatePanel.ID = "updPrd";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control153(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control134()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdPrd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control132(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control133();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control134();
		__ctrl.Add(cell2);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control131()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control132(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control130(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control131();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControl__control129()
	{
		Table table = new Table();
		table.ApplyStyleSheetSkin(this);
		table.CssClass = "partition";
		__BuildControl__control130(table.Rows);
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
	private void __BuildControl__control159(Control __ctrl)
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
	private AsyncPostBackTrigger __BuildControl__control161()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKid",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control160(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control161();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control163()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlEq",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control162(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control163();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control165()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlDemand",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control164(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control165();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control167()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlKwh",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control166(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control167();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control169()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlPf",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control168(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control169();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control171()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblSrc",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control170(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control171();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control173()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "rblPf",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control172(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control173();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control175()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "txtPf",
			EventName = "TextChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control174(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control175();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control177()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlFav",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control176(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control177();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control179()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetDmdTag",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control178(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control179();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control181()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnGetEq",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control180(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control181();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpQry()
	{
		UpdatePanel updatePanel = (updpQry = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control159);
		updatePanel.ID = "updpQry";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control160(updatePanel.Triggers);
		__BuildControl__control162(updatePanel.Triggers);
		__BuildControl__control164(updatePanel.Triggers);
		__BuildControl__control166(updatePanel.Triggers);
		__BuildControl__control168(updatePanel.Triggers);
		__BuildControl__control170(updatePanel.Triggers);
		__BuildControl__control172(updatePanel.Triggers);
		__BuildControl__control174(updatePanel.Triggers);
		__BuildControl__control176(updatePanel.Triggers);
		__BuildControl__control178(updatePanel.Triggers);
		__BuildControl__control180(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control158()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		UpdatePanel obj = __BuildControlupdpQry();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control157(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control158();
		__ctrl.Add(cell);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control156()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		tableRow.CssClass = "tblrow";
		__BuildControl__control157(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control155(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control156();
		__ctrl.Add(row);
	}

	[DebuggerNonUserCode]
	private Table __BuildControltblBtns()
	{
		Table table = (tblBtns = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "tblBtns";
		__BuildControl__control155(table.Rows);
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
	private void __BuildControl__control182(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                <div id=\"divLoad\"></div>\r\n                <div id=\"divView\">\r\n                    "));
		Literal obj = __BuildControlltChart();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </div>\r\n            "));
	}

	[DebuggerNonUserCode]
	private PostBackTrigger __BuildControl__control184()
	{
		return new PostBackTrigger
		{
			ControlID = "btnQry"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control183(UpdatePanelTriggerCollection __ctrl)
	{
		PostBackTrigger item = __BuildControl__control184();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupdpCht()
	{
		UpdatePanel updatePanel = (updpCht = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control182);
		updatePanel.ID = "updpCht";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		updatePanel.ChildrenAsTriggers = false;
		__BuildControl__control183(updatePanel.Triggers);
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
		UpdatePanel obj = __BuildControlupdpTitle();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n    <hr class=\"style2\"/>\r\n    "));
		Table obj2 = __BuildControl__control107();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\"/>"));
		Table obj3 = __BuildControl__control129();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<hr class=\"style2\"/><div align=\"right\">\r\n        "));
		Table obj4 = __BuildControltblBtns();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</div><div align=\"center\">\r\n        "));
		UpdatePanel obj5 = __BuildControlupdpCht();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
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
	private HiddenField __BuildControlhidJsonValue()
	{
		HiddenField hiddenField = (hidJsonValue = new HiddenField());
		hiddenField.ID = "hidJsonValue";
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
	private HiddenField __BuildControlHidTagList()
	{
		HiddenField hiddenField = (HidTagList = new HiddenField());
		hiddenField.ID = "HidTagList";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidDlgTitle()
	{
		HiddenField hiddenField = (hidDlgTitle = new HiddenField());
		hiddenField.ID = "hidDlgTitle";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidCate1()
	{
		HiddenField hiddenField = (hidCate1 = new HiddenField());
		hiddenField.ID = "hidCate1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidMeter()
	{
		HiddenField hiddenField = (hidMeter = new HiddenField());
		hiddenField.ID = "hidMeter";
		hiddenField.Value = "Meter";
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
	private HiddenField __BuildControlhidType1_0()
	{
		HiddenField hiddenField = (hidType1_0 = new HiddenField());
		hiddenField.ID = "hidType1_0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_0_0()
	{
		HiddenField hiddenField = (hidType1_0_0 = new HiddenField());
		hiddenField.ID = "hidType1_0_0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_1()
	{
		HiddenField hiddenField = (hidType1_1 = new HiddenField());
		hiddenField.ID = "hidType1_1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_1_0()
	{
		HiddenField hiddenField = (hidType1_1_0 = new HiddenField());
		hiddenField.ID = "hidType1_1_0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_1_1()
	{
		HiddenField hiddenField = (hidType1_1_1 = new HiddenField());
		hiddenField.ID = "hidType1_1_1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_1_2()
	{
		HiddenField hiddenField = (hidType1_1_2 = new HiddenField());
		hiddenField.ID = "hidType1_1_2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_1_3()
	{
		HiddenField hiddenField = (hidType1_1_3 = new HiddenField());
		hiddenField.ID = "hidType1_1_3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_2()
	{
		HiddenField hiddenField = (hidType1_2 = new HiddenField());
		hiddenField.ID = "hidType1_2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_2_0()
	{
		HiddenField hiddenField = (hidType1_2_0 = new HiddenField());
		hiddenField.ID = "hidType1_2_0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_2_1()
	{
		HiddenField hiddenField = (hidType1_2_1 = new HiddenField());
		hiddenField.ID = "hidType1_2_1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_2_2()
	{
		HiddenField hiddenField = (hidType1_2_2 = new HiddenField());
		hiddenField.ID = "hidType1_2_2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_2_3()
	{
		HiddenField hiddenField = (hidType1_2_3 = new HiddenField());
		hiddenField.ID = "hidType1_2_3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType1_3()
	{
		HiddenField hiddenField = (hidType1_3 = new HiddenField());
		hiddenField.ID = "hidType1_3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidCate2()
	{
		HiddenField hiddenField = (hidCate2 = new HiddenField());
		hiddenField.ID = "hidCate2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_0()
	{
		HiddenField hiddenField = (hidType2_0 = new HiddenField());
		hiddenField.ID = "hidType2_0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_1()
	{
		HiddenField hiddenField = (hidType2_1 = new HiddenField());
		hiddenField.ID = "hidType2_1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_2()
	{
		HiddenField hiddenField = (hidType2_2 = new HiddenField());
		hiddenField.ID = "hidType2_2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_3()
	{
		HiddenField hiddenField = (hidType2_3 = new HiddenField());
		hiddenField.ID = "hidType2_3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_4()
	{
		HiddenField hiddenField = (hidType2_4 = new HiddenField());
		hiddenField.ID = "hidType2_4";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_5()
	{
		HiddenField hiddenField = (hidType2_5 = new HiddenField());
		hiddenField.ID = "hidType2_5";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_6()
	{
		HiddenField hiddenField = (hidType2_6 = new HiddenField());
		hiddenField.ID = "hidType2_6";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType2_7()
	{
		HiddenField hiddenField = (hidType2_7 = new HiddenField());
		hiddenField.ID = "hidType2_7";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidChart3()
	{
		HiddenField hiddenField = (hidChart3 = new HiddenField());
		hiddenField.ID = "hidChart3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_0()
	{
		HiddenField hiddenField = (hidType3_0 = new HiddenField());
		hiddenField.ID = "hidType3_0";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_1()
	{
		HiddenField hiddenField = (hidType3_1 = new HiddenField());
		hiddenField.ID = "hidType3_1";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_2()
	{
		HiddenField hiddenField = (hidType3_2 = new HiddenField());
		hiddenField.ID = "hidType3_2";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_3()
	{
		HiddenField hiddenField = (hidType3_3 = new HiddenField());
		hiddenField.ID = "hidType3_3";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_4()
	{
		HiddenField hiddenField = (hidType3_4 = new HiddenField());
		hiddenField.ID = "hidType3_4";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_5()
	{
		HiddenField hiddenField = (hidType3_5 = new HiddenField());
		hiddenField.ID = "hidType3_5";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidType3_6()
	{
		HiddenField hiddenField = (hidType3_6 = new HiddenField());
		hiddenField.ID = "hidType3_6";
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
		HiddenField obj6 = __BuildControlhidJsonValue();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj7 = __BuildControlHidList();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj8 = __BuildControlHidTagList();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj9 = __BuildControlhidDlgTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj10 = __BuildControlhidCate1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj11 = __BuildControlhidMeter();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj12 = __BuildControlHidPrivLevel();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj13 = __BuildControlhidType1_0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj14 = __BuildControlhidType1_0_0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj15 = __BuildControlhidType1_1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj15);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj16 = __BuildControlhidType1_1_0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj16);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj17 = __BuildControlhidType1_1_1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj17);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj18 = __BuildControlhidType1_1_2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj18);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj19 = __BuildControlhidType1_1_3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj19);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj20 = __BuildControlhidType1_2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj20);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj21 = __BuildControlhidType1_2_0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj21);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj22 = __BuildControlhidType1_2_1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj22);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj23 = __BuildControlhidType1_2_2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj23);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj24 = __BuildControlhidType1_2_3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj24);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj25 = __BuildControlhidType1_3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj25);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj26 = __BuildControlhidCate2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj26);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj27 = __BuildControlhidType2_0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj27);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj28 = __BuildControlhidType2_1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj28);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj29 = __BuildControlhidType2_2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj29);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj30 = __BuildControlhidType2_3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj30);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj31 = __BuildControlhidType2_4();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj31);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj32 = __BuildControlhidType2_5();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj32);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj33 = __BuildControlhidType2_6();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj33);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj34 = __BuildControlhidType2_7();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj34);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj35 = __BuildControlhidChart3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj35);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj36 = __BuildControlhidType3_0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj36);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj37 = __BuildControlhidType3_1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj37);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj38 = __BuildControlhidType3_2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj38);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj39 = __BuildControlhidType3_3();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj39);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj40 = __BuildControlhidType3_4();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj40);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj41 = __BuildControlhidType3_5();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj41);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj42 = __BuildControlhidType3_6();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj42);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj43 = __BuildControlhidErrMsg1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj43);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj44 = __BuildControlhidInfoMsg10();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj44);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj45 = __BuildControlhidInfoMsg11();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj45);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj46 = __BuildControlhidInfoMsg12();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj46);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HiddenField obj47 = __BuildControlhidInfoMsg13();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj47);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n<br />"));
		HiddenField obj48 = __BuildControlhidInfoMsg14();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj48);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("<br />"));
		HiddenField obj49 = __BuildControlhidInfoMsg15();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj49);
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_ebillanalysis_aspx __ctrl)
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
		return 1012027082;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
