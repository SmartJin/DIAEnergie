using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class demandcontrol_aspx : DemandControl, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public demandcontrol_aspx()
	{
		base.AppRelativeVirtualPath = "~/DemandControl.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DemandControl.aspx", "~/DemandControl.aspx.cs" });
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
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/dmdcontrol" }));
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
	private void __BuildControlTree(demandcontrol_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n    <img src=\"img/icon16b_square.png\" />&nbsp;\r\n    <span class=\"langPageTitle\"></span>\r\n    <div id=\"dmd-hierarchy-container\" class=\"hierarchy-container\">\r\n        <table id=\"treeTable\" class=\"tb-border\">\r\n            <thead></thead>\r\n            <tfoot>\r\n                <tr>\r\n                    <td colspan=\"7\">\r\n                        <div id=\"emstfoot\"></div>\r\n                    </td>\r\n                </tr>\r\n            </tfoot>\r\n            <tbody></tbody>\r\n        </table>\r\n        <div id=\"dmd-tree-edit-dlg\" class=\"dmd-dialog-container\">\r\n            <table>\r\n                <tr>\r\n                    <td><span class=\"langHierName\"></span>：</td>\r\n                    <td colspan=\"3\"><span class=\"node-name-in-dlg\">name</span></td>\r\n                    <td>\r\n                        (<span class=\"langContract\"></span>：\r\n                        <span class=\"node-contract-in-dlg\"></span> kW)\r\n                    </td>\r\n                </tr>\r\n            </table>\r\n            <hr />\r\n            <div class=\"dmd-setting-region\">\r\n                <input type=\"radio\" name=\"dmd-setting-mode\" value=\"alarmScale\" />\r\n                <span class=\"langSetAlarm\"></span>\r\n                <input type=\"radio\" name=\"dmd-setting-mode\" value=\"ctrlStrategy\" />\r\n                <span class=\"langSetControl\"></span>\r\n            </div>\r\n            <div>\r\n                <div class=\"dmd-ac-panel\">\r\n                    <form id=\"alarm-scale-form\" method=\"post\">\r\n                    <br />\r\n                    <table id=\"dmd-alarm-clasf-table\" class=\"table-ac\">\r\n                        <tr>\r\n                            <td><span class=\"langAlarmScale\"></span></td>\r\n                            <td><input id=\"spin-alarm-scale\" name=\"spin-alarm-scale\" size=\"3\" /></td>\r\n                        </tr>\r\n                    </table>\r\n                    <hr />\r\n                    <table id=\"dmd-alarm-scale-table\" class=\"table-ac\">\r\n                    </table>\r\n                    </form>\r\n                </div>\r\n                <div class=\"dmd-cs-panel\">\r\n                    <form id=\"control-strategy-form\" method=\"post\">\r\n                    <br />\r\n                    <table id=\"dmd-selector-table\" class=\"table-cs\">\r\n                        <tr>\r\n                            <td><span class=\"langDemandTag\"></span></td>\r\n                            <td>\r\n                                <select id=\"dmd-select-dmtag\"></select>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                    <hr />\r\n                    <table id=\"dmd-control-strategy-table\" class=\"table-cs\">\r\n                        <tr>\r\n                            <td><span class=\"langDevice\"></span></td>\r\n                            <td>\r\n                                <select id=\"dmd-select-device\"></select>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td><span class=\"langTag\"></span></td>\r\n                            <td>\r\n                                <select id=\"dmd-select-tag\"></select>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td><span class=\"langAlarmScale\"></span></td>\r\n                            <td>\r\n                                <select id=\"dmd-select-alarm\"></select> kW\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td><span class=\"langInterval\"></span></td>\r\n                            <td>\r\n                                <input type=\"text\" id=\"dmd-input-interval\" class=\"validate[required,custom[integer]] text-input\" /> \r\n                                <span class=\"langSeconds\"></span>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td><span class=\"langControlType\"></span></td>\r\n                            <td>\r\n                                <input type=\"radio\" name=\"dmd-control-type\" value=\"0\" />\r\n                                <span class=\"langUnload\"></span>\r\n                                <input type=\"radio\" name=\"dmd-control-type\" value=\"1\" />\r\n                                <span class=\"langLoad\"></span>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td><span class=\"langControlStrategy\"></span></td>\r\n                            <td>\r\n                                <input type=\"radio\" name=\"dmd-control-strategy\" value=\"0\" />\r\n                                <span class=\"langOff\"></span>\r\n                                <input type=\"radio\" name=\"dmd-control-strategy\" value=\"1\" />\r\n                                <span class=\"langOn\"></span>\r\n                                <input type=\"radio\" name=\"dmd-control-strategy\" value=\"2\" />\r\n                                <span class=\"langValueInput\"></span>\r\n                                <input type='text' id='value-input' size='8' />\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <input type=\"button\" id=\"btn-add-strategy\" value=\"+\" />\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                    <br />\r\n                    <label class=\"notice-desc\"><span class=\"langUnloadTable\"></span></label>\r\n                    <table id=\"dmd-control-strategy-unload\" class=\"dmd-cs-table\">\r\n                        <thead>\r\n                            <tr class=\"dmd-cs-table-heading\">\r\n                                <th><span class=\"langSequence\"></span></th>\r\n                                <th><span class=\"langDevice\"></span></th>\r\n                                <th><span class=\"langTag\"></span></th>\r\n                                <th><span class=\"langAlarmScale\"></span></th>\r\n                                <th><span class=\"langInterval\"></span></th>\r\n                                <th><span class=\"langStrategy\"></span></th>\r\n                                <th><span class=\"langEnable\"></span></th>\r\n                                <th></th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n                        </tbody>\r\n                    </table>\r\n                    <br />\r\n                    <label class=\"notice-desc\"><span class=\"langLoadTable\"></span></label>\r\n                    <table id=\"dmd-control-strategy-load\" class=\"dmd-cs-table\">\r\n                        <thead>\r\n                            <tr class=\"dmd-cs-table-heading\">\r\n                                <th><span class=\"langSequence\"></span></th>\r\n                                <th><span class=\"langDevice\"></span></th>\r\n                                <th><span class=\"langTag\"></span></th>\r\n                                <th><span class=\"langAlarmScale\"></span></th>\r\n                                <th><span class=\"langInterval\"></span></th>\r\n                                <th><span class=\"langStrategy\"></span></th>\r\n                                <th><span class=\"langEnable\"></span></th>\r\n                                <th></th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n                        </tbody>\r\n                    </table>\r\n                    </form>\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n     ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n    ");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/dmdcontrol" }));
		__w.Write("\r\n</body>\r\n</html>");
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
