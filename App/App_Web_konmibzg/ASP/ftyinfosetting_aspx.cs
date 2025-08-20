using System;
using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Helpers;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class ftyinfosetting_aspx : FtyInfoSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public ftyinfosetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/FtyInfoSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/FtyInfoSetting.aspx", "~/FtyInfoSetting.aspx.cs" });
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
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/factoryset" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/factoryset" }));
		__w.Write("\r\n\r\n    <style type=\"text/css\">\r\n        input.wide { width: 100px; }\r\n        .style1\r\n        {\r\n            width: 12%;\r\n        }\r\n        #set-iframe{\r\n            overflow: hidden;\r\n        }\r\n        body {\r\n            overflow-x: hidden;\r\n        }\r\n\r\n    </style>\r\n    <script type=\"text/javascript\">\r\n        my_function = null;\r\n        $(function Authorization() {\r\n            var vObj = GetPriv(location.pathname);\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                $('input:submit').show();\r\n                if (document.getElementById('btnBiiAddType') != null)\r\n                    document.getElementById('btnBiiAddType').style.display = '';\r\n                if (document.getElementById('btnbiiAdd') != null)\r\n                    document.getElementById('btnbiiAdd').style.display = '';\r\n                if (document.getElementById('lbtnDel') != null)\r\n                    document.getElementById('lbtnDel').style.display = '';\r\n                if (document.getElementById('lbtnEdit') != null)\r\n                    document.getElementById('lbtnEdit').style.display = '';\r\n                if (document.getElementById('btnSave') != null)\r\n                    document.getElementById('btnSave').style.display = '';\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n                $('input:submit').hide();\r\n                if (document.getElementById('btnBiiAddType') != null)\r\n                    document.getElementById('btnBiiAddType').style.display = 'none';\r\n                if (document.getElementById('btnbiiAdd') != null)\r\n                    document.getElementById('btnbiiAdd').style.display = 'none';\r\n                if (document.getElementById('lbtnDel') != null)\r\n                    document.getElementById('lbtnDel').style.display = 'none';\r\n                if (document.getElementById('lbtnEdit') != null)\r\n                    document.getElementById('lbtnEdit').style.display = 'none';\r\n                if (document.getElementById('btnSave') != null)\r\n                    document.getElementById('btnSave').style.display = 'none';\r\n            } else { //不允許\r\n                //location.replace('Mainpage.aspx');\r\n            }\r\n\r\n            function my_fun() {\r\n                Authorization();\r\n            }\r\n            my_function = my_fun;\r\n        });\r\n\r\n        function AuthoCheck() {\r\n            if (my_function != null)\r\n                my_function();\r\n        };\r\n\r\n        function IsNumeric( event, bPoint )\r\n        {\r\n            var code = event.which ? event.which : event.keyCode;\r\n            var bValid = ( (code>=48) && (code<=57) );  /* {0-9} allowed */\r\n            if ( !('undefined'===typeof bPoint) && Boolean(bPoint) )\r\n            {\r\n                bValid = ( bValid || (46==code) );  /* . allowed */\r\n            }\r\n            if ( !bValid )  return false;\r\n\r\n            return true;\r\n        };\r\n\r\n        function CheckDeleteButton()\r\n        {\r\n            if (confirm(getMuiText('langConfirmDelete')) === true)\r\n                return true;\r\n            else\r\n                return false;\r\n        }\r\n    </script>\r\n");
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private ScriptManager __BuildControlscrMgr()
	{
		ScriptManager scriptManager = (scrMgr = new ScriptManager());
		scriptManager.ID = "scrMgr";
		scriptManager.ScriptMode = ScriptMode.Release;
		scriptManager.AsyncPostBackError += base.scrMgr_AsyncPostBackError;
		return scriptManager;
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
		label.CssClass = "langFactorySetting";
		label.Font.Bold = true;
		label.Font.Size = FontUnit.Large;
		label.ForeColor = Color.FromArgb(51, 102, 153);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFtypeV1()
	{
		Label label = (lblFtypeV1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFtypeV1";
		label.CssClass = "TabItemActive langFactoryDataType";
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFitemV1()
	{
		LinkButton linkButton = (lbtFitemV1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFitemV1";
		linkButton.CommandArgument = "vwFitem";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataItem";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtHierarchyV1()
	{
		LinkButton linkButton = (lbtHierarchyV1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtHierarchyV1";
		linkButton.CommandArgument = "vwHierarchy";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive fs-hierarchy-tab langFactoryDataHierarchy";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFinfoV1()
	{
		LinkButton linkButton = (lbtFinfoV1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFinfoV1";
		linkButton.CommandArgument = "vwFinfo";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataContent";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpFtype1()
	{
		Panel panel = (pFtype1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pFtype1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj = __BuildControllblFtypeV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj2 = __BuildControllbtFitemV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj3 = __BuildControllbtHierarchyV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj4 = __BuildControllbtFinfoV1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control8()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(20.0, UnitType.Percentage);
		tableHeaderCell.CssClass = "langTypeName";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control7(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control8();
		__ctrl.Add(cell);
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
	private TextBox __BuildControltxName_t()
	{
		TextBox textBox = (txName_t = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txName_t";
		textBox.Width = new Unit(90.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control11()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		TextBox obj = __BuildControltxName_t();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnBiiAddType()
	{
		Button button = (btnBiiAddType = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnBiiAddType";
		button.Enabled = true;
		button.BackColor = Color.FromArgb(51, 153, 255);
		button.CssClass = "langCreate";
		button.Click += base.btnBiiAddType_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control12()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Left;
		Button obj = __BuildControlbtnBiiAddType();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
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
		__BuildControl__control10(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control5(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control6();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control9();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControlTable1()
	{
		Table table = (Table1 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "Table1";
		table.BorderWidth = new Unit(1.0, UnitType.Pixel);
		__BuildControl__control5(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control14()
	{
		return new BoundField
		{
			DataField = "bii_id",
			HeaderText = "BII_ID",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control15()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "name";
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langTypeName";
		return boundField;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control18()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnDel";
		button.CausesValidation = false;
		button.CommandName = "Delete";
		button.OnClientClick = "return CheckDeleteButton();";
		button.CssClass = "langDelete";
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control19()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnEdit";
		button.CausesValidation = false;
		button.CommandName = "Edit";
		button.CssClass = "langEdit";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control17(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj = __BuildControl__control18();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj2 = __BuildControl__control19();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control21()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnUpd";
		button.CausesValidation = true;
		button.CommandName = "Update";
		button.CssClass = "langSave";
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control22()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnCl";
		button.CausesValidation = false;
		button.CommandName = "Cancel";
		button.CssClass = "langCancel";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control20(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj = __BuildControl__control21();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                            "));
		Button obj2 = __BuildControl__control22();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                        "));
	}

	[DebuggerNonUserCode]
	private TemplateField __BuildControl__control16()
	{
		return new TemplateField
		{
			ItemTemplate = new CompiledBindableTemplateBuilder(__BuildControl__control17, null),
			EditItemTemplate = new CompiledBindableTemplateBuilder(__BuildControl__control20, null),
			ShowHeader = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control13(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control14();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control15();
		__ctrl.Add(field2);
		TemplateField field3 = __BuildControl__control16();
		__ctrl.Add(field3);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvBii()
	{
		GridView gridView = (grvBii = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvBii";
		gridView.DataKeyNames = new string[4] { "bii_id", "kid", "nm", "name" };
		gridView.BackColor = Color.LightGoldenrodYellow;
		gridView.BorderColor = Color.Tan;
		gridView.BorderWidth = new Unit(1.0, UnitType.Pixel);
		gridView.CellPadding = 2;
		gridView.ForeColor = Color.Black;
		gridView.GridLines = GridLines.Both;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control13(gridView.Columns);
		gridView.RowDeleting += base.grvBii_RowDeleting;
		gridView.RowEditing += base.grvBii_RowEditing;
		gridView.RowCancelingEdit += base.grvBii_RowCancelingEdit;
		gridView.RowUpdating += base.grvBii_RowUpdating;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpFtype2()
	{
		Panel panel = (pFtype2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pFtype2";
		panel.CssClass = "ContentPanel";
		panel.Width = new Unit(60.0, UnitType.Percentage);
		panel.BorderWidth = new Unit(1.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Table obj = __BuildControlTable1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br /><hr />\r\n                            "));
		GridView obj2 = __BuildControlgrvBii();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwFtype()
	{
		View view = (vwFtype = new View());
		view.ID = "vwFtype";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlpFtype1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlpFtype2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFtypeV2()
	{
		LinkButton linkButton = (lbtFtypeV2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFtypeV2";
		linkButton.CommandArgument = "vwFtype";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataType";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFitemV2()
	{
		Label label = (lblFitemV2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFitemV2";
		label.CssClass = "TabItemActive langFactoryDataItem";
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtHierarchyV2()
	{
		LinkButton linkButton = (lbtHierarchyV2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtHierarchyV2";
		linkButton.CommandArgument = "vwHierarchy";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive fs-hierarchy-tab langFactoryDataHierarchy";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFinfoV2()
	{
		LinkButton linkButton = (lbtFinfoV2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFinfoV2";
		linkButton.CommandArgument = "vwFinfo";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataContent";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpFitem1()
	{
		Panel panel = (pFitem1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pFitem1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj = __BuildControllbtFtypeV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj2 = __BuildControllblFitemV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj3 = __BuildControllbtHierarchyV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj4 = __BuildControllbtFinfoV2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control26()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(10.0, UnitType.Percentage);
		tableHeaderCell.CssClass = "langTypeName";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control27()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(10.0, UnitType.Percentage);
		tableHeaderCell.CssClass = "langItemName";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control28()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(10.0, UnitType.Percentage);
		tableHeaderCell.CssClass = "langUnit";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control29()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(5.0, UnitType.Percentage);
		tableHeaderCell.CssClass = "langAppend";
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private TableHeaderCell __BuildControl__control30()
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.ApplyStyleSheetSkin(this);
		tableHeaderCell.Width = new Unit(5.0, UnitType.Percentage);
		return tableHeaderCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control25(TableCellCollection __ctrl)
	{
		TableHeaderCell cell = __BuildControl__control26();
		__ctrl.Add(cell);
		TableHeaderCell cell2 = __BuildControl__control27();
		__ctrl.Add(cell2);
		TableHeaderCell cell3 = __BuildControl__control28();
		__ctrl.Add(cell3);
		TableHeaderCell cell4 = __BuildControl__control29();
		__ctrl.Add(cell4);
		TableHeaderCell cell5 = __BuildControl__control30();
		__ctrl.Add(cell5);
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
	private DropDownList __BuildControlddlBtypeFi()
	{
		DropDownList dropDownList = (ddlBtypeFi = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlBtypeFi";
		dropDownList.DataTextField = "type";
		dropDownList.DataValueField = "bii_id";
		dropDownList.AutoPostBack = true;
		dropDownList.CssClass = "list-input";
		dropDownList.SelectedIndexChanged += base.ddlBtypeFi_SelectedIndexChanged;
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control33()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		DropDownList obj = __BuildControlddlBtypeFi();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxName_zh_tw()
	{
		TextBox textBox = (txName_zh_tw = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txName_zh_tw";
		textBox.Width = new Unit(75.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control34()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		TextBox obj = __BuildControltxName_zh_tw();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControltxUnit()
	{
		TextBox textBox = (txUnit = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "txUnit";
		textBox.Width = new Unit(75.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control35()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		TextBox obj = __BuildControltxUnit();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private CheckBox __BuildControlCheckBoxAppend()
	{
		CheckBox checkBox = (CheckBoxAppend = new CheckBox());
		checkBox.ApplyStyleSheetSkin(this);
		checkBox.ID = "CheckBoxAppend";
		return checkBox;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control36()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		CheckBox obj = __BuildControlCheckBoxAppend();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnbiiAdd()
	{
		Button button = (btnbiiAdd = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnbiiAdd";
		button.Enabled = false;
		button.BackColor = Color.Gray;
		button.CssClass = "langCreate";
		button.Click += base.btnbiiAdd_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private TableCell __BuildControl__control37()
	{
		TableCell tableCell = new TableCell();
		tableCell.ApplyStyleSheetSkin(this);
		tableCell.HorizontalAlign = HorizontalAlign.Left;
		Button obj = __BuildControlbtnbiiAdd();
		((IParserAccessor)tableCell).AddParsedSubObject((object)obj);
		return tableCell;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control32(TableCellCollection __ctrl)
	{
		TableCell cell = __BuildControl__control33();
		__ctrl.Add(cell);
		TableCell cell2 = __BuildControl__control34();
		__ctrl.Add(cell2);
		TableCell cell3 = __BuildControl__control35();
		__ctrl.Add(cell3);
		TableCell cell4 = __BuildControl__control36();
		__ctrl.Add(cell4);
		TableCell cell5 = __BuildControl__control37();
		__ctrl.Add(cell5);
	}

	[DebuggerNonUserCode]
	private TableRow __BuildControl__control31()
	{
		TableRow tableRow = new TableRow();
		tableRow.ApplyStyleSheetSkin(this);
		__BuildControl__control32(tableRow.Cells);
		return tableRow;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control23(TableRowCollection __ctrl)
	{
		TableRow row = __BuildControl__control24();
		__ctrl.Add(row);
		TableRow row2 = __BuildControl__control31();
		__ctrl.Add(row2);
	}

	[DebuggerNonUserCode]
	private Table __BuildControlTable2()
	{
		Table table = (Table2 = new Table());
		table.ApplyStyleSheetSkin(this);
		table.ID = "Table2";
		table.BorderWidth = new Unit(1.0, UnitType.Pixel);
		__BuildControl__control23(table.Rows);
		return table;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control39()
	{
		return new BoundField
		{
			DataField = "bii_id",
			HeaderText = "BII_ID",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control40()
	{
		return new BoundField
		{
			DataField = "kid",
			HeaderText = "KID",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control41()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "bii_type";
		boundField.ReadOnly = true;
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.Visible = false;
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control42()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "Type";
		boundField.ReadOnly = true;
		boundField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.HeaderStyle.CssClass = "langTypeName";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control43()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "name";
		boundField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langItemName";
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control44()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "unit";
		boundField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		boundField.ControlStyle.CssClass = "wide";
		boundField.HeaderStyle.CssClass = "langUnit";
		return boundField;
	}

	[DebuggerNonUserCode]
	private CheckBox __BuildControl__control47()
	{
		CheckBox checkBox = new CheckBox();
		checkBox.TemplateControl = this;
		checkBox.ApplyStyleSheetSkin(this);
		checkBox.ID = "v_append";
		checkBox.DataBinding += __DataBinding__control47;
		return checkBox;
	}

	public void __DataBinding__control47(object sender, EventArgs e)
	{
		CheckBox obj = (CheckBox)sender;
		_ = (IDataItemContainer)obj.BindingContainer;
		obj.Checked = bool.Parse((Eval("v_append").ToString() == "1") ? "True" : "False");
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control46(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		CheckBox obj = __BuildControl__control47();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
	}

	[DebuggerNonUserCode]
	private TemplateField __BuildControl__control45()
	{
		TemplateField templateField = new TemplateField();
		templateField.ItemTemplate = new CompiledBindableTemplateBuilder(__BuildControl__control46, null);
		templateField.ItemStyle.Width = new Unit(5.0, UnitType.Percentage);
		templateField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		templateField.HeaderStyle.CssClass = "langAppend";
		return templateField;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control50()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnDel_i";
		button.CausesValidation = false;
		button.CommandName = "Delete";
		button.OnClientClick = "return CheckDeleteButton();";
		button.CssClass = "langDelete";
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control51()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnEdit_i";
		button.CausesValidation = false;
		button.CommandName = "Edit";
		button.CssClass = "langEdit";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control49(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Button obj = __BuildControl__control50();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Button obj2 = __BuildControl__control51();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control53()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnUpd_i";
		button.CausesValidation = true;
		button.CommandName = "Update";
		button.CssClass = "langSave";
		return button;
	}

	[DebuggerNonUserCode]
	private Button __BuildControl__control54()
	{
		Button button = new Button();
		button.TemplateControl = this;
		button.ApplyStyleSheetSkin(this);
		button.ID = "lbtnCl_i";
		button.CausesValidation = false;
		button.CommandName = "Cancel";
		button.CssClass = "langCancel";
		return button;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control52(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Button obj = __BuildControl__control53();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                    "));
		Button obj2 = __BuildControl__control54();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                                "));
	}

	[DebuggerNonUserCode]
	private TemplateField __BuildControl__control48()
	{
		TemplateField templateField = new TemplateField();
		templateField.ItemTemplate = new CompiledBindableTemplateBuilder(__BuildControl__control49, null);
		templateField.EditItemTemplate = new CompiledBindableTemplateBuilder(__BuildControl__control52, null);
		templateField.ShowHeader = false;
		templateField.ItemStyle.Width = new Unit(10.0, UnitType.Percentage);
		return templateField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control38(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control39();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control40();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control41();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control42();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control43();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control44();
		__ctrl.Add(field6);
		TemplateField field7 = __BuildControl__control45();
		__ctrl.Add(field7);
		TemplateField field8 = __BuildControl__control48();
		__ctrl.Add(field8);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlgrvFty()
	{
		GridView gridView = (grvFty = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "grvFty";
		gridView.DataKeyNames = new string[8] { "bii_id", "kid", "nm", "bii_type", "Type", "name", "unit", "v_append" };
		gridView.BackColor = Color.LightGoldenrodYellow;
		gridView.BorderColor = Color.Tan;
		gridView.BorderWidth = new Unit(1.0, UnitType.Pixel);
		gridView.CellPadding = 2;
		gridView.ForeColor = Color.Black;
		gridView.GridLines = GridLines.Both;
		gridView.AutoGenerateColumns = false;
		__BuildControl__control38(gridView.Columns);
		gridView.RowDeleting += base.grvFty_RowDeleting;
		gridView.RowEditing += base.grvFty_RowEditing;
		gridView.RowCancelingEdit += base.grvFty_RowCancelingEdit;
		gridView.RowUpdating += base.grvFty_RowUpdating;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpFitem2()
	{
		Panel panel = (pFitem2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pFitem2";
		panel.CssClass = "ContentPanel";
		panel.Width = new Unit(80.0, UnitType.Percentage);
		panel.BorderWidth = new Unit(1.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                     "));
		Table obj = __BuildControlTable2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br /><hr /><br />\r\n                    "));
		GridView obj2 = __BuildControlgrvFty();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwFitem()
	{
		View view = (vwFitem = new View());
		view.ID = "vwFitem";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlpFitem1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlpFitem2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFtypeV3()
	{
		LinkButton linkButton = (lbtFtypeV3 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFtypeV3";
		linkButton.CommandArgument = "vwFtype";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataType";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFitemV3()
	{
		LinkButton linkButton = (lbtFitemV3 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFitemV3";
		linkButton.CommandArgument = "vwFitem";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataItem";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtHierarchyV3()
	{
		LinkButton linkButton = (lbtHierarchyV3 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtHierarchyV3";
		linkButton.CommandArgument = "vwHierarchy";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive fs-hierarchy-tab langFactoryDataHierarchy";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblFinfoV3()
	{
		Label label = (lblFinfoV3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblFinfoV3";
		label.CssClass = "TabItemActive langFactoryDataContent";
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj = __BuildControllbtFtypeV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj2 = __BuildControllbtFitemV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj3 = __BuildControllbtHierarchyV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj4 = __BuildControllblFinfoV3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbHierarchy()
	{
		Label label = (lbHierarchy = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbHierarchy";
		label.CssClass = "langFactoryHierarchy";
		label.Text = "Label";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlhierarchyForInfo()
	{
		TextBox textBox = (hierarchyForInfo = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "hierarchyForInfo";
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbMonth1()
	{
		Label label = (lbMonth1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbMonth1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbValue1()
	{
		Label label = (lbValue1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbValue1";
		label.CssClass = "langValue";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbMonth2()
	{
		Label label = (lbMonth2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbMonth2";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbValue2()
	{
		Label label = (lbValue2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbValue2";
		label.CssClass = "langValue";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbMonth3()
	{
		Label label = (lbMonth3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbMonth3";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllbValue3()
	{
		Label label = (lbValue3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lbValue3";
		label.CssClass = "langValue";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCtype2()
	{
		Label label = (lblCtype2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCtype2";
		label.CssClass = "langFactoryDataType";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb1()
	{
		Label label = (lb1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb1";
		label.Text = "1";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox1()
	{
		TextBox textBox = (TextBox1 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox1";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb13()
	{
		Label label = (lb13 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb13";
		label.Text = "13";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox13()
	{
		TextBox textBox = (TextBox13 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox13";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb25()
	{
		Label label = (lb25 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb25";
		label.Text = "25";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox25()
	{
		TextBox textBox = (TextBox25 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox25";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCitem()
	{
		Label label = (lblCitem = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCitem";
		label.CssClass = "langFactoryDataItem";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb2()
	{
		Label label = (lb2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb2";
		label.Text = "2";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox2()
	{
		TextBox textBox = (TextBox2 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox2";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb14()
	{
		Label label = (lb14 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb14";
		label.Text = "14";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox14()
	{
		TextBox textBox = (TextBox14 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox14";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb26()
	{
		Label label = (lb26 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb26";
		label.Text = "26";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox26()
	{
		TextBox textBox = (TextBox26 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox26";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCtype()
	{
		Label label = (lblCtype = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCtype";
		label.CssClass = "langType";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb3()
	{
		Label label = (lb3 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb3";
		label.Text = "3";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox3()
	{
		TextBox textBox = (TextBox3 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox3";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb15()
	{
		Label label = (lb15 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb15";
		label.Text = "15";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox15()
	{
		TextBox textBox = (TextBox15 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox15";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb27()
	{
		Label label = (lb27 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb27";
		label.Text = "27";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox27()
	{
		TextBox textBox = (TextBox27 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox27";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCyear()
	{
		Label label = (lblCyear = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCyear";
		label.CssClass = "langYear";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb4()
	{
		Label label = (lb4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb4";
		label.Text = "4";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox4()
	{
		TextBox textBox = (TextBox4 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox4";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb16()
	{
		Label label = (lb16 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb16";
		label.Text = "16";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox16()
	{
		TextBox textBox = (TextBox16 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox16";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb28()
	{
		Label label = (lb28 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb28";
		label.Text = "28";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox28()
	{
		TextBox textBox = (TextBox28 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox28";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCmonth()
	{
		Label label = (lblCmonth = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCmonth";
		label.CssClass = "langMonth";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb5()
	{
		Label label = (lb5 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb5";
		label.Text = "5";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox5()
	{
		TextBox textBox = (TextBox5 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox5";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb17()
	{
		Label label = (lb17 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb17";
		label.Text = "17";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox17()
	{
		TextBox textBox = (TextBox17 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox17";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb29()
	{
		Label label = (lb29 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb29";
		label.Text = "29";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox29()
	{
		TextBox textBox = (TextBox29 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox29";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb6()
	{
		Label label = (lb6 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb6";
		label.Text = "6";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox6()
	{
		TextBox textBox = (TextBox6 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox6";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb18()
	{
		Label label = (lb18 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb18";
		label.Text = "18";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox18()
	{
		TextBox textBox = (TextBox18 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox18";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb30()
	{
		Label label = (lb30 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb30";
		label.Text = "30";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox30()
	{
		TextBox textBox = (TextBox30 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox30";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb7()
	{
		Label label = (lb7 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb7";
		label.Text = "7";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox7()
	{
		TextBox textBox = (TextBox7 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox7";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb19()
	{
		Label label = (lb19 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb19";
		label.Text = "19";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox19()
	{
		TextBox textBox = (TextBox19 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox19";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb31()
	{
		Label label = (lb31 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb31";
		label.Text = "31";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox31()
	{
		TextBox textBox = (TextBox31 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox31";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb8()
	{
		Label label = (lb8 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb8";
		label.Text = "8";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox8()
	{
		TextBox textBox = (TextBox8 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox8";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb20()
	{
		Label label = (lb20 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb20";
		label.Text = "20";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox20()
	{
		TextBox textBox = (TextBox20 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox20";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb9()
	{
		Label label = (lb9 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb9";
		label.Text = "9";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox9()
	{
		TextBox textBox = (TextBox9 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox9";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb21()
	{
		Label label = (lb21 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb21";
		label.Text = "21";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox21()
	{
		TextBox textBox = (TextBox21 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox21";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb10()
	{
		Label label = (lb10 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb10";
		label.Text = "10";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox10()
	{
		TextBox textBox = (TextBox10 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox10";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb22()
	{
		Label label = (lb22 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb22";
		label.Text = "22";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox22()
	{
		TextBox textBox = (TextBox22 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox22";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb11()
	{
		Label label = (lb11 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb11";
		label.Text = "11";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox11()
	{
		TextBox textBox = (TextBox11 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox11";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb23()
	{
		Label label = (lb23 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb23";
		label.Text = "23";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox23()
	{
		TextBox textBox = (TextBox23 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox23";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb12()
	{
		Label label = (lb12 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb12";
		label.Text = "12";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox12()
	{
		TextBox textBox = (TextBox12 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox12";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllb24()
	{
		Label label = (lb24 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lb24";
		label.Text = "24";
		return label;
	}

	[DebuggerNonUserCode]
	private TextBox __BuildControlTextBox24()
	{
		TextBox textBox = (TextBox24 = new TextBox());
		textBox.ApplyStyleSheetSkin(this);
		textBox.ID = "TextBox24";
		textBox.Width = new Unit(100.0, UnitType.Percentage);
		return textBox;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpFinfo()
	{
		Panel panel = (pFinfo = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "pFinfo";
		panel.CssClass = "ContentPanel";
		panel.Width = new Unit(90.0, UnitType.Percentage);
		panel.BorderWidth = new Unit(1.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <table style=\"width: 100%;\" border=\"0\">\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj = __BuildControllbHierarchy();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj2 = __BuildControlhierarchyForInfo();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj3 = __BuildControllbMonth1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\" align=\"center\">\r\n                                "));
		Label obj4 = __BuildControllbValue1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj5 = __BuildControllbMonth2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\" align=\"center\">\r\n                                "));
		Label obj6 = __BuildControllbValue2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj7 = __BuildControllbMonth3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\" align=\"center\">\r\n                                "));
		Label obj8 = __BuildControllbValue3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                        </tr>\r\n                        <tr id=\"hier-tree-tr\" style=\"display: none;\">\r\n                            <td class=\"style1\">&nbsp;</td>\r\n                            <td><div id=\"hierTreeContainerBox\"></div></td>\r\n                            <td colspan=\"6\"></td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">"));
		Label obj9 = __BuildControllblCtype2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                <select ID=\"fi-type-box\">\r\n                                </select></td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj10 = __BuildControllb1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj11 = __BuildControlTextBox1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj12 = __BuildControllb13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj13 = __BuildControlTextBox13();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj14 = __BuildControllb25();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj15 = __BuildControlTextBox25();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td></tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj16 = __BuildControllblCitem();
		((IParserAccessor)panel).AddParsedSubObject((object)obj16);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td width=\"15%\">\r\n                                <select ID=\"fi-item-box\"></select></td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj17 = __BuildControllb2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj17);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj18 = __BuildControlTextBox2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj18);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj19 = __BuildControllb14();
		((IParserAccessor)panel).AddParsedSubObject((object)obj19);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj20 = __BuildControlTextBox14();
		((IParserAccessor)panel).AddParsedSubObject((object)obj20);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj21 = __BuildControllb26();
		((IParserAccessor)panel).AddParsedSubObject((object)obj21);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj22 = __BuildControlTextBox26();
		((IParserAccessor)panel).AddParsedSubObject((object)obj22);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td></tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj23 = __BuildControllblCtype();
		((IParserAccessor)panel).AddParsedSubObject((object)obj23);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td width=\"15%\">\r\n                                <select id=\"fs-info-type-box\">\r\n                                    <option class=\"langDay\" value=\"0\">day</option>\r\n                                    <option class=\"langMonth\" value=\"1\" selected>month</option>\r\n                                </select></td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj24 = __BuildControllb3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj24);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj25 = __BuildControlTextBox3();
		((IParserAccessor)panel).AddParsedSubObject((object)obj25);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj26 = __BuildControllb15();
		((IParserAccessor)panel).AddParsedSubObject((object)obj26);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj27 = __BuildControlTextBox15();
		((IParserAccessor)panel).AddParsedSubObject((object)obj27);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj28 = __BuildControllb27();
		((IParserAccessor)panel).AddParsedSubObject((object)obj28);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj29 = __BuildControlTextBox27();
		((IParserAccessor)panel).AddParsedSubObject((object)obj29);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td></tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj30 = __BuildControllblCyear();
		((IParserAccessor)panel).AddParsedSubObject((object)obj30);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td width=\"10%\">\r\n                                <select id=\"fs-info-year-box\"></select> </td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj31 = __BuildControllb4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj31);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj32 = __BuildControlTextBox4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj32);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj33 = __BuildControllb16();
		((IParserAccessor)panel).AddParsedSubObject((object)obj33);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj34 = __BuildControlTextBox16();
		((IParserAccessor)panel).AddParsedSubObject((object)obj34);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj35 = __BuildControllb28();
		((IParserAccessor)panel).AddParsedSubObject((object)obj35);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj36 = __BuildControlTextBox28();
		((IParserAccessor)panel).AddParsedSubObject((object)obj36);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">\r\n                                "));
		Label obj37 = __BuildControllblCmonth();
		((IParserAccessor)panel).AddParsedSubObject((object)obj37);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            </td>\r\n                            <td width=\"10%\">\r\n                                <select id=\"fs-info-month-box\"></select></td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj38 = __BuildControllb5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj38);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj39 = __BuildControlTextBox5();
		((IParserAccessor)panel).AddParsedSubObject((object)obj39);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj40 = __BuildControllb17();
		((IParserAccessor)panel).AddParsedSubObject((object)obj40);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj41 = __BuildControlTextBox17();
		((IParserAccessor)panel).AddParsedSubObject((object)obj41);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                                "));
		Label obj42 = __BuildControllb29();
		((IParserAccessor)panel).AddParsedSubObject((object)obj42);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                                "));
		TextBox obj43 = __BuildControlTextBox29();
		((IParserAccessor)panel).AddParsedSubObject((object)obj43);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td></tr>\r\n                        <tr>\r\n                            <td class=\"style1\">&nbsp;</td>\r\n                            <td width=\"10%\">\r\n                                &nbsp;</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj44 = __BuildControllb6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj44);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                            "));
		TextBox obj45 = __BuildControlTextBox6();
		((IParserAccessor)panel).AddParsedSubObject((object)obj45);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj46 = __BuildControllb18();
		((IParserAccessor)panel).AddParsedSubObject((object)obj46);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                            "));
		TextBox obj47 = __BuildControlTextBox18();
		((IParserAccessor)panel).AddParsedSubObject((object)obj47);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj48 = __BuildControllb30();
		((IParserAccessor)panel).AddParsedSubObject((object)obj48);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td>\r\n                            <td width=\"15%\">\r\n                            "));
		TextBox obj49 = __BuildControlTextBox30();
		((IParserAccessor)panel).AddParsedSubObject((object)obj49);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td></tr>\r\n                        <tr>\r\n                            <td class=\"style1\">&nbsp;</td><td width=\"10%\">&nbsp;</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj50 = __BuildControllb7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj50);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj51 = __BuildControlTextBox7();
		((IParserAccessor)panel).AddParsedSubObject((object)obj51);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj52 = __BuildControllb19();
		((IParserAccessor)panel).AddParsedSubObject((object)obj52);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj53 = __BuildControlTextBox19();
		((IParserAccessor)panel).AddParsedSubObject((object)obj53);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj54 = __BuildControllb31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj54);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj55 = __BuildControlTextBox31();
		((IParserAccessor)panel).AddParsedSubObject((object)obj55);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td></tr><tr>\r\n                            <td\r\n                                    class=\"style1\">&nbsp;</td><td width=\"10%\">&nbsp;</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj56 = __BuildControllb8();
		((IParserAccessor)panel).AddParsedSubObject((object)obj56);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">"));
		TextBox obj57 = __BuildControlTextBox8();
		((IParserAccessor)panel).AddParsedSubObject((object)obj57);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj58 = __BuildControllb20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj58);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj59 = __BuildControlTextBox20();
		((IParserAccessor)panel).AddParsedSubObject((object)obj59);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">&nbsp;</td><td width=\"15%\"></td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">&nbsp;</td><td width=\"10%\">&nbsp;</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj60 = __BuildControllb9();
		((IParserAccessor)panel).AddParsedSubObject((object)obj60);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj61 = __BuildControlTextBox9();
		((IParserAccessor)panel).AddParsedSubObject((object)obj61);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj62 = __BuildControllb21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj62);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj63 = __BuildControlTextBox21();
		((IParserAccessor)panel).AddParsedSubObject((object)obj63);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">&nbsp;</td><td width=\"15%\"></td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\">&nbsp;</td><td width=\"10%\">&nbsp;</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj64 = __BuildControllb10();
		((IParserAccessor)panel).AddParsedSubObject((object)obj64);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj65 = __BuildControlTextBox10();
		((IParserAccessor)panel).AddParsedSubObject((object)obj65);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj66 = __BuildControllb22();
		((IParserAccessor)panel).AddParsedSubObject((object)obj66);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj67 = __BuildControlTextBox22();
		((IParserAccessor)panel).AddParsedSubObject((object)obj67);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">&nbsp;</td><td width=\"15%\"></td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\"></td>\r\n                            <td width=\"10%\"></td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj68 = __BuildControllb11();
		((IParserAccessor)panel).AddParsedSubObject((object)obj68);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj69 = __BuildControlTextBox11();
		((IParserAccessor)panel).AddParsedSubObject((object)obj69);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj70 = __BuildControllb23();
		((IParserAccessor)panel).AddParsedSubObject((object)obj70);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj71 = __BuildControlTextBox23();
		((IParserAccessor)panel).AddParsedSubObject((object)obj71);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">&nbsp;</td><td width=\"15%\"></td>\r\n                        </tr>\r\n                        <tr><td class=\"style1\"></td><td width=\"10%\"></td>\r\n                            <td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj72 = __BuildControllb12();
		((IParserAccessor)panel).AddParsedSubObject((object)obj72);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj73 = __BuildControlTextBox12();
		((IParserAccessor)panel).AddParsedSubObject((object)obj73);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">\r\n                            "));
		Label obj74 = __BuildControllb24();
		((IParserAccessor)panel).AddParsedSubObject((object)obj74);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"15%\">\r\n                            "));
		TextBox obj75 = __BuildControlTextBox24();
		((IParserAccessor)panel).AddParsedSubObject((object)obj75);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("</td><td width=\"10%\" align=\"center\">&nbsp;</td><td width=\"15%\"></td>\r\n\r\n                        </tr>\r\n                        <tr>\r\n                            <td class=\"style1\"></td>\r\n                            <td width=\"10%\">\r\n\r\n                                <input type=\"button\" id=\"fi-save-btn\" class=\"langSave\"/>\r\n                            </td>\r\n                            <td colspan=\"6\"></td>\r\n\r\n                        </tr>\r\n                    </table>\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwFinfo()
	{
		View view = (vwFinfo = new View());
		view.ID = "vwFinfo";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlpFinfo();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFtypeV4()
	{
		LinkButton linkButton = (lbtFtypeV4 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFtypeV4";
		linkButton.CommandArgument = "vwFtype";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataType";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFitemV4()
	{
		LinkButton linkButton = (lbtFitemV4 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFitemV4";
		linkButton.CommandArgument = "vwFitem";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataItem";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblHierarchyV4()
	{
		Label label = (lblHierarchyV4 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblHierarchyV4";
		label.CssClass = "TabItemActive langFactoryDataHierarchy";
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControllbtFinfoV4()
	{
		LinkButton linkButton = (lbtFinfoV4 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "lbtFinfoV4";
		linkButton.CommandArgument = "vwFinfo";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CssClass = "TabItemInactive langFactoryDataContent";
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpanelHier1()
	{
		Panel panel = (panelHier1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "panelHier1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj = __BuildControllbtFtypeV4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj2 = __BuildControllbtFitemV4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj3 = __BuildControllblHierarchyV4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		LinkButton obj4 = __BuildControllbtFinfoV4();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlpanelHier2()
	{
		Panel panel = (panelHier2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "panelHier2";
		panel.CssClass = "ContentPanel";
		panel.Width = new Unit(90.0, UnitType.Percentage);
		panel.BorderWidth = new Unit(1.0, UnitType.Pixel);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <div id=\"fs-hier-outter-div\" style=\"height: 800px;\">\r\n                        <iframe src=\"FactoryHierarchy.aspx\" border=\"0\" id=\"iframe\" style=\"height: 100%; background-color: #f8fcfe;border: 0px;\"></iframe>\r\n                    </div>\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlvwHierarchy()
	{
		View view = (vwHierarchy = new View());
		view.ID = "vwHierarchy";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlpanelHier1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlpanelHier2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlmvMain()
	{
		MultiView multiView = (mvMain = new MultiView());
		multiView.TemplateControl = this;
		multiView.ID = "mvMain";
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj = __BuildControlvwFtype();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj2 = __BuildControlvwFitem();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj2);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj3 = __BuildControlvwFinfo();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj3);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj4 = __BuildControlvwHierarchy();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj4);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control4(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		MultiView obj = __BuildControlmvMain();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n        "));
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control56()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control57()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control58()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control59()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control60()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control61()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control62()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control63()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control64()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control65()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control66()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control67()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control68()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control69()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control70()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control71()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control72()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control73()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control74()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control75()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control76()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control77()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control78()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control79()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control80()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control81()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control82()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control83()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control84()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control85()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control86()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control87()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control88()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control89()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control90()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control91()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control92()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control93()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control94()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control95()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control96()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control97()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control98()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control99()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control100()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control101()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control102()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control103()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control104()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control105()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control106()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control107()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control108()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control109()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control110()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control111()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control112()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control113()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control114()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control115()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control116()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control117()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control118()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control119()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control120()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control121()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control122()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control123()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control124()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control125()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control126()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control127()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control128()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control129()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control130()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control131()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control132()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control133()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control134()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control135()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control136()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control137()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control138()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control139()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control140()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control141()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control142()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control143()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control144()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control145()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control146()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control147()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control148()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control149()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control150()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control151()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control152()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control153()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control154()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control155()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control156()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control157()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control158()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control159()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control160()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control161()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control162()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control163()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control164()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control165()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control166()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control167()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control168()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control169()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control170()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control171()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control172()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control173()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control174()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control175()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control176()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control177()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control178()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control179()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control180()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control181()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control55(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control56();
		__ctrl.Add(item);
		AsyncPostBackTrigger item2 = __BuildControl__control57();
		__ctrl.Add(item2);
		AsyncPostBackTrigger item3 = __BuildControl__control58();
		__ctrl.Add(item3);
		AsyncPostBackTrigger item4 = __BuildControl__control59();
		__ctrl.Add(item4);
		AsyncPostBackTrigger item5 = __BuildControl__control60();
		__ctrl.Add(item5);
		AsyncPostBackTrigger item6 = __BuildControl__control61();
		__ctrl.Add(item6);
		AsyncPostBackTrigger item7 = __BuildControl__control62();
		__ctrl.Add(item7);
		AsyncPostBackTrigger item8 = __BuildControl__control63();
		__ctrl.Add(item8);
		AsyncPostBackTrigger item9 = __BuildControl__control64();
		__ctrl.Add(item9);
		AsyncPostBackTrigger item10 = __BuildControl__control65();
		__ctrl.Add(item10);
		AsyncPostBackTrigger item11 = __BuildControl__control66();
		__ctrl.Add(item11);
		AsyncPostBackTrigger item12 = __BuildControl__control67();
		__ctrl.Add(item12);
		AsyncPostBackTrigger item13 = __BuildControl__control68();
		__ctrl.Add(item13);
		AsyncPostBackTrigger item14 = __BuildControl__control69();
		__ctrl.Add(item14);
		AsyncPostBackTrigger item15 = __BuildControl__control70();
		__ctrl.Add(item15);
		AsyncPostBackTrigger item16 = __BuildControl__control71();
		__ctrl.Add(item16);
		AsyncPostBackTrigger item17 = __BuildControl__control72();
		__ctrl.Add(item17);
		AsyncPostBackTrigger item18 = __BuildControl__control73();
		__ctrl.Add(item18);
		AsyncPostBackTrigger item19 = __BuildControl__control74();
		__ctrl.Add(item19);
		AsyncPostBackTrigger item20 = __BuildControl__control75();
		__ctrl.Add(item20);
		AsyncPostBackTrigger item21 = __BuildControl__control76();
		__ctrl.Add(item21);
		AsyncPostBackTrigger item22 = __BuildControl__control77();
		__ctrl.Add(item22);
		AsyncPostBackTrigger item23 = __BuildControl__control78();
		__ctrl.Add(item23);
		AsyncPostBackTrigger item24 = __BuildControl__control79();
		__ctrl.Add(item24);
		AsyncPostBackTrigger item25 = __BuildControl__control80();
		__ctrl.Add(item25);
		AsyncPostBackTrigger item26 = __BuildControl__control81();
		__ctrl.Add(item26);
		AsyncPostBackTrigger item27 = __BuildControl__control82();
		__ctrl.Add(item27);
		AsyncPostBackTrigger item28 = __BuildControl__control83();
		__ctrl.Add(item28);
		AsyncPostBackTrigger item29 = __BuildControl__control84();
		__ctrl.Add(item29);
		AsyncPostBackTrigger item30 = __BuildControl__control85();
		__ctrl.Add(item30);
		AsyncPostBackTrigger item31 = __BuildControl__control86();
		__ctrl.Add(item31);
		AsyncPostBackTrigger item32 = __BuildControl__control87();
		__ctrl.Add(item32);
		AsyncPostBackTrigger item33 = __BuildControl__control88();
		__ctrl.Add(item33);
		AsyncPostBackTrigger item34 = __BuildControl__control89();
		__ctrl.Add(item34);
		AsyncPostBackTrigger item35 = __BuildControl__control90();
		__ctrl.Add(item35);
		AsyncPostBackTrigger item36 = __BuildControl__control91();
		__ctrl.Add(item36);
		AsyncPostBackTrigger item37 = __BuildControl__control92();
		__ctrl.Add(item37);
		AsyncPostBackTrigger item38 = __BuildControl__control93();
		__ctrl.Add(item38);
		AsyncPostBackTrigger item39 = __BuildControl__control94();
		__ctrl.Add(item39);
		AsyncPostBackTrigger item40 = __BuildControl__control95();
		__ctrl.Add(item40);
		AsyncPostBackTrigger item41 = __BuildControl__control96();
		__ctrl.Add(item41);
		AsyncPostBackTrigger item42 = __BuildControl__control97();
		__ctrl.Add(item42);
		AsyncPostBackTrigger item43 = __BuildControl__control98();
		__ctrl.Add(item43);
		AsyncPostBackTrigger item44 = __BuildControl__control99();
		__ctrl.Add(item44);
		AsyncPostBackTrigger item45 = __BuildControl__control100();
		__ctrl.Add(item45);
		AsyncPostBackTrigger item46 = __BuildControl__control101();
		__ctrl.Add(item46);
		AsyncPostBackTrigger item47 = __BuildControl__control102();
		__ctrl.Add(item47);
		AsyncPostBackTrigger item48 = __BuildControl__control103();
		__ctrl.Add(item48);
		AsyncPostBackTrigger item49 = __BuildControl__control104();
		__ctrl.Add(item49);
		AsyncPostBackTrigger item50 = __BuildControl__control105();
		__ctrl.Add(item50);
		AsyncPostBackTrigger item51 = __BuildControl__control106();
		__ctrl.Add(item51);
		AsyncPostBackTrigger item52 = __BuildControl__control107();
		__ctrl.Add(item52);
		AsyncPostBackTrigger item53 = __BuildControl__control108();
		__ctrl.Add(item53);
		AsyncPostBackTrigger item54 = __BuildControl__control109();
		__ctrl.Add(item54);
		AsyncPostBackTrigger item55 = __BuildControl__control110();
		__ctrl.Add(item55);
		AsyncPostBackTrigger item56 = __BuildControl__control111();
		__ctrl.Add(item56);
		AsyncPostBackTrigger item57 = __BuildControl__control112();
		__ctrl.Add(item57);
		AsyncPostBackTrigger item58 = __BuildControl__control113();
		__ctrl.Add(item58);
		AsyncPostBackTrigger item59 = __BuildControl__control114();
		__ctrl.Add(item59);
		AsyncPostBackTrigger item60 = __BuildControl__control115();
		__ctrl.Add(item60);
		AsyncPostBackTrigger item61 = __BuildControl__control116();
		__ctrl.Add(item61);
		AsyncPostBackTrigger item62 = __BuildControl__control117();
		__ctrl.Add(item62);
		AsyncPostBackTrigger item63 = __BuildControl__control118();
		__ctrl.Add(item63);
		AsyncPostBackTrigger item64 = __BuildControl__control119();
		__ctrl.Add(item64);
		AsyncPostBackTrigger item65 = __BuildControl__control120();
		__ctrl.Add(item65);
		AsyncPostBackTrigger item66 = __BuildControl__control121();
		__ctrl.Add(item66);
		AsyncPostBackTrigger item67 = __BuildControl__control122();
		__ctrl.Add(item67);
		AsyncPostBackTrigger item68 = __BuildControl__control123();
		__ctrl.Add(item68);
		AsyncPostBackTrigger item69 = __BuildControl__control124();
		__ctrl.Add(item69);
		AsyncPostBackTrigger item70 = __BuildControl__control125();
		__ctrl.Add(item70);
		AsyncPostBackTrigger item71 = __BuildControl__control126();
		__ctrl.Add(item71);
		AsyncPostBackTrigger item72 = __BuildControl__control127();
		__ctrl.Add(item72);
		AsyncPostBackTrigger item73 = __BuildControl__control128();
		__ctrl.Add(item73);
		AsyncPostBackTrigger item74 = __BuildControl__control129();
		__ctrl.Add(item74);
		AsyncPostBackTrigger item75 = __BuildControl__control130();
		__ctrl.Add(item75);
		AsyncPostBackTrigger item76 = __BuildControl__control131();
		__ctrl.Add(item76);
		AsyncPostBackTrigger item77 = __BuildControl__control132();
		__ctrl.Add(item77);
		AsyncPostBackTrigger item78 = __BuildControl__control133();
		__ctrl.Add(item78);
		AsyncPostBackTrigger item79 = __BuildControl__control134();
		__ctrl.Add(item79);
		AsyncPostBackTrigger item80 = __BuildControl__control135();
		__ctrl.Add(item80);
		AsyncPostBackTrigger item81 = __BuildControl__control136();
		__ctrl.Add(item81);
		AsyncPostBackTrigger item82 = __BuildControl__control137();
		__ctrl.Add(item82);
		AsyncPostBackTrigger item83 = __BuildControl__control138();
		__ctrl.Add(item83);
		AsyncPostBackTrigger item84 = __BuildControl__control139();
		__ctrl.Add(item84);
		AsyncPostBackTrigger item85 = __BuildControl__control140();
		__ctrl.Add(item85);
		AsyncPostBackTrigger item86 = __BuildControl__control141();
		__ctrl.Add(item86);
		AsyncPostBackTrigger item87 = __BuildControl__control142();
		__ctrl.Add(item87);
		AsyncPostBackTrigger item88 = __BuildControl__control143();
		__ctrl.Add(item88);
		AsyncPostBackTrigger item89 = __BuildControl__control144();
		__ctrl.Add(item89);
		AsyncPostBackTrigger item90 = __BuildControl__control145();
		__ctrl.Add(item90);
		AsyncPostBackTrigger item91 = __BuildControl__control146();
		__ctrl.Add(item91);
		AsyncPostBackTrigger item92 = __BuildControl__control147();
		__ctrl.Add(item92);
		AsyncPostBackTrigger item93 = __BuildControl__control148();
		__ctrl.Add(item93);
		AsyncPostBackTrigger item94 = __BuildControl__control149();
		__ctrl.Add(item94);
		AsyncPostBackTrigger item95 = __BuildControl__control150();
		__ctrl.Add(item95);
		AsyncPostBackTrigger item96 = __BuildControl__control151();
		__ctrl.Add(item96);
		AsyncPostBackTrigger item97 = __BuildControl__control152();
		__ctrl.Add(item97);
		AsyncPostBackTrigger item98 = __BuildControl__control153();
		__ctrl.Add(item98);
		AsyncPostBackTrigger item99 = __BuildControl__control154();
		__ctrl.Add(item99);
		AsyncPostBackTrigger item100 = __BuildControl__control155();
		__ctrl.Add(item100);
		AsyncPostBackTrigger item101 = __BuildControl__control156();
		__ctrl.Add(item101);
		AsyncPostBackTrigger item102 = __BuildControl__control157();
		__ctrl.Add(item102);
		AsyncPostBackTrigger item103 = __BuildControl__control158();
		__ctrl.Add(item103);
		AsyncPostBackTrigger item104 = __BuildControl__control159();
		__ctrl.Add(item104);
		AsyncPostBackTrigger item105 = __BuildControl__control160();
		__ctrl.Add(item105);
		AsyncPostBackTrigger item106 = __BuildControl__control161();
		__ctrl.Add(item106);
		AsyncPostBackTrigger item107 = __BuildControl__control162();
		__ctrl.Add(item107);
		AsyncPostBackTrigger item108 = __BuildControl__control163();
		__ctrl.Add(item108);
		AsyncPostBackTrigger item109 = __BuildControl__control164();
		__ctrl.Add(item109);
		AsyncPostBackTrigger item110 = __BuildControl__control165();
		__ctrl.Add(item110);
		AsyncPostBackTrigger item111 = __BuildControl__control166();
		__ctrl.Add(item111);
		AsyncPostBackTrigger item112 = __BuildControl__control167();
		__ctrl.Add(item112);
		AsyncPostBackTrigger item113 = __BuildControl__control168();
		__ctrl.Add(item113);
		AsyncPostBackTrigger item114 = __BuildControl__control169();
		__ctrl.Add(item114);
		AsyncPostBackTrigger item115 = __BuildControl__control170();
		__ctrl.Add(item115);
		AsyncPostBackTrigger item116 = __BuildControl__control171();
		__ctrl.Add(item116);
		AsyncPostBackTrigger item117 = __BuildControl__control172();
		__ctrl.Add(item117);
		AsyncPostBackTrigger item118 = __BuildControl__control173();
		__ctrl.Add(item118);
		AsyncPostBackTrigger item119 = __BuildControl__control174();
		__ctrl.Add(item119);
		AsyncPostBackTrigger item120 = __BuildControl__control175();
		__ctrl.Add(item120);
		AsyncPostBackTrigger item121 = __BuildControl__control176();
		__ctrl.Add(item121);
		AsyncPostBackTrigger item122 = __BuildControl__control177();
		__ctrl.Add(item122);
		AsyncPostBackTrigger item123 = __BuildControl__control178();
		__ctrl.Add(item123);
		AsyncPostBackTrigger item124 = __BuildControl__control179();
		__ctrl.Add(item124);
		AsyncPostBackTrigger item125 = __BuildControl__control180();
		__ctrl.Add(item125);
		AsyncPostBackTrigger item126 = __BuildControl__control181();
		__ctrl.Add(item126);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control183()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "ddlBtypeFi",
			EventName = "SelectedIndexChanged"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control182(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control183();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control185()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnBiiAddType",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control184(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control185();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control187()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "btnbiiAdd",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control186(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control187();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control189()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control188(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control189();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control191()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV1",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control190(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control191();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control193()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control192(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control193();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control195()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFinfoV2",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control194(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control195();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control197()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFtypeV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control196(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control197();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private AsyncPostBackTrigger __BuildControl__control199()
	{
		return new AsyncPostBackTrigger
		{
			ControlID = "lbtFitemV3",
			EventName = "Click"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control198(UpdatePanelTriggerCollection __ctrl)
	{
		AsyncPostBackTrigger item = __BuildControl__control199();
		__ctrl.Add(item);
	}

	[DebuggerNonUserCode]
	private UpdatePanel __BuildControlupanAddWarn()
	{
		UpdatePanel updatePanel = (upanAddWarn = new UpdatePanel());
		updatePanel.ContentTemplate = new CompiledTemplateBuilder(__BuildControl__control4);
		updatePanel.ID = "upanAddWarn";
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		__BuildControl__control55(updatePanel.Triggers);
		__BuildControl__control182(updatePanel.Triggers);
		__BuildControl__control184(updatePanel.Triggers);
		__BuildControl__control186(updatePanel.Triggers);
		__BuildControl__control188(updatePanel.Triggers);
		__BuildControl__control190(updatePanel.Triggers);
		__BuildControl__control192(updatePanel.Triggers);
		__BuildControl__control194(updatePanel.Triggers);
		__BuildControl__control196(updatePanel.Triggers);
		__BuildControl__control198(updatePanel.Triggers);
		return updatePanel;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		ScriptManager obj2 = __BuildControlscrMgr();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		System.Web.UI.WebControls.Image obj3 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControllblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		UpdatePanel obj5 = __BuildControlupanAddWarn();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		htmlForm.SetRenderMethodDelegate(__Renderform1);
		return htmlForm;
	}

	private void __Renderform1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n        ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n        ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n    ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n    <div class=\"maincontainer\">\r\n        ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("&nbsp;\r\n        ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n        ");
		parameterContainer.Controls[4].RenderControl(__w);
		__w.Write("\r\n    </div>\r\n    ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(ftyinfosetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional //EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControlHead1();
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
		return 673949817;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
