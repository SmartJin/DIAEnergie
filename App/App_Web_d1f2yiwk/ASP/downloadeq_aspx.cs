using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class downloadeq_aspx : DownloadEQ, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public downloadeq_aspx()
	{
		base.AppRelativeVirtualPath = "~/DownloadEQ.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DownloadEQ.aspx", "~/DownloadEQ.aspx.cs" });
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
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control5()
	{
		return new BoundField
		{
			DataField = "eid",
			HeaderText = "EQ ID"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control6()
	{
		return new BoundField
		{
			DataField = "eqnm",
			HeaderText = "EQ Name"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control7()
	{
		return new BoundField
		{
			DataField = "pt",
			HeaderText = "Protocol "
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control8()
	{
		return new BoundField
		{
			DataField = "tp",
			HeaderText = "EQ Type"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control9()
	{
		return new BoundField
		{
			DataField = "md",
			HeaderText = "Model Name"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control10()
	{
		return new BoundField
		{
			DataField = "cm",
			HeaderText = "Comment"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control4(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control5();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control6();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control7();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control8();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control9();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control10();
		__ctrl.Add(field6);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView1()
	{
		GridView gridView = (GridView1 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView1";
		gridView.AutoGenerateColumns = false;
		__BuildControl__control4(gridView.Columns);
		return gridView;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    <div>\r\n    \r\n        "));
		GridView obj = __BuildControlGridView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    \r\n    </div>\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(downloadeq_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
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
		return -1531619569;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
