using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Reflection;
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
using clComputerBasic;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class IPSetting : Page, IRequiresSessionState
{
	private string vKid = DataHandlerDBCommon.GetDeviceID();

	private string vSuccess = "";

	private string vFail = "";

	private static string _clientLang = "zh-tw";

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HtmlHead Head1;

	protected HtmlInputHidden pl;

	protected System.Web.UI.WebControls.Image Image2;

	protected Label lblTitle;

	protected Label lblNet1;

	protected LinkButton lbtProxy1;

	protected LinkButton lbtModbus1;

	protected Panel Panel1;

	protected Label lblEcard;

	protected DropDownList ddlNetCard;

	protected RadioButtonList rblIP;

	protected Label lblIpAdd;

	protected TextBox txtIP;

	protected Label lblMask;

	protected TextBox txtMask;

	protected Label lblGw;

	protected TextBox txtGate;

	protected Label lblDns1;

	protected TextBox txtDNS1;

	protected Label lblDns2;

	protected TextBox txtDNS2;

	protected Button btnNetCard;

	protected Label lblNet;

	protected Panel Panel2;

	protected View View1;

	protected LinkButton lbtNet2;

	protected Label lblPxy2;

	protected LinkButton lbtModbus2;

	protected Panel Panel3;

	protected Label lblEnabled;

	protected RadioButtonList rdbStart;

	protected Label lblPxyIp;

	protected TextBox txtPxyServer;

	protected Label lblPn;

	protected TextBox txtPxyPort;

	protected Label lblAccount;

	protected TextBox txtPxyAccount;

	protected Label lblPw;

	protected TextBox txtPxyPassword;

	protected Label lblDns;

	protected TextBox txtPxyLan;

	protected Button btnPxy;

	protected Button btnPxyTest;

	protected Label lblPxy;

	protected Panel Panel4;

	protected View View2;

	protected LinkButton LinkButton1;

	protected LinkButton LinkButton2;

	protected Label Label2;

	protected Panel Panel5;

	protected Label lblPortNumber;

	protected Label lblPort;

	protected RadioButtonList rblOnOff;

	protected Button btnModBus;

	protected Panel Panel6;

	protected View View3;

	protected MultiView MultiView1;

	protected HiddenField hidSuccess;

	protected HiddenField hidFailed;

	protected HiddenField hidConfig;

	protected HiddenField hidDataValidation_Main;

	protected HiddenField hidDataValidation_Account;

	protected HiddenField hidDataValidation_Password;

	protected HiddenField hidDataValidation_Port;

	protected HiddenField hidDataValidation_Name;

	protected HiddenField hidFieldSuccess;

	protected HiddenField hidFieldFail;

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

	protected void Page_Load(object sender, EventArgs e)
	{
		csrftoken.Value = base.Request.Cookies["__AntiXsrfToken"].Value.ToString();
		_clientLang = HttpContext.Current.Request.Cookies["_lang"].Value;
		vSuccess = hidSuccess.Value;
		vFail = hidFailed.Value;
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue();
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

	protected void _showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}

	protected void _SetEnable(bool pResult, string pType)
	{
		if (!(pType == "Net"))
		{
			if (pType == "Pxy")
			{
				txtPxyServer.Enabled = pResult;
				txtPxyAccount.Enabled = pResult;
				txtPxyLan.Enabled = pResult;
				txtPxyPassword.Enabled = pResult;
				txtPxyPort.Enabled = pResult;
				btnPxyTest.Enabled = pResult;
			}
		}
		else
		{
			txtIP.Enabled = pResult;
			txtMask.Enabled = pResult;
			txtDNS2.Enabled = pResult;
			txtDNS1.Enabled = pResult;
			txtGate.Enabled = pResult;
		}
	}

	protected void _SetItemDefaultValue()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		new DataTable();
		List<objItem> collection = new objNetworkAdapter().getCollection();
		ddlNetCard.DataSource = collection;
		int count = collection.Count;
		string text = DataHandlerDBCommon._GetPMTValue("Prxy", vKid);
		ddlNetCard.DataBind();
		if (count > 1)
		{
			ddlNetCard.SelectedValue = collection[1].cbValue;
		}
		ddlNetCard_SelectedIndexChanged(ddlNetCard, null);
		_SetEnable(pResult: false, "Pxy");
		string[] array = text.Split(';');
		if (array.Length == 6)
		{
			rdbStart.SelectedValue = array[0];
			rdbStart_SelectedIndexChanged(null, null);
			txtPxyServer.Text = array[1];
			txtPxyPort.Text = array[2];
			txtPxyAccount.Text = array[3];
			txtPxyPassword.Attributes.Add("Value", array[4]);
			txtPxyLan.Text = array[5];
		}
		string mainAPIni = DataHandlerCommon.GetMainAPIni("ModbusSlavePort");
		string text2 = DataHandlerCommon._GetXMLNode("IPSetting.aspx.xml", "langLblPortNumber", _clientLang);
		if (mainAPIni != "")
		{
			lblPortNumber.Text = text2 + mainAPIni;
		}
		else
		{
			lblPortNumber.Text = text2 + "502";
		}
		for (int i = 0; i <= rblOnOff.Items.Count - 1; i++)
		{
			if (DataHandlerDBCommon._GetPMTValue("KILLCOMMGR", vKid).Contains(rblOnOff.Items[i].Value))
			{
				rblOnOff.Items[i].Selected = true;
			}
		}
	}

	protected void btnNetCard_Click(object sender, EventArgs e)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		string text = string.Empty;
		string text2 = ddlNetCard.SelectedValue.ToString();
		string text3 = rblIP.SelectedValue.ToString();
		string value = hidConfig.Value;
		if (string.IsNullOrEmpty(text2))
		{
			base.ClientScript.RegisterStartupScript(typeof(Page), "body", "<script>alert('" + value + "')</script>");
			return;
		}
		if (text3 == "1")
		{
			text = new objNetworkAdapter().setNetworkAdapterToDHCP(text2);
		}
		else if (text3 == "2")
		{
			objNetworkAdapter val = new objNetworkAdapter();
			text = ((!val.chkInfoRegular(txtIP.Text.Trim())) ? "IPAddress Config Is Fail!" : ((!val.chkInfoRegular(txtMask.Text.Trim())) ? "SubnetMask Config Is Fail!" : "Y"));
			if (!string.IsNullOrEmpty(txtDNS1.Text.Trim()))
			{
				text = ((!val.chkInfoRegular(txtDNS1.Text.Trim())) ? "DNS1 Config Is Fail!" : "Y");
			}
			if (!string.IsNullOrEmpty(txtDNS2.Text.Trim()))
			{
				text = ((!val.chkInfoRegular(txtDNS2.Text.Trim())) ? "DNS2 Config Is Fail!" : "Y");
			}
			if (text == "Y")
			{
				val.IPAddress = new string[1] { txtIP.Text.Trim() };
				val.IPSubnet = new string[1] { txtMask.Text.Trim() };
				val.DefaultIPGateway = new string[1] { txtGate.Text.Trim() };
				val.DNSServerSearchOrder = new string[2]
				{
					txtDNS1.Text.Trim(),
					txtDNS2.Text.Trim()
				};
				text = val.setNetworkAdapterToStatic(text2, val);
				val = null;
			}
		}
		base.ClientScript.RegisterStartupScript(typeof(Page), "body", "<script>alert('" + text + "')</script>");
	}

	protected void ddlNetCard_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		string text = ddlNetCard.SelectedValue.ToString();
		txtIP.Text = "";
		txtMask.Text = "";
		txtGate.Text = "";
		txtDNS1.Text = "";
		txtDNS2.Text = "";
		objNetworkAdapter networkAdapterInfo = new objNetworkAdapter().getNetworkAdapterInfo(text);
		if (networkAdapterInfo == null)
		{
			return;
		}
		if (networkAdapterInfo.DHCPEnabled)
		{
			rblIP.SelectedValue = "1";
			_SetEnable(pResult: false, "Net");
			return;
		}
		_SetEnable(pResult: true, "Net");
		rblIP.SelectedValue = "2";
		txtIP.Text = ((networkAdapterInfo.IPAddress == null) ? "" : networkAdapterInfo.IPAddress[0]);
		txtMask.Text = ((networkAdapterInfo.IPSubnet == null) ? "" : networkAdapterInfo.IPSubnet[0]);
		txtGate.Text = ((networkAdapterInfo.DefaultIPGateway == null) ? "" : networkAdapterInfo.DefaultIPGateway[0]);
		if (networkAdapterInfo.DNSServerSearchOrder == null)
		{
			txtDNS1.Text = "";
			txtDNS2.Text = "";
		}
		else if (networkAdapterInfo.DNSServerSearchOrder.Length == 2)
		{
			txtDNS1.Text = networkAdapterInfo.DNSServerSearchOrder[0];
			txtDNS2.Text = networkAdapterInfo.DNSServerSearchOrder[1];
		}
		else if (networkAdapterInfo.DNSServerSearchOrder.Length == 1)
		{
			txtDNS1.Text = networkAdapterInfo.DNSServerSearchOrder[0];
			txtDNS2.Text = "";
		}
	}

	protected void _MsgIni()
	{
		lblNet.Text = "";
		lblPxy.Text = "";
	}

	protected bool _PxyText()
	{
		string text = "";
		bool flag = false;
		try
		{
			WebRequest webRequest = WebRequest.Create("http://www.google.com.tw");
			webRequest.Timeout = 5000;
			if (int.Parse(rdbStart.SelectedValue) == 1)
			{
				webRequest.Proxy = new WebProxy(txtPxyServer.Text.Trim(), int.Parse(txtPxyPort.Text.Trim()));
				webRequest.Proxy.Credentials = new NetworkCredential(txtPxyAccount.Text.Trim(), txtPxyPassword.Text.Trim(), txtPxyLan.Text.Trim());
			}
			webRequest.Method = "GET";
			WebResponse response = webRequest.GetResponse();
			StreamReader streamReader = new StreamReader(response.GetResponseStream());
			streamReader.ReadToEnd();
			streamReader.Close();
			response.Close();
		}
		catch (Exception ex)
		{
			text = ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, text);
		}
		flag = true;
		if (text.Length > 0)
		{
			flag = false;
		}
		return flag;
	}

	protected bool _DataValidation(string Status)
	{
		string value = hidDataValidation_Main.Value;
		string value2 = hidDataValidation_Account.Value;
		string value3 = hidDataValidation_Password.Value;
		string value4 = hidDataValidation_Port.Value;
		string value5 = hidDataValidation_Name.Value;
		_MsgIni();
		StringBuilder stringBuilder = new StringBuilder();
		if (Status == "Pxy" && rdbStart.SelectedValue == "1")
		{
			if (txtPxyServer.Text.Trim() == "")
			{
				stringBuilder.Append(value + "</br>");
			}
			if (txtPxyAccount.Text.Trim() == "")
			{
				stringBuilder.Append(value2 + "</br>");
			}
			if (txtPxyPassword.Text.Trim() == "")
			{
				stringBuilder.Append(value3 + "</br>");
			}
			if (txtPxyPort.Text.Trim() == "")
			{
				stringBuilder.Append(value4 + "</br>");
			}
			if (txtPxyLan.Text.Trim() == "")
			{
				stringBuilder.Append(value5 + "</br>");
			}
		}
		if (stringBuilder.Length > 0)
		{
			if (Status == "Pxy")
			{
				_showMsg(stringBuilder.ToString());
				lblPxy.ForeColor = Color.Red;
			}
			return false;
		}
		return true;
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

	protected void btnPxy_Click(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		_ = hidSuccess.Value;
		string value = hidFailed.Value;
		new MessageModel().IsCompleted = true;
		if (_DataValidation("Pxy"))
		{
			if (rdbStart.SelectedValue == "0")
			{
				DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("Prxy", vKid);
				text = "0;";
				val.vl = text;
				_UpdatePmt("Prxy", DaoConst.KidValue, val);
				return;
			}
			if (!_PxyText())
			{
				_showMsg(value);
				return;
			}
			text = "1;" + txtPxyServer.Text.Trim() + ";" + txtPxyPort.Text + ";" + txtPxyAccount.Text.Trim() + ";" + txtPxyPassword.Text.Trim() + ";" + txtPxyLan.Text.Trim();
			DIAE_pmtMapModel val2 = DIAE_pmtSQLRepository.GetObject("Prxy", vKid);
			val2.vl = text;
			_UpdatePmt("Prxy", DaoConst.KidValue, val2);
		}
	}

	protected void btnPxyTest_Click(object sender, EventArgs e)
	{
		if (!_PxyText())
		{
			_showMsg(vFail);
		}
		else
		{
			_showMsg(vSuccess);
		}
	}

	protected void rdbStart_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (rdbStart.SelectedValue == "1")
		{
			_SetEnable(pResult: true, "Pxy");
		}
		else
		{
			_SetEnable(pResult: false, "Pxy");
		}
	}

	protected void rblIP_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool pResult = !(rblIP.SelectedValue == "1");
		_SetEnable(pResult, "Net");
	}

	protected void _ClearMessage()
	{
		lblNet.Text = "";
		lblPxy.Text = "";
	}

	protected void View_Click(object sender, EventArgs e)
	{
		_ClearMessage();
	}

	protected void btnModBus_Click(object sender, EventArgs e)
	{
		string vl = "";
		for (int i = 0; i <= rblOnOff.Items.Count - 1; i++)
		{
			if (rblOnOff.Items[i].Selected)
			{
				vl = rblOnOff.Items[i].Value;
			}
		}
		DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("KILLCOMMGR", vKid);
		val.vl = vl;
		_UpdatePmt("KILLCOMMGR", vKid, val);
	}
}
