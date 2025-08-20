using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class initialsetting_aspx : InitialSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public initialsetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/InitialSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/InitialSetting.aspx", "~/InitialSetting.aspx.cs" });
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
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/initialset" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/initialset" }));
	}

	[DebuggerNonUserCode]
	private Label __BuildControl__control4()
	{
		Label label = new Label();
		label.ApplyStyleSheetSkin(this);
		label.CssClass = "langLblTitle";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblCountry()
	{
		Label label = (lblCountry = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblCountry";
		label.CssClass = "langLblCountry";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlNation()
	{
		DropDownList dropDownList = (ddlNation = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlNation";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Image __BuildControlimgcountry0()
	{
		Image image = (imgcountry0 = new Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "imgcountry0";
		image.ImageUrl = "~/img/icon20_signcheck.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Image __BuildControlimgcountry1()
	{
		Image image = (imgcountry1 = new Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "imgcountry1";
		image.ImageUrl = "~/img/icon20_signerror.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTimeZone()
	{
		Label label = (lblTimeZone = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTimeZone";
		label.CssClass = "langLblTimeZone";
		return label;
	}

	[DebuggerNonUserCode]
	private DropDownList __BuildControlddlTimeZone()
	{
		DropDownList dropDownList = (ddlTimeZone = new DropDownList());
		dropDownList.ApplyStyleSheetSkin(this);
		dropDownList.ID = "ddlTimeZone";
		dropDownList.DataTextField = "cbText";
		dropDownList.DataValueField = "cbValue";
		return dropDownList;
	}

	[DebuggerNonUserCode]
	private Image __BuildControlimgtimezone0()
	{
		Image image = (imgtimezone0 = new Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "imgtimezone0";
		image.ImageUrl = "~/img/icon20_signcheck.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Image __BuildControlimgtimezone1()
	{
		Image image = (imgtimezone1 = new Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "imgtimezone1";
		image.ImageUrl = "~/img/icon20_signerror.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlbtnSet()
	{
		Button button = (btnSet = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "btnSet";
		button.CssClass = "ui-button langBtnSet";
		button.Click += base.btnSet_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidSelect()
	{
		HiddenField hiddenField = (hidSelect = new HiddenField());
		hiddenField.ID = "hidSelect";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidSelNation()
	{
		HiddenField hiddenField = (hidSelNation = new HiddenField());
		hiddenField.ID = "hidSelNation";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidErrSet()
	{
		HiddenField hiddenField = (hidErrSet = new HiddenField());
		hiddenField.ID = "hidErrSet";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlhidErrNation()
	{
		HiddenField hiddenField = (hidErrNation = new HiddenField());
		hiddenField.ID = "hidErrNation";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		Label obj = __BuildControl__control4();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		Label obj2 = __BuildControllblCountry();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		DropDownList obj3 = __BuildControlddlNation();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		Image obj4 = __BuildControlimgcountry0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		Image obj5 = __BuildControlimgcountry1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		Label obj6 = __BuildControllblTimeZone();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj6);
		DropDownList obj7 = __BuildControlddlTimeZone();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj7);
		Image obj8 = __BuildControlimgtimezone0();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj8);
		Image obj9 = __BuildControlimgtimezone1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj9);
		Button obj10 = __BuildControlbtnSet();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj10);
		HiddenField obj11 = __BuildControlhidSelect();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj11);
		HiddenField obj12 = __BuildControlhidSelNation();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj12);
		HiddenField obj13 = __BuildControlhidErrSet();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj13);
		HiddenField obj14 = __BuildControlhidErrNation();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj14);
		htmlForm.SetRenderMethodDelegate(__Renderform1);
		return htmlForm;
	}

	private void __Renderform1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n     ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n    <div id=\"myForm\" class=\"ui-dialog\">\r\n        <div class=\"ui-dialog-titlebar\">\r\n            ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n        </div>\r\n        <table class=\"tblLayout\">\r\n            <tr>\r\n                <td class=\"style1\">\r\n                    ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n                </td>\r\n                <td class=\"style1\">\r\n                    ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("&nbsp;\r\n                    ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n                    ");
		parameterContainer.Controls[4].RenderControl(__w);
		__w.Write("\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td class=\"style1\">\r\n                    ");
		parameterContainer.Controls[5].RenderControl(__w);
		__w.Write("\r\n                </td>\r\n                <td>\r\n                    ");
		parameterContainer.Controls[6].RenderControl(__w);
		__w.Write("\r\n                    ");
		parameterContainer.Controls[7].RenderControl(__w);
		__w.Write("\r\n                    ");
		parameterContainer.Controls[8].RenderControl(__w);
		__w.Write("\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td class=\"style1\">&nbsp;</td>\r\n                <td>\r\n                    ");
		parameterContainer.Controls[9].RenderControl(__w);
		__w.Write("\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </div>\r\n    ");
		parameterContainer.Controls[10].RenderControl(__w);
		__w.Write("\r\n    ");
		parameterContainer.Controls[11].RenderControl(__w);
		__w.Write("\r\n    ");
		parameterContainer.Controls[12].RenderControl(__w);
		__w.Write("\r\n    ");
		parameterContainer.Controls[13].RenderControl(__w);
		__w.Write("\r\n");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(initialsetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n"));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<script type=\"text/javascript\">\r\n    $(function () {\r\n        /* Add special handling here because of time difference (server handling first) */\r\n        $('#ddlNation option:eq(0)').text( $(\"#hidSelect\").val() );\r\n    });\r\n</script>\r\n</body>\r\n</html>\r\n\r\n"));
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
		return -945570173;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
