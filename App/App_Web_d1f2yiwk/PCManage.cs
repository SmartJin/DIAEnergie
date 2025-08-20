using System;
using System.Collections.Generic;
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
using AjaxControlToolkit;
using ASP;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class PCManage : Page, IRequiresSessionState
{
	private class ReservedModel
	{
		public int isClear { get; set; }

		public int Mins { get; set; }

		public int Hours { get; set; }

		public int Days { get; set; }

		public int Months { get; set; }

		public int Years { get; set; }
	}

	private static string vConnStr = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType());

	private string vKid = DataHandlerDBCommon.GetDeviceID();

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlHead Head1;

	protected HtmlInputHidden pl;

	protected ToolkitScriptManager ToolkitScriptManager1;

	protected Image Image2;

	protected Label langLblTitle;

	protected Label langLblLang;

	protected LinkButton langLbtSMTPL;

	protected LinkButton langLbtURL;

	protected LinkButton langLbtCLEARL;

	protected Panel Panel3;

	protected Label langLblddlLanguage;

	protected DropDownList ddlLanguage;

	protected Button btnLanguage;

	protected Label lblMessage_Lan;

	protected Panel Panel7;

	protected View View3;

	protected LinkButton langLbtLangS;

	protected Label langLblSMTP;

	protected LinkButton langLbtURS;

	protected LinkButton langLbtCLEARS;

	protected Panel Panel10;

	protected Label Label20;

	protected Label lblSMTPServer;

	protected TextBox txtSMTPServer;

	protected Label lblSMTPAccount;

	protected TextBox txtSMTPAccount;

	protected Label lblSMTPPassword;

	protected TextBox txtSMTPPassword;

	protected Label lblSMTPProt;

	protected TextBox txtSMTPProt;

	protected Label lblSendMail;

	protected TextBox txtSendMail;

	protected Label lblSSLSMTPEnable;

	protected DropDownList ddlSSLSMTPEnable;

	protected Label lblSMTPEnable;

	protected DropDownList ddlEnable;

	protected Label lblSMTP;

	protected Button btnSMTP;

	protected Panel Panel9;

	protected View View5;

	protected LinkButton langLbtLangU;

	protected LinkButton langLbtSMTPU;

	protected Label langLblUR;

	protected LinkButton langLbtCLEARU;

	protected Panel Panel11;

	protected Label langLblUpd0;

	protected DropDownList ddlU;

	protected Label langLblUpd1;

	protected Label langLblUpd2;

	protected Button btnUpd;

	protected Label langLblSav0;

	protected DropDownList ddlS;

	protected Label langLblSav1;

	protected Label langLblSav2;

	protected Button btnSav;

	protected Label lblRateMessage;

	protected Panel Panel12;

	protected View View6;

	protected LinkButton langLbtLangC;

	protected LinkButton langLbtSMTPC;

	protected LinkButton langLbtURC;

	protected Label langLblCLEAR;

	protected Panel Panel1;

	protected Label lblExecute;

	protected DropDownList selClear;

	protected Label lblClear;

	protected DropDownList selYear;

	protected Label lblYear0;

	protected DropDownList selMonth;

	protected Label lblMonth0;

	protected Button btnSure;

	protected TextBox txtMin;

	protected TextBox txtHour;

	protected TextBox txtDay;

	protected TextBox txtMonth;

	protected TextBox txtYear;

	protected Panel Panel2;

	protected View View7;

	protected MultiView MultiView1;

	protected HiddenField hidFieldSuccess;

	protected HiddenField hidYear;

	protected HiddenField hidExecute;

	protected HiddenField hidEmail;

	protected HiddenField hidAccount;

	protected HiddenField hidPassword;

	protected HiddenField hidPort;

	protected HiddenField hidServer;

	protected HiddenField hidFieldFail;

	protected HiddenField hidClearAll;

	protected HiddenField errMsgClear1;

	protected HiddenField errMsgClear2;

	protected HiddenField errMsgClear3;

	protected HiddenField hidClearDisabled;

	protected HiddenField hidCheckTime;

	protected HiddenField csrftoken;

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

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	public static string getAntiForgeryToken()
	{
		string text = default(string);
		string text2 = default(string);
		AntiForgery.GetTokens((string)null, ref text, ref text2);
		return text + ":" + text2;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		csrftoken.Value = base.Request.Cookies["__AntiXsrfToken"].Value.ToString();
		if (base.Request.QueryString["Sid"] != null)
		{
			MultiView1.ActiveViewIndex = Convert.ToInt32(base.Request.QueryString["Sid"]);
		}
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue();
		}
	}

	protected void _showMsg(string pMsg)
	{
		Literal literal = new Literal();
		literal.Text = "<script>alert('" + pMsg + "')</script><br>";
		Page.Header.Controls.AddAt(0, literal);
	}

	protected void _SetItemDefaultValue()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		new DIAE_pmtMapModel();
		string vl = DIAE_pmtSQLRepository.GetObject("SMTP", vKid).vl;
		string[] array = vl.Split(';');
		if (array.Length == 7)
		{
			ddlEnable.SelectedValue = ((array[0] == "0") ? "N" : "Y");
			txtSMTPServer.Text = array[1];
			ddlSSLSMTPEnable.SelectedValue = ((array[2] == "0") ? "N" : "Y");
			txtSMTPProt.Text = array[3];
			txtSMTPAccount.Text = array[4];
			txtSMTPPassword.Attributes.Add("Value", array[5]);
			txtSendMail.Text = array[6];
		}
		vl = DIAE_pmtSQLRepository.GetObject("RCI", vKid).vl;
		ddlS.SelectedValue = vl;
		vl = DIAE_pmtSQLRepository.GetObject("RTI", vKid).vl;
		ddlU.SelectedValue = vl;
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		IList<string> list = DataHandlerCommon._GetXMLList("language.xml", text);
		ddlLanguage.Items.Clear();
		foreach (string item in list)
		{
			string[] array2 = item.Split(';');
			ddlLanguage.Items.Add(new ListItem(array2[1], array2[0].Replace("-Text", "")));
		}
		ddlLanguage.SelectedIndex = -1;
		ddlLanguage.SelectedValue = text;
		DIAE_pmtMapModel val = new DIAE_pmtMapModel();
		IList<ScriptTypeMapModel> disablePCManageClearHtmlId = DataHandlerCommon.GetDisablePCManageClearHtmlId();
		if (disablePCManageClearHtmlId != null)
		{
			if (disablePCManageClearHtmlId.Count > 0)
			{
				hidClearDisabled.Value = "1";
				foreach (ScriptTypeMapModel item2 in disablePCManageClearHtmlId)
				{
					_ = item2;
					lblYear0.Visible = true;
					lblMonth0.Visible = true;
					selYear.Visible = true;
					selMonth.Visible = true;
					lblClear.Visible = true;
					string pCManage = DataHandlerCommon.GetPCManage("Year");
					int result = 0;
					int.TryParse(pCManage, out result);
					selYear.Items.Clear();
					string text2 = DataHandlerCommon._GetXMLNode("PCManage.aspx.xml", "hidClearAll", HttpContext.Current.Response.Cookies["_lang"].Value);
					selYear.Items.Add(new ListItem(text2, "999"));
					for (int i = 0; i <= result; i++)
					{
						selYear.Items.Add(new ListItem(i.ToString(), i.ToString()));
					}
					val = DIAE_pmtSQLRepository.GetObject("DLY", vKid);
					if (val != null)
					{
						string[] array3 = val.vl.Split(';');
						if (array3.Length == 2)
						{
							selClear.SelectedValue = ((array3[0] == "0") ? "N" : "Y");
							selYear.SelectedValue = array3[1];
						}
						else if (array3.Length == 3)
						{
							selClear.SelectedValue = ((array3[0] == "0") ? "N" : "Y");
							selYear.SelectedValue = array3[1];
							selMonth.SelectedValue = array3[2];
						}
						else
						{
							selClear.SelectedIndex = -1;
						}
					}
					((TextBox)FindControl("txtMin")).Visible = false;
					((TextBox)FindControl("txtHour")).Visible = false;
					((TextBox)FindControl("txtDay")).Visible = false;
					((TextBox)FindControl("txtMonth")).Visible = false;
					((TextBox)FindControl("txtYear")).Visible = false;
				}
			}
			else
			{
				lblYear0.Visible = false;
				lblMonth0.Visible = false;
				selYear.Visible = false;
				selMonth.Visible = false;
			}
		}
		else
		{
			hidClearDisabled.Value = "1";
			txtMin.Visible = false;
			txtHour.Visible = false;
			txtDay.Visible = false;
			txtMonth.Visible = false;
			txtYear.Visible = false;
		}
		val = DIAE_pmtSQLRepository.GetObject("ReservedData", vKid);
		if (val != null && val.vl != "")
		{
			ReservedModel reservedModel = DataHandlerCommon.ConvertToJsonObject<ReservedModel>(val.vl);
			if (reservedModel != null)
			{
				txtMin.Text = reservedModel.Mins.ToString();
				txtHour.Text = reservedModel.Hours.ToString();
				txtDay.Text = reservedModel.Days.ToString();
				txtMonth.Text = reservedModel.Months.ToString();
				txtYear.Text = reservedModel.Years.ToString();
				selClear.SelectedValue = ((reservedModel.isClear == 1) ? "Y" : "N");
			}
		}
		selClear_SelectedIndexChanged(this, null);
	}

	private MessageModel _UpdatePmt(string pPnm, string pKid, DIAE_pmtMapModel pModel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val = ((!(DIAE_pmtSQLRepository.GetObject("DLY", vKid).pnm != "")) ? DIAE_pmtSQLRepository.Create(pModel) : DIAE_pmtSQLRepository.Modify(pModel));
		if (!val.IsCompleted)
		{
			_showMsg(hidFieldFail.Value + val.MessagesDesc);
		}
		else
		{
			_showMsg(hidFieldSuccess.Value);
		}
		return val;
	}

	protected void btnSMTP_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_pmtMapModel val = new DIAE_pmtMapModel();
		string pPnm = (val.pnm = "SMTP");
		val.kid = vKid;
		val.cm = "";
		val.pmadr = "";
		val.vl = ((ddlEnable.SelectedValue == "Y") ? "1" : "0") + ";" + txtSMTPServer.Text + ";" + ((ddlSSLSMTPEnable.SelectedValue == "Y") ? "1" : "0") + ";" + txtSMTPProt.Text + ";" + txtSMTPAccount.Text + ";" + txtSMTPPassword.Text + ";" + txtSendMail.Text;
		_UpdatePmt(pPnm, vKid, val);
	}

	protected void btnUpd_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		new MessageModel();
		DIAE_pmtMapModel val = new DIAE_pmtMapModel();
		string pPnm = (val.pnm = "RTI");
		val.kid = vKid;
		val.cm = "";
		val.pmadr = "";
		val.vl = ddlU.SelectedValue;
		if (_UpdatePmt(pPnm, vKid, val).IsCompleted)
		{
			string pError = "";
			string pSql = "update DIAE_sts set pmt='1'";
			ADODBInterface.ExcuteSQL(vConnStr, pSql, out pError);
		}
	}

	protected void btnSav_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		new MessageModel();
		DIAE_pmtMapModel val = new DIAE_pmtMapModel();
		string pPnm = (val.pnm = "RCI");
		val.kid = vKid;
		val.cm = "";
		val.pmadr = "";
		val.vl = ddlS.SelectedValue;
		if (_UpdatePmt(pPnm, vKid, val).IsCompleted)
		{
			DaoConst.SaveInterval = ddlS.SelectedValue;
			string pError = "";
			string pSql = "update DIAE_sts set pmt='1'";
			ADODBInterface.ExcuteSQL(vConnStr, pSql, out pError);
		}
	}

	protected void btnLanguage_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		new MessageModel();
		DIAE_pmtMapModel val = new DIAE_pmtMapModel();
		string pPnm = (val.pnm = "Lang");
		val.kid = vKid;
		val.cm = "";
		val.pmadr = "";
		val.vl = ddlLanguage.SelectedValue;
		if (_UpdatePmt(pPnm, vKid, val).IsCompleted)
		{
			HttpCookie httpCookie = new HttpCookie("_lang");
			httpCookie.Value = ddlLanguage.SelectedValue;
			httpCookie.Expires = DateTime.Now.AddDays(90.0);
			HttpContext.Current.Response.Cookies.Add(httpCookie);
			string script = "<script language='javascript'>window.parent.location.href='Setting.aspx?acc=0&sid=2'</script>";
			base.ClientScript.RegisterStartupScript(typeof(Page), "body", script);
		}
	}

	protected void btnSure_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		DIAE_pmtMapModel val = new DIAE_pmtMapModel();
		MessageModel val2 = new MessageModel();
		if (hidClearDisabled.Value == "1")
		{
			val.pnm = "DLY";
			val.kid = vKid;
			val.cm = "";
			val.pmadr = "";
			val.vl = ((selClear.SelectedValue == "Y") ? "1" : "0") + ";" + selYear.SelectedValue + ";" + selMonth.SelectedValue;
			_UpdatePmt("DLY", vKid, val);
			return;
		}
		ReservedModel reservedModel = new ReservedModel();
		reservedModel.Mins = Convert.ToInt32(txtMin.Text);
		reservedModel.Hours = Convert.ToInt32(txtHour.Text);
		reservedModel.Days = Convert.ToInt32(txtDay.Text);
		reservedModel.Months = Convert.ToInt32(txtMonth.Text);
		reservedModel.Years = Convert.ToInt32(txtYear.Text);
		reservedModel.isClear = ((selClear.SelectedValue == "Y") ? 1 : 0);
		val2.IsCompleted = true;
		val = DIAE_pmtSQLRepository.GetObject("ReservedData", vKid);
		if (val != null)
		{
			if (val.pnm != "")
			{
				val.vl = DataHandlerCommon.ConvertToJsonString(reservedModel);
				val2 = DIAE_pmtSQLRepository.Modify(val);
				return;
			}
			val = new DIAE_pmtMapModel();
			val.pnm = "ReservedData";
			val.kid = vKid;
			val.cm = "";
			val.pmadr = "";
			val.vl = DataHandlerCommon.ConvertToJsonString(reservedModel);
			val2 = DIAE_pmtSQLRepository.Create(val);
		}
		else
		{
			val = new DIAE_pmtMapModel();
			val.pnm = "ReservedData";
			val.kid = vKid;
			val.cm = "";
			val.pmadr = "";
			val.vl = DataHandlerCommon.ConvertToJsonString(reservedModel);
			val2 = DIAE_pmtSQLRepository.Create(val);
		}
	}

	protected void selClear_SelectedIndexChanged(object sender, EventArgs e)
	{
		lblClear.Visible = true;
		lblYear0.Visible = true;
		selYear.Visible = true;
		lblMonth0.Visible = true;
		selMonth.Visible = true;
		if (selClear.SelectedValue == "N")
		{
			lblClear.Visible = false;
			lblYear0.Visible = false;
			selYear.Visible = false;
			lblMonth0.Visible = false;
			selMonth.Visible = false;
		}
	}
}
