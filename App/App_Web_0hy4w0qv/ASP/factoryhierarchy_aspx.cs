using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class factoryhierarchy_aspx : FactoryHierarchy, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public factoryhierarchy_aspx()
	{
		base.AppRelativeVirtualPath = "~/FactoryHierarchy.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/FactoryHierarchy.aspx", "~/FactoryHierarchy.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control4()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlLink obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/factoryhier" }));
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n         "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(factoryhierarchy_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n    <div id=\"fs-hierarchy-container\">\r\n        <table id=\"treetable\" class=\"tb-border\">\r\n            <thead></thead>\r\n            <tfoot>\r\n                <tr>\r\n                    <td colspan=\"7\"><div id=\"emstfoot\"></div></td>\r\n                </tr>\r\n            </tfoot>\r\n            <tbody>\r\n            </tbody>\r\n        </table>\r\n\r\n        <div class=\"fs-dialog-container\" id=\"fs-tree-edit-dlg\">\r\n            <table>\r\n                <tr>\r\n                    <td><span class=\"langHierName\">名稱</span>：</td>\r\n                    <td colspan=\"3\"><span id=\"node-name-in-dlg\">name</span></td>\r\n                </tr>\r\n                <tr>\r\n                    <td></td><td><span class=\"langTypeAssignFrom\">type assign</span></td><td></td><td><span class=\"langTypeAssignTo\">Selected item</span></td>\r\n                </tr>\r\n                <tr>\r\n                    <td><span class=\"langTypeAssign\">type assign</span>：</td>\r\n                    <td><select multiple id=\"fs-type-assign-left\" class=\"combobox\"></select></td>\r\n                    <td>\r\n                        <input type=\"button\" id=\"btn-to\" value=\">\" class=\"btn btn-xs btn-default\">\r\n                        <br/>\r\n                        <input type=\"button\" id=\"btn-return\" value=\"<\" class=\"btn btn-xs btn-default\">\r\n                    </td>\r\n                    <td><select multiple id=\"fs-type-assign-right\" class=\"combobox\"></select></td>\r\n                </tr>\r\n\r\n            </table>\r\n        </div>\r\n\r\n    </div>\r\n    ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n    ");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/factoryhier" }));
		__w.Write("\r\n</body>\r\n</html>\r\n");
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
		return 1452351368;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
