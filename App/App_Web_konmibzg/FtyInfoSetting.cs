using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Profile;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;
using DiaConst;

public class FtyInfoSetting : Page, IRequiresSessionState
{
	private const int Biicnt = 4;

	private const int Ftycnt = 8;

	private static readonly string ConnectionStringConfig = DaoConst.ConnString;

	private static string _language = "1";

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlHead Head1;

	protected HiddenField csrftoken;

	protected ScriptManager scrMgr;

	protected System.Web.UI.WebControls.Image Image2;

	protected Label lblTitle;

	protected Label lblFtypeV1;

	protected LinkButton lbtFitemV1;

	protected LinkButton lbtHierarchyV1;

	protected LinkButton lbtFinfoV1;

	protected Panel pFtype1;

	protected TextBox txName_t;

	protected Button btnBiiAddType;

	protected Table Table1;

	protected GridView grvBii;

	protected Panel pFtype2;

	protected View vwFtype;

	protected LinkButton lbtFtypeV2;

	protected Label lblFitemV2;

	protected LinkButton lbtHierarchyV2;

	protected LinkButton lbtFinfoV2;

	protected Panel pFitem1;

	protected DropDownList ddlBtypeFi;

	protected TextBox txName_zh_tw;

	protected TextBox txUnit;

	protected CheckBox CheckBoxAppend;

	protected Button btnbiiAdd;

	protected Table Table2;

	protected GridView grvFty;

	protected Panel pFitem2;

	protected View vwFitem;

	protected LinkButton lbtFtypeV3;

	protected LinkButton lbtFitemV3;

	protected LinkButton lbtHierarchyV3;

	protected Label lblFinfoV3;

	protected Panel Panel1;

	protected Label lbHierarchy;

	protected TextBox hierarchyForInfo;

	protected Label lbMonth1;

	protected Label lbValue1;

	protected Label lbMonth2;

	protected Label lbValue2;

	protected Label lbMonth3;

	protected Label lbValue3;

	protected Label lblCtype2;

	protected Label lb1;

	protected TextBox TextBox1;

	protected Label lb13;

	protected TextBox TextBox13;

	protected Label lb25;

	protected TextBox TextBox25;

	protected Label lblCitem;

	protected Label lb2;

	protected TextBox TextBox2;

	protected Label lb14;

	protected TextBox TextBox14;

	protected Label lb26;

	protected TextBox TextBox26;

	protected Label lblCtype;

	protected Label lb3;

	protected TextBox TextBox3;

	protected Label lb15;

	protected TextBox TextBox15;

	protected Label lb27;

	protected TextBox TextBox27;

	protected Label lblCyear;

	protected Label lb4;

	protected TextBox TextBox4;

	protected Label lb16;

	protected TextBox TextBox16;

	protected Label lb28;

	protected TextBox TextBox28;

	protected Label lblCmonth;

	protected Label lb5;

	protected TextBox TextBox5;

	protected Label lb17;

	protected TextBox TextBox17;

	protected Label lb29;

	protected TextBox TextBox29;

	protected Label lb6;

	protected TextBox TextBox6;

	protected Label lb18;

	protected TextBox TextBox18;

	protected Label lb30;

	protected TextBox TextBox30;

	protected Label lb7;

	protected TextBox TextBox7;

	protected Label lb19;

	protected TextBox TextBox19;

	protected Label lb31;

	protected TextBox TextBox31;

	protected Label lb8;

	protected TextBox TextBox8;

	protected Label lb20;

	protected TextBox TextBox20;

	protected Label lb9;

	protected TextBox TextBox9;

	protected Label lb21;

	protected TextBox TextBox21;

	protected Label lb10;

	protected TextBox TextBox10;

	protected Label lb22;

	protected TextBox TextBox22;

	protected Label lb11;

	protected TextBox TextBox11;

	protected Label lb23;

	protected TextBox TextBox23;

	protected Label lb12;

	protected TextBox TextBox12;

	protected Label lb24;

	protected TextBox TextBox24;

	protected Panel pFinfo;

	protected View vwFinfo;

