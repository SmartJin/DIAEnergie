using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private const string UdTableName = "DIAE_ud";

	private const string UdMapTableName = "DIAE_udmapmap";

	private const string UdMappgMapTableName = "DIAE_udmappgmap";

	private const string UdMaphrefMapTableName = "DIAE_udmaphrefmap";

	private const string UdGroupMapTableName = "DIAE_udgroupmap";

	private const string UdCtrlPrivMapTableName = "DIAE_udctrlprivmap";

	private const string HidFieldName = "hid";

	private const string KidFieldName = "kid";

	private const string MidFieldName = "mid";

	private const string PropFieldName = "prop";

	private const string HrefFieldName = "href";

	private const string PgidFieldName = "pgid";

	private const string PgkidFieldName = "pgkid";

	private const string GroupIdFieldName = "groupid";

	private const string UdGrpIdFieldName = "udgrpid";

	private const string MapIdFieldName = "mapid";

	private const string TsFieldName = "ts";

	private const string GrpNameFieldName = "grp_name";

	public static MessageModel UpdateZindex(int zindex, string hid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("zindex", (object)zindex, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		string text = "update DIAE_ud set iz=@zindex where hid=@hid";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			if (SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null) != 1)
			{
				val.IsCompleted = false;
			}
		}
		return val;
	}

	public static MessageModel UpdateChartLocation(int ct, int cl, int iw, int ih, string hid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = "";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("ct", (object)ct, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("cl", (object)cl, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("iw", (object)iw, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("ih", (object)ih, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text = "update DIAE_ud set ct=@ct,cl=@cl,iw=@iw,ih=@ih where hid=@hid";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			if (SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null) != 1)
			{
				val.IsCompleted = false;
			}
		}
		return val;
	}

	public static MessageModel UpdateLocation(string tp, int ct, int cl, string hid, int pgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = "";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		switch (tp)
		{
		case "topleft":
			text = "update DIAE_ud set cl=@cl,ct=@ct where hid=@hid and pgid=@pgid";
			val2.Add("cl", (object)cl, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("ct", (object)ct, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			break;
		case "left":
		case "right":
			text = "update DIAE_ud set cl=@cl where hid=@hid and pgid=@pgid";
			val2.Add("cl", (object)cl, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			break;
		case "top":
		case "bottom":
			text = "update DIAE_ud set ct=@ct where hid=@hid and pgid=@pgid";
			val2.Add("ct", (object)ct, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			break;
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			if (SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null) != 1)
			{
				val.IsCompleted = false;
			}
		}
		return val;
	}

	public static IEnumerable<PageUDInfoMapModel> GetCollectionByPage(int pageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<PageUDInfoMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("pgid", (object)pageId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		string text = "select a.pgid, a.kid,a.hid,a.udnm,coalesce(a.html,'') as html ,coalesce(a.maphtml,'') as maphtml,a.tp,coalesce(a.cm,'') as cm ";
		text += ",a.udtp,coalesce(a.tid,'') as tid,coalesce(a.hl,'') as hl,coalesce(a.kl,'') as kl";
		text += ",a.ct,a.cl,a.iw,a.ih,a.iz ";
		text += " From DIAE_ud a  where a.pgid=@pgid";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<PageUDInfoMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_udMapModel> GetCollectionby(DIAE_udQbeModel pQbe, out int pTotal)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		IEnumerable<DIAE_udMapModel> enumerable = null;
		pTotal = 0;
		string text = "select a.pgid, a.kid,a.hid,a.udnm,coalesce(a.html,'') as html ,coalesce(a.maphtml,'') as maphtml,a.tp,coalesce(a.cm,'') as cm ";
		text += ",a.udtp,coalesce(a.tid,'') as tid,coalesce(a.hl,'') as hl,coalesce(a.kl,'') as kl";
		text += ",a.ct,a.cl,a.iw,a.ih,a.iz ";
		text += " From DIAE_ud a ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		DynamicParameters val = new DynamicParameters();
		if (pQbe != null)
		{
			if (pQbe.pgid != 0)
			{
				text2 += " And a.pgid =@pgid ";
				val.Add("pgid", (object)pQbe.pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.hid))
			{
				text2 += " And a.hid=@hid ";
				val.Add("hid", (object)pQbe.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.udnm))
			{
				text2 += " And a.udnm  like @udnm ";
				val.Add("udnm", (object)("%" + pQbe.udnm + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cm))
			{
				text2 += " And cm=@cm ";
				val.Add("cm", (object)pQbe.cm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.html))
			{
				text2 += " And html like @html ";
				val.Add("html", (object)("%" + pQbe.html + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.tp))
			{
				text2 += " And a.tp =@tp";
				val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 += " And a.kid =@kid ";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.maphtml))
			{
				text2 += " And a.maphtml like @maphtml ";
				val.Add("maphtml", (object)("%" + pQbe.maphtml + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.udtp))
			{
				text2 += " And a.udtp =@udtp ";
				val.Add("udtp", (object)pQbe.udtp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.tid))
			{
				text2 += " And a.tid =@tid ";
				val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, text + text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}

	public static DIAE_udpgMapModel GetObjectWithPage(string pHid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		DIAE_udpgMapModel val2 = new DIAE_udpgMapModel();
		string text = "select DIAE_UD.* from DIAE_UD ";
		text += " inner join DIAE_pg on DIAE_ud.pgid=DIAE_pg.pgid ";
		text += " where HID=@hid and DIAE_ud.kid=@kid";
		val.Add("hid", (object)pHid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_udpgMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 != null)
		{
			IEnumerable<hierstag> enumerable = null;
			string text2 = "";
			int num = 0;
			string text3 = "Tag;FB";
			switch (((DIAE_udMapModel)val2).tp)
			{
			case "tmp_Text_":
			case "tmp_InputVal_":
			{
				string[] array4 = ((DIAE_udMapModel)val2).udnm.Split(';');
				if (text3.Contains(array4[0]))
				{
					string[] array = array4[1].Split(';');
					enumerable = DIAE_tagSQLRepository.getTagHierbyId(array);
					string[] array2 = array;
					foreach (string tid3 in array2)
					{
						hierstag val6 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid3)).FirstOrDefault();
						text2 = ((!(text2 == "")) ? (text2 + ";" + val6.hier_id) : val6.hier_id.ToString());
					}
				}
				else if (array4[0] == "LOOP")
				{
					string[] array = array4[1].Split(';');
					enumerable = DIAE_tagSQLRepository.getTagHierbyId(array);
					string[] array2 = array;
					foreach (string tid4 in array2)
					{
						hierstag val7 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid4)).FirstOrDefault();
						text2 = ((!(text2 == "")) ? (text2 + ";" + val7.hier_id) : val7.hier_id.ToString());
					}
				}
				val2.hiers = text2;
				break;
			}
			case "tmp_MiscMultiBline_":
			case "tmp_Pump_":
			case "tmp_CompMbyDMY_":
			case "tmp_Knob_":
			case "tmp_Rocker_":
			case "tmp_Fan_":
			case "tmp_ProgressBar_":
			case "tmp_TextRank_":
			case "tmp_MultiSeriesCurChart_":
			{
				string[] array = ((DIAE_udMapModel)val2).tid.Split(';');
				string[] array3 = ((DIAE_udMapModel)val2).udtp.Split(';');
				enumerable = DIAE_tagSQLRepository.getTagHierbyId(array);
				string[] array2 = array;
				foreach (string tid2 in array2)
				{
					if (text3.Contains(array3[num]))
					{
						if (tid2 != "")
						{
							hierstag val5 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid2)).FirstOrDefault();
							text2 = ((val5 == null) ? ((!(text2 == "")) ? (text2 + ";") : "") : ((!(text2 == "")) ? (text2 + ";" + val5.hier_id) : val5.hier_id.ToString()));
						}
						else
						{
							text2 = ((!(text2 == "")) ? (text2 + ";") : "");
						}
					}
					else
					{
						text2 = ((!(array3[num] == "Hier") && !(array3[num] == "Cate")) ? ((!(text2 == "")) ? (text2 + ";") : "") : ((!(text2 == "")) ? (text2 + ";" + array[num]) : array[num]));
					}
					num++;
				}
				val2.hiers = text2;
				break;
			}
			case "tmp_ColorOnOff_":
			{
				ColorOnOffMapModel val3 = DataHandlerCommon.ConvertToJsonObject<ColorOnOffMapModel>(((DIAE_udMapModel)val2).html);
				if (val3.tid != "")
				{
					string[] array = val3.tid.Split(';');
					enumerable = DIAE_tagSQLRepository.getTagHierbyId(array);
					string[] array2 = array;
					foreach (string tid in array2)
					{
						hierstag val4 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid)).FirstOrDefault();
						text2 = ((!(text2 == "")) ? (text2 + ";" + val4.hier_id) : val4.hier_id.ToString());
					}
				}
				val2.hiers = text2;
				break;
			}
			}
		}
		return val2;
	}

	public static DIAE_udMapModel GetObject(string pHid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		DIAE_udMapModel val2 = new DIAE_udMapModel();
		string text = "select udnm,hid,coalesce(tid,'') as tid,coalesce(hl,'')as hl, coalesce(kl,'') as kl,kid ";
		text += ",coalesce(cm,'') as cm,coalesce(html,'') as html,coalesce(maphtml,'') as maphtml,tp,pgid,udtp";
		text += ",ct,cl,iw,ih,iz,coalesce(ft,0) as ft,coalesce(fc,0) as fc,coalesce(fre,0) as fre ";
		text += " From DIAE_ud ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = " and hid =@hid and kid =@kid";
		val.Add("hid", (object)pHid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, text + text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_ud GetByHid(string hid)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from {0} where {1}=@{1}", "DIAE_ud", "hid");
		DynamicParameters val = new DynamicParameters();
		val.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_ud>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static int Delete(string pHid, string pKID)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		int result = 0;
		DynamicParameters val = new DynamicParameters();
		val.Add("hid", (object)pHid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKID, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "Delete from  DIAE_ud where hid=@hid and kid=@kid";
			result = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception)
		{
			result = -999;
		}
		return result;
	}

	public static MessageModel Create(DIAE_udMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string format = "Insert into DIAE_ud({0})values({1})";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = "";
		string text2 = "";
		PropertyInfo[] properties = typeof(DIAE_udMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			empty = Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null));
			text += ((text == "") ? propertyInfo.Name : ("," + propertyInfo.Name));
			text2 += ((text2 == "") ? ("@" + propertyInfo.Name) : (",@" + propertyInfo.Name));
			if (propertyInfo.Name.ToLower() == "ts")
			{
				dictionary.Add($"{propertyInfo.Name}", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));
			}
			else if (empty != null)
			{
				dictionary.Add($"{propertyInfo.Name}", empty);
			}
		}
		try
		{
			ADODBInterface.ExecuteSqlWithParameters(vConnStr, string.Format(format, text, text2), dictionary, vDBType);
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			throw;
		}
	}

	public static MessageModel Modify(DIAE_udMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string format = "update DIAE_ud  set {0} where hid='{1}' and kid ='{2}' ";
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			empty = ((((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null) == null) ? null : ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null)) : $"{((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null):yyyy/MM/dd HH:mm:ss}"));
			if (propertyInfo.Name.ToLower() != "hid" && propertyInfo.Name.ToLower() != "kid" && empty != null && (!(empty == "0") || !(propertyInfo.Name.ToLower() == "pgid")))
			{
				dictionary.Add($"{propertyInfo.Name}", empty);
				text += ((text == "") ? (propertyInfo.Name + "=@" + propertyInfo.Name) : ("," + propertyInfo.Name + "=@" + propertyInfo.Name));
			}
		}
		try
		{
			ADODBInterface.ExecuteSqlWithParameters(vConnStr, string.Format(format, text, pInstance.hid, pInstance.kid), dictionary, vDBType);
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			throw;
		}
	}

	public static DIAE_udMultiModel GetMultiObject(string pHid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		DIAE_udMultiModel val = new DIAE_udMultiModel();
		DIAE_udMapModel dIAE_udMap = new DIAE_udMapModel();
		IEnumerable<DIAE_udmapmapMapModel> dIAE_udmapmapMaps;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = string.Format("select * from {0} where {1}=@{1} and {2}=@{2} ", "DIAE_ud", "hid", "kid");
			DynamicParameters val2 = new DynamicParameters();
			val2.Add("hid", (object)pHid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			dIAE_udMap = SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			text = string.Format("select * from {0} where {1}=@{1} and {2}=@{2} ", "DIAE_udmapmap", "hid", "kid");
			val2 = new DynamicParameters();
			val2.Add("hid", (object)pHid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			dIAE_udmapmapMaps = SqlMapper.Query<DIAE_udmapmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		val.DIAE_udMap = dIAE_udMap;
		val.DIAE_udmapmapMaps = dIAE_udmapmapMaps;
		return val;
	}

	public static IEnumerable<DIAE_udMultiModel> GetCollection(DIAE_udQbeModel qbe)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		IList<DIAE_udMultiModel> list = new List<DIAE_udMultiModel>();
		IEnumerable<DIAE_udMapModel> enumerable = null;
		DIAE_udMultiModel val = new DIAE_udMultiModel();
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			stringBuilder.Append("select * from diae_ud where 1=1 ");
			if (qbe.pgid != 0)
			{
				stringBuilder.AppendFormat(" and pgid ={0} ", qbe.pgid);
			}
			if (!string.IsNullOrEmpty(qbe.tp))
			{
				stringBuilder.AppendFormat(" and tp='{0}'", qbe.tp);
			}
			enumerable = SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null)
			{
				DynamicParameters val2 = new DynamicParameters();
				foreach (DIAE_udMapModel item in enumerable)
				{
					text = string.Format("select * from {0} where {1}=@{1} and {2}=@{2} ", "DIAE_udmapmap", "hid", "kid");
					val2 = new DynamicParameters();
					val2.Add("hid", (object)item.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val2.Add("kid", (object)item.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					IEnumerable<DIAE_udmapmapMapModel> dIAE_udmapmapMaps = SqlMapper.Query<DIAE_udmapmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
					text = string.Format("select * from {0} where {1}=@{1} and {2}=@{2} ", "DIAE_udctrlprivmap", "hid", "kid");
					val2 = new DynamicParameters();
					val2.Add("hid", (object)item.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val2.Add("kid", (object)item.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					IEnumerable<DIAE_udctrlprivmapMapModel> dIAE_udctrlprivmapMaps = SqlMapper.Query<DIAE_udctrlprivmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
					text = string.Format("select * from {0} where {1}=@{1} ", "DIAE_udgroupmap", "hid");
					val2 = new DynamicParameters();
					val2.Add("hid", (object)item.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					IEnumerable<DIAE_udgroupmapMapModel> dIAE_udgroupmapMaps = SqlMapper.Query<DIAE_udgroupmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
					val = new DIAE_udMultiModel();
					val.DIAE_udMap = item;
					val.DIAE_udmapmapMaps = dIAE_udmapmapMaps;
					val.DIAE_udctrlprivmapMaps = dIAE_udctrlprivmapMaps;
					val.DIAE_udgroupmapMaps = dIAE_udgroupmapMaps;
					list.Add(val);
				}
			}
		}
		return list;
	}

	public static MessageModel BatchCreate(IEnumerable<DIAE_udMultiModel> batchInstances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected O, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Expected O, but got Unknown
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (DIAE_udMultiModel batchInstance in batchInstances)
			{
				string text = "";
				string queryString = "";
				List<DIAE_SeqQbeModel> list = new List<DIAE_SeqQbeModel>();
				DIAE_SeqQbeModel val2 = new DIAE_SeqQbeModel();
				val2.Para_Name = "SeqName";
				val2.Para_Value = "DIAE_UD_HID_SEQ";
				val2.Para_InOut = "In";
				val2.Para_Type = "Varchar";
				val2.Para_Size = 128;
				((ICollection<DIAE_SeqQbeModel>)list).Add(val2);
				val2 = new DIAE_SeqQbeModel();
				val2.Para_Name = "SeqKid";
				val2.Para_Value = batchInstance.DIAE_udMap.kid;
				val2.Para_InOut = "In";
				val2.Para_Type = "Varchar";
				val2.Para_Size = 128;
				((ICollection<DIAE_SeqQbeModel>)list).Add(val2);
				val2 = new DIAE_SeqQbeModel();
				val2.Para_Name = "MaxSeq";
				val2.Para_InOut = "Out";
				val2.Para_Type = "Int";
				val2.Para_Size = 128;
				((ICollection<DIAE_SeqQbeModel>)list).Add(val2);
				SqlCommand sqlCommand = new SqlCommand("DIAE_Seq_Create", sqlConnection);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Clear();
				sqlCommand.Transaction = sqlTransaction;
				SqlParameter sqlParameter = null;
				foreach (DIAE_SeqQbeModel item in (IEnumerable<DIAE_SeqQbeModel>)list)
				{
					object value = ADODB_MSSQL.SPObject(item.Para_Type);
					sqlParameter = new SqlParameter("@" + item.Para_Name, value);
					sqlParameter.Size = item.Para_Size;
					sqlParameter.Value = item.Para_Value;
					if (item.Para_InOut == "In")
					{
						sqlParameter.Direction = ParameterDirection.Input;
					}
					else
					{
						sqlParameter.Direction = ParameterDirection.Output;
					}
					sqlCommand.Parameters.Add(sqlParameter);
				}
				IDataReader dataReader = sqlCommand.ExecuteReader();
				for (int i = 0; i <= sqlCommand.Parameters.Count - 1; i++)
				{
					if (sqlCommand.Parameters[i].Direction == ParameterDirection.Output)
					{
						text = (string)sqlCommand.Parameters[i].Value;
					}
				}
				batchInstance.DIAE_udMap.hid = "resize_" + text;
				dataReader.Close();
				SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				_GetDefaultQueryInfo("insert into DIAE_ud ({0}) values ({1}); ", out queryString, out var paraDic, batchInstance.DIAE_udMap);
				sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				sqlCommand2.Parameters.Clear();
				foreach (KeyValuePair<string, string> item2 in paraDic)
				{
					sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
				}
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
				if (batchInstance.DIAE_udgroupmapMaps != null)
				{
					foreach (DIAE_udgroupmapMapModel dIAE_udgroupmapMap in batchInstance.DIAE_udgroupmapMaps)
					{
						dIAE_udgroupmapMap.hid = "resize_" + text;
						_GetDefaultQueryInfo_Gp("insert into DIAE_udgroupmap ({0}) values ({1}); ", out queryString, out paraDic, dIAE_udgroupmapMap);
						SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
						sqlCommand3.Parameters.Clear();
						foreach (KeyValuePair<string, string> item3 in paraDic)
						{
							sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
						}
						sqlCommand3.Transaction = sqlTransaction;
						sqlCommand3.ExecuteNonQuery();
					}
				}
				if (batchInstance.DIAE_udctrlprivmapMaps != null)
				{
					foreach (DIAE_udctrlprivmapMapModel dIAE_udctrlprivmapMap in batchInstance.DIAE_udctrlprivmapMaps)
					{
						dIAE_udctrlprivmapMap.hid = "resize_" + text;
						_GetDefaultQueryInfo_Ctrl("insert into DIAE_udctrlprivmap ({0}) values ({1}); ", out queryString, out paraDic, dIAE_udctrlprivmapMap);
						SqlCommand sqlCommand4 = new SqlCommand(queryString, sqlConnection);
						sqlCommand4.Parameters.Clear();
						foreach (KeyValuePair<string, string> item4 in paraDic)
						{
							sqlCommand4.Parameters.AddWithValue(item4.Key, item4.Value);
						}
						sqlCommand4.Transaction = sqlTransaction;
						sqlCommand4.ExecuteNonQuery();
					}
				}
				if (batchInstance.DIAE_udmapmapMaps == null)
				{
					continue;
				}
				foreach (DIAE_udmapmapMapModel dIAE_udmapmapMap in batchInstance.DIAE_udmapmapMaps)
				{
					string text2 = "";
					List<DIAE_SeqQbeModel> list2 = new List<DIAE_SeqQbeModel>();
					val2 = new DIAE_SeqQbeModel();
					val2.Para_Name = "SeqName";
					val2.Para_Value = "DIAE_ud_map_seq";
					val2.Para_InOut = "In";
					val2.Para_Type = "Varchar";
					val2.Para_Size = 128;
					((ICollection<DIAE_SeqQbeModel>)list2).Add(val2);
					val2 = new DIAE_SeqQbeModel();
					val2.Para_Name = "SeqKid";
					val2.Para_Value = batchInstance.DIAE_udMap.kid;
					val2.Para_InOut = "In";
					val2.Para_Type = "Varchar";
					val2.Para_Size = 128;
					((ICollection<DIAE_SeqQbeModel>)list2).Add(val2);
					val2 = new DIAE_SeqQbeModel();
					val2.Para_Name = "MaxSeq";
					val2.Para_InOut = "Out";
					val2.Para_Type = "Int";
					val2.Para_Size = 128;
					((ICollection<DIAE_SeqQbeModel>)list2).Add(val2);
					SqlCommand sqlCommand5 = new SqlCommand("DIAE_Seq_Create", sqlConnection);
					sqlCommand5.CommandType = CommandType.StoredProcedure;
					sqlCommand5.Parameters.Clear();
					sqlCommand5.Transaction = sqlTransaction;
					sqlParameter = null;
					foreach (DIAE_SeqQbeModel item5 in (IEnumerable<DIAE_SeqQbeModel>)list2)
					{
						object value2 = ADODB_MSSQL.SPObject(item5.Para_Type);
						sqlParameter = new SqlParameter("@" + item5.Para_Name, value2);
						sqlParameter.Size = item5.Para_Size;
						sqlParameter.Value = item5.Para_Value;
						if (item5.Para_InOut == "In")
						{
							sqlParameter.Direction = ParameterDirection.Input;
						}
						else
						{
							sqlParameter.Direction = ParameterDirection.Output;
						}
						sqlCommand5.Parameters.Add(sqlParameter);
					}
					IDataReader dataReader2 = sqlCommand5.ExecuteReader();
					for (int j = 0; j <= sqlCommand5.Parameters.Count - 1; j++)
					{
						if (sqlCommand5.Parameters[j].Direction == ParameterDirection.Output)
						{
							text2 = (string)sqlCommand5.Parameters[j].Value;
						}
					}
					dIAE_udmapmapMap.hid = "resize_" + text;
					dIAE_udmapmapMap.mid = "tmp_Mpoint_" + text + text2;
					dataReader2.Close();
					_GetDefaultQueryInfo_Map("insert into DIAE_udmapmap ({0}) values ({1}); ", out queryString, out paraDic, dIAE_udmapmapMap);
					SqlCommand sqlCommand6 = new SqlCommand(queryString, sqlConnection);
					sqlCommand6.Parameters.Clear();
					foreach (KeyValuePair<string, string> item6 in paraDic)
					{
						sqlCommand6.Parameters.AddWithValue(item6.Key, item6.Value);
					}
					sqlCommand6.Transaction = sqlTransaction;
					sqlCommand6.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue) : $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}");
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Gp(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udgroupmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udgroupmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "mapid", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Ctrl(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udctrlprivmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udctrlprivmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "udgrpid", ignoreCase: true) == 0)
				{
					continue;
				}
				if (string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0)
				{
					value = DaoConst.KidValue;
				}
				else
				{
					if (string.Compare(propertyInfo.Name, "grp_name", ignoreCase: true) == 0)
					{
						continue;
					}
					value = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				}
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Map(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udmapmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udmapmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue) : $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}");
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}
}
