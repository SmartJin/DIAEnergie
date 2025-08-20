using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class downloadch_aspx : DownloadCH, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public downloadch_aspx()
	{
		base.AppRelativeVirtualPath = "~/DownloadCH.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DownloadCH.aspx", "~/DownloadCH.aspx.cs" });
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
			DataField = "cid",
			HeaderText = "Channel ID "
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control6()
	{
		return new BoundField
		{
			DataField = "chnm",
			HeaderText = "Channel Name "
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control7()
	{
		return new BoundField
		{
			DataField = "tp",
			HeaderText = "Channel Type"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control8()
	{
		return new BoundField
		{
			DataField = "pt",
			HeaderText = "Channel Protocol "
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control9()
	{
		return new BoundField
		{
			DataField = "cm",
			HeaderText = "Comment Message"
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
	private void __BuildControlTree(downloadch_aspx __ctrl)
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
		return 1261338401;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
