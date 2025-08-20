using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class HandlerUIPage : IHttpHandler, IRequiresSessionState
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		string token = context.Request.Headers["Authorization"] ?? string.Empty;
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string text2 = context.Request.QueryString["tp"] ?? string.Empty;
		string text3 = context.Request.QueryString["kid"] ?? string.Empty;
		string text4 = context.Request.QueryString["sn"] ?? string.Empty;
		if (context.Request.QueryString["PageId"] != null)
		{
		}
		if (context.Request.QueryString["SLang"] != null)
		{
		}
		string s = context.Request.QueryString["PostionHeight"] ?? string.Empty;
		string s2 = context.Request.QueryString["PostionWidth"] ?? string.Empty;
		string text5 = "";
		string pError = "";
		int pTotal = 0;
		DataTable dataTable = new DataTable();
		new DataTable();
		new DataTable();
		string connString = DaoConst.ConnString;
		_ = DateTime.Now;
		int result = 0;
		MessageModel val = new MessageModel();
		IEnumerable<DIAE_pgMapModel> enumerable = null;
		IEnumerable<PageConfigurationInfoMapModel> enumerable2 = null;
		DIAE_pgQbeModel val2 = new DIAE_pgQbeModel();
		int result2 = 0;
		int result3 = 0;
		new DynamicParameters();
		switch (text)
		{
		case "GetHtmlId":
		{
			IList<DIAE_SeqQbeModel> pPara = null;
			new DIAE_SeqQbeModel
			{
				Para_InOut = "In",
				Para_Name = "Seq_Name",
				Para_Type = "VarChar",
				Para_Value = "UD_HID_SEQ"
			};
			string s3 = ADODBInterface.ExecSP(connString, "DIAE_Seq_Create", pPara, out pError);
			if (pError != "")
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, text + pError);
			}
			context.Response.Write(s3);
			break;
		}
		case "Page_HmPg":
		{
			string text6 = DataHandlerCommon.tokenToUser(token);
			short[] array = DIAE_privgrpSQLRepository.GetHierList(text6, text3).ToArray();
			if (array.Length == 0)
			{
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			}
			text5 = "Select DIAE_uspgmap.pgid as pid , pgnm as nm  from DIAE_us ";
			text5 += " inner join DIAE_uspgmap on DIAE_uspgmap.uid=DIAE_us.uid ";
			text5 += " inner join DIAE_pg on DIAE_uspgmap.pgid=DIAE_pg.pgid  ";
			text5 = text5 + " where unm=" + Common._Addquotation(text6);
			text5 = text5 + " and DIAE_uspgmap.kid=" + Common._Addquotation(text3);
			text5 = text5 + " and hier_id in (" + string.Join(",", array) + ") ";
			dataTable = ADODBInterface.OpenDataTable(connString, text5, out pError);
			if (pError != "")
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, text + "-" + pError);
			}
			context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
			break;
		}
		case "Page_WH":
			if (!int.TryParse(s, out result3))
			{
				throw new Exception("Height is invalid");
			}
			if (!int.TryParse(s2, out result2))
			{
				throw new Exception("Width is invalid");
			}
			if (!int.TryParse(text4, out result))
			{
				throw new Exception("Page Id is invalid");
			}
			val = DIAE_pgSQLRepository.ModifyHeightWidth(result3, result2, result);
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			break;
		case "Page_set":
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			text5 = "update DIAE_pg set hm='0' ";
			SqlMapper.Execute((IDbConnection)sqlConnection, text5, (object)null, (IDbTransaction)null, (int?)null, (CommandType?)null);
			text5 = "update pg set hm='1' where pgid=@pgid ";
			new DynamicParameters().Add("pgid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, text5, (object)null, (IDbTransaction)null, (int?)null, (CommandType?)null);
			break;
		}
		case "Page_Info":
			val2.pgid = Convert.ToInt32(text4);
			enumerable = DIAE_pgSQLRepository.GetCollectionby(val2, out pTotal);
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(enumerable));
			break;
		case "Page_Json":
			if (text4 != "")
			{
				val2.pgid = Convert.ToInt32(text4);
			}
			if (text2 != "")
			{
				val2.tp = text2;
			}
			((GenericQbeModel)val2).OrderBy = " hm desc,pgnm";
			enumerable2 = DIAE_pgSQLRepository.GetPageConfigurationList(val2);
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(enumerable2));
			break;
		}
	}
}
