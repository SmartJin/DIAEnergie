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
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class HandlerPage_KID : IHttpHandler, IRequiresSessionState
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_36f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_36fe: Expected O, but got Unknown
		//IL_27e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ed: Expected O, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Expected O, but got Unknown
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Expected O, but got Unknown
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d17: Expected O, but got Unknown
		//IL_225c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2263: Expected O, but got Unknown
		//IL_22b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22be: Expected O, but got Unknown
		//IL_2302: Unknown result type (might be due to invalid IL or missing references)
		//IL_2309: Expected O, but got Unknown
		//IL_1fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb3: Expected O, but got Unknown
		//IL_1c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c13: Expected O, but got Unknown
		//IL_1c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4d: Expected O, but got Unknown
		//IL_1fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_2001: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new HttpException(DaoConst.noAuthority);
		}
		HttpFileCollection files = context.Request.Files;
		string pUser = DataHandlerCommon.tokenToUser((context.Request.Headers["Authorization"] ?? string.Empty).Replace("Bearer ", ""));
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		if (context.Request.QueryString["ddl"] != null)
		{
		}
		if (context.Request.QueryString["svalue"] != null)
		{
		}
		string text2 = context.Request.QueryString["kid"] ?? string.Empty;
		string text3 = context.Request.QueryString["kl"] ?? string.Empty;
		string text4 = context.Request.QueryString["sn"] ?? string.Empty;
		string text5 = context.Request.Form["temp"] ?? string.Empty;
		string text6 = context.Request.Form["width"] ?? string.Empty;
		string text7 = context.Request.Form["height"] ?? string.Empty;
		string text8 = context.Request.Form["top"] ?? string.Empty;
		string text9 = context.Request.Form["left"] ?? string.Empty;
		if (context.Request.Form["pagenum"] != null)
		{
		}
		string text10 = context.Request.Form["strhtml"] ?? string.Empty;
		string text11 = context.Request.Form["kid"] ?? string.Empty;
		string hid = context.Request.Form["ztemp"] ?? string.Empty;
		string s = context.Request.Form["zindex"] ?? string.Empty;
		string text12 = context.Request.QueryString["GN"] ?? string.Empty;
		string text13 = context.Request.QueryString["FN"] ?? string.Empty;
		string text14 = context.Request.QueryString["EN"] ?? string.Empty;
		string text15 = context.Request.QueryString["HtmlId"] ?? string.Empty;
		string text16 = context.Request.QueryString["PostionTop"] ?? string.Empty;
		string text17 = context.Request.QueryString["PostionLeft"] ?? string.Empty;
		string text18 = context.Request.QueryString["PageTableNum"] ?? string.Empty;
		string text19 = context.Request.QueryString["ICO"] ?? string.Empty;
		string text20 = context.Request.QueryString["PostionHeight"] ?? string.Empty;
		string text21 = context.Request.QueryString["PostionWidth"] ?? string.Empty;
		string text22 = context.Request.QueryString["PostionZindex"] ?? string.Empty;
		string text23 = context.Request.QueryString["CType"] ?? string.Empty;
		string text24 = context.Request.QueryString["PYear"] ?? string.Empty;
		string text25 = context.Request.QueryString["PMonth"] ?? string.Empty;
		string text26 = context.Request.QueryString["PDay"] ?? string.Empty;
		string text27 = context.Request.QueryString["strHTML"] ?? string.Empty;
		string text28 = context.Request.QueryString["HL"] ?? string.Empty;
		string text29 = context.Request.QueryString["UDName"] ?? string.Empty;
		string text30 = context.Request.QueryString["Comment"] ?? string.Empty;
		string text31 = context.Request.QueryString["UType"] ?? string.Empty;
		string text32 = context.Request.QueryString["tp"] ?? string.Empty;
		string text33 = context.Request.QueryString["fre"] ?? string.Empty;
		if (context.Request.QueryString["isH"] != null)
		{
		}
		if (context.Request.QueryString["FBFre"] != null)
		{
		}
		if (context.Request.QueryString["FBFreNum"] != null)
		{
		}
		if (context.Request.QueryString["UnitFB"] != null)
		{
		}
		string text34 = context.Request.QueryString["maphtml"] ?? string.Empty;
		string pUser2 = context.Request.QueryString["unm"] ?? string.Empty;
		string connString = DaoConst.ConnString;
		string s2 = context.Request.QueryString["PageId"] ?? string.Empty;
		string text35 = "";
		string tid = "";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		new DataTable();
		_ = DateTime.Now;
		string text36 = "";
		string pError = "";
		int result = 0;
		MessageModel val = new MessageModel();
		DIAE_udMapModel val2 = new DIAE_udMapModel();
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		int result5 = 0;
		int result6 = 0;
		int result7 = 0;
		int result8 = 0;
		DynamicParameters val3 = new DynamicParameters();
		int pTotal = 0;
		string pError2 = "";
		IList<short> list = new List<short>();
		if (text15.Trim() != "")
		{
			string[] array = text15.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('_');
				pError2 = "{0} : {1}";
				string message = string.Format(pError2, DaoConst.invalidParameter, "htmlid");
				if (array2.Length == 2)
				{
					if (!(array2[0].ToLower() != "resize"))
					{
						int result9 = 0;
						if (!int.TryParse(array2[1], out result9))
						{
							throw new Exception(message);
						}
						continue;
					}
					throw new Exception(message);
				}
				throw new Exception(message);
			}
		}
		IEnumerable<short> vPrivs;
		switch (text)
		{
		case "Page_Json":
		{
			text35 = "Select pgnm,pgid,cm,pw,ph,hier_id from DIAE_PG  ";
			text35 += " where 1=1 and del <>'1' ";
			list = DIAE_privgrpSQLRepository.GetHierList(pUser, text2);
			if (list.Count > 0)
			{
				text35 += " And hier_id in @hier_ids";
				val3.Add("hier_ids", (object)list, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (text4 != "")
			{
				text35 += " And pgid=@pgid";
				val3.Add("pgid", (object)text4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (text32 != "")
			{
				text35 += " And tp=@tp";
				val3.Add("tp", (object)text32, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			else
			{
				text35 += " and coalesce(tp,'')=''";
			}
			text35 += " order by pgnm,pgid";
			IEnumerable<DIAE_pgMapModel> pValue = null;
			using (SqlConnection sqlConnection4 = new SqlConnection(DaoConst.ConnString))
			{
				pValue = SqlMapper.Query<DIAE_pgMapModel>((IDbConnection)sqlConnection4, text35, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			context.Response.End();
			break;
		}
		case "RegQuery_Dialog":
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			text35 = "update DIAE_UD set TID=@tid,HL=@hl,ts=@ts,html=@html,udtp=@udtp,kl=@kl where HID =@hid";
			val3.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("html", (object)text27, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("hid", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("udtp", (object)text31, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("kl", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("tid", (object)text13, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("hl", (object)text14, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, text35, (object)null, (IDbTransaction)null, (int?)null, (CommandType?)null);
			break;
		}
		case "SaveChartLocation":
			text11 = DaoConst.KidValue;
			if (int.TryParse(text6, out result4) && int.TryParse(text7, out result5) && int.TryParse(text8, out result6) && int.TryParse(text9, out result7))
			{
				val2 = DIAE_udSQLRepository.GetObject(text5, text11);
				if (val2 != null)
				{
					DIAE_udSQLRepository.UpdateChartLocation(result6, result7, result4, result5, text5);
					break;
				}
				throw new Exception("parameter is invalid");
			}
			throw new Exception("parameter is invalid");
		case "Page_WH":
			if (!int.TryParse(text20, out result3))
			{
				throw new Exception("Height is invalid");
			}
			if (!int.TryParse(text21, out result2))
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
		case "Page_Info":
		{
			IEnumerable<PageInfoMapModel> pValue2 = null;
			if (int.TryParse(text4, out result))
			{
				int maxRequestLength = DataHandlerCommon.GetMaxRequestLength();
				val3.Add("pgid", (object)result, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text35 = "Select pw,ph," + maxRequestLength + " as reqmaxlen  from DIAE_PG where PGID=@pgid";
				using SqlConnection sqlConnection6 = new SqlConnection(DaoConst.ConnString);
				pValue2 = SqlMapper.Query<PageInfoMapModel>((IDbConnection)sqlConnection6, text35, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue2));
			break;
		}
		case "SaveLocation":
		{
			text11 = DaoConst.KidValue;
			val2 = DIAE_udSQLRepository.GetObject(text5, text11);
			val3 = new DynamicParameters();
			val3.Add("ct", (object)text8, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("cl", (object)text9, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("hid", (object)text5, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("kid", (object)text11, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			if (val2 == null)
			{
				break;
			}
			switch (val2.tp)
			{
			case "tmp_Button_":
			{
				string text47 = ((val2.maphtml == null) ? "" : val2.maphtml);
				val3.Add("html", (object)text10, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				if (text47 != "")
				{
					ChartButtonPropModel val13 = DataHandlerCommon.ConvertToJsonObject<ChartButtonPropModel>(text47);
					if (val13 != null)
					{
						val13.width = text6;
						val13.height = text7;
						val3.Add("maphtml", (object)DataHandlerCommon.ConvertToJsonString(val13), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
						text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts,MAPHTML=@maphtml where HID =@hid and kid=@kid";
					}
					else
					{
						text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
					}
				}
				else
				{
					text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
				}
				break;
			}
			case "tmp_Html_":
			{
				string[] array3 = val2.hl.Substring(0, val2.hl.IndexOf(";")).Split('/');
				val3.Add("html", (object)text10, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				string text46 = text7 + "/" + text6 + "/" + array3[2] + ";" + val2.hl.Substring(val2.hl.IndexOf(";") + 1);
				val3.Add("hl", (object)text46, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text35 = "update DIAE_UD set HL=@hl,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
				break;
			}
			case "tmp_ColorOnOff_":
			{
				ChartColorOnOffPropModel obj = DataHandlerCommon.ConvertToJsonObject<ChartColorOnOffPropModel>(val2.html);
				obj.width = text6;
				obj.height = text7;
				string text45 = DataHandlerCommon.ConvertToJsonString(obj);
				val3.Add("html", (object)text45, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
				break;
			}
			case "tmp_InternalInput_":
			{
				text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
				InternalInputMapModel val12 = DataHandlerCommon.ConvertToJsonObject<InternalInputMapModel>(val2.html);
				val12.iw = Convert.ToInt32(text6);
				val12.ih = Convert.ToInt32(text7);
				val3.Add("html", (object)DataHandlerCommon.ConvertToJsonString(val12), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				break;
			}
			case "tmp_Accordion_":
				text35 = "update DIAE_UD set CT=@ct,CL=@cl,TS=@ts where HID =@hid and kid=@kid";
				break;
			case "tmp_Gauge_":
				text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
				val3.Add("html", (object)val2.html, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				break;
			default:
				text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,HTML=@html,TS=@ts where HID =@hid and kid=@kid";
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("html", (object)text10, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				break;
			case "tmp_TextRank_":
			case "tmp_MAP_":
			case "tmp_AFDD_":
			case "tmp_Alarm_":
			case "tmp_Event_":
				text35 = "update DIAE_UD set IW =@iw,IH=@ih,CT=@ct,CL=@cl,TS=@ts where HID =@hid and kid=@kid";
				val3.Add("iw", (object)text6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text7, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				break;
			}
			using SqlConnection sqlConnection5 = new SqlConnection(DaoConst.ConnString);
			SqlMapper.Execute((IDbConnection)sqlConnection5, text35, (object)val3, (IDbTransaction)null, (int?)null, (CommandType?)null);
			break;
		}
		case "SaveZindex":
			if (int.TryParse(s, out result8))
			{
				DIAE_udSQLRepository.UpdateZindex(result8, hid);
			}
			break;
		case "PerQuery_Dialog":
		{
			using SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString);
			text35 = "update DIAE_UD set TS=@ts,HTML=@html where HID =@hid";
			val3.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("html", (object)text27, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("hid", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection2, text35, (object)null, (IDbTransaction)null, (int?)null, (CommandType?)null);
			break;
		}
		case "GetExecMode":
		{
			DIAE_usMapModel val14 = DIAE_usSQLRepository.GetObject(pUser2);
			if (val14 == null || val14.uid == 0)
			{
				break;
			}
			string text48 = context.Request.QueryString["pgid"].Trim() ?? string.Empty;
			if (text48.Length > 0)
			{
				if (!int.TryParse(text48, out result))
				{
					throw new Exception("page id is not invalid");
				}
				text35 = $"SELECT pgid FROM DIAE_pg WHERE pgid={text48}";
				if (ADODBInterface.OpenDataTable(connString, text35, out pError2).Rows.Count > 0)
				{
					text35 = "SELECT pgnm,pgid,cm,pw,ph FROM DIAE_pg WHERE kid='{0}' AND pgid={1}";
					text35 = string.Format(text35, DaoConst.KidValue, text48);
				}
				else
				{
					text35 = "SELECT pgnm,pgid,cm,pw,ph FROM DIAE_pg WHERE kid = '{0}'";
					text35 += " AND COALESCE(tp,'') = '' and pgid in (select pgid from DIAE_pgplay where uid={1} and kid = '{2}' ) ";
					text35 = string.Format(text35, DaoConst.KidValue, val14.uid, DaoConst.KidValue);
				}
				dataTable = ADODBInterface.OpenDataTable(connString, text35, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				HttpSessionState session = context.Session;
				if (session != null && session["PGID"] != null)
				{
					session.Remove("PGID");
				}
				break;
			}
			text35 = "select * from DIAE_pgplay where uid ={0} and kid ='{1}'";
			text35 = string.Format(text35, val14.uid, DaoConst.KidValue);
			dataTable2 = ADODBInterface.OpenDataTable(connString, text35, out pError2);
			if (dataTable2.Rows.Count > 0)
			{
				text35 = "SELECT {0} FROM DIAE_pg A, DIAE_pgplay B WHERE B.uid = '{1}' AND A.pgid = B.pgid";
				text35 += " AND B.kid = '{2}' ORDER BY idx";
				dataTable = ADODBInterface.OpenDataTable(connString, string.Format(text35, "B.idx, A.pgid, B.itv, A.pgnm, A.pw, A.ph", val14.uid, DaoConst.KidValue), out pError2);
			}
			else
			{
				bool flag = false;
				if (val14.hm_pg > 0)
				{
					flag = ADODBInterface.OpenDataTable(connString, "SELECT pgid FROM DIAE_pg WHERE pgid=" + val14.hm_pg, out pError2).Rows.Count > 0;
				}
				if (flag)
				{
					text35 = "SELECT pgnm,pgid,cm,pw,ph FROM DIAE_pg WHERE kid = '{0}' AND pgid = {1}";
					dataTable = ADODBInterface.OpenDataTable(connString, string.Format(text35, DaoConst.KidValue, val14.hm_pg), out pError2);
				}
				else
				{
					text35 = "SELECT a.pgnm,a.pgid,a.cm,a.pw,a.ph FROM DIAE_pg a left join DIAE_uspgmap b on a.pgid =b.pgid and a.kid=b.kid WHERE a.kid = '{0}'";
					text35 += " AND COALESCE(a.tp,'') = '' And b.uid ={1} ";
					dataTable = ADODBInterface.OpenDataTable(connString, string.Format(text35, DaoConst.KidValue, val14.uid), out pError2);
				}
			}
			context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
			break;
		}
		case "GetPageData":
		{
			if (!int.TryParse(s2, out result))
			{
				throw new Exception("parameter is invalid");
			}
			IList<string> list2 = "tmp_Fan_,tmp_Light_,tmp_Pump_,tmp_Rocker_,tmp_Knob_,tmp_InputVal_,tmp_ColorOnOff_,tmp_InternalInput_".Split(',');
			DIAE_usMultiModel multiObject = DIAE_usSQLRepository.GetMultiObject(DIAE_usSQLRepository.GetObject(pUser).uid);
			vPrivs = multiObject.DIAE_privusergrpMaps.Select((DIAE_privusergrpMapModel a) => a.grp_id);
			IList<PageUDInfoMapModel> list3 = new List<PageUDInfoMapModel>();
			IEnumerable<PageUDInfoMapModel> collectionByPage = DIAE_udSQLRepository.GetCollectionByPage(result);
			if (collectionByPage != null)
			{
				foreach (PageUDInfoMapModel item in collectionByPage)
				{
					PageUDInfoMapModel val8 = new PageUDInfoMapModel();
					val8 = item;
					if (list2.Contains(item.tp))
					{
						IEnumerable<DIAE_udctrlprivmapMapModel> collectionby = DIAE_udctrlprivmapSQLRepository.GetCollectionby(new DIAE_udctrlprivmapQbeModel
						{
							hid = item.hid,
							kid = item.kid
						}, out pTotal);
						if (pTotal > 0)
						{
							if (collectionby.Where((DIAE_udctrlprivmapMapModel a) => vPrivs.Contains(a.grp_id)).Count() > 0)
							{
								val8.CTRLPRIV = 1;
							}
							else
							{
								val8.CTRLPRIV = 0;
							}
						}
						else
						{
							val8.CTRLPRIV = 0;
						}
					}
					if (item.tp.Contains("Weather"))
					{
						int result10 = 0;
						if (int.TryParse(item.tid, out result10))
						{
							DIAE_TAGMapModel val9 = DIAE_tagSQLRepository.GetObject(result10, item.kid);
							DIAE_script_msg val10 = DIAE_script_msgSQLRepository.GetObject(result10);
							DIAE_wl_lang val11 = DIAE_wl_langSQLRepository.GetObject(val9.Tag_Reg.Split(';')[0], HttpContext.Current.Request.Cookies["_lang"].Value);
							val10.msg = val9.Tag_Unit + ";" + val11.name + ";" + val10.msg;
							val8.OPT = DataHandlerCommon.ConvertToJsonString(val10);
						}
					}
					if (item.tp.Contains("MAP"))
					{
						DIAE_udMultiModel multiObject2 = DIAE_udSQLRepository.GetMultiObject(item.hid, item.kid);
						string text44 = "";
						string maphtml = "";
						foreach (DIAE_udmapmapMapModel dIAE_udmapmapMap in multiObject2.DIAE_udmapmapMaps)
						{
							text44 = text44 + ";" + dIAE_udmapmapMap.prop;
							DataHandlerCommon.ConvertToJsonObject<ChartMapPropertyModel>(dIAE_udmapmapMap.prop);
						}
						if (item.hl == "")
						{
							val8.hl = text44;
						}
						if (item.maphtml == "")
						{
							val8.maphtml = maphtml;
						}
					}
					list3.Add(val8);
				}
			}
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(list3));
			context.Response.End();
			break;
		}
		case "GetMultiUDItems":
		{
			string[] array4 = text15.Split(',');
			IList<string> list2 = DataHandlerCommon._GetCtrlCmps("CtrlCmps.xml");
			DIAE_usMultiModel multiObject = DIAE_usSQLRepository.GetMultiObject(DIAE_usSQLRepository.GetObject(pUser).uid);
			vPrivs = multiObject.DIAE_privusergrpMaps.Select((DIAE_privusergrpMapModel a) => a.grp_id);
			pTotal = 0;
			text35 = "SELECT HID,IW,IH,IZ,CT,CL,TP,UDNM,CM,HL,TID,HTML,KL,UDTP,KID,coalesce(MAPHTML,'') as MAPHTML FROM DIAE_UD WHERE hid in @hid";
			val3.Add("hid", (object)array4, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			IEnumerable<PageUDInfoMapModel> collectionByPage = null;
			using (SqlConnection sqlConnection7 = new SqlConnection(DaoConst.ConnString))
			{
				collectionByPage = SqlMapper.Query<PageUDInfoMapModel>((IDbConnection)sqlConnection7, text35, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			IList<PageUDInfoMapModel> list3 = new List<PageUDInfoMapModel>();
			if (collectionByPage != null && collectionByPage.Count() > 0)
			{
				PageUDInfoMapModel val15 = new PageUDInfoMapModel();
				foreach (PageUDInfoMapModel item2 in collectionByPage)
				{
					if (list2.Contains(item2.tp))
					{
						IEnumerable<DIAE_udctrlprivmapMapModel> collectionby2 = DIAE_udctrlprivmapSQLRepository.GetCollectionby(new DIAE_udctrlprivmapQbeModel
						{
							hid = item2.hid,
							kid = item2.kid
						}, out pTotal);
						if (pTotal > 0)
						{
							if (collectionby2.Where((DIAE_udctrlprivmapMapModel a) => vPrivs.Contains(a.grp_id)).Count() > 0)
							{
								item2.CTRLPRIV = 1;
							}
							else
							{
								item2.CTRLPRIV = 0;
							}
						}
						else
						{
							item2.CTRLPRIV = 0;
						}
					}
					else
					{
						item2.CTRLPRIV = 0;
					}
					if (item2.tp.Contains("Weather"))
					{
						int result11 = 0;
						if (int.TryParse(item2.tid, out result11))
						{
							DIAE_TAGMapModel val16 = DIAE_tagSQLRepository.GetObject(result11, item2.kid);
							DIAE_script_msg val17 = DIAE_script_msgSQLRepository.GetObject(result11);
							DIAE_wl_lang val18 = DIAE_wl_langSQLRepository.GetObject(val16.Tag_Reg.Split(';')[0], HttpContext.Current.Request.Cookies["_lang"].Value);
							val17.msg = val16.Tag_Unit + ";" + val18.name + ";" + val17.msg;
							item2.OPT = DataHandlerCommon.ConvertToJsonString(val17);
						}
					}
					if (item2.tp.Contains("MAP"))
					{
						DIAE_udMultiModel multiObject3 = DIAE_udSQLRepository.GetMultiObject(item2.hid, item2.kid);
						string text49 = "";
						string maphtml2 = "";
						foreach (DIAE_udmapmapMapModel dIAE_udmapmapMap2 in multiObject3.DIAE_udmapmapMaps)
						{
							text49 = text49 + ";" + dIAE_udmapmapMap2.prop;
							DataHandlerCommon.ConvertToJsonObject<ChartMapPropertyModel>(dIAE_udmapmapMap2.prop);
						}
						if (item2.hl == "")
						{
							item2.hl = text49;
						}
						if (item2.maphtml == "")
						{
							item2.maphtml = maphtml2;
						}
					}
					list3.Add(item2);
				}
			}
			context.Response.ContentType = "application/json";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(list3));
			break;
		}
		case "BindtoDLL_Table":
		{
			MessageModel val4 = new MessageModel();
			val4.IsCompleted = true;
			if (files.Count > 0)
			{
				if (!Enumerable.Contains(value: Path.GetExtension(files[0].FileName).Replace(".", ""), source: "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF|mp4|MP4".Split('|')))
				{
					val4 = new MessageModel();
					val4.IsCompleted = false;
					val4.MessagesDesc = "invalid extension";
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(val4));
					context.Response.End();
				}
				if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
				{
					MessageModel val5 = new MessageModel();
					val5.IsCompleted = false;
					val5.MessagesDesc = "invalid filename";
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(val5));
					context.Response.End();
				}
				string text38 = "~/UploadFile/SWF/";
				string text39 = "";
				string text40 = text28;
				if (text19.Contains("Pic") && text29.Split(';')[0] == "Custom")
				{
					text40 = "#" + text40;
				}
				foreach (string file in context.Request.Files)
				{
					_ = context.Request.Files[file];
					text39 = Path.GetFileName(files[0].FileName);
					text39 = ((text39.IndexOf(text15) > -1) ? text39 : (text15 + text39));
					switch (Path.GetExtension(files[0].FileName).ToLower())
					{
					case ".mp4":
						text38 = "~/UploadFile/MP4/";
						text27 = " <video width=\"100%\" height=\"100%\" controls><source src=\"" + text38.Replace("~/", "") + text39 + "\" type=\"video/mp4\"></video>";
						goto IL_259e;
					case ".swf":
						text38 = "~/UploadFile/SWF/";
						text27 = "<embed src=\"" + text38.Replace("~/", "") + text39 + "\" width=\"100%\" height=\"100%\" wmode=\"transparent\" />";
						goto IL_259e;
					case ".png":
					case ".bmp":
					case ".jpg":
					case ".gif":
					case ".jepg":
						text38 = "~/UploadFile/IMG/";
						text27 = "<img src=\"" + text38 + text39 + "\" width=\"100%\" height=\"100%\" />";
						text27 = "<a href=\"" + text40 + "\" target=\"_self\">" + text27 + "</a>";
						goto IL_259e;
					default:
						{
							throw new Exception(DaoConst.invalidParameter);
						}
						IL_259e:
						if (files[0].FileName != "")
						{
							string filename = DataHandlerCommon.GetWebConfigSetting("APPath", out pError) + "UploadFile\\" + text38.Replace("~/UploadFile/", "") + text39;
							if (!Directory.Exists(DataHandlerCommon.GetWebConfigSetting("APPath", out pError) + "UploadFile\\" + text38.Replace("~/UploadFile/", "")))
							{
								Directory.CreateDirectory(DataHandlerCommon.GetWebConfigSetting("APPath", out pError) + "UploadFile\\" + text38.Replace("~/UploadFile/", ""));
							}
							try
							{
								files[0].SaveAs(filename);
							}
							catch (Exception ex)
							{
								val4.IsCompleted = false;
								val4.MessagesDesc = ex.Message.ToString();
								DataRow dataRow = dataTable2.NewRow();
								dataRow["tid"] = "";
								dataRow["un"] = "";
								dataRow["msg"] = DataHandlerCommon.ConvertToJsonString(val4);
								dataTable2.Rows.Add(dataRow);
								context.Response.Write(JsonConvert.SerializeObject((object)dataTable2, (Formatting)1));
								context.Response.End();
								goto end_IL_26dc;
							}
						}
						break;
					}
					continue;
					end_IL_26dc:
					break;
				}
			}
			string text41 = "";
			text41 = text23 switch
			{
				"Day" => text23 + ";" + text26 + text27, 
				"Month" => text23 + ";" + text25 + text27, 
				"Year" => text23 + ";" + text24 + text27, 
				_ => text27, 
			};
			text12.Split(':');
			text13.Split(':');
			string text42 = text14.Replace(':', ';');
			text36 = text31.Replace(':', ';');
			string text43 = text13.Replace(':', ';');
			if (text14 != "")
			{
				text28 = text42;
			}
			DIAE_udMapModel val6 = DIAE_udSQLRepository.GetObject(text15, text2);
			val3 = new DynamicParameters();
			if (val6 != null)
			{
				if (val6.hid != "")
				{
					val3.Add("hid", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("kid", (object)text2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("tid", (object)text43, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("udnm", (object)text29, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("cm", (object)text30, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("udtp", (object)text36, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("fre", (object)((text33 == "") ? 0L : Convert.ToInt64(text33)), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("kl", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("hl", (object)text28, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					switch (text19)
					{
					default:
						text35 = "update DIAE_UD set TID=@tid ,UDNM =@udnm, CM=@cm,TS=@ts,UDTP=@udtp ,HTML=@html,FRE=@fre,KL=@kl,HL=@hl,MAPHTML=@maphtml  where HID =@hid and kid=@kid";
						val3.Add("html", (object)text41, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
						val3.Add("maphtml", (object)text34, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
						break;
					case "tmp_Flash_":
					case "tmp_Video_":
						text35 = "update DIAE_UD set TID=@tid ,UDNM =@udnm, CM=@cm,TS=@ts,UDTP=@udtp {0},FRE=@fre,KL=@kl,HL=@hl where HID =@hid and kid=@kid";
						text35 = string.Format(text35, (text41 == "") ? "" : ",HTML=@html");
						if (text41 != "")
						{
							val3.Add("html", (object)text41, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
						}
						break;
					case "tmp_Pic_":
						text35 = "update DIAE_UD set TID=@tid ,UDNM =@udnm, CM=@cm,TS=@ts,UDTP=@udtp {0} ,FRE=@fre,KL=@kl,HL=@hl,MAPHTML=@maphtml where HID =@hid and kid=@kid ";
						val3.Add("maphtml", (object)text34, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
						text35 = string.Format(text35, (text41 == "") ? "" : ",HTML=@html");
						if (text41 != "")
						{
							val3.Add("html", (object)text41, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
						}
						break;
					}
				}
				else
				{
					text35 = "insert into DIAE_UD (UDNM,TID,HID,CT,CL,TP,PGID,HL,IW,IH,FT,FC,CM,TS,HTML,UDTP,IZ,FRE,KID,KL,MAPHTML)values (@udnm,@tid,@hid,@ct,@cl,@tp,@pgid,@hl,@iw,@ih,0,0,@cm,@ts,@html,@udtp,@iz,@fre,@kid,@kl,@maphtml)";
					val3.Add("hid", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("kid", (object)text2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("tid", (object)text43, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("udnm", (object)text29, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("cm", (object)text30, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("udtp", (object)text36, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("fre", (object)((text33 == "") ? 0L : Convert.ToInt64(text33)), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("kl", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("hl", (object)text28, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("html", (object)text41, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("maphtml", (object)text34, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("iw", (object)text21, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("ih", (object)text20, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("iz", (object)text22, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("ct", (object)text16, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("cl", (object)text17, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("tp", (object)text19, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val3.Add("pgid", (object)text18, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
			else
			{
				text35 = "insert into DIAE_UD (UDNM,TID,HID,CT,CL,TP,PGID,HL,IW,IH,FT,FC,CM,TS,HTML,UDTP,IZ,FRE,KID,KL,MAPHTML)values (@udnm,@tid,@hid,@ct,@cl,@tp,@pgid,@hl,@iw,@ih,0,0,@cm,@ts,@html,@udtp,@iz,@fre,@kid,@kl,@maphtml)";
				val3.Add("hid", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("kid", (object)text2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("tid", (object)text43, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("udnm", (object)text29, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("cm", (object)text30, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("udtp", (object)text36, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("fre", (object)((text33 == "") ? 0L : Convert.ToInt64(text33)), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("kl", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("hl", (object)text28, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("html", (object)text41, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("maphtml", (object)text34, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iw", (object)text21, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ih", (object)text20, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("iz", (object)text22, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("ct", (object)text16, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("cl", (object)text17, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("tp", (object)text19, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val3.Add("pgid", (object)text18, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			try
			{
				using SqlConnection sqlConnection3 = new SqlConnection(DaoConst.ConnString);
				SqlMapper.Execute((IDbConnection)sqlConnection3, text35, (object)val3, (IDbTransaction)null, (int?)null, (CommandType?)null);
			}
			catch (Exception ex2)
			{
				val4.IsCompleted = false;
				val4.MessagesDesc = ex2.Message.ToString();
			}
			UDTagMapModel val7 = new UDTagMapModel();
			val7.tid = tid;
			val7.un = text43;
			val7.msg = DataHandlerCommon.ConvertToJsonString(val4);
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val7));
			break;
		}
		case "GetHtmlId":
		{
			string text37 = "";
			if (DataHandlerCommon.GetDBType() != "MSSQL")
			{
				text35 = "select nextval('ud_hid_seq')";
				text37 = ADODBInterface.GetData(connString, text35, out pError2);
			}
			else
			{
				text37 = DataHandlerDBCommon.GetSeq("DIAE_UD_HID_SEQ", "DIAE_Seq_Create", DataHandlerCommon.GetDBType());
			}
			context.Response.Write(text37);
			break;
		}
		}
	}
}
