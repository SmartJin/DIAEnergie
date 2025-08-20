using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class HandlerTag_KID : IHttpHandler, IRequiresSessionState
{
	private class ResultModel
	{
		public int tid { get; set; }

		public string tagnm { get; set; }

		public string data { get; set; }

		public string un { get; set; }

		public int sc { get; set; }

		public string eqnm { get; set; }

		public string dc { get; set; }
	}

	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected O, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Expected O, but got Unknown
		//IL_10e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e7: Expected O, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected O, but got Unknown
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b35: Expected O, but got Unknown
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected O, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected O, but got Unknown
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbb: Expected O, but got Unknown
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Expected O, but got Unknown
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string text2 = "";
		string text3 = context.Request.QueryString["eid"] ?? string.Empty;
		string text4 = context.Request.QueryString["kid"] ?? string.Empty;
		string text5 = context.Request.QueryString["hier_lst"] ?? string.Empty;
		string s = context.Request.QueryString["hier_id"] ?? string.Empty;
		string s2 = context.Request.QueryString["egy_id"] ?? string.Empty;
		new DataTable();
		new DataTable();
		new DataTable();
		new DataTable();
		if (context.Request.QueryString["hid"] != null)
		{
		}
		if (context.Request.QueryString["tbid"] != null)
		{
		}
		if (context.Request.QueryString["Cddl"] != null)
		{
		}
		string text6 = context.Request.QueryString["tid"] ?? string.Empty;
		if (context.Request.QueryString["tidstate"] != null)
		{
		}
		if (context.Request.QueryString["fbid"] != null)
		{
		}
		if (context.Request.QueryString["stype"] != null)
		{
		}
		if (context.Request.QueryString["sid"] != null)
		{
		}
		string text7 = context.Request.QueryString["un"] ?? string.Empty;
		string text8 = context.Request.QueryString["eqtp"] ?? string.Empty;
		string text9 = context.Request.QueryString["it"] ?? string.Empty;
		string text10 = context.Request.QueryString["tagtp"] ?? string.Empty;
		string connString = DaoConst.ConnString;
		DataHandlerCommon.GetDBType();
		int pTotal = 0;
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
		DIAE_EQMapModel val2 = new DIAE_EQMapModel();
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		DynamicParameters val3 = new DynamicParameters();
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		_ = HttpContext.Current.Request.Cookies.Get("token").Value;
		IEnumerable<DropDownMapModel> pValue = null;
		DIAE_HASPMapModel val4 = new DIAE_HASPMapModel();
		switch (text)
		{
		case "GetTAGbyH":
		{
			val = new DIAE_TAGQbeModel();
			List<short> list = new List<short>();
			string[] array2 = text5.Split(',');
			for (int num = 0; num <= array2.Length - 1; num++)
			{
				list.Add(Convert.ToInt16(array2[num]));
			}
			val.Tag_Hiers = list;
			((GenericQbeModel)val).OrderBy = "tagnm";
			IEnumerable<ComboItemModel<int, string>> pValue4 = from a in DIAE_tagSQLRepository.GetCollectionby(val, out pTotal)
				select new ComboItemModel<int, string>
				{
					Text = a.Tag_Name,
					Value = a.Tag_id
				};
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue4));
			context.Response.End();
			break;
		}
		case "GetColorOnOffTagList":
		{
			using (SqlConnection sqlConnection8 = new SqlConnection(connString))
			{
				text2 = "select tid as value,tagnm as text from DIAE_tag where del <>'1'  " + ((text3 == "") ? "" : " and eid =@eid") + " and coalesce(rw,'0')<>'0' and tp <>'STRING' and kid=@kid order by text ";
				val3 = new DynamicParameters();
				if (text3 != "")
				{
					val3.Add("eid", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				val3.Add("kid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection8, text2, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "GetTagList1":
		{
			using (SqlConnection sqlConnection5 = new SqlConnection(connString))
			{
				text2 = "select tid as value,tagnm as text from DIAE_tag where del <>'1' and eid =@eid and un =@un and coalesce(search,'0')<>'0' and kid=@kid order by text ";
				val3 = new DynamicParameters();
				val3.Add("eid", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("un", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("kid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection5, text2, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "GetTagConf":
		{
			result = 0;
			if (!int.TryParse(text6, out result))
			{
				throw new Exception("parameter invalid");
			}
			IHICT_History iHICT_History = new HICT_Tag(result, text4);
			if (text10 == "LOOP")
			{
				iHICT_History = new HICT_Loop(result.ToString(), text4, "");
			}
			context.Response.Write(iHICT_History._GetConf());
			break;
		}
		case "GetTagInfo":
			if (int.TryParse(text6, out result))
			{
				DIAE_shifttagMapModel tagObject = DIAE_tagSQLRepository.GetTagObject(result, DaoConst.KidValue);
				context.Response.Write(DataHandlerCommon.ConvertToJsonString(tagObject));
				break;
			}
			throw new Exception("parameter is invalid");
		case "GetTagbyTp":
		{
			if (text4 != "" && text4 != DaoConst.KidValue)
			{
				throw new Exception("kid is invalid");
			}
			result = 0;
			if (text6 != "" && !int.TryParse(text6, out result))
			{
				throw new Exception("tid is invalid");
			}
			if (!"Tag,Script,LOOP,DEMAND".ToLower().Contains(text10.ToLower()))
			{
				throw new Exception("tagtp is invalid");
			}
			IHICT_History iHICT_History = new HICT_Tag(result, text4, text10);
			if (!(text5 == ""))
			{
				text5.Split(',').Select(int.Parse).ToArray();
				if (text10 == "LOOP")
				{
					iHICT_History = new HICT_Loop(text6, text4, "");
				}
				context.Response.Write(iHICT_History._GetDdlLst(text5.Split(',')));
			}
			break;
		}
		case "GetScriptTagList":
			if (!(text5 == ""))
			{
				string name = new FileInfo(HttpContext.Current.Request.UrlReferrer.AbsolutePath).Name;
				string text11 = " and coalesce(search,'0')<>'0' ";
				if ("UIDesign.aspx" == name)
				{
					text11 = "";
				}
				string text12 = ((text10 == "SCRIPT") ? DataHandlerCommon.GetScriptType() : "");
				string[] array = text5.Split(',');
				array.Select(int.Parse).ToArray();
				string s3 = "[]";
				string text13 = "";
				new DataTable();
				if (array.Length == 0 || array == null)
				{
					context.Response.Write(s3);
				}
				IEnumerable<DropDownMapModel> pValue3 = null;
				val3 = new DynamicParameters();
				text13 = "select tid as value, tagnm as text, un as unit from DIAE_tag where del='0' and eid IN @eid " + text11 + " order by text";
				val3.Add("eid", (object)string.Join(",", array), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				if (text10 == "SCRIPT")
				{
					val3 = new DynamicParameters();
					val3.Add("hier_id", (object)array, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("tp", (object)text12.Replace("'", "").Split(','), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					text13 = "select tid as value, tagnm as text, un as unit from DIAE_tag where del='0'  and tp in @tp and hier_id IN @hier_id " + text11 + " order by text";
				}
				using (SqlConnection sqlConnection6 = new SqlConnection(DaoConst.ConnString))
				{
					pValue3 = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection6, text13, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				}
				context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue3));
			}
			break;
		case "GetMeterEQNM":
			val2 = DIAE_eqSQLRepository.GetObject(Convert.ToInt16(text3));
			context.Response.Write(val2.Eq_Name);
			break;
		case "GetEqConf":
		{
			if (!int.TryParse(text3, out result2))
			{
				throw new Exception("parameter invalid");
			}
			IHICT_History iHICT_History = new HICT_Eqp(result2.ToString(), text4);
			context.Response.Write(iHICT_History._GetConf());
			break;
		}
		case "GetTagEQListByType":
		{
			using (SqlConnection sqlConnection9 = new SqlConnection(DaoConst.ConnString))
			{
				text2 = "SELECT eid AS value, eqnm AS text FROM DIAE_eq WHERE eid IN ";
				text2 += "(SELECT DISTINCT eid FROM DIAE_tag WHERE del<>'1') AND kid = @kid ";
				text2 += "AND lower(tp) = @tp AND del<>'1' ORDER BY text";
				val3 = new DynamicParameters();
				val3.Add("kid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("tp", (object)text8, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection9, text2, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "GetTagList":
		{
			int pTotal2 = 0;
			DIAE_TAGQbeModel val5 = new DIAE_TAGQbeModel();
			if (text7.Trim().Length > 0)
			{
				val5.Tag_Unit = text7.Trim();
			}
			if (text9.Trim().Length > 0)
			{
				val5.Tag_It = text9.Trim();
			}
			if (text3.Trim().Length > 0)
			{
				val5.Tag_Eqid = Convert.ToInt32(text3);
			}
			if (text4.Trim().Length > 0)
			{
				val5.Tag_Kid = text4.Trim();
			}
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val5, out pTotal2);
			IEnumerable<DropDownMapModel> pValue2 = null;
			if (pTotal2 > 0)
			{
				pValue2 = ((IEnumerable<DIAE_TAGMapModel>)collectionby.OrderBy((DIAE_TAGMapModel a) => a.Tag_Name)).Select((Func<DIAE_TAGMapModel, DropDownMapModel>)((DIAE_TAGMapModel a) => new DropDownMapModel
				{
					text = a.Tag_Name,
					value = a.Tag_id.ToString()
				}));
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue2));
			break;
		}
		case "GetLocalICS":
		{
			using (SqlConnection sqlConnection3 = new SqlConnection(connString))
			{
				text2 = "select top 1 kid from DIAE_hasp order by sn asc  ";
				val4 = SqlMapper.Query<DIAE_HASPMapModel>((IDbConnection)sqlConnection3, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			}
			context.Response.Write(val4.Kid);
			break;
		}
		case "GetOnOffTagList":
		{
			using (SqlConnection sqlConnection2 = new SqlConnection(connString))
			{
				text2 = "select tid as value,tagnm as text from DIAE_tag where del <>'1' " + ((text3 == "") ? "" : " and eid =@eid") + " and coalesce(rw,'0')<>'0' and tp <>'STRING' and kid=@kid order by text ";
				val3 = new DynamicParameters();
				if (text3 != "")
				{
					val3.Add("eid", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				val3.Add("kid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection2, text2, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "GetLpId":
		{
			if (!int.TryParse(s, out result3))
			{
				throw new Exception("parameter invalid");
			}
			if (!int.TryParse(s2, out result4))
			{
				throw new Exception("parameter invalid");
			}
			IHICT_History iHICT_History = new HICT_Loop(result3.ToString(), result4.ToString(), text4, "");
			context.Response.Write(iHICT_History._GetConf());
			break;
		}
		case "GetEQbyH":
		{
			IHICT_History iHICT_History = new HICT_Eqp(text3, text4);
			if (!(text5 == ""))
			{
				context.Response.Write(iHICT_History._GetDdlLst(text5.Split(',')));
			}
			break;
		}
		case "GetOnOffICSList":
		{
			using (SqlConnection sqlConnection7 = new SqlConnection(connString))
			{
				text2 = "select top 1 kid as value, nm as text from DIAE_hasp order by sn  ";
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection7, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "GetICSList":
		{
			text2 = "select top 1 tp from DIAE_hasp order by sn asc  ";
			text2 = ((!(ADODB_Common.GetData(connString, text2) == "ICS")) ? "select kid as value, nm as text,sn from DIAE_hasp where del='0' order by sn asc " : "select top 1 kid as value, nm as text,sn from DIAE_hasp order by sn asc ");
			using (SqlConnection sqlConnection4 = new SqlConnection(connString))
			{
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection4, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "GetTagParent":
		{
			if (!int.TryParse(text6, out result))
			{
				throw new Exception("parameter invalid");
			}
			IHICT_History iHICT_History = new HICT_Tag(result, text4, text10);
			if (text10 == "LOOP")
			{
				iHICT_History = new HICT_Loop(result.ToString(), text4, "");
			}
			context.Response.Write(iHICT_History._GetTagParent());
			break;
		}
		case "GetTagEQList":
		{
			using (SqlConnection sqlConnection = new SqlConnection(connString))
			{
				text2 = " select eid as value,eqnm as text from DIAE_eq where eid in(select distinct eid from DIAE_tag where del<>'1') and del<>'1' and kid=@kid order by text";
				val3 = new DynamicParameters();
				val3.Add("kid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection, text2, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		}
	}
}
