using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class AlarmSetting : Page, IRequiresSessionState
{
	protected HtmlInputHidden pl;

	protected System.Web.UI.WebControls.Image Image2;

	protected Label langLblTitle;

	protected Label langLblMail;

	protected LinkButton langLbtSMS;

	protected LinkButton langLbtSMSYL;

	protected LinkButton langLbtSMSGSM1;

	protected Panel Panel1;

	protected Label langLblEmailRTimes;

	protected TextBox txtEmailRTimes;

	protected RegularExpressionValidator RegularExpressionValidator1;

	protected Label langLblEmailRMins;

	protected TextBox txtEmailRMins;

	protected RegularExpressionValidator RegularExpressionValidator2;

	protected Label langLblAlarmReport;

	protected DropDownList ddlAlarmReport;

	protected Label lblEmailMessage;

	protected Button btnEmail;

	protected Panel Panel2;

	protected View View1;

	protected LinkButton langLbtMailS;

	protected LinkButton langLbtSMSS;

	protected Label langLblSMS;

	protected Panel Panel3;

	protected Label langLblSMSRTimes;

	protected TextBox txtSMSRTimes;

	protected RegularExpressionValidator RegularExpressionValidator3;

	protected Label langLblSMSRMins;

	protected TextBox txtSMSRMins;

	protected RegularExpressionValidator RegularExpressionValidator4;

	protected Label lblSMSMessage;

	protected Button btnSMS;

	protected Panel Panel4;

	protected View View2;

	protected LinkButton langLbtMailY;

	protected LinkButton langLbtSMSY;

	protected Label langLblSMSYL;

	protected LinkButton langLbtSMSGSM2;

	protected Panel Panel5;

	protected Label langLblSMSservIP;

	protected TextBox txtSMSservIP;

	protected Label langLblSMSservPort;

	protected TextBox txtSMSservPort;

	protected RegularExpressionValidator RegularExpressionValidator5;

	protected Label langLblSMSTunnel;

	protected TextBox txtSMSTunnel;

	protected Label Label4;

	protected Button btnSMSYL;

	protected Panel Panel6;

	protected View View3;

	protected LinkButton langLbtMailG;

	protected LinkButton langLbtSMSG;

	protected Label langLblSMSGSM;

	protected Panel Panel7;

	protected Label langLbGSMEnable;

	protected DropDownList ddlGSMEnable;

	protected Label langLbComPort;

	protected DropDownList ddComPort;

	protected Label langLbSIMPin;

	protected TextBox txtSIMPin;

	protected RegularExpressionValidator regexSIMPassword;

	protected Label lblGSMMessage;

	protected Button btnSMSGSM;

	protected Panel Panel8;

	protected View ViewGTM;

	protected MultiView MultiView1;

	protected HiddenField hidFieldSuccess;

	protected HiddenField hidFieldFail;

	protected HtmlForm form1;

	private static string vConnStr = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType());

	private string vKid = DataHandlerDBCommon.GetDeviceID();

	private static string _clientLang = "zh-tw";

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		string text = "";
		string text2 = (string)Session["Lang"];
		string value = (string)Session["LoginUser"];
		text = (string.IsNullOrEmpty(text2) ? "0" : text2) switch
		{
			"2" => "用户登入逾时，请重新登入系统！", 
			"1" => "用戶登入逾時，請重新登入系統!", 
			"0" => "Connection timeout! Please, login again!", 
			_ => "用戶登入逾時，請重新登入系統!", 
		};
		if (string.IsNullOrEmpty(value))
		{
			showMsg(text);
			base.Response.Redirect("Login.aspx");
		}
		_clientLang = HttpContext.Current.Request.Cookies["_lang"].Value;
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue();
		}
	}

	protected void _SetItemDefaultValue()
	{
		for (int num = 20; num > 0; num--)
		{
			ddComPort.Items.Insert(0, new ListItem("COM " + num, num.ToString()));
		}
		string text = "";
		text = DataHandlerDBCommon._GetPMTValue("ERT", vKid);
		if (text.Split(';').Length == 2)
		{
			txtEmailRTimes.Text = text.Split(';')[0];
			txtEmailRMins.Text = text.Split(';')[1];
		}
		text = DataHandlerDBCommon._GetPMTValue("MRT", vKid);
		if (text.Split(';').Length == 2)
		{
			txtSMSRTimes.Text = text.Split(';')[0];
			txtSMSRMins.Text = text.Split(';')[1];
		}
		text = DataHandlerDBCommon._GetPMTValue("ADE", vKid);
		ddlAlarmReport.SelectedValue = text;
		text = DataHandlerDBCommon._GetPMTValue("UniRemotingServiceIP", vKid);
		txtSMSservIP.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("UniRemotingServicePort", vKid);
		txtSMSservPort.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("UniRemotingServiceTunnelName", vKid);
		txtSMSTunnel.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("GSM_COM_Port", vKid);
		ddComPort.SelectedValue = text;
		text = DataHandlerDBCommon._GetPMTValue("GSM_SIM_Pin", vKid);
		txtSIMPin.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("GSM_Enabled", vKid);
		ddlGSMEnable.SelectedValue = ((text == "1") ? "Y" : "N");
	}

	protected void showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}

	protected void LinkButton1_Click(object sender, EventArgs e)
	{
		_SetItemDefaultValue();
	}

	protected void LinkButton2_Click(object sender, EventArgs e)
	{
		_SetItemDefaultValue();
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

	protected void _showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}

	protected void btnEmail_Click(object sender, EventArgs e)
	{
		string pMessage = "";
		StringBuilder stringBuilder = new StringBuilder();
		new DataTable();
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("ERT", vKid);
		obj.vl = txtEmailRTimes.Text + ";" + txtEmailRMins.Text;
		MessageModel val = DIAE_pmtSQLRepository.Modify(obj);
		if (!val.IsCompleted)
		{
			stringBuilder.Append(val.MessagesDesc);
		}
		DIAE_pmtMapModel obj2 = DIAE_pmtSQLRepository.GetObject("ADE", vKid);
		obj2.vl = ddlAlarmReport.SelectedValue;
		val = DIAE_pmtSQLRepository.Modify(obj2);
		if (!val.IsCompleted)
		{
			stringBuilder.Append(val.MessagesDesc);
		}
		SetMessage(lblEmailMessage, (!val.IsCompleted) ? (-999) : 0, pMessage, stringBuilder.ToString());
	}

	protected void SetMessage(Label lbl, int pResult, string pMessage, string pError)
	{
		string text = DataHandlerCommon._GetXMLNode("AlarmSetting.aspx.xml", "SetSuccess", _clientLang);
		string text2 = DataHandlerCommon._GetXMLNode("AlarmSetting.aspx.xml", "SetFail", _clientLang);
		lbl.ForeColor = ((pResult != -999) ? Color.Blue : Color.Red);
		if (pResult != -999)
		{
			showMsg(pMessage + text);
		}
		else
		{
			showMsg(pMessage + text2 + pError);
		}
	}

	protected void btnSMS_Click(object sender, EventArgs e)
	{
		string pMessage = "";
		string pError = "";
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("MRT", vKid);
		obj.vl = txtSMSRTimes.Text + ";" + txtSMSRMins.Text;
		MessageModel val = DIAE_pmtSQLRepository.Modify(obj);
		if (!val.IsCompleted)
		{
			pError = val.MessagesDesc;
		}
		SetMessage(lblEmailMessage, (!val.IsCompleted) ? (-999) : 0, pMessage, pError);
	}

	protected void btnSMSYL_Click(object sender, EventArgs e)
	{
		string pMessage = "";
		StringBuilder stringBuilder = new StringBuilder();
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("UniRemotingServiceIP", vKid);
		obj.vl = txtSMSservIP.Text;
		MessageModel val = DIAE_pmtSQLRepository.Modify(obj);
		if (!val.IsCompleted)
		{
			stringBuilder.Append(val.MessagesDesc);
		}
		DIAE_pmtMapModel obj2 = DIAE_pmtSQLRepository.GetObject("UniRemotingServicePort", vKid);
		obj2.vl = txtSMSservPort.Text;
		val = DIAE_pmtSQLRepository.Modify(obj2);
		if (!val.IsCompleted)
		{
			stringBuilder.Append(val.MessagesDesc);
		}
		DIAE_pmtMapModel obj3 = DIAE_pmtSQLRepository.GetObject("UniRemotingServiceTunnelName", vKid);
		obj3.vl = txtSMSTunnel.Text;
		val = DIAE_pmtSQLRepository.Modify(obj3);
		if (!val.IsCompleted)
		{
			stringBuilder.Append(val.MessagesDesc);
		}
		SetMessage(lblEmailMessage, (!val.IsCompleted) ? (-999) : 0, pMessage, stringBuilder.ToString());
	}

	protected void btnSMSGSM_Click(object sender, EventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		string pMessage = "";
		StringBuilder stringBuilder = new StringBuilder();
		DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("GSM_COM_Port", vKid);
		MessageModel val2 = new MessageModel();
		val2.IsCompleted = true;
		if (val == null)
		{
			val = new DIAE_pmtMapModel();
			val.pnm = "GSM_COM_Port";
			val.kid = DaoConst.KidValue;
			val.vl = ddComPort.Text;
			val2 = DIAE_pmtSQLRepository.Create(val);
		}
		else
		{
			val.vl = ddComPort.Text;
			val2 = DIAE_pmtSQLRepository.Modify(val);
		}
		if (!val2.IsCompleted)
		{
			stringBuilder.Append(val2.MessagesDesc);
		}
		val = DIAE_pmtSQLRepository.GetObject("GSM_SIM_Pin", vKid);
		val2 = new MessageModel();
		val2.IsCompleted = true;
		if (val == null)
		{
			val = new DIAE_pmtMapModel();
			val.pnm = "GSM_SIM_Pin";
			val.vl = txtSIMPin.Text;
			val2 = DIAE_pmtSQLRepository.Create(val);
		}
		else
		{
			val.vl = txtSIMPin.Text;
			val2 = DIAE_pmtSQLRepository.Modify(val);
		}
		if (!val2.IsCompleted)
		{
			stringBuilder.Append(val2.MessagesDesc);
		}
		val2 = new MessageModel();
		val2.IsCompleted = true;
		val = DIAE_pmtSQLRepository.GetObject("GSM_Enabled", vKid);
		if (val == null)
		{
			val = new DIAE_pmtMapModel();
			val.pnm = "GSM_Enabled";
			val.kid = DaoConst.KidValue;
			val.vl = ((ddlGSMEnable.SelectedValue == "Y") ? "1" : "0");
			val2 = DIAE_pmtSQLRepository.Create(val);
		}
		else
		{
			val.vl = ((ddlGSMEnable.SelectedValue == "Y") ? "1" : "0");
			val2 = DIAE_pmtSQLRepository.Modify(val);
		}
		if (!val2.IsCompleted)
		{
			stringBuilder.Append(val2.MessagesDesc);
		}
		SetMessage(lblGSMMessage, (!val2.IsCompleted) ? (-999) : 0, pMessage, stringBuilder.ToString());
	}
}
