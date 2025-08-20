using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class shiftsetting_aspx : ShiftSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public shiftsetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/ShiftSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ShiftSetting.aspx", "~/ShiftSetting.aspx.cs" });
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
	private HtmlForm __BuildControlcsrfForm1()
	{
		HtmlForm htmlForm = (csrfForm1 = new HtmlForm());
		htmlForm.ID = "csrfForm1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n      "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    \r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(shiftsetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlForm obj = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n\r\n<!DOCTYPE html>\r\n<html>\r\n<head>\r\n  <meta charset=\"utf-8\">\r\n  <title>班別設定</title>\r\n  <meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge,chrome=1\"/>\r\n  <link rel=\"stylesheet\" type=\"text/css\" href=\"css/white-delta/jquery-ui-1.9.2.custom.css\" />\r\n  ");
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/ShiftSetting" }));
		__w.Write("\r\n</head>\r\n<body>\r\n  <div class=\"maincontainer\">\r\n    <header class=\"page-header\">\r\n      <h1 class=\"page-title langLblTitle\"></h1>\r\n    </header>\r\n\r\n    <div id=\"Panel2\" class=\"TabContainer\">\r\n      <span class=\"TabItemActive langLblTitle\"></span>\r\n    </div>\r\n    <div class=\"ContentPanel\">\r\n      <div>\r\n        <button type=\"button\" id=\"btnAdd\" class=\"langBtnAdd\"></button>\r\n      </div>\r\n      <hr>\r\n      <table id=\"shift-table\" class=\"table-style1\">\r\n        <thead>\r\n          <tr>\r\n            <th><span class=\"langLblShiftName\"></span></th>\r\n            <th><span class=\"langLblStartTime\"></span></th>\r\n            <th><span class=\"langLblEndTime\"></span></th>\r\n            <th><span class=\"langLblWorkDays\"></span></th>\r\n            <th><span class=\"langLblRestDays\"></span></th>\r\n            <th><span class=\"langLblStartDate\"></span></th>\r\n            <th class=\"col-edit\"><span class=\"langLblEdit\"></span></th>\r\n            <th class=\"col-delete\"><span class=\"langLblDelete\"></span></th>\r\n          </tr>\r\n        </thead>\r\n        <tbody id=\"table-data\">\r\n        </tbody>\r\n      </table>\r\n    </div>\r\n  </div>\r\n\r\n  <!-- form model -->\r\n  <div id=\"dialog-form\">\r\n    <form>\r\n      <p>\r\n        <label for=\"shiftName\" class=\"langLblShiftName\"></label>\r\n        <input type=\"text\" id=\"shiftName\" name=\"shiftName\" class=\"validate[required,custom[onlyLetterNumber]] text-input\">\r\n      </p>\r\n      <p>\r\n        <label for=\"startHour\" class=\"langLblStartTime\"></label>\r\n        <select id=\"startHour\" name=\"startHour\"></select>：<select id=\"startMin\" name=\"startMin\"></select>\r\n      </p>\r\n      <p>\r\n        <label for=\"endHour\" class=\"langLblEndTime\"></label>\r\n        <select id=\"endHour\" name=\"endHour\"></select>：<select id=\"endMin\" name=\"endMin\"></select>\r\n      </p>\r\n      <p>\r\n        <label for=\"shiftEnabled\" class=\"langLblShiftEnabled\"></label>\r\n        <input type=\"checkbox\" id=\"shiftEnabled\" name=\"shiftEnabled\">\r\n      </p>\r\n      <p>\r\n        <label for=\"workDays\" class=\"langLblWorkDays\"></label>\r\n        <select id=\"workDays\" name=\"workDays\" disabled>\r\n          <option value=\"1\">1</option>\r\n          <option value=\"2\">2</option>\r\n          <option value=\"3\">3</option>\r\n          <option value=\"4\">4</option>\r\n          <option value=\"5\">5</option>\r\n          <option value=\"6\">6</option>\r\n          <option value=\"7\">7</option>\r\n        </select>\r\n        <label for=\"restDays\" class=\"langLblRestDays\"></label>\r\n        <select id=\"restDays\" name=\"restDays\" disabled>\r\n          <option value=\"1\">1</option>\r\n          <option value=\"2\">2</option>\r\n          <option value=\"3\">3</option>\r\n          <option value=\"4\">4</option>\r\n          <option value=\"5\">5</option>\r\n          <option value=\"6\">6</option>\r\n          <option value=\"7\">7</option>\r\n        </select>\r\n      </p>\r\n      <p>\r\n        <label for=\"startDate\" class=\"langLblStartDate\"></label>\r\n        <input type=\"text\" id=\"startDate\" name=\"startDate\" size=\"10\" disabled>\r\n      </p>\r\n      <p class=\"error-msg\"></p>\r\n      <input type=\"hidden\" id=\"sid\" name=\"sid\">\r\n      \r\n    </form>\r\n  </div>\r\n\r\n  <!-- confirm dialog -->\r\n  <div id=\"dialog-confirm\">\r\n    <p class=\"langLblDeleteConfirm\"></p>\r\n  </div>\r\n     ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n  ");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/ShiftSetting" }));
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
		return 610632715;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
