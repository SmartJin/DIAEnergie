using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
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
using AuthorizeR;
using DiaConst;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;

public class SysEnergyloop : Page, IRequiresSessionState
{
	public class Tree
	{
		private string cnstr = DaoConst.ConnString;

		public int NodeID { get; set; }

		public int ParentID { get; set; }

		public string NodeName { get; set; }

		public bool isHaveChild()
		{
			bool result = false;
			string text = "";
			string pError = "";
			new DataTable();
			try
			{
				text = ("select * from DIAE_energytype where parent=" + NodeID) ?? "";
				if (ADODBInterface.OpenDataTable(cnstr, text, out pError).Rows.Count > 0)
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public IList<Tree> getChild()
		{
			IList<Tree> list = new List<Tree>();
			string text = "";
			string pError = "";
			new DataTable();
			try
			{
				text = ("select * from DIAE_energytype where parent=" + NodeID) ?? "";
				foreach (DataRow row in ADODBInterface.OpenDataTable(cnstr, text, out pError).Rows)
				{
					Tree tree = new Tree();
					tree.NodeID = int.Parse(row["egy_id"].ToString());
					tree.NodeName = row["name"].ToString();
					tree.ParentID = int.Parse(row["parent"].ToString());
					list.Add(tree);
				}
				return list;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public bool isHaveChild_H()
		{
			bool result = false;
			string text = "";
			string pError = "";
			new DataTable();
			try
			{
				text = ("select * from DIAE_hierarchy where parent=" + NodeID) ?? "";
				if (ADODBInterface.OpenDataTable(cnstr, text, out pError).Rows.Count > 0)
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public IList<Tree> getChild_H()
		{
			IList<Tree> list = new List<Tree>();
			string text = "";
			string pError = "";
			new DataTable();
			try
			{
				text = ("select * from DIAE_hierarchy where parent=" + NodeID) ?? "";
				foreach (DataRow row in ADODBInterface.OpenDataTable(cnstr, text, out pError).Rows)
				{
					Tree tree = new Tree();
					tree.NodeID = int.Parse(row["hier_id"].ToString());
					tree.NodeName = row["name"].ToString();
					tree.ParentID = int.Parse(row["parent"].ToString());
					list.Add(tree);
				}
				return list;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}

	private static string cnn_str = DaoConst.ConnString;

	private static string strKid = DaoConst.KidValue;

	private static short[] Authority_hier;

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected HiddenField csrftoken;

	protected HtmlForm csrfForm1;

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
		try
		{
			string text = (string)Session["LoginUser"];
			if (string.IsNullOrEmpty(text))
			{
				cnn_str = "";
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<script type=text/javascript>");
				stringBuilder.AppendFormat("window.parent.location.href='{0}'</script>", VirtualPathUtility.ToAbsolute("~/Login.aspx"));
				base.Response.Write(stringBuilder.ToString());
			}
			else
			{
				Authority_hier = DIAE_privgrpSQLRepository.GetHierList(text, strKid).ToArray();
			}
		}
		catch (Exception ex)
		{
			base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
			string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
			base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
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

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	public static string getAntiForgeryToken()
	{
		string text = default(string);
		string text2 = default(string);
		AntiForgery.GetTokens((string)null, ref text, ref text2);
		return text + ":" + text2;
	}

	[AuthRMethod("SysEnergyloop.aspx", 2)]
	[WebMethod]
	[ScriptMethod]
	public static string ReadEGLP()
	{
		string result = "[]";
		string text = "";
		DataTable dataTable = new DataTable();
		new DataTable();
		string text2 = "";
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		if (string.Join(",", Authority_hier) == "")
		{
			return result;
		}
		try
		{
			text = $"select DIAE_eq.eqnm as eqnm ,DIAE_eq.del as eq_del,DIAE_tag.del as tag_del, DIAE_tag.tagnm as tagnm,DIAE_tag.un as un, DIAE_eq.cm  as cm, loop_id, is_loop, egy_id, DIAE_loopmap.hier_id as hier_id from DIAE_loopmap left join DIAE_tag on DIAE_loopmap.tid=DIAE_tag.tid left join DIAE_eq on DIAE_loopmap.eid=DIAE_eq.eid order by is_loop";
			string pError = "";
			dataTable = ADODBInterface.OpenDataTable(cnn_str, text, out pError);
			if (dataTable.Rows.Count <= 0)
			{
				return result;
			}
			text2 = string.Format("hier_id in ({0})", string.Join(",", Authority_hier));
			if (dataTable.Select(text2).Length == 0)
			{
				return result;
			}
			return DT_To_Json(dataTable.Select(text2).CopyToDataTable());
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [ReadEGLP]", innerException);
		}
	}

	[AuthRMethod("SysEnergyloop.aspx", 2)]
	[WebMethod]
	[ScriptMethod]
	public static string ReadEGLPbyID(string lid)
	{
		string result = "[]";
		string text = "";
		new DataTable();
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		string text2 = "";
		text2 = ((lid == "") ? "" : ("where loop_id=" + lid + " "));
		try
		{
			text = string.Format("select * from DIAE_loopmap " + text2);
			string pError = "";
			return DT_To_Json(ADODBInterface.OpenDataTable(cnn_str, text, out pError));
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [ReadEGLPbyID]", innerException);
		}
	}

	[AuthRMethod("SysEnergyloop.aspx", 2)]
	[WebMethod]
	[ScriptMethod]
	public static string ReadEGLPbyHier(string hier_id)
	{
		string result = "[]";
		string text = "";
		new DataTable();
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		if (hier_id == "")
		{
			return result;
		}
		string text2 = "";
		text2 = " and hier_id=" + hier_id + " ";
		try
		{
			text = string.Format("select * from DIAE_loopmap inner join  DIAE_eq on DIAE_loopmap.eid=DIAE_eq.eid  where DIAE_loopmap.is_loop='0' and DIAE_eq.del='0' " + text2);
			string pError = "";
			return DT_To_Json(ADODBInterface.OpenDataTable(cnn_str, text, out pError));
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [ReadEGLPbyHier]", innerException);
		}
	}

	[AuthRMethod("SysEnergyloop.aspx", 1)]
	[WebMethod]
	[ScriptMethod]
	public static string InsertEGLP(string data)
	{
		string result = "[]";
		string text = "";
		dynamic val = JObject.Parse(data);
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		try
		{
			text = string.Format("Insert into DIAE_loopmap  ( is_loop , egy_id , hier_id , eid , tid , kid , ts )Values ( {0} , {1} , {2} , {3} , {4} , {5} , {6} )", val.is_loop, val.egy_id, val.hier_id, val.eid, val.tid, Common._Addquotation(strKid), Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}"));
			string pError = "";
			ADODBInterface.ExcuteSQL(cnn_str, text, out pError);
			return result;
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [InsertEGLP]", innerException);
		}
	}

	[WebMethod]
	[ScriptMethod]
	public static string Insertchk(string data)
	{
		string result = "[]";
		DataTable dataTable = new DataTable();
		string pError = "";
		string text = "";
		dynamic val = JObject.Parse(data);
		try
		{
			if (val.lid != 0)
			{
				text = string.Format("select loop_id from DIAE_loopmap where egy_id='{0}' and hier_id='{1}' and eid='{2}' and tid='{3}'  and loop_id='{4}' ", val.egy_id, val.hier_id, val.eid, val.tid, val.lid);
				dataTable = ADODBInterface.OpenDataTable(cnn_str, text, out pError);
				if (dataTable.Rows.Count > 0)
				{
					return result;
				}
			}
			text = string.Format("select loop_id from DIAE_loopmap where egy_id='{0}' and hier_id='{1}' and eid='{2}' and tid='{3}' ", val.egy_id, val.hier_id, val.eid, val.tid);
			dataTable = ADODBInterface.OpenDataTable(cnn_str, text, out pError);
			if (dataTable.Rows.Count <= 0)
			{
				return result;
			}
			return DT_To_Json(dataTable);
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [Insertchk]", innerException);
		}
	}

	[WebMethod]
	[ScriptMethod]
	public static string LookRepeatchk(string data)
	{
		string pError = "";
		string result = "[]";
		DataTable dataTable = new DataTable();
		string text = "";
		dynamic val = JObject.Parse(data);
		try
		{
			if (val.is_loop != 0)
			{
				dataTable = ADODBInterface.OpenDataTable(pSql: (!((val.lid != 0) ? true : false)) ? ((string)string.Format("select loop_id from DIAE_loopmap where egy_id='{0}' and hier_id='{1}'  and is_loop='1'  ", val.egy_id, val.hier_id)) : ((string)string.Format("select loop_id from DIAE_loopmap where egy_id='{0}' and hier_id='{1}'  and is_loop='1' and loop_id <>{2}   ", val.egy_id, val.hier_id, val.lid)), pConnStr: cnn_str, pError: out pError);
			}
			if (dataTable.Rows.Count <= 0)
			{
				return result;
			}
			return DT_To_Json(dataTable);
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [LookRepeatchk]", innerException);
		}
	}

	[AuthRMethod("SysEnergyloop.aspx", 1)]
	[WebMethod]
	[ScriptMethod]
	public static string EditEGLP(string data)
	{
		string result = "[]";
		string text = "";
		dynamic val = JObject.Parse(data);
		if (!_ISAuth(MethodBase.GetCurrentMethod()))
		{
			return result;
		}
		if (val.loop_id == "")
		{
			return result;
		}
		try
		{
			text = string.Format("update DIAE_loopmap  set is_loop = {0} , egy_id = {1} , hier_id = {2} , eid = {3} , tid = {4} , kid ={5} , ts = {6}   where loop_id = {7} ", val.is_loop, val.egy_id, val.hier_id, val.eid, val.tid, Common._Addquotation(strKid), Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}"), val.loop_id);
			string pError = "";
			ADODBInterface.ExcuteSQL(cnn_str, text, out pError);
			return result;
		}
		catch (NpgsqlException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in [EditEGLP]", innerException);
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

	[WebMethod]
	[ScriptMethod]
	public static string GetEGJson()
	{
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string pgUser = DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies.Get("token").Value);
		string text = "[";
		try
		{
			IList<Tree> list = rtn_ETroot(pgUser);
			foreach (Tree item in list)
			{
				text = ((item == list[list.Count - 1]) ? (text + GetEGJsonByModel(item)) : (text + GetEGJsonByModel(item) + ","));
			}
		}
		catch (Exception ex)
		{
			Common.writeLog("GetEGJson", ex.Message.ToString());
			throw new Exception("Error in [GetEGJson]", ex);
		}
		text += "]";
		return text.Replace("'", "\"");
	}

	public static string GetEGJsonByModel(Tree t)
	{
		string text = "";
		bool flag = t.isHaveChild();
		text = "{'key':'" + t.NodeID + "','title':'" + HttpUtility.HtmlEncode(t.NodeName) + "','icon':false,'isFolder':" + flag.ToString().ToLower();
		if (!flag)
		{
			return text + "}";
		}
		text += ",'children':[";
		IList<Tree> child = t.getChild();
		foreach (Tree item in child)
		{
			text = ((item == child[child.Count - 1]) ? (text + GetEGJsonByModel(item)) : (text + GetEGJsonByModel(item) + ","));
		}
		return text + "]}";
	}

	public static IList<Tree> rtn_ETroot(string pgUser)
	{
		IList<Tree> list = new List<Tree>();
		string text = "";
		new DataTable();
		string pError = "";
		try
		{
			if (string.IsNullOrEmpty(pgUser))
			{
				return list;
			}
			string connString = DaoConst.ConnString;
			text = "select * from DIAE_energytype where parent=0";
			foreach (DataRow row in ADODBInterface.OpenDataTable(connString, text, out pError).Rows)
			{
				Tree tree = new Tree();
				tree.NodeID = int.Parse(row["egy_id"].ToString());
				tree.NodeName = HttpUtility.HtmlEncode(row["name"].ToString());
				tree.ParentID = int.Parse(row["parent"].ToString());
				list.Add(tree);
			}
			return list;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
