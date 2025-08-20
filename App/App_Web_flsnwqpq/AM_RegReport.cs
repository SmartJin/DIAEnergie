using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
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
using AuthorizeR;
using DiaConst;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;

public class AM_RegReport : Page, IRequiresSessionState
{
	public class dataModel
	{
		public string name { get; set; }

		public string tagtp { get; set; }

		public string tagid { get; set; }

		public string kid { get; set; }

		public string model { get; set; }

		public string yname { get; set; }

		public string xname { get; set; }

		public string indtplst { get; set; }

		public string indlst { get; set; }
	}

	public class dataModel_Edit
	{
		public string name { get; set; }

		public string tagtp { get; set; }

		public string tagid { get; set; }

		public string kid { get; set; }

		public string model { get; set; }

		public string yname { get; set; }

		public string xname { get; set; }

		public string indtplst { get; set; }

		public string indlst { get; set; }

		public int reg_id { get; set; }
	}

	public class RegModel
	{
		public string reg_id { get; set; }
	}

	protected HiddenField csrftoken;

	protected HtmlForm csrfForm;

	private static string cnn_str = "";

	public static string strICS = DaoConst.KidValue;

	private static readonly string connString = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType());

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	[DllImport("LinearRegressionDLL.dll", CharSet = CharSet.Ansi)]
	public static extern int MultipleRegression([In][Out] double[,] data, int rows, int cols, [In][Out] double[] Answer, [In][Out] double[] SquarePoor);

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
		Page.Header.DataBind();
		HttpCookie httpCookie = HttpContext.Current.Request.Cookies["_lang"];
		if (httpCookie == null && (string)Session["LoginUser"] == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type=text/javascript>");
			stringBuilder.AppendFormat("window.parent.location.href='{0}'</script>", VirtualPathUtility.ToAbsolute("~/Login.aspx"));
			base.Response.Write(stringBuilder.ToString());
		}
		else
		{
			cnn_str = DaoConst.ConnString;
		}
	}

	public static bool _ISAuth(MethodBase m)
	{
		bool result = false;
		if (((AuthRMethodAttribute)m.GetCustomAttributes(typeof(AuthRMethodAttribute), inherit: true)[0])._isauth)
		{
			result = true;
		}
		return result;
	}

	[AuthRMethod("AM/AM_RegReport.aspx", 2)]
	[WebMethod]
	[ScriptMethod]
	public static string ReadReg()
	{
		string result = "[]";
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		try
		{
			return DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetAll());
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

	[WebMethod]
	[ScriptMethod]
	public static string ReadRegf(int reg_id)
	{
		string text = "[]";
		if (reg_id == 0)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		try
		{
			return DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetCollectionF(reg_id));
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

	[WebMethod]
	[ScriptMethod]
	public static string ReadREGbyID(int reg_id)
	{
		string text = "[]";
		if (reg_id == 0)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		try
		{
			return DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetCollectionby(reg_id));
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

	[WebMethod]
	[ScriptMethod]
	public static string ReadRegIND(int reg_id)
	{
		string text = "[]";
		if (reg_id == 0)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		try
		{
			return DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetCollectionIND(reg_id));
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

	[WebMethod]
	[ScriptMethod]
	public static string ReadChart(string data)
	{
		string text = "";
		try
		{
			dynamic val = JObject.Parse(data);
			IREG_WAPI iREG_WAPI = ((!(val.model == "COP")) ? new REG_LINEAR(data, strICS) : new REG_COP(data, strICS));
			text = iREG_WAPI.GetFormula();
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
		return "[" + text + "]";
	}

	[WebMethod]
	[ScriptMethod]
	public static string ReadChartData(string data)
	{
		string text = "";
		try
		{
			dynamic val = JObject.Parse(data);
			IREG_WAPI iREG_WAPI = ((!(val.model == "COP")) ? new REG_LINEAR(data, strICS) : new REG_COP(data, strICS));
			text = iREG_WAPI.GetChartData();
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
		return "[" + text + "]";
	}

	[AuthRMethod("AM/AM_RegReport.aspx", 2)]
	[WebMethod]
	[ScriptMethod]
	public static string ReadEstimate(string data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Expected O, but got Unknown
		//IL_0cdc: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		new DataTable();
		string text = "";
		new JObject();
		DataRow dataRow = null;
		try
		{
			dynamic val = JObject.Parse(data);
			string s = val.sdate;
			string s2 = val.edate;
			string text2 = val.datetp;
			string text3 = val.DTid;
			string text4 = val.DTp;
			string text5 = val.INDTid;
			string text6 = val.INDTp;
			string kid = val.kid;
			string kid2 = val.kid;
			DateTime dateTime = DateTime.Parse(s);
			DateTime dateTime2 = DateTime.Parse(s2);
			long num = 0L;
			dataTable3 = new DataTable();
			dataTable3.Columns.Add("Dependent", typeof(string));
			dataTable3.Columns.Add("INDependent", typeof(string));
			dataTable3.Columns.Add("ts", typeof(string));
			if (!(text2 == "H"))
			{
				if (text2 == "D")
				{
					num = (dateTime2.Ticks / 10000L - dateTime.Ticks / 10000L) / 86400000L;
					for (int i = 0; i <= num; i++)
					{
						DataRow dataRow2 = null;
						dataRow2 = dataTable3.NewRow();
						dataRow2[0] = null;
						dataRow2[1] = null;
						dataRow2[2] = dateTime.AddDays(i).ToString("yyyy/MM/dd");
						dataTable3.Rows.Add(dataRow2);
					}
				}
			}
			else
			{
				num = (dateTime2.AddDays(1.0).Ticks / 10000L - dateTime.Ticks / 10000L) / 3600000L;
				for (int j = 0; j <= num; j++)
				{
					DataRow dataRow3 = null;
					dataRow3 = dataTable3.NewRow();
					dataRow3[0] = null;
					dataRow3[1] = null;
					dataRow3[2] = dateTime.AddHours(j).ToString("yyyy/MM/dd HH:mm:ss");
					dataTable3.Rows.Add(dataRow3);
				}
			}
			IHICT_History iHICT_History = new HICT_Tag(int.Parse(text3), kid);
			if (text4 == "LOOP")
			{
				iHICT_History = new HICT_Loop(text3, kid, "");
			}
			string tlnm = ((text2 == "H") ? "D" : "M");
			string text7 = ((text2 == "H") ? "yyyy/MM/dd HH:mm:ss" : "yyyy/MM/dd");
			DateTime result = default(DateTime);
			string text8 = iHICT_History._GetData(dateTime.ToString("yyyy/MM/dd"), dateTime2.ToString("yyyy/MM/dd") + " 23:59:59", tlnm);
			dataTable = new DataTable
			{
				Columns = 
				{
					{
						"Dependent",
						typeof(string)
					},
					{
						"ts",
						typeof(string)
					}
				}
			};
			dataRow = null;
			foreach (JObject item in ((JToken)JArray.Parse(text8)).Children<JObject>())
			{
				dataRow = dataTable.NewRow();
				dataRow[0] = ((object)item["result"]).ToString();
				if (DateTime.TryParse(((object)item["ts"]).ToString(), out result))
				{
					dataRow[1] = result.ToString(text7);
					dataTable.Rows.Add(dataRow);
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				MergeSqlTable(dataTable, dataTable3);
				DataView defaultView = dataTable.DefaultView;
				defaultView.Sort = "ts asc";
				dataTable = defaultView.ToTable();
			}
			IHICT_History iHICT_History2 = new HICT_Tag(int.Parse(text5), kid2);
			if (text6 == "LOOP")
			{
				iHICT_History2 = new HICT_Loop(text5, kid2, "");
			}
			string text9 = iHICT_History2._GetData(dateTime.ToString("yyyy/MM/dd"), dateTime2.ToString("yyyy/MM/dd") + " 23:59:59", tlnm);
			dataTable2 = new DataTable
			{
				Columns = 
				{
					{
						"INDependent",
						typeof(string)
					},
					{
						"ts",
						typeof(string)
					}
				}
			};
			dataRow = null;
			foreach (JObject item2 in ((JToken)JArray.Parse(text9)).Children<JObject>())
			{
				dataRow = dataTable2.NewRow();
				dataRow[0] = ((object)item2["result"]).ToString();
				if (DateTime.TryParse(((object)item2["ts"]).ToString(), out result))
				{
					dataRow[1] = result.ToString(text7);
					dataTable2.Rows.Add(dataRow);
				}
			}
			if (dataTable2.Rows.Count > 0)
			{
				MergeSqlTable(dataTable2, dataTable3);
				DataView defaultView2 = dataTable2.DefaultView;
				defaultView2.Sort = "ts asc";
				dataTable2 = defaultView2.ToTable();
			}
			double[] array = new double[dataTable3.Rows.Count];
			double[] array2 = new double[dataTable3.Rows.Count];
			double a = 0.0;
			double b = 0.0;
			double r = 0.0;
			if (dataTable3.Rows.Count > 0)
			{
				for (int k = 0; k <= dataTable3.Rows.Count - 1; k++)
				{
					DataRow[] array3 = (dataTable.Columns.Contains("ts") ? dataTable.Select(string.Concat("ts='", dataTable3.Rows[k]["ts"], "'")) : null);
					DataRow[] array4 = (dataTable2.Columns.Contains("ts") ? dataTable2.Select(string.Concat("ts='", dataTable3.Rows[k]["ts"], "'")) : null);
					if (array3 != null && array4 != null)
					{
						DataRow[] array5 = array3;
						foreach (DataRow dataRow4 in array5)
						{
							dataTable3.Rows[k]["Dependent"] = dataRow4["Dependent"];
						}
						array5 = array4;
						foreach (DataRow dataRow5 in array5)
						{
							dataTable3.Rows[k]["INDependent"] = dataRow5["INDependent"];
						}
					}
				}
				for (int m = 0; m <= dataTable3.Rows.Count - 1; m++)
				{
					if (Convert.IsDBNull(dataTable3.Rows[m]["INDependent"]))
					{
						array[m] = 0.0;
					}
					else if (dataTable3.Rows[m]["INDependent"].ToString().Trim() == "")
					{
						array[m] = 0.0;
					}
					else
					{
						array[m] = Convert.ToDouble(dataTable3.Rows[m]["INDependent"]);
					}
					if (Convert.IsDBNull(dataTable3.Rows[m]["Dependent"]))
					{
						array2[m] = 0.0;
					}
					else if (dataTable3.Rows[m]["Dependent"].ToString().Trim() == "")
					{
						array2[m] = 0.0;
					}
					else
					{
						array2[m] = Convert.ToDouble(dataTable3.Rows[m]["Dependent"]);
					}
				}
				LeastSquare(dataTable3.Rows.Count, array, array2, out a, out b, out r);
			}
			JObject val2 = new JObject();
			((JContainer)val2).Add((object)new JProperty("Corr", (object)Math.Round(r, 2)));
			text = ((object)val2).ToString();
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception ex2)
		{
			HttpContext.Current.Application.Set($"_DIAEXP_{ex2.GetHashCode()}", ex2);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			HttpContext.Current.Response.Redirect(Path.Combine("~", string.Format(format, ex2.GetHashCode())), endResponse: false);
		}
		return "[" + text + "]";
	}

	[AuthRMethod("AM/AM_RegReport.aspx", 1)]
	[WebMethod]
	[ScriptMethod]
	public static string InsertReg(string data)
	{
		string result = "[]";
		new DataTable();
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		try
		{
			dataModel dataModel = DataHandlerCommon.ConvertToJsonObject<dataModel>(data);
			string value = $"{DateTime.Now:yyyy-MM-dd}";
			SqlConnection sqlConnection = new SqlConnection(connString);
			SqlCommand sqlCommand = new SqlCommand("Insert into DIAE_reg  ( name , tagtp , tagid , kid , sdate , edate , model, yname, ts ) values ( @name , @tagtp ,@tagid ,@kid ,@sdate , @edate ,@model ,@yname, @ts);  select scope_identity();", sqlConnection);
			sqlCommand.Parameters.AddWithValue("name", dataModel.name);
			sqlCommand.Parameters.AddWithValue("tagtp", dataModel.tagtp);
			sqlCommand.Parameters.AddWithValue("tagid", dataModel.tagid);
			sqlCommand.Parameters.AddWithValue("kid", dataModel.kid);
			sqlCommand.Parameters.AddWithValue("sdate", value);
			sqlCommand.Parameters.AddWithValue("edate", value);
			sqlCommand.Parameters.AddWithValue("model", dataModel.model);
			sqlCommand.Parameters.AddWithValue("yname", dataModel.yname);
			sqlCommand.Parameters.AddWithValue("ts", $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Open();
			SqlTransaction sqlTransaction = null;
			try
			{
				sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
				long num = Convert.ToInt64(sqlCommand.ExecuteScalar());
				string indlst = dataModel.indlst;
				string indtplst = dataModel.indtplst;
				string xname = dataModel.xname;
				string[] array = indlst.Split(',');
				string[] array2 = indtplst.Split(',');
				string[] array3 = xname.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					SqlCommand sqlCommand2 = new SqlCommand(string.Format("Insert into DIAE_reg_ind ({0}, {1}, {2}, {3}, {4}) values (@{0},@{1}, @{2}, @{3}, @{4})", "reg_id", "tagtp", "tagid", "xname", "kid"), sqlConnection);
					sqlCommand2.Parameters.AddWithValue("reg_id", num);
					sqlCommand2.Parameters.AddWithValue("tagtp", array2[i]);
					sqlCommand2.Parameters.AddWithValue("tagid", array[i]);
					sqlCommand2.Parameters.AddWithValue("xname", array3[i]);
					sqlCommand2.Parameters.AddWithValue("kid", strICS);
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
				sqlTransaction.Commit();
				return result;
			}
			catch (Exception ex)
			{
				sqlTransaction?.Rollback();
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
				throw new Exception("Insert Regresssion Error");
			}
			finally
			{
				sqlConnection.Close();
				sqlConnection.Dispose();
			}
		}
		catch (NpgsqlException ex2)
		{
			throw ex2;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [InsertEGLP]", innerException);
		}
	}

	[AuthRMethod("AM/AM_RegReport.aspx", 1)]
	[WebMethod]
	[ScriptMethod]
	public static string InsertRegf(string data)
	{
		string result = "[]";
		string text = "";
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		string pError = "";
		try
		{
			dynamic val = JObject.Parse(data);
			text = string.Format("Update DIAE_reg Set   sdate = N'{0}' , edate = N'{1}' , datetp = N'{2}' , ts = '{3}'  where sn = N'{4}' ", string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(val.sdate)), string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(val.edate)), val.datetp, $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}", val.reg_id);
			if (ADODBInterface.ExcuteSQL(cnn_str, text, out pError) < 0)
			{
				throw new Exception("Edit Regresssion Error");
			}
			text = string.Format("delete FROM DIAE_reg_f WHERE reg_id ='{0}'", val.reg_id);
			ADODBInterface.ExcuteSQL(cnn_str, text, out pError);
			text = string.Format("Insert into DIAE_reg_f  ( reg_id , formula , coefficient , constant ,verify_r , verify_f , digcoef) Values ( '{0}' , N'{1}' , N'{2}' , N'{3}' , N'{4}' , N'{5}' ,N'{6}')", val.reg_id, val.formula, val.coefficient, val.constant, val.verify_r, val.verify_f, val.digcoef);
			ADODBInterface.ExcuteSQL(cnn_str, text, out pError);
			return result;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [InsertEGLP]", innerException);
		}
	}

	[AuthRMethod("AM/AM_RegReport.aspx", 1)]
	[WebMethod]
	[ScriptMethod]
	public static string EditReg(string data)
	{
		string result = "[]";
		string text = "";
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		try
		{
			dataModel_Edit dataModel_Edit = DataHandlerCommon.ConvertToJsonObject<dataModel_Edit>(data);
			_ = $"{DateTime.Now:yyyy-MM-dd}";
			text = "Update DIAE_reg Set   name = @name , tagtp = @tagtp , tagid =@tagid , kid =@kid , model=@model, yname=@yname , ts = @ts  where sn = @sn ";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("@name", dataModel_Edit.name);
			dictionary.Add("@tagtp", dataModel_Edit.tagtp);
			dictionary.Add("@tagid", dataModel_Edit.tagid);
			dictionary.Add("@kid", dataModel_Edit.kid);
			dictionary.Add("@model", dataModel_Edit.model);
			dictionary.Add("@yname", dataModel_Edit.yname);
			dictionary.Add("@ts", $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
			dictionary.Add("@sn", dataModel_Edit.reg_id.ToString());
			if (ADODB_MSSQL.ExecuteSqlWithParameters(connString, text, dictionary) < 0)
			{
				throw new Exception("Edit Regresssion Error");
			}
			text = "delete FROM DIAE_reg_ind WHERE reg_id =@reg_id";
			dictionary = new Dictionary<string, string>();
			dictionary.Add("@reg_id", dataModel_Edit.reg_id.ToString());
			ADODB_MSSQL.ExecuteSqlWithParameters(connString, text, dictionary);
			string indlst = dataModel_Edit.indlst;
			string indtplst = dataModel_Edit.indtplst;
			string xname = dataModel_Edit.xname;
			string[] array = indlst.Split(',');
			string[] array2 = indtplst.Split(',');
			string[] array3 = xname.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				text = "Insert into DIAE_reg_ind   ( reg_id,tagtp,tagid,xname,kid) Values ( @reg_id , @tagtp ,@tagid ,@xname, @kid)";
				dictionary = new Dictionary<string, string>();
				dictionary.Add("@reg_id", dataModel_Edit.reg_id.ToString());
				dictionary.Add("@tagtp", array2[i]);
				dictionary.Add("@tagid", array[i]);
				dictionary.Add("@xname", array3[i]);
				dictionary.Add("@kid", strICS);
				ADODB_MSSQL.ExecuteSqlWithParameters(connString, text, dictionary);
			}
			return result;
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [EditReg]", innerException);
		}
	}

	[AuthRMethod("AM/AM_RegReport.aspx", 1)]
	[WebMethod]
	[ScriptMethod]
	public static string DeleteReg(string data)
	{
		string result = "[]";
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		try
		{
			RegModel regModel = DataHandlerCommon.ConvertToJsonObject<RegModel>(data);
			int result2 = 0;
			int.TryParse(regModel.reg_id, out result2);
			if (result2 == 0)
			{
				return result;
			}
			DIAE_regSQLRepository.Delete(result2);
			return result;
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [DeleteReg]", innerException);
		}
	}

	protected static string DT_To_Json(DataTable dt)
	{
		if (dt.Rows.Count == 0)
		{
			DataRow row = dt.NewRow();
			dt.Rows.Add(row);
		}
		return JsonConvert.SerializeObject((object)dt, (Formatting)1);
	}

	public static DataTable MergeSqlTable(DataTable Sqldt, DataTable Inidt)
	{
		RemoveDuplicateRows(Sqldt, "ts");
		Inidt.PrimaryKey = new DataColumn[1] { Inidt.Columns["ts"] };
		if (Sqldt.Rows.Count != 0)
		{
			try
			{
				Sqldt.Merge(Inidt, preserveChanges: true);
			}
			catch (Exception ex)
			{
				Sqldt = Inidt;
				HttpContext.Current.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
				string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
				HttpContext.Current.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
			}
		}
		else
		{
			Sqldt = Inidt;
		}
		DataView defaultView = Sqldt.DefaultView;
		defaultView.Sort = "ts asc";
		Sqldt = defaultView.ToTable();
		return Sqldt;
	}

	public static DataTable RemoveDuplicateRows(DataTable dTable, string colName)
	{
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row2 in dTable.Rows)
		{
			if (hashtable.Contains(row2[colName]))
			{
				arrayList.Add(row2);
			}
			else
			{
				hashtable.Add(row2[colName], string.Empty);
			}
		}
		foreach (DataRow item in arrayList)
		{
			dTable.Rows.Remove(item);
		}
		return dTable;
	}

	public static bool IsNumeric(string strNumber)
	{
		if (strNumber == "")
		{
			return false;
		}
		return !new Regex("[^0-9.-]").IsMatch(strNumber);
	}

	public static void LeastSquare(int n, double[] x, double[] y, out double a, out double b, out double r)
	{
		a = 0.0;
		b = 0.0;
		r = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		for (int i = 0; i < n; i++)
		{
			num += x[i];
			num2 += y[i];
			num3 += x[i] * y[i];
			num4 += x[i] * x[i];
			num5 += y[i] * y[i];
		}
		double num6 = (double)n * num4 - num * num;
		if (num6 != 0.0)
		{
			a = Math.Round(((double)n * num3 - num * num2) / num6, 2);
			b = Math.Round((num2 * num4 - num * num3) / num6, 2);
			r = Math.Round((num3 - num * num2 / (double)n) / Math.Sqrt((num4 - num * num / (double)n) * (num5 - num2 * num2 / (double)n)), 2);
			Math.Round(b * b * (num4 - (double)n * Math.Round(num / (double)n, 3) * Math.Round(num / (double)n, 3)), 3);
			Math.Round(num5 - (double)n * Math.Round(num2 / (double)n, 3) * Math.Round(num2 / (double)n, 3), 3);
		}
	}
}