	protected LinkButton lbtFtypeV4;

	protected LinkButton lbtFitemV4;

	protected Label lblHierarchyV4;

	protected LinkButton lbtFinfoV4;

	protected Panel panelHier1;

	protected Panel panelHier2;

	protected View vwHierarchy;

	protected MultiView mvMain;

	protected UpdatePanel upanAddWarn;

	protected HtmlForm form1;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Init(object sender, EventArgs e)
	{
		HttpCookie httpCookie = base.Request.Cookies["__AntiXsrfToken"];
		if (httpCookie != null && Guid.TryParse(httpCookie.Value, out var _))
		{
			_antiXsrfTokenValue = httpCookie.Value;
			Page.ViewStateUserKey = _antiXsrfTokenValue;
		}
		else
		{
			_antiXsrfTokenValue = Guid.NewGuid().ToString("N");
			Page.ViewStateUserKey = _antiXsrfTokenValue;
			HttpCookie httpCookie2 = new HttpCookie("__AntiXsrfToken")
			{
				HttpOnly = true,
				Value = _antiXsrfTokenValue
			};
			if (FormsAuthentication.RequireSSL && base.Request.IsSecureConnection)
			{
				httpCookie2.Secure = true;
			}
			base.Response.Cookies.Set(httpCookie2);
		}
		Page.PreLoad += master_Page_PreLoad;
	}

