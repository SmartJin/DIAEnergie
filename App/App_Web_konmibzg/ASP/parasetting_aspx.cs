using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class parasetting_aspx : ParaSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public parasetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/ParaSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ParaSetting.aspx", "~/ParaSetting.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/syssetting" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/paraset" }));
		__w.Write("\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            var vObj = GetPriv(location.pathname);\r\n            var vPrivObj = $.parseJSON(vObj.responseText);\r\n            if (vPrivObj.lev_id == 1) { //允許\r\n                if (document.getElementById('btnWeather') != null)\r\n                    document.getElementById('btnWeather').style.display = '';\r\n            } else if (vPrivObj.lev_id == 2) {  //檢視\r\n                if (document.getElementById('btnWeather') != null)\r\n                    document.getElementById('btnWeather').style.display = 'none';\r\n            } else { //不允許\r\n                location.replace('Mainpage.aspx');\r\n            }\r\n        });\r\n    </script>\r\n");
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
	private Label __BuildControllblCorres()
	{
		Label label = (lblCorres = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCorres";
		label.CssClass = "TabItemActive langLblCorres";
		label.Visible = false;
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControlLinkButton1()
	{
		LinkButton linkButton = (LinkButton1 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "LinkButton1";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View2";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "TabContainer";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n             "));
		Label obj = __BuildControllblCorres();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		LinkButton obj2 = __BuildControlLinkButton1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private FileUpload __BuildControlupdMap()
	{
		FileUpload fileUpload = (updMap = new FileUpload());
		fileUpload.ApplyStyleSheetSkin(this);
		fileUpload.ID = "updMap";
		return fileUpload;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnMap()
	{
		Button button = (btnMap = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnMap";
		button.CssClass = "langBtnUpload";
		button.Click += base.btnMap_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCons()
	{
		Label label = (lblCons = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCons";
		label.CssClass = "langLblLimit";
		return label;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator1()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator1 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator1";
		regularExpressionValidator.ControlToValidate = "updMap";
		regularExpressionValidator.ErrorMessage = "副檔名有誤";
		regularExpressionValidator.CssClass = "langREV";
		regularExpressionValidator.ValidationExpression = "^([a-zA-Z].*|[1-9].*)\\.(csv|CSV)$";
		regularExpressionValidator.Font.Names = new string[1] { "微軟正黑體" };
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel2()
	{
		Panel panel = (Panel2 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel2";
		panel.CssClass = "ContentPanel";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                <table>\r\n                    <tr>\r\n                        <td>\r\n                            &nbsp;\r\n                            "));
		FileUpload obj = __BuildControlupdMap();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                            "));
		Button obj2 = __BuildControlbtnMap();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                    </tr>\r\n                    <tr>\r\n                        <td>\r\n                            "));
		Label obj3 = __BuildControllblCons();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            &nbsp;\r\n                            "));
		RegularExpressionValidator obj4 = __BuildControlRegularExpressionValidator1();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                    </tr>\r\n                    <tr>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                    </tr>\r\n                </table>\r\n            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView1()
	{
		View view = (View1 = new View());
		view.ID = "View1";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		Panel obj2 = __BuildControlPanel2();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return view;
	}

	[DebuggerNonUserCode]
	private LinkButton __BuildControlLinkButton2()
	{
		LinkButton linkButton = (LinkButton2 = new LinkButton());
		linkButton.ApplyStyleSheetSkin(this);
		linkButton.ID = "LinkButton2";
		linkButton.CssClass = "TabItemInactive";
		linkButton.CommandName = "SwitchViewByID";
		linkButton.CommandArgument = "View1";
		linkButton.Font.Names = new string[1] { "微軟正黑體" };
		linkButton.Visible = false;
		return linkButton;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblUpload()
	{
		Label label = (lblUpload = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblUpload";
		label.CssClass = "TabItemActive langLblUpload";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel3()
	{
		Panel panel = (Panel3 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel3";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		LinkButton obj = __BuildControlLinkButton2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Label obj2 = __BuildControllblUpload();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private FileUpload __BuildControlupdWeather()
	{
		FileUpload fileUpload = (updWeather = new FileUpload());
		fileUpload.ApplyStyleSheetSkin(this);
		fileUpload.ID = "updWeather";
		return fileUpload;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnWeather()
	{
		Button button = (btnWeather = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnWeather";
		button.CssClass = "langBtnUpload";
		button.Click += base.btnWeather_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblLimit()
	{
		Label label = (lblLimit = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblLimit";
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.CssClass = "langLblLimit";
		return label;
	}

	[DebuggerNonUserCode]
	private RegularExpressionValidator __BuildControlRegularExpressionValidator2()
	{
		RegularExpressionValidator regularExpressionValidator = (RegularExpressionValidator2 = new RegularExpressionValidator());
		regularExpressionValidator.ApplyStyleSheetSkin(this);
		regularExpressionValidator.ID = "RegularExpressionValidator2";
		regularExpressionValidator.ControlToValidate = "updWeather";
		regularExpressionValidator.CssClass = "langREV";
		regularExpressionValidator.ValidationExpression = "^([a-zA-Z].*|[1-9].*)\\.(csv|CSV)$";
		regularExpressionValidator.Font.Names = new string[1] { "微軟正黑體" };
		return regularExpressionValidator;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel4()
	{
		Panel panel = (Panel4 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel4";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                <table style=\"width: 100%;\">\r\n                    <tr>\r\n                        <td>\r\n                            &nbsp;\r\n                            "));
		FileUpload obj = __BuildControlupdWeather();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                            "));
		Button obj2 = __BuildControlbtnWeather();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n\r\n                        </td>\r\n                    </tr>\r\n                    <tr>\r\n                        <td>\r\n                            "));
		Label obj3 = __BuildControllblLimit();
		((IParserAccessor)panel).AddParsedSubObject((object)obj3);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                            &nbsp;\r\n                            "));
		RegularExpressionValidator obj4 = __BuildControlRegularExpressionValidator2();
		((IParserAccessor)panel).AddParsedSubObject((object)obj4);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                    </tr>\r\n                    <tr>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                        <td>\r\n                            &nbsp;\r\n                        </td>\r\n                    </tr>\r\n                </table>\r\n            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView2()
	{
		View view = (View2 = new View());
		view.ID = "View2";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		Panel obj = __BuildControlPanel3();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		Panel obj2 = __BuildControlPanel4();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlMultiview1()
	{
		MultiView multiView = (Multiview1 = new MultiView());
		multiView.ID = "Multiview1";
		multiView.ActiveViewIndex = 1;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		View obj = __BuildControlView1();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		View obj2 = __BuildControlView2();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj2);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return multiView;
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
		htmlForm.Enctype = "multipart/form-data";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		HtmlInputHidden obj = __BuildControlpl();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		System.Web.UI.WebControls.Image obj2 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n        "));
		Label obj3 = __BuildControllblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		MultiView obj4 = __BuildControlMultiview1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n         "));
		HiddenField obj5 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(parasetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<body>\r\n<div class=\"maincontainer\">\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</div>\r\n</body>\r\n</html>\r\n"));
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
		return 1975186416;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
