using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class diae_carbon_aspx : DIAE_carbon, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public diae_carbon_aspx()
	{
		base.AppRelativeVirtualPath = "~/DIAE_carbon.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DIAE_carbon.aspx", "~/DIAE_carbon.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("charset", "utf-8");
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control4()
	{
		HtmlTitle htmlTitle = new HtmlTitle();
		((IParserAccessor)htmlTitle).AddParsedSubObject((object)new LiteralControl("排放係數"));
		return htmlTitle;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control5()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control6()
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
		HtmlMeta obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlLink obj4 = __BuildControl__control6();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/DIAE_carbon" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/DIAE_carbon" }));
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
	private void __BuildControlTree(diae_carbon_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n     <div class=\"row\">\r\n        <div class=\"col-md-9\">\r\n            <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" ></span>\r\n            <br/>\r\n            <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\"/>\r\n            <div id=\"DIAE_carbon_Qbe\" class=\"sexyborder\">\r\n            <table id =\"QbeTable\" >\r\n                <tr><td><span id=\"Qbe_Area_Text\"></span></td><td><select id=\"Qbe_Area\"><option value=\"0\"></option></select> <input type=\"button\" class=\"addCarbonArea\" value=\"...\"/></td><td><span id=\"Qbe_Name_Text\"></span></td><td><input type=\"text\" id=\"Qbe_Name\" value=\"\" maxlength=\"64\" /></td><td></td><td></td></tr>\r\n                <tr><td><span id=\"Qbe_Year_Text\"></span></td><td><input type=\"number\" id=\"Qbe_Year\" value=\"\" /></td><td><span id=\"Qbe_Reference_Text\"></span></td><td><input type=\"text\" id=\"Qbe_Reference\" value=\"\" maxlength=\"128\" /></td><td></td><td></td></tr>\r\n                <tr>\r\n                    <td><span id=\"Qbe_Class_Text\"></span></td><td><select id=\"Qbe_Class\"><option value=\"0\"></option><option value=\"1\"></option><option value=\"2\"></option><option value=\"3\"></option><option value=\"4\"></option><option value=\"5\"></option><option value=\"6\"></option></select></td>\r\n                </tr>\r\n            </table>\r\n            </div>\r\n            <div class=\"container-fluid\">\r\n                <img id=\"DIAE_carbon_DeleteAll\" alt=\"\" src=\"img/icon16k_trashcan1.png\" class=\"btnDelete\" />\r\n                <img id=\"DIAE_carbon_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                <img id=\"DIAE_carbon_Add\" alt=\"\"  src=\"img/Add1.png\" class=\"btnAdd\" />\r\n                <img id=\"DIAE_carbon_Export\" alt=\"\" src=\"img/icon16k_export.png\" class=\"btnExport\"/>\r\n                <img id=\"DIAE_carbon_Import\" alt=\"\" src=\"img/icon16k_upload.png\" class=\"btnImport\"/>\r\n                <table id=\"DIAE_carbon_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\">\r\n                <thead>\r\n                    <tr>\r\n                        <th data-column-id=\"RowId\" data-identifier=\"true\" data-type=\"numeric\" data-width=\"0%\"></th>\r\n                        <th data-column-id=\"Id\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"5%\"><span id=\"grid_Id_Text\">Id</span></th>\r\n                        <th data-column-id=\"AreaId\" data-formatter=\"cell\" data-width=\"0%\"></th>\r\n                        <th data-column-id=\"Year\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_Year_Text\"></span></th>\r\n                        <th data-column-id=\"AreaName\" data-formatter=\"cell\" data-width=\"15%\"><span id=\"grid_AreaName_Text\"></span></th>\r\n                        <th data-column-id=\"Name\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"15%\"><span id=\"grid_Name_Text\"></span></th>\r\n                        <th data-column-id=\"Reference\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"20%\"><span id=\"grid_Reference_Text\"></span></th>\r\n                        <th data-column-id=\"addYears\" data-formatter=\"link\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_AddYear_Text\"></span></th>\r\n                        <th data-column-id=\"ts\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"15%\"><span id=\"grid_ts_Text\"></span></th>\r\n                        <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"15%\"></th>\r\n                    </tr>\r\n                </thead>\r\n                <tbody></tbody>\r\n                </table>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div id=\"diasetDIAE_carbon\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" >\r\n        <form id=\"form_DIAE_carbon\"  method=\"post\">\r\n            <div class=\"dialogui_table\">\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"hidden\" name=\"DIAE_carbon_Id\" id=\"DIAE_carbon_Id\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Name_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input id=\"DIAE_carbon_Name\" data-validation-engine=\"validate[required,custom[onlyLetterNumber2]] text-input\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Class_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><select id=\"DIAE_carbon_Class\"><option value=\"0\"></option><option value=\"1\"></option><option value=\"2\"></option><option value=\"3\"></option><option value=\"4\"></option><option value=\"5\"></option><option value=\"6\"></option></select></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Area_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <select id=\"DIAE_carbon_AreaId\" data-validation-engine=\"validate[required]\">\r\n                            <option value=\"\"></option>\r\n                            \r\n                        </select>\r\n                        <input type=\"button\" class=\"addCarbonArea\" value=\"...\"/>\r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Unit_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <select id=\"DIAE_carbon_UnitId\" data-validation-engine=\"validate[required]\">\r\n                            <option value=\"none\">none</option>\r\n                            \r\n                        </select>\r\n                        \r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Year_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <input type=\"number\" name=\"DIAE_carbon_Year\" id=\"DIAE_carbon_Year\"  data-validation-engine=\"validate[required,custom[integer]]text-input\"  />\r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Month_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <table>\r\n                             <tr><td>1</td><td><input type=\"number\" id=\"DIAE_carbon_Month_1\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>2</td><td><input type=\"number\" id=\"DIAE_carbon_Month_2\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>3</td><td><input type=\"number\" id=\"DIAE_carbon_Month_3\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>4</td><td><input type=\"number\" id=\"DIAE_carbon_Month_4\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>5</td><td><input type=\"number\" id=\"DIAE_carbon_Month_5\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>6</td><td><input type=\"number\" id=\"DIAE_carbon_Month_6\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>7</td><td><input type=\"number\" id=\"DIAE_carbon_Month_7\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>8</td><td><input type=\"number\" id=\"DIAE_carbon_Month_8\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>9</td><td><input type=\"number\" id=\"DIAE_carbon_Month_9\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>10</td><td><input type=\"number\" id=\"DIAE_carbon_Month_10\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>11</td><td><input type=\"number\" id=\"DIAE_carbon_Month_11\" class=\"cssMonth\"/></td></tr>\r\n                             <tr><td>12</td><td><input type=\"number\" id=\"DIAE_carbon_Month_12\" class=\"cssMonth\"/></td></tr>\r\n                        </table>\r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Reference_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbon_Reference\" id=\"DIAE_carbon_Reference\"  data-validation-engine=\"validate[custom[onlyLetterNumber3]]text-input\"  /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_Remark_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbon_Remark\" id=\"DIAE_carbon_Remark\"  data-validation-engine=\"validate[custom[onlyLetterNumber3]]text-input\"  /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                \r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbon_ts_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbon_ts\" id=\"DIAE_carbon_ts\" readonly=\"readonly\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n            </div>\r\n        <input type=\"hidden\" id=\"hidDIAE_carbon_Type\" value=\"Init\" />\r\n        <input type=\"hidden\" id=\"NameDuplicated\" value=\"\"/>\r\n        </form>\r\n    </div>\r\n    <div id=\"diasetDIAE_carbon_DeleteItem\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteItem_Text\">Do you want to delete the selected item?</span>\r\n        <span></span>\r\n    </div>\r\n    <div id=\"diasetDIAE_carbon_DeleteAll\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteAllItem_Text\">Do you want to delete all selected items?</span>\r\n         <span></span>\r\n    </div>\r\n    <div id=\"diasetCarbonYear\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" >\r\n        <form id=\"form_CarbonYear\"  method=\"post\">\r\n            <div class=\"dialogui_table\">\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"hidden\" name=\"DIAE_carbonYear_Id\" id=\"DIAE_carbonYear_Id\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Name_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input id=\"DIAE_carbonYear_Name\" data-validation-engine=\"validate[required,custom[onlyLetterNumber2]] text-input\" readonly=\"readonly\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                 <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Class_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><select id=\"DIAE_carbonYear_Class\"><option value=\"0\"></option><option value=\"1\"></option><option value=\"2\"></option><option value=\"3\"></option><option value=\"4\"></option><option value=\"5\"></option><option value=\"6\"></option></select></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Area_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <select id=\"DIAE_carbonYear_AreaId\" data-validation-engine=\"validate[required]\" readonly=\"readonly\">\r\n                            <option value=\"\"></option>\r\n                            \r\n                        </select>\r\n                        \r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Unit_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <select id=\"DIAE_carbonYear_UnitId\" data-validation-engine=\"validate[required]\" readonly=\"readonly\">\r\n                            <option value=\"\"></option>\r\n                            \r\n                        </select>\r\n                        \r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Year_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <input type=\"number\" name=\"DIAE_carbonYear_Year\" id=\"DIAE_carbonYear_Year\"  data-validation-engine=\"validate[required,custom[integer]]text-input\"  />\r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                     <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Month_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <table>\r\n                             <tr><td>1</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_1\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>2</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_2\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>3</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_3\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>4</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_4\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>5</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_5\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>6</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_6\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>7</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_7\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>8</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_8\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>9</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_9\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>10</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_10\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>11</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_11\" class=\"cssYearMonth\"/></td></tr>\r\n                             <tr><td>12</td><td><input type=\"number\" id=\"DIAE_carbonYear_Month_12\" class=\"cssYearMonth\"/></td></tr>\r\n                        </table>\r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Reference_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbonYear_Reference\" id=\"DIAE_carbonYear_Reference\" readonly=\"readonly\"  data-validation-engine=\"validate[custom[onlyLetterNumber2]]text-input\"  /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_Remark_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbonYear_Remark\" id=\"DIAE_carbonYear_Remark\"  readonly=\"readonly\" data-validation-engine=\"validate[custom[onlyLetterNumber2]]text-input\"  /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                \r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonYear_ts_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbonYear_ts\" id=\"DIAE_carbonYear_ts\" readonly=\"readonly\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n            </div>\r\n\r\n        </form>\r\n    </div>\r\n    <div id=\"diasetCarbonArea\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" >\r\n        <form id=\"form_CarbonArea\"  method=\"post\">\r\n           <iframe src=\"DIAE_carbonArea.aspx\" width=\"1024\" height=\"768\">\r\n           </iframe>\r\n        </form>\r\n    </div>\r\n     <div id=\"diasetCarbonUpload\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" >\r\n        <form id=\"form_CarbonUpload\" class=\"formular\" method=\"post\">\r\n           <div class=\"dialogui_table\">\r\n               <div class=\"dialogui_tr\">\r\n               <div class=\"dialogui_td1\"><input type=\"file\" id=\"fileCarbon\" name=\"fileCarbon\"  class=\"validate[checkFileType[xls|XLS|XLSX|xlsx], funcCall[Chk_FileName]]\"/></div>\r\n               <div class=\"dialogui_td2\"></div>\r\n              </div>\r\n               <div class=\"dialogui_tr\">\r\n                   <div class=\"dialogui_td1\"><div class=\"error-msg\" style=\"color:red;\"></div></div>\r\n                   <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n            </div>\r\n        </form>\r\n    </div>\r\n     "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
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
		return 379327414;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
