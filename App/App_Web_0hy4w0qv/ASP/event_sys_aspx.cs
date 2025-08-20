using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class event_sys_aspx : Event_Sys, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public event_sys_aspx()
	{
		base.AppRelativeVirtualPath = "~/Event_Sys.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/Event_Sys.aspx", "~/Event_Sys.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "Content-Type");
		htmlMeta.Content = "text/html; charset=utf-8";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control4()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control5()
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
		HtmlMeta obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlLink obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/Event_Sys" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/Event_Sys" })));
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
	private void __BuildControlTree(event_sys_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n <body>        \r\n        \r\n            <div class=\"row\">\r\n                \r\n                <div class=\"col-md-9\">\r\n                        <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" ></span>\r\n                        <br/>\r\n                        <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\" />\r\n                        <div id=\"DIAE_slog_Qbe\" class=\"sexyborder\">\r\n                        <table id =\"QbeTable\" >\r\n                        <tr><td><span id=\"Qbe_kid_Text\" style=\"display:none;\"></span><span id=\"Qbe_tp_Text\"></span></td><td><select id=\"Qbe_kid\" style=\"display:none;\"></select><select id=\"Qbe_tp\" ></select></td><td><span id=\"Qbe_msg_Text\"></span></td><td><input type=\"text\" id=\"Qbe_msg\" value=\"\" /></td><td></td><td></td></tr>\r\n                        <tr><td><span id=\"Qbe_ts_Text\"></span></td><td colspan=\"5\"><input type=\"text\" id=\"Qbe_ts_dates\" value=\"\" /><select id=\"Qbe_ts_hours\"></select>:<select id=\"Qbe_ts_mins\"></select> <input type=\"text\" id=\"Qbe_ts_datee\" value=\"\" /> <select id=\"Qbe_ts_houre\"></select>:<select id=\"Qbe_ts_mine\"></select> </td></tr>\r\n                        </table>\r\n \r\n                        </div>\r\n                        <div class=\"container-fluid\">\r\n                        <img id=\"DIAE_slog_DeleteAll\" alt=\"\" src=\"img/icon16k_trashcan1.png\" class=\"btnDelete\" />\r\n                        <img id=\"DIAE_slog_Export\" alt=\"\" src=\"img/icon16k_export.png\" class=\"btnQuery\">\r\n                        <img id=\"DIAE_slog_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                        <br/>\r\n                        <table id=\"DIAE_slog_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\" >\r\n                            <thead>\r\n                                <tr>\r\n                                    <th data-column-id=\"sid\" data-identifier=\"true\" data-type=\"numeric\"   data-align=\"center\" data-width=\"0%\">&nbsp</th>\r\n                                    <th data-column-id=\"msg\"  data-type=\"cell\" data-align=\"left\" data-width=\"70%\"><span id=\"grid_msg_Text\"> </span></th>\r\n                                    <th data-column-id=\"ts\" data-order=\"asc\" data-align=\"center\" data-header-align=\"center\" data-width=\"15%\"><span id=\"grid_ts_Text\"></span></th>\r\n                                    <th data-column-id=\"tpnm\" data-css-class=\"cell\"  data-filterable=\"true\" data-align=\"center\" data-width=\"15%\"><span id=\"grid_tpnm_Text\"></span></th>\r\n                                </tr>\r\n                            </thead>\r\n                            <tbody>\r\n                            </tbody>\r\n                        </table>\r\n\r\n                </div>\r\n            </div>\r\n        </div>  \r\n    <div id=\"diasetDIAE_slog_DeleteAll\"  title=\"delete\" style=\"display:none\">\r\n<span id=\"DeleteAllItem_Text\">Do you want to delete all selected items?</span>\r\n<span></span>\r\n</div>\r\n     "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    </body>\r\n\r\n</html>\r\n"));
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
		return -1956515894;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
