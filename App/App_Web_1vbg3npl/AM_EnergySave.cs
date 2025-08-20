using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using Dapper;
using DiaConst;
using Newtonsoft.Json.Linq;
using Npgsql;
using OfficeOpenXml;

public class AM_EnergySave : Page, IRequiresSessionState
{
	protected HiddenField csrftoken;

	protected HiddenField HidPrivLevel;

	protected HtmlForm form1;

	private static string cnn_str = "";

	public static string strICS = "";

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
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
		}
		Page.Header.DataBind();
		cnn_str = DaoConst.ConnString;
		HttpCookie httpCookie = HttpContext.Current.Request.Cookies["_lang"];
		if (httpCookie == null && (string)Session["LoginUser"] == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type=text/javascript>");
			stringBuilder.AppendFormat("window.parent.location.href='{0}'</script>", VirtualPathUtility.ToAbsolute("~/Login.aspx"));
			base.Response.Write(stringBuilder.ToString());
		}
		else if (base.Request.Url.Query != "")
		{
			string data = base.Request.QueryString["data"];
			if ((base.Request.QueryString["exp"] ?? string.Empty) == "1")
			{
				ExportEPPlus(data);
			}
		}
	}

	[WebMethod]
	[ScriptMethod]
	public static string SetPFEXFile(string data)
	{
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Expected O, but got Unknown
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Expected O, but got Unknown
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Expected O, but got Unknown
		string result = "[]";
		string text = "";
		string pError = "";
		string text2 = "";
		string text3 = "";
		try
		{
			dynamic val = JObject.Parse(data);
			string text4 = val.pid;
			_ = (string)val.filename;
			string text5 = val.datetp;
			string[] array = Convert.ToString(val.xid).Split(',');
			_ = (string[])Convert.ToString(val.xname).Split(',');
			string[] array2 = Convert.ToString(val.coef).Split(',');
			string text6 = DataHandlerCommon.GetWebConfigSetting("APPath", out pError) + "UploadFile\\CSV\\";
			ExcelPackage val2 = new ExcelPackage(new FileInfo(text6 + val.filename));
			try
			{
				ExcelWorkbook workbook = val2.Workbook;
				if (workbook != null)
				{
					if (workbook.Worksheets.Count <= 0)
					{
						return result;
					}
					ExcelWorksheet val3 = ((IEnumerable<ExcelWorksheet>)workbook.Worksheets).First();
					int row = val3.Dimension.Start.Row;
					int row2 = val3.Dimension.End.Row;
					int column = val3.Dimension.Start.Column;
					int column2 = val3.Dimension.End.Column;
					row = 2;
					ExcelRange source = val3.Cells[1, column, 1, column2];
					if (((IEnumerable<ExcelRangeBase>)source).Count() - 1 != array.Length)
					{
						throw new Exception("Wrong File format");
					}
					for (int i = row; i <= row2; i++)
					{
						if (!((IEnumerable<ExcelRangeBase>)source).Any((ExcelRangeBase c) => !string.IsNullOrEmpty(c.Text)))
						{
							continue;
						}
						text2 = ((ExcelRangeBase)val3.Cells[i, 1]).Text.Replace("/", "-");
						DynamicParameters val4 = new DynamicParameters();
						for (int num = 0; num < array.Length; num++)
						{
							text3 = ((ExcelRangeBase)val3.Cells[i, num + 2]).Text;
							if (IsNumeric(text3) && IsNumeric(array2[num]) && DateTime.TryParse(text2, out var _))
							{
								double? num2 = 0.0;
								new DataTable();
								text2 = ((text5 == "H") ? DateTime.Parse(text2).ToString("yyyy-MM-dd HH:00:00") : DateTime.Parse(text2).ToString("yyyy-MM-dd"));
								num2 = ((!(array2[num] != "") || !(array[num] != "")) ? ((double?)null) : (num2 + Math.Round(Convert.ToDouble(text3) * Convert.ToDouble(array2[num]), 2)));
								val4 = new DynamicParameters();
								using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
								text = "Insert into DIAE_pf_ex ( pfid , date , data , reg_ind_id , data_cal ) Values (@pfid,@date,@data,@reg_ind_id,@data_cal)";
								val4.Add("pfid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
								val4.Add("date", (object)text2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
								val4.Add("data", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
								val4.Add("reg_ind_id", (object)array[num], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
								val4.Add("data_cal", (object)num2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
								SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val4, (IDbTransaction)null, (int?)null, (CommandType?)null);
							}
						}
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
		return result;
	}

	private void ExportEPPlus(string data)
	{
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Expected O, but got Unknown
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			string text = "D";
			string[] array = new string[0];
			dynamic val = JObject.Parse(data);
			if (val.sdate != "" && val.edate != "")
			{
				string s = val.sdate;
				string s2 = val.edate;
				dateTime = DateTime.Parse(s);
				dateTime2 = DateTime.Parse(s2);
			}
			if (val.datetp != "")
			{
				text = val.datetp;
			}
			if (val.indnm != "")
			{
				array = ((string)val.indnm).Split(',');
			}
			ExcelPackage val2 = new ExcelPackage();
			ExcelWorksheet val3 = val2.Workbook.Worksheets.Add("Sheet1");
			_ = ((ExcelRangeBase)val3.Cells[1, 1]).Style.HorizontalAlignment;
			((ExcelRangeBase)val3.Cells[1, 1]).AutoFitColumns();
			val3.Column(1).Style.Locked = true;
			((ExcelRangeBase)val3.Cells[1, 1]).Value = "Date";
			for (int i = 1; i <= array.Length; i++)
			{
				((ExcelRangeBase)val3.Cells[1, i + 1]).Value = array[i - 1];
			}
			TimeSpan timeSpan = dateTime2 - dateTime;
			for (int j = 0; j <= timeSpan.Days; j++)
			{
				if (!(text == "D"))
				{
					if (text == "H")
					{
						for (int k = 0; k < 24; k++)
						{
							((ExcelRangeBase)val3.Cells[j * 24 + k + 2, 1]).Value = dateTime.AddDays(j).AddHours(k).ToString("yyyy-MM-dd HH:00:00");
						}
					}
				}
				else
				{
					((ExcelRangeBase)val3.Cells[j + 2, 1]).Value = dateTime.AddDays(j).ToString("yyyy-MM-dd");
				}
			}
			base.Response.Clear();
			base.Response.AddHeader("content-disposition", "attachment; filename=Performance.xlsx");
			base.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			base.Response.BinaryWrite(val2.GetAsByteArray());
			base.Response.End();
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
	}

	public static bool IsNumeric(string strNumber)
	{
		if (strNumber == "")
		{
			return false;
		}
		return !new Regex("[^0-9.-]").IsMatch(strNumber);
	}
}
