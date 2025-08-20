using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading;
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
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class Calendar : Page, IRequiresSessionState
{
	protected HiddenField csrftoken;

	protected HtmlInputHidden pl;

	protected HtmlInputHidden uid;

	protected System.Web.UI.WebControls.Image Image2;

	protected Label lblTitle;

	protected Label lbl_Cale_Name;

	protected DropDownList Cale_Name;

	protected TextBox txtCale_Name;

	protected HiddenField hidCaleID;

	protected ImageButton Cale_Edit;

	protected ImageButton Cale_Delete;

	protected Label lbl_Cale_Desc;

	protected TextBox Cale_Desc;

	protected Label lbl_Cale_Def;

	protected CheckBox Cale_Def;

	protected Label lbl_Cale_WO;

	protected DropDownList Cale_WO;

	protected Button btnCreate;

	protected Button btnAdd;

	protected Button btnUpd;

	protected Button btnBatch;

	protected Panel Panel1;

	protected Label lblYear;

	protected DropDownList ddlYear;

	protected Button btnOpen;

	protected System.Web.UI.WebControls.Calendar Calendar1;

	protected System.Web.UI.WebControls.Calendar Calendar2;

	protected System.Web.UI.WebControls.Calendar Calendar3;

	protected System.Web.UI.WebControls.Calendar Calendar4;

	protected System.Web.UI.WebControls.Calendar Calendar5;

	protected System.Web.UI.WebControls.Calendar Calendar6;

	protected System.Web.UI.WebControls.Calendar Calendar7;

	protected System.Web.UI.WebControls.Calendar Calendar8;

	protected System.Web.UI.WebControls.Calendar Calendar9;

	protected System.Web.UI.WebControls.Calendar Calendar10;

	protected System.Web.UI.WebControls.Calendar Calendar11;

	protected System.Web.UI.WebControls.Calendar Calendar12;

	protected Label lblSet;

	protected Label Calendar_Date;

	protected TextBox HDDT;

	protected Label Calendar_explain;

	protected TextBox HDCM;

	protected Label Calendar_type;

	protected RadioButtonList HDGP;

	protected Button btnF;

	protected Button btnC;

	protected HtmlGenericControl hdsetting1;

	protected HtmlForm formCal;

	private static string vConnStr = DaoConst.ConnString;

	private string vKid = DaoConst.KidValue;

	private const string HdTableName = "DIAE_hd";

	private const string TsFieldName = "ts";

	private const string Id_cldFieldName = "id_cld";

	private const string KidFieldName = "kid";

	private static string CmFieldName = "cm";

	private static string CtyFieldName = "cty";

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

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
		string cid = base.Request.QueryString["cid"] ?? string.Empty;
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue(cid);
			string value = "changeblock();";
			Cale_Name.Attributes.Add("onchange", value);
			uid.Value = "";
		}
	}

	protected void _InitCalendar(string pYear)
	{
		Calendar1.VisibleDate = Convert.ToDateTime(pYear + "/01/01");
		Calendar2.VisibleDate = Convert.ToDateTime(pYear + "/02/01");
		Calendar3.VisibleDate = Convert.ToDateTime(pYear + "/03/01");
		Calendar4.VisibleDate = Convert.ToDateTime(pYear + "/04/01");
		Calendar5.VisibleDate = Convert.ToDateTime(pYear + "/05/01");
		Calendar6.VisibleDate = Convert.ToDateTime(pYear + "/06/01");
		Calendar7.VisibleDate = Convert.ToDateTime(pYear + "/07/01");
		Calendar8.VisibleDate = Convert.ToDateTime(pYear + "/08/01");
		Calendar9.VisibleDate = Convert.ToDateTime(pYear + "/09/01");
		Calendar10.VisibleDate = Convert.ToDateTime(pYear + "/10/01");
		Calendar11.VisibleDate = Convert.ToDateTime(pYear + "/11/01");
		Calendar12.VisibleDate = Convert.ToDateTime(pYear + "/12/01");
	}

	protected void _InitField(string pYear)
	{
		Cale_Name.SelectedIndex = -1;
		Cale_Desc.Text = "";
		Cale_Def.Checked = false;
		Cale_WO.SelectedIndex = -1;
		_InitCalendar(pYear);
	}

	protected void _SetEnable()
	{
		Cale_Name.Enabled = true;
		Cale_Desc.Enabled = false;
		Cale_Def.Enabled = false;
		Cale_WO.Enabled = false;
		Cale_Name.Visible = true;
		Cale_Desc.Visible = true;
		Cale_Def.Visible = true;
		Cale_WO.Visible = true;
		btnOpen.Visible = false;
	}

	protected void _SetItemDefaultValue(string Cid)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		int year = DateTime.Now.Year;
		if (!(Cid == ""))
		{
			Convert.ToInt16(Cid);
		}
		else
		{
			Convert.ToInt16("0");
		}
		DIAE_hd_cldMapModel val = new DIAE_hd_cldMapModel();
		DIAE_hd_cldQbeModel val2 = new DIAE_hd_cldQbeModel();
		((GenericQbeModel)val2).OrderBy = "def desc, id asc";
		int pTotal = 0;
		_InitField(year.ToString());
		ddlYear.Items.Clear();
		for (int num = year + 50; num >= year - 5; num--)
		{
			ddlYear.Items.Insert(0, new ListItem(num.ToString(), num.ToString()));
		}
		ddlYear.SelectedValue = year.ToString();
		Cale_Name.Items.Clear();
		_SetEnable();
		IEnumerable<DIAE_hd_cldMapModel> collectionby = DIAE_hd_cldSQLRepository.GetCollectionby(val2, out pTotal);
		if (collectionby != null)
		{
			IEnumerable<ComboItemModel<int, string>> dataSource = from a in collectionby
				orderby a.name
				select new ComboItemModel<int, string>
				{
					Value = a.id,
					Text = a.name
				};
			val = collectionby.FirstOrDefault();
			Cale_Name.DataSource = dataSource;
			Cale_Name.DataBind();
			if (val != null && val.def != "1" && DIAE_hd_cldSQLRepository.SetDefault(val.id).IsCompleted)
			{
				val.def = "1";
			}
			Cale_Name.SelectedValue = val.id.ToString();
			Cale_Name.ToolTip = val.id.ToString();
			Cale_Desc.Text = val.descri;
			Cale_WO.SelectedValue = val.type;
			Cale_Def.Checked = val.def == "1";
			ddlYear_SelectedIndexChanged(ddlYear, null);
		}
		HDDT.Attributes.Add("readonly", "readonly");
		btnC.Attributes.Add("onclick", "hidDiv()");
	}

	protected SelectedDatesCollection setCalendarinit(int i)
	{
		SelectedDatesCollection selectedDates = Calendar1.SelectedDates;
		switch (i)
		{
		case 1:
			selectedDates = Calendar1.SelectedDates;
			break;
		case 2:
			selectedDates = Calendar2.SelectedDates;
			break;
		case 3:
			selectedDates = Calendar3.SelectedDates;
			break;
		case 4:
			selectedDates = Calendar4.SelectedDates;
			break;
		case 5:
			selectedDates = Calendar5.SelectedDates;
			break;
		case 6:
			selectedDates = Calendar6.SelectedDates;
			break;
		case 7:
			selectedDates = Calendar7.SelectedDates;
			break;
		case 8:
			selectedDates = Calendar8.SelectedDates;
			break;
		case 9:
			selectedDates = Calendar9.SelectedDates;
			break;
		case 10:
			selectedDates = Calendar10.SelectedDates;
			break;
		case 11:
			selectedDates = Calendar11.SelectedDates;
			break;
		case 12:
			selectedDates = Calendar12.SelectedDates;
			break;
		}
		selectedDates.Clear();
		return selectedDates;
	}

	protected bool _SetValuebyYear(string pYear, short pCid)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		bool result = false;
		SelectedDatesCollection selectedDates = Calendar1.SelectedDates;
		string e_time = pYear + "-12-31 00:00:00";
		string s_time = pYear + "-01-01 00:00:00";
		_ = DateTime.Now;
		DIAE_hdQbeModel val = new DIAE_hdQbeModel();
		val.id_cld = pCid;
		val.s_time = s_time;
		val.e_time = e_time;
		IEnumerable<DIAE_hdMapModel> enumerable = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int pTotal = 0;
		if (val.id_cld != 0)
		{
			enumerable = DIAE_hdSQLRepository.GetCollectionby(val, out pTotal);
		}
		if (enumerable.Count() > 0)
		{
			result = true;
			for (int i = 1; i <= 12; i++)
			{
				selectedDates = setCalendarinit(i);
				foreach (DIAE_hdMapModel item in enumerable)
				{
					num = item.ts.Year;
					num2 = item.ts.Month;
					num3 = Convert.ToInt16(item.ts.Date.ToString("dd"));
					if (num2 == i)
					{
						selectedDates.Add(new DateTime(num, num2, num3));
					}
				}
			}
		}
		else
		{
			for (int j = 1; j <= 12; j++)
			{
				switch (j)
				{
				case 1:
					selectedDates = Calendar1.SelectedDates;
					break;
				case 2:
					selectedDates = Calendar2.SelectedDates;
					break;
				case 3:
					selectedDates = Calendar3.SelectedDates;
					break;
				case 4:
					selectedDates = Calendar4.SelectedDates;
					break;
				case 5:
					selectedDates = Calendar5.SelectedDates;
					break;
				case 6:
					selectedDates = Calendar6.SelectedDates;
					break;
				case 7:
					selectedDates = Calendar7.SelectedDates;
					break;
				case 8:
					selectedDates = Calendar8.SelectedDates;
					break;
				case 9:
					selectedDates = Calendar9.SelectedDates;
					break;
				case 10:
					selectedDates = Calendar10.SelectedDates;
					break;
				case 11:
					selectedDates = Calendar11.SelectedDates;
					break;
				case 12:
					selectedDates = Calendar12.SelectedDates;
					break;
				}
				selectedDates.Clear();
			}
		}
		return result;
	}

	protected void _SetValue1(string strdate, string strdel)
	{
		SelectedDatesCollection selectedDates = Calendar1.SelectedDates;
		switch (Convert.ToDateTime(strdate).Month.ToString())
		{
		case "12":
			selectedDates = Calendar12.SelectedDates;
			break;
		case "11":
			selectedDates = Calendar11.SelectedDates;
			break;
		case "10":
			selectedDates = Calendar10.SelectedDates;
			break;
		case "7":
			selectedDates = Calendar7.SelectedDates;
			break;
		case "4":
			selectedDates = Calendar4.SelectedDates;
			break;
		case "5":
			selectedDates = Calendar5.SelectedDates;
			break;
		case "3":
			selectedDates = Calendar3.SelectedDates;
			break;
		case "1":
			selectedDates = Calendar1.SelectedDates;
			break;
		case "6":
			selectedDates = Calendar6.SelectedDates;
			break;
		case "8":
			selectedDates = Calendar8.SelectedDates;
			break;
		case "9":
			selectedDates = Calendar9.SelectedDates;
			break;
		case "2":
			selectedDates = Calendar2.SelectedDates;
			break;
		}
		int year = Convert.ToDateTime(strdate).Year;
		int month = Convert.ToDateTime(strdate).Month;
		int day = Convert.ToInt16(Convert.ToDateTime(strdate).Date.ToString("dd"));
		if (strdel == "0")
		{
			selectedDates.Add(new DateTime(year, month, day));
		}
		else
		{
			selectedDates.Remove(new DateTime(year, month, day));
		}
	}

	protected void _SetDetail(CalendarDay _CalDate, TableCell _TbCell)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (_CalDate.IsOtherMonth)
		{
			_TbCell.Text = "&nbsp;";
			_TbCell.BackColor = Color.WhiteSmoke;
		}
		_CalDate.IsSelectable = false;
		DIAE_hdMapModel val = new DIAE_hdMapModel();
		short result = 0;
		if (short.TryParse(Cale_Name.SelectedValue, out result))
		{
			val = DIAE_hdSQLRepository.GetObject(_CalDate.Date, result);
		}
		string text = ((val != null) ? val.cm : "");
		string text2 = "0";
		if (val != null)
		{
			text2 = (val.cm.StartsWith("ND;") ? "2" : ((val.cty == "TW") ? "2" : (_CalDate.IsSelected ? "1" : "0")));
		}
		_TbCell.Attributes.Add("onclick", "gethd('" + _CalDate.Date.ToString("yyyy-MM-dd") + "','" + text2 + "' ,'" + text + "');");
		_TbCell.Attributes.Add("id", _CalDate.Date.Month + "-" + _CalDate.Date.Day + "-" + Common.GetWeekNum(_CalDate.Date));
	}

	protected void _showMsg(string AlertMessage)
	{
		string script = $"alert('{AlertMessage}');";
		ScriptManager.RegisterStartupScript(this, GetType(), "alert", script, addScriptTags: true);
	}

	protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
	{
		_InitCalendar(ddlYear.SelectedValue);
		short result = 0;
		short.TryParse(Cale_Name.SelectedValue, out result);
		bool flag = _SetValuebyYear(ddlYear.SelectedValue, result);
		btnOpen.Visible = !(Cale_WO.SelectedValue == "0") && !flag;
	}

	protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
	{
		_SetDetail(e.Day, e.Cell);
	}

	protected void btnF_Click(object sender, EventArgs e)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		string text = "0";
		string text2 = ((HttpContext.Current.Request.Cookies["lang"] == null) ? "" : HttpContext.Current.Request.Cookies["lang"].Value);
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "en-us";
		}
		DataHandlerCommon._GetXMLNode("Calendar.aspx.xml", "langSuccess", text2);
		string text3 = "";
		new DataTable();
		text3 = DataHandlerDBCommon._GetPMTValue("CTY", vKid);
		DIAE_hdQbeModel val = new DIAE_hdQbeModel();
		int pTotal = 0;
		val.id_cld = Convert.ToInt16(Cale_Name.SelectedValue);
		val.s_time = HDDT.Text + " 00:00:00";
		val.e_time = HDDT.Text + " 23:59:59";
		DIAE_hdSQLRepository.GetCollectionby(val, out pTotal);
		string cm = _GetHolidayDescFromInput(HDCM.Text, int.Parse(HDGP.SelectedValue));
		MessageModel val2 = new MessageModel();
		val2.IsCompleted = true;
		DIAE_hdMapModel val3 = new DIAE_hdMapModel();
		if (pTotal != 0)
		{
			if (int.Parse(HDGP.SelectedValue) >= 1)
			{
				val3.kid = vKid;
				val3.ts = Convert.ToDateTime(HDDT.Text + " 00:00:00");
				val3.cm = cm;
				val3.id_cld = Convert.ToInt16(Cale_Name.SelectedValue);
				val3.cty = "";
				val2 = DIAE_hdSQLRepository.Modify(val3);
				text = "0";
			}
			else
			{
				val2 = DIAE_hdSQLRepository.Delete(HDDT.Text + " 00:00:00", Convert.ToInt16(Cale_Name.SelectedValue));
				text = "1";
			}
		}
		else if (int.Parse(HDGP.SelectedValue) >= 1)
		{
			val3.kid = vKid;
			val3.ts = Convert.ToDateTime(HDDT.Text + " 00:00:00");
			val3.cm = cm;
			val3.id_cld = Convert.ToInt16(Cale_Name.SelectedValue);
			val3.cty = text3;
			val2 = DIAE_hdSQLRepository.Create(val3);
			text = "0";
		}
		else
		{
			text = "1";
		}
		if (val2.IsCompleted)
		{
			Page.ClientScript.RegisterStartupScript(GetType(), "body", "showSuccess()", addScriptTags: true);
		}
		else
		{
			base.ClientScript.RegisterStartupScript(typeof(Page), "body", "<script language='javascript'>$('#hdsetting1').hide();</script>");
		}
		_SetValue1(HDDT.Text, text);
	}

	protected string _GetHolidayDescFromInput(string holidayDesc, int dayType)
	{
		if (dayType == 0)
		{
			return holidayDesc;
		}
		string result = "WE;" + holidayDesc;
		if (dayType == 2)
		{
			result = "ND;" + holidayDesc;
		}
		return result;
	}

	protected void Cale_Name_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool flag = true;
		short num = Convert.ToInt16(Cale_Name.SelectedValue);
		DIAE_hd_cldMapModel val = DIAE_hd_cldSQLRepository.GetObject(num);
		if (val != null)
		{
			Cale_Desc.Text = val.descri;
			Cale_Def.Checked = val.def == "1";
			Cale_WO.SelectedValue = val.type;
			flag = _SetValuebyYear(ddlYear.SelectedValue, num);
		}
		Cale_Name.ToolTip = Cale_Name.SelectedValue;
		btnOpen.Visible = !(Cale_WO.SelectedValue == "0") && !flag;
		Thread.Sleep(1000);
		Page.ClientScript.RegisterStartupScript(GetType(), "body", "$.unblockUI();", addScriptTags: true);
	}

	protected void btnOpen_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		IEnumerable<DIAE_hdMapModel> enumerable = DataHandlerCommon._ReturnHoliday(Convert.ToInt32(ddlYear.SelectedValue), Cale_WO.SelectedValue);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			foreach (DIAE_hdMapModel item in enumerable)
			{
				SqlCommand sqlCommand = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}) values (@{1}, @{2}, @{3}, @{4}, @{5})", "DIAE_hd", "ts", CmFieldName, CtyFieldName, "kid", "id_cld"), sqlConnection);
				sqlCommand.Parameters.AddWithValue("ts", item.ts);
				sqlCommand.Parameters.AddWithValue(CmFieldName, item.cm);
				sqlCommand.Parameters.AddWithValue(CtyFieldName, item.cty);
				sqlCommand.Parameters.AddWithValue("id_cld", Cale_Name.SelectedValue);
				sqlCommand.Parameters.AddWithValue("kid", vKid);
				sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
				sqlCommand.ExecuteNonQuery();
				sqlTransaction.Commit();
				btnOpen.Visible = false;
				_SetValuebyYear(ddlYear.SelectedValue, Convert.ToInt16(Cale_Name.SelectedValue));
			}
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}
}
