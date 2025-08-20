using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class demandanalysis_aspx : DemandMgmt, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public demandanalysis_aspx()
	{
		base.AppRelativeVirtualPath = "~/DemandAnalysis.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DemandAnalysis.aspx", "~/DemandAnalysis.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControl__control2()
	{
		HtmlForm htmlForm = new HtmlForm();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n  "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n  "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(demandanalysis_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlForm obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html>\r\n<html>\r\n<head>\r\n  <meta charset=\"utf-8\">\r\n  <title>需量分析</title>\r\n  <meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge,chrome=1\"/>\r\n  ");
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/demand_analysis" }));
		__w.Write("\r\n</head>\r\n<body>\r\n  <header class=\"page-header\">\r\n    <h1 class=\"page-title langLblTitle\"></h1>\r\n    <a href=\"");
		__w.Write(ResolveUrl("~/Scripting.aspx"));
		__w.Write("\" target=\"_parent\"><span id=\"lblOpen\" class=\"langLblOpen\"></span></a>\r\n  </header>\r\n\r\n  <div class=\"query-panel-wrapper\">\r\n    <div class=\"query-panel-block title\">\r\n      <span class=\"langLblDmd\"></span>\r\n    </div>\r\n    <div class=\"query-panel-block query-source\">\r\n      <span class=\"langLblHier\"></span>\r\n      <hr class=\"hr-style3\">\r\n      <input type=\"text\" id=\"hierTreeInput\" maxlength=\"80\" readonly=\"readonly\">\r\n    </div>\r\n    <div class=\"query-panel-block query-source\">\r\n      <span class=\"langLblTag\"></span>\r\n      <hr class=\"hr-style3\">\r\n      <div class=\"input-group\">\r\n        <select id=\"select-demand-tags\"></select>\r\n      </div>\r\n    </div>\r\n    <hr class=\"hr-style4\">\r\n    <div class=\"query-panel-block title\">\r\n      <span class=\"langLblTime\"></span>\r\n    </div>\r\n    <div class=\"query-panel-block\">\r\n      <div>\r\n        <label class=\"query-label langLblFmt\"></label>\r\n        <input type=\"radio\" id=\"rblPrd_0\" name=\"rblPrd\" value=\"15m\"> <label for=\"rblPrd_0\" class=\"langSpan15m\"></label>\r\n        <input type=\"radio\" id=\"rblPrd_1\" name=\"rblPrd\" value=\"H\" checked=\"checked\"> <label for=\"rblPrd_1\" class=\"langSpanH\"></label>\r\n        <input type=\"radio\" id=\"rblPrd_2\" name=\"rblPrd\" value=\"D\"> <label for=\"rblPrd_2\" class=\"langSpanD\"></label>\r\n        <input type=\"radio\" id=\"rblPrd_3\" name=\"rblPrd\" value=\"M\"> <label for=\"rblPrd_3\" class=\"langSpanM\"></label>\r\n      </div>\r\n      <div>\r\n        <label class=\"query-label langLblSt\"></label>\r\n        <input type=\"text\" id=\"startDate\" readonly=\"readonly\">\r\n      </div>\r\n      <div>\r\n        <label class=\"query-label langLblEnd\"></label>\r\n        <input type=\"text\" id=\"endDate\" readonly=\"readonly\">\r\n      </div>\r\n    </div>\r\n\r\n    <hr class=\"hr-style4\">\r\n\r\n    <div id=\"query-button-group\">\r\n      <button type=\"button\" id=\"btnQuery\" class=\"langBtnQry\"></button>\r\n      <button type=\"button\" id=\"btnExportChart\" class=\"langBtnCht\"></button>\r\n      <button type=\"button\" id=\"btnExportExcel\" class=\"langBtnExl\"></button>\r\n    </div>\r\n  </div>\r\n\r\n  <div class=\"chart-wrapper\">\r\n    <div class=\"chart-loading\"></div>\r\n    <div id=\"chart-container\"></div>\r\n  </div>\r\n  ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n  ");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/demand_analysis" }));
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
		return 550992311;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