	protected void master_Page_PreLoad(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			ViewState["__AntiXsrfToken"] = Page.ViewStateUserKey;
			ViewState["__AntiXsrfUserName"] = Context.User.Identity.Name ?? string.Empty;
		}
		else if ((string)ViewState["__AntiXsrfToken"] != _antiXsrfTokenValue || (string)ViewState["__AntiXsrfUserName"] != (Context.User.Identity.Name ?? string.Empty))
		{
			throw new InvalidOperationException("Validation of Anti - XSRF token failed.");
		}
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		csrftoken.Value = base.Request.Cookies["__AntiXsrfToken"].Value.ToString();
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
		}
		ScriptManager.RegisterStartupScript(this, GetType(), "AuthoCheck", "AuthoCheck();", addScriptTags: true);
		ScriptManager.RegisterStartupScript(this, GetType(), "initFtyInfoJsAtCodeBehind", "initFtyInfoJsAtCodeBehind();", addScriptTags: true);
		if (!base.IsPostBack)
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["_lang"];
			if (httpCookie == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<script type=text/javascript>");
				stringBuilder.AppendFormat("window.parent.location.href='{0}'</script>", VirtualPathUtility.ToAbsolute("~/Login.aspx"));
				base.Response.Write(stringBuilder.ToString());
			}
			else
			{
				_language = new DiaAM().GetLangCode(httpCookie.Value);
				_BindBiiData();
				_BindFtyData();
				UpdateBiiType();
				hierarchyForInfo.Attributes["onclick"] = "buildHierarchyTree()";
			}
		}
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	public static string getAntiForgeryToken()
	{
		string text = default(string);
		string text2 = default(string);
		AntiForgery.GetTokens((string)null, ref text, ref text2);
		return text + ":" + text2;
	}

	private void Page_Error(object sender, EventArgs e)
	{
		base.Server.Transfer(Path.Combine("~", "ErrorPages/GenericErrorPage.aspx"), preserveForm: true);
	}

	protected void btnBiiAddType_Click(object sender, EventArgs e)
	{
		try
		{
			if (txName_t.Text.Trim().Length == 0)
			{
				_ShowI18nErrMsgByF2E("langEmptySubmit");
				return;
			}
			List<string> list = new List<string>();
			string deviceID = DataHandlerDBCommon.GetDeviceID();
			list.Add(deviceID);
			list.Add(txName_t.Text.Trim());
			DiaAM diaAM = new DiaAM();
			if (diaAM.IsBiiItemExisted(list))
			{
				_ShowI18nErrMsgByF2E("langDuplicatedData");
				return;
			}
			diaAM.InsertFtyItem(list);
			UpdateBiiType();
			txName_t.Text = "";
			_BindBiiData();
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvBii_RowDeleting(object sender, GridViewDeleteEventArgs e)
	{
		try
		{
			if (!DiaDbgUtil.ASRT_RETURN(grvBii.Rows.Count > 0 && e.RowIndex >= 0))
			{
				IOrderedDictionary values = grvBii.DataKeys[e.RowIndex].Values;
				if (!DiaDbgUtil.ASRT_RETURN(4 == values.Count))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("DELETE DIAE_bii WHERE");
					stringBuilder.AppendFormat(" kid = '{0}' AND (bii_id = {1} OR bii_type = {2})", Convert.ToString(values[1]), Convert.ToString(values[0]), Convert.ToString(values[0]));
					string pError = "";
					ADODBInterface.ExcuteSQL(ConnectionStringConfig, stringBuilder.ToString(), out pError);
					UpdateBiiType();
					_BindBiiData();
					_BindFtyData();
					_CheckBtnStatus();
				}
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvBii_RowEditing(object sender, GridViewEditEventArgs e)
	{
		try
		{
			if (!DiaDbgUtil.ASRT_RETURN(grvBii.Rows.Count > 0 && e.NewEditIndex >= 0))
			{
				IOrderedDictionary values = grvBii.DataKeys[e.NewEditIndex].Values;
				if (!DiaDbgUtil.ASRT_RETURN(4 == values.Count))
				{
					grvBii.EditIndex = e.NewEditIndex;
					_BindBiiData();
				}
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvBii_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
	{
		try
		{
			grvBii.EditIndex = -1;
			_BindBiiData();
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvBii_RowUpdating(object sender, GridViewUpdateEventArgs e)
	{
		try
		{
			if (DiaDbgUtil.ASRT_RETURN(e.RowIndex >= 0))
			{
				return;
			}
			IOrderedDictionary values = grvBii.DataKeys[e.RowIndex].Values;
			if (!DiaDbgUtil.ASRT_RETURN(4 == values.Count))
			{
				string text = ((TextBox)grvBii.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
				if (text.Trim().Length == 0)
				{
					_ShowI18nErrMsgByF2E("langEmptySubmit");
					return;
				}
				List<string> list = new List<string>();
				list.Add(Convert.ToString(values[1]));
				list.Add(text);
				DiaAM diaAM = new DiaAM();
				list.Add(Convert.ToString(values[0]));
				diaAM.UpdateFtyItem(list);
				grvBii.EditIndex = -1;
				_BindBiiData();
				_BindFtyData();
				UpdateBiiType();
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void ddlBtypeFi_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (!DiaDbgUtil.ASRT_RETURN(sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlBtypeFi")))
			{
				_CheckBtnStatus();
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	private void _CheckBtnStatus()
	{
		try
		{
			if (vwFtype.Visible)
			{
				btnBiiAddType.Enabled = true;
				btnBiiAddType.BackColor = ColorTranslator.FromHtml("#3399FF");
			}
			else if (vwFitem.Visible)
			{
				bool flag = ddlBtypeFi.Text.Trim().Length > 0;
				btnbiiAdd.Enabled = flag;
				string htmlColor = (flag ? "#3399FF" : "#808080");
				btnbiiAdd.BackColor = ColorTranslator.FromHtml(htmlColor);
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvFty_RowDeleting(object sender, GridViewDeleteEventArgs e)
	{
		try
		{
			if (!DiaDbgUtil.ASRT_RETURN(grvFty.Rows.Count > 0 && e.RowIndex >= 0))
			{
				IOrderedDictionary values = grvFty.DataKeys[e.RowIndex].Values;
				if (!DiaDbgUtil.ASRT_RETURN(8 == values.Count))
				{
					string format = "DELETE DIAE_bii WHERE bii_id={0} AND kid='{1}'";
					format = string.Format(format, Convert.ToString(values[0]), Convert.ToString(values[1]));
					string pError = "";
					ADODBInterface.ExcuteSQL(ConnectionStringConfig, format, out pError);
					_BindFtyData();
					_CheckBtnStatus();
				}
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format2 = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format2, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvFty_RowEditing(object sender, GridViewEditEventArgs e)
	{
		try
		{
			if (!DiaDbgUtil.ASRT_RETURN(grvFty.Rows.Count > 0 && e.NewEditIndex >= 0))
			{
				IOrderedDictionary values = grvFty.DataKeys[e.NewEditIndex].Values;
				if (!DiaDbgUtil.ASRT_RETURN(8 == values.Count))
				{
					grvFty.EditIndex = e.NewEditIndex;
					_BindFtyData();
				}
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvFty_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
	{
		try
		{
			grvFty.EditIndex = -1;
			_BindFtyData();
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void grvFty_RowUpdating(object sender, GridViewUpdateEventArgs e)
	{
		try
		{
			if (DiaDbgUtil.ASRT_RETURN(e.RowIndex >= 0))
			{
				return;
			}
			IOrderedDictionary values = grvFty.DataKeys[e.RowIndex].Values;
			if (!DiaDbgUtil.ASRT_RETURN(8 == values.Count))
			{
				GridViewRow gridViewRow = grvFty.Rows[e.RowIndex];
				string text = ((TextBox)gridViewRow.Cells[4].Controls[0]).Text;
				string text2 = ((TextBox)gridViewRow.Cells[5].Controls[0]).Text;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("v_append");
				if (text.Trim().Length == 0 || text2.Trim().Length == 0)
				{
					_ShowI18nErrMsgByF2E("langEmptySubmit");
					return;
				}
				List<string> list = new List<string>();
				list.Add(Convert.ToString(values[1]));
				list.Add(text);
				list.Add(text2);
				list.Add(checkBox.Checked ? "1" : "0");
				DiaAM diaAM = new DiaAM();
				list.Add(Convert.ToString(values[0]));
				diaAM.UpdateFtyItem(list);
				grvFty.EditIndex = -1;
				_BindFtyData();
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	private void _ShowI18nErrMsgByF2E(string className)
	{
		string script = $"showErrMsgFromCodeBehind('{className}')";
		ScriptManager.RegisterStartupScript(this, GetType(), "showErrMsgFromCodeBehind", script, addScriptTags: true);
	}

	private void _BindBiiData()
	{
		try
		{
			grvBii.DataSource = new DiaAM().GetBiiTypeList(_language);
			grvBii.DataBind();
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	private void _BindFtyData()
	{
		try
		{
			grvFty.DataSource = new DiaAM().GetBiiItemList(_language);
			grvFty.DataBind();
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void scrMgr_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
	{
		scrMgr.AsyncPostBackErrorMessage = e.Exception.Message;
	}

	private void UpdateBiiType()
	{
		try
		{
			ddlBtypeFi.Items.Clear();
			ddlBtypeFi.DataSource = new DiaAM().GetBiiTypeList(_language, DataHandlerDBCommon.GetDeviceID());
			ddlBtypeFi.DataBind();
			ddlBtypeFi.Items.Insert(0, new ListItem(""));
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}

	protected void btnbiiAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (ddlBtypeFi.SelectedValue.Trim().Length == 0)
			{
				return;
			}
			string text = txName_zh_tw.Text.Trim();
			string text2 = txUnit.Text.Trim();
			if (ddlBtypeFi.SelectedValue.Trim().Length == 0 || text.Length == 0 || text2.Length == 0)
			{
				_ShowI18nErrMsgByF2E("langEmptySubmit");
				return;
			}
			List<string> list = new List<string>();
			list.Add(DataHandlerDBCommon.GetDeviceID());
			list.Add(text);
			list.Add(text2);
			list.Add(CheckBoxAppend.Checked ? "1" : "0");
			DiaAM diaAM = new DiaAM();
			if (diaAM.IsBiiItemExisted(list))
			{
				_ShowI18nErrMsgByF2E("langDuplicatedData");
				return;
			}
			list.Add(ddlBtypeFi.SelectedValue);
			diaAM.InsertFtyItem(list);
			txName_zh_tw.Text = "";
			txUnit.Text = "";
			CheckBoxAppend.Checked = false;
			_BindFtyData();
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
		}
	}
}
