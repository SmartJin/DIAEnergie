using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class energysetting_aspx : EnergySetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public energysetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/EnergySetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/EnergySetting.aspx", "~/EnergySetting.aspx.cs" });
			__initialized = true;
		}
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
	private HtmlTitle __BuildControl__control4()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlMeta obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/syssetting" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/syssetting" }));
		__w.Write("\r\n\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            var vObj = GetPriv(location.pathname);\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                $('#imgAdd').show();\r\n                $('#imgEdit').show();\r\n                $('.btn-edit').show();\r\n                $('.btn-delete').show();\r\n\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n                $('#imgAdd').hide();\r\n                $('#imgEdit').hide();\r\n                $('.btn-edit').hide();\r\n                $('.btn-delete').hide();\r\n\r\n            } else { //不允許\r\n                location.replace('Mainpage.aspx');\r\n            }\r\n        });\r\n    </script>\r\n\r\n");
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
	private Label __BuildControllangLblTitle()
	{
		Label label = (langLblTitle = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblTitle";
		label.Font.Bold = true;
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Font.Size = FontUnit.Large;
		label.ForeColor = Color.FromArgb(51, 102, 153);
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblEgy()
	{
		Label label = (langLblEgy = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblEgy";
		label.CssClass = "TabItemActive";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel2()
	{
		Panel panel = (Panel2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel2";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj = __BuildControllangLblEgy();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblSegmentType()
	{
		Label label = (langLblSegmentType = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblSegmentType";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control6()
	{
		return new ListItem
		{
			Value = "P",
			Text = "峰值"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control7()
	{
		return new ListItem
		{
			Value = "V",
			Text = "谷值"
		};
	}

	[DebuggerNonUserCode]
	private ListItem __BuildControl__control8()
	{
		return new ListItem
		{
			Value = "N",
			Text = "平值"
		};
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
	private DropDownList __BuildControlddlEType()
	{
		DropDownList dropDownList = (ddlEType = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlEType";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		__BuildControl__control5(dropDownList.Items);
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblStartTime()
	{
		Label label = (langLblStartTime = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblStartTime";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTSTIME()
	{
		DropDownList dropDownList = (ddlTSTIME = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTSTIME";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel1()
	{
		Label label = (Label1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label1";
		label.Text = "：";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTSMIN()
	{
		DropDownList dropDownList = (ddlTSMIN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTSMIN";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllangLblEndTime()
	{
		Label label = (langLblEndTime = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "langLblEndTime";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTETIME()
	{
		DropDownList dropDownList = (ddlTETIME = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTETIME";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLabel2()
	{
		Label label = (Label2 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "Label2";
		label.Text = "：";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTEMIN()
	{
		DropDownList dropDownList = (ddlTEMIN = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTEMIN";
		dropDownList.Font.Names = new string[1] { "微軟正黑體" };
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private ImageButton __BuildControlimgAdd()
	{
		ImageButton imageButton = (imgAdd = new ImageButton());
		imageButton.ApplyStyleSheetSkin(this);
		imageButton.ID = "imgAdd";
		imageButton.ImageUrl = "~/img/save.png";
		imageButton.Width = new Unit(20.0, UnitType.Pixel);
		imageButton.Click += base.btnSet_Click;
		return imageButton;
	}

	[DebuggerNonUserCode]
	private ImageButton __BuildControlimgEdit()
	{
		ImageButton imageButton = (imgEdit = new ImageButton());
		imageButton.ApplyStyleSheetSkin(this);
		imageButton.ID = "imgEdit";
		imageButton.ImageUrl = "~/img/save.png";
		imageButton.Width = new Unit(20.0, UnitType.Pixel);
		imageButton.Click += base.btnEdit_Click;
		return imageButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblMessage()
	{
		Label label = (lblMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblMessage";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidIndex()
	{
		HiddenField hiddenField = (hidIndex = new HiddenField());
		hiddenField.ID = "hidIndex";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control10()
	{
		return new BoundField
		{
			DataField = "EType"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control11()
	{
		return new BoundField
		{
			DataField = "ESTIME"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control12()
	{
		return new BoundField
		{
			DataField = "EETIME"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control14(Style __ctrl)
	{
		__ctrl.CssClass = "btn-delete";
	}

	[DebuggerNonUserCode]
	private CommandField __BuildControl__control13()
	{
		CommandField commandField = new CommandField();
		commandField.ShowCancelButton = false;
		commandField.ShowDeleteButton = true;
		commandField.ButtonType = ButtonType.Image;
		commandField.DeleteImageUrl = "img/dev_delete.png";
		__BuildControl__control14(commandField.ControlStyle);
		return commandField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control16(Style __ctrl)
	{
		__ctrl.CssClass = "btn-delete";
	}

	[DebuggerNonUserCode]
	private ButtonField __BuildControl__control15()
	{
		ButtonField buttonField = new ButtonField();
		buttonField.ButtonType = ButtonType.Image;
		buttonField.ImageUrl = "img/dev_edit.png";
		buttonField.CommandName = "EditRow";
		__BuildControl__control16(buttonField.ControlStyle);
		return buttonField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control17()
	{
		return new BoundField
		{
			HeaderText = "ETYPEID",
			Visible = false
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control9(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control10();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control11();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control12();
		__ctrl.Add(field3);
		CommandField field4 = __BuildControl__control13();
		__ctrl.Add(field4);
		ButtonField field5 = __BuildControl__control15();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control17();
		__ctrl.Add(field6);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control18(TableItemStyle __ctrl)
	{
		__ctrl.Font.Names = new string[1] { "微軟正黑體" };
		__ctrl.BackColor = Color.FromArgb(0, 173, 239);
		__ctrl.ForeColor = Color.White;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control19(TableItemStyle __ctrl)
	{
		__ctrl.Font.Names = new string[1] { "微軟正黑體" };
		__ctrl.BackColor = Color.White;
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView1()
	{
		GridView gridView = (GridView1 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView1";
		gridView.AutoGenerateColumns = false;
		gridView.Width = new Unit(706.0, UnitType.Pixel);
		__BuildControl__control9(gridView.Columns);
		__BuildControl__control18(gridView.HeaderStyle);
		__BuildControl__control19(gridView.RowStyle);
		gridView.RowDeleting += base.GridView1_RowDeleting;
		gridView.RowCommand += base.GridView1_RowCommand;
		return gridView;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel6()
	{
		Panel panel = (Panel6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel6";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <table style=\"width:80%;\">\r\n                        <tr>\r\n                             <td >\r\n                                 "));
		Label obj = __BuildControllangLblSegmentType();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n                             <td >\r\n                                 "));
		DropDownList obj2 = __BuildControlddlEType();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n                         </tr>\r\n\r\n                         <tr>\r\n                             <td >\r\n                                 "));
		Label obj3 = __BuildControllangLblStartTime();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n                             <td >\r\n                                  "));
		DropDownList obj4 = __BuildControlddlTSTIME();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                 "));
		Label obj5 = __BuildControlLabel1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj5);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                 "));
		DropDownList obj6 = __BuildControlddlTSMIN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj6);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n \r\n                         </tr>\r\n                        <tr>\r\n                             <td >\r\n                                "));
		Label obj7 = __BuildControllangLblEndTime();
		((IParserAccessor)panel).AddParsedSubObject((object)obj7);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n                             <td >\r\n                                 "));
		DropDownList obj8 = __BuildControlddlTETIME();
		((IParserAccessor)panel).AddParsedSubObject((object)obj8);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                 "));
		Label obj9 = __BuildControlLabel2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj9);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                 "));
		DropDownList obj10 = __BuildControlddlTEMIN();
		((IParserAccessor)panel).AddParsedSubObject((object)obj10);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                \r\n                                 "));
		ImageButton obj11 = __BuildControlimgAdd();
		((IParserAccessor)panel).AddParsedSubObject((object)obj11);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                 "));
		ImageButton obj12 = __BuildControlimgEdit();
		((IParserAccessor)panel).AddParsedSubObject((object)obj12);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n\r\n                         </tr>\r\n                        <tr>\r\n                             <td colspan=\"2\">\r\n                                 "));
		Label obj13 = __BuildControllblMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj13);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                                 "));
		HiddenField obj14 = __BuildControlhidIndex();
		((IParserAccessor)panel).AddParsedSubObject((object)obj14);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n                             \r\n                        </tr>\r\n                         <tr>\r\n                             <td  colspan=\"2\">\r\n                                 "));
		GridView obj15 = __BuildControlGridView1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj15);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                             </td>\r\n                         </tr>\r\n\r\n                    </table>\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView2()
	{
		View view = (View2 = new View());
		view.ID = "View2";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlPanel2();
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
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj = __BuildControlView2();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n\r\n\r\n        "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HtmlInputHidden obj = __BuildControlpl();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		System.Web.UI.WebControls.Image obj2 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n    "));
		Label obj3 = __BuildControllangLblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n\r\n    "));
		MultiView obj4 = __BuildControlMultiView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(energysetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"maincontainer\">\r\n\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n\r\n</body>\r\n</html>\r\n"));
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
		return 1615084662;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
