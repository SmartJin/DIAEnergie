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
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_eqSQLRepository
{
	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	private static readonly string ConnString = DaoConst.ConnString;

	private const string EidField = "eid";

	private const string EqnmField = "eqnm";

	private const string KidField = "kid";

	private const string PgidField = "pgid";

	private const string DcField = "dc";

	private const string TableName = "DIAE_eq";

	private const string AidField = "aid";

	private const string SnField = "sn";

	private const string TidField = "tid";

	private const string TsField = "ts";

	private const string ImgField = "img";

	private const string PtField = "pt";

	private const string FcField = "fc";

	private const string MdField = "md";

	public static IEnumerable<hierstag> getEqHierbyId(string[] eids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("eids", (object)eids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<hierstag> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select b.eid as tid,c.hier_id  from diae_eq b left join diae_pg c on b.pgid=c.pgid where b.eid in @eids ";
		return SqlMapper.Query<hierstag>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static int EquipmentCount()
	{
		int num = 0;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT COUNT(*) as result FROM DIAE_eq WHERE del='0' AND tp not in( 'ICS','Router','Visual','DIACloud','DIALDev')";
		return SqlMapper.Query<int>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static bool checkOPCUAClientExisted(int eid, string url)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		IEnumerable<DIAE_eq> enumerable = null;
		bool flag = false;
		DynamicParameters val = new DynamicParameters();
		if (eid == 0)
		{
			val.Add("url", (object)(url + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "SELECT eid FROM DIAE_eq WHERE tpt like @url and del<>1 ";
			enumerable = SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		else
		{
			val.Add("url", (object)(url + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("eid", (object)eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString);
			string text2 = "SELECT eid FROM DIAE_eq WHERE tpt like @url and eid <>@eid and del<>1";
			enumerable = SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection2, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable == null)
		{
			return false;
		}
		if (enumerable.Count() == 0)
		{
			return false;
		}
		return true;
	}

	public static int GetEquipIdByHid(int pgid, string hid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_eq val = new DIAE_eq();
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "SELECT eid FROM DIAE_eq WHERE del='0' AND  pgid=@pgid and hid=@hid ";
			val = SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val == null)
		{
			return 0;
		}
		return val.eid;
	}

	public static int GetUsedCount()
	{
		Dictionary<string, string> paraDict = new Dictionary<string, string>();
		int result = 0;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(ConnString, "SELECT COUNT(*) FROM DIAE_eq WHERE del='0' AND tp not in ('ICS','Router','Visual','DIACloud','DIALDev')", paraDict);
			if (dataWithParameters.Rows.Count > 0)
			{
				result = Convert.ToInt32(dataWithParameters.Rows[0][0]);
			}
		}
		catch (Exception)
		{
			result = 0;
		}
		return result;
	}

	public static IEnumerable<DIAE_eq> GetEqList()
	{
		IEnumerable<DIAE_eq> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT * FROM DIAE_eq WHERE del='0' AND  tp <> 'ICS' AND tp <> 'Router' order by eqnm ";
		return SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_eq> CheckPortStation(int port, int station)
	{
		IEnumerable<DIAE_eq> enumerable = null;
		IList<DIAE_eq> list = new List<DIAE_eq>();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select * from DIAE_eq where del=0 and tp in ('Modbus','PLC','Meter') and pt like '2;COM%'";
			enumerable = SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable.Count() > 0)
		{
			string[] array = null;
			foreach (DIAE_eq item in enumerable)
			{
				array = item.pt.Split(';');
				if (array.Length == 8 && array[1] == "COM" + port && array[7] == station.ToString())
				{
					list.Add(item);
				}
			}
		}
		return list.AsEnumerable();
	}

	public static DIAE_EQMapModel GetObjectByNameAndHierarchy(string name, int hid)
	{
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				"@hier_id",
				hid.ToString()
			},
			{ "@eqnm", name }
		};
		return ADODB_MSSQL.GetDataWithParameters(ConnString, "\r\n            select eq.eid, eq.kid, eq.eqnm\r\n            from DIAE_eq eq\r\n            inner join DIAE_pg pg on pg.pgid=eq.pgid\r\n            where pg.tp='cfg' and pg.hier_id=@hier_id and eq.eqnm=@eqnm", paraDict).AsEnumerable().Select((Func<DataRow, DIAE_EQMapModel>)((DataRow row) => new DIAE_EQMapModel
		{
			Eq_id = row.Field<int>("eid"),
			Eq_Name = row.Field<string>("eqnm")
		}))
			.FirstOrDefault();
	}

	public static int CheckDIACloud(string type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		int result = 0;
		DynamicParameters val = new DynamicParameters();
		val.Add("tp", (object)type, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select * from DIAE_eq where del=0 and tp=@tp and pt like '1;%' ";
			if (SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault() != null)
			{
				result = 1;
			}
		}
		return result;
	}

	public static MessageModel updateImgbyEid(int eid, byte[] images)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("eid", (object)eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("img", (object)images, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.IsCompleted = true;
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = $"update DIAE_eq set img=@img where eid=@eid";
			SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		return val;
	}

	public static IEnumerable<DropDownModel> GetEquipListByHierAndType(short[] hier_ids, string Type)
	{
		IEnumerable<DropDownModel> enumerable = null;
		string text = "";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		text = "select eid as value,eqnm as text,tp from DIAE_eq where 1=1 and del<>'1' ";
		text += " And pgid in (select pgid from DIAE_pg where tp='cfg' and hier_id in @hier_id)";
		text += " And tp not in ('ICS','Router') And tp =@tp";
		text += " order by text ";
		return SqlMapper.Query<DropDownModel>((IDbConnection)sqlConnection, text, (object)new
		{
			hier_id = hier_ids,
			tp = Type
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DropDownModel> GetEquipListByHier(short hier_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		DIAE_hierarchyQbeModel val = new DIAE_hierarchyQbeModel
		{
			hier_id = hier_id,
			OrderBy = "name"
		};
		int pTotal = 0;
		IList<short> source = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(val, out pTotal).ToList())
			select a.hier_id).ToList();
		IEnumerable<DropDownModel> enumerable = null;
		string text = "";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		text = "select eid as value,eqnm as text,tp from DIAE_eq where 1=1 and del<>'1' ";
		text += " And pgid in (select pgid from DIAE_pg where tp='cfg' and hier_id in @hier_id)";
		text += " And tp not in ('ICS','Router')";
		text += " order by text ";
		return SqlMapper.Query<DropDownModel>((IDbConnection)sqlConnection, text, (object)new
		{
			hier_id = source.ToArray()
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_equipmentStatusMapModel> GetEquipmentsStatus(int pageId)
	{
		IEnumerable<DIAE_equipmentStatusMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = $"select a.eid,a.hid,a.dc,a.tp,a.eid,b.hid as cid, c.hid as rt from DIAE_eq a left join DIAE_ch b on a.cid=b.cid  left join DIAE_eq c on a.rt =c.eid where a.del<>1 and a.tp<>'ICS' and a.pgid ={pageId} order by a.dc desc  ";
		return SqlMapper.Query<DIAE_equipmentStatusMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel CheckCloudUsed(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		IEnumerable<DIAE_eq> collectionby = GetCollectionby(new DIAE_EQQbeModel
		{
			tp = "Modbus"
		});
		ModbusConfigMapModel val2 = new ModbusConfigMapModel();
		foreach (DIAE_eq item in collectionby)
		{
			if (item.reserve1 != "")
			{
				val2 = DataHandlerCommon.ConvertToJsonObject<ModbusConfigMapModel>(item.reserve1);
				if (val2 != null && val2.EnableDIACloud == 1 && val2.Cloud == id.ToString())
				{
					val.IsCompleted = true;
					break;
				}
			}
		}
		return val;
	}

	public static IEnumerable<DIAE_eq> GetCollectionby(DIAE_EQQbeModel pQbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_eq where del<>1 ";
		if (pQbe.EQ_Id != 0)
		{
			text += " And eid =@eid ";
			val.Add("eid", (object)pQbe.EQ_Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.hid))
		{
			text += " And hid =@hid ";
			val.Add("hid", (object)pQbe.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.pgid != 0)
		{
			text += " And pgid =@pgid ";
			val.Add("pgid", (object)pQbe.pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.cid != 0)
		{
			text += " And cid =@cid ";
			val.Add("cid", (object)pQbe.cid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.rt != 0)
		{
			text += " And rt =@rt ";
			val.Add("rt", (object)pQbe.rt, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.EQ_Hier != 0)
		{
			text += " And pgid in (select pgid from DIAE_pg where hier_id =@hier_id)";
			val.Add("hier_id", (object)pQbe.EQ_Hier, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.EQ_Rw))
		{
			text += " And eid in (select eid from DIAE_tag where rw =@rw) ";
			val.Add("rw", (object)pQbe.EQ_Rw, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.eqnm))
		{
			text += string.Format(" And eqnm like @eqnm", pQbe.eqnm);
			val.Add("eqnm", (object)(pQbe.eqnm + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.tp))
		{
			text += " And tp = @tp ";
			val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.tpNotIn))
		{
			text += " And tp not in @tpNotIn ";
			val.Add("tpNotIn", (object)pQbe.tpNotIn.Split(','), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.search))
		{
			text += " And search =@search";
			val.Add("search", (object)pQbe.search, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
		{
			text += $" order by {((GenericQbeModel)pQbe).OrderBy} desc ";
		}
		return SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_EQMapModel GetObject(int eid)
	{
		string queryString = string.Format("select {0}, {1}, {2}, {3},{4},{5},{6},{7} from {8} where {0}=@{0}", "eid", "kid", "eqnm", "pgid", "dc", "pt", "fc", "md", "DIAE_eq");
		Dictionary<string, string> paraDict = new Dictionary<string, string> { 
		{
			"eid",
			eid.ToString()
		} };
		return ADODB_MSSQL.GetDataWithParameters(DaoConst.ConnString, queryString, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_EQMapModel>)((DataRow row) => new DIAE_EQMapModel
		{
			Eq_id = row.Field<int>("eid"),
			Eq_Name = row.Field<string>("eqnm"),
			Eq_Pgid = row.Field<int>("pgid"),
			Eq_Kid = row.Field<string>("kid"),
			Eq_Dc = row.Field<string>("dc"),
			pt = row.Field<string>("pt"),
			fc = row.Field<string>("fc"),
			md = row.Field<string>("md")
		}))
			.FirstOrDefault();
	}

	public static DIAE_eq GetObjectByHidAndPgid(string hid, int pageId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		string text = "select * from DIAE_eq where 1=1 and del<>1 ";
		DIAE_eq val = new DIAE_eq();
		DynamicParameters val2 = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		text += " And pgid =@pgid and hid=@hid ";
		val2.Add("pgid", (object)pageId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_equipMapModel GetObjectWithChByHidAndPgid(string hid, int pageId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		string text = "select a.*,b.hid as ch from DIAE_eq a left join DIAE_ch b on a.cid=b.cid where 1=1 and a.del<>1 ";
		DIAE_equipMapModel val = new DIAE_equipMapModel();
		DynamicParameters val2 = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		val2.Add("pgid", (object)pageId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text += " And a.pgid =@pgid and a.hid=@hid ";
		return SqlMapper.Query<DIAE_equipMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_eq GetEquipmentObjectByHtmlId(string htmlId, int pgId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_eq val = new DIAE_eq();
		DynamicParameters val2 = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_eq where del=0 and hid=@hid and pgid=@pgid ";
		val2.Add("pgid", (object)pgId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("hid", (object)htmlId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_eq GetEquipmentObject(int eqpId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_eq val = new DIAE_eq();
		DynamicParameters val2 = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_eq where del<>1 and eid=@eid ";
		val2.Add("eid", (object)eqpId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_EQMapModel> GetEQCollectionBy(DIAE_EQQbeModel pQbe, out string pError)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		IEnumerable<DIAE_EQMapModel> result = null;
		pError = "";
		string dbType = DaoConst.dbType;
		string text = "select eid as Eq_id,eqnm as Eq_Name,kid as Eq_Kid ";
		text += " From DIAE_eq ";
		text = ((!(dbType == "MSSQL")) ? (text + " Where 1==1 and tp not in ('ICS','Router') ") : (text + " Where 1=1 and tp not in ('ICS','Router') "));
		string text2 = "";
		DynamicParameters val = new DynamicParameters();
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.EQ_Del))
			{
				text2 += "  And COALESCE(del,'0')=@del ";
				val.Add("del", (object)pQbe.EQ_Del, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.EQ_Id != 0)
			{
				text2 += " And eid=@eid ";
				val.Add("eid", (object)pQbe.EQ_Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.EQ_Kid))
			{
				text2 += " And kid =@kid ";
				val.Add("kid", (object)pQbe.EQ_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.EQ_Hier != 0)
			{
				DIAE_hierarchyQbeModel val2 = new DIAE_hierarchyQbeModel
				{
					hier_id = (short)pQbe.EQ_Hier,
					OrderBy = "name"
				};
				int pTotal = 0;
				IList<short> source = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(val2, out pTotal).ToList())
					select a.hier_id).ToList();
				text2 += " And pgid in (select pgid from DIAE_pg where tp='cfg' and hier_id in @hiers )";
				val.Add("hiers", (object)source.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.EQ_Ag != 0)
			{
				text2 += " And eid in (select eid from DIAE_tag a left join  DIAE_agtagmap b on a.tid = b.tid and a.kid =b.tkid where  b.agid =@agid )";
				val.Add("agid", (object)pQbe.EQ_Ag, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		string text3 = " order by  eqnm ";
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			result = SqlMapper.Query<DIAE_EQMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			pError = MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
		return result;
	}

	public static IEnumerable<ComboItemModel<int, string>> GetEQDDL(DIAE_EQQbeModel pQbePara, out string pError)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		pError = "";
		IEnumerable<DIAE_EQMapModel> eQCollectionBy = GetEQCollectionBy(pQbePara, out pError);
		new DIAE_TAGQbeModel().Tag_Del = "0";
		return eQCollectionBy.Select((DIAE_EQMapModel a) => new ComboItemModel<int, string>
		{
			Text = a.Eq_Name,
			Value = a.Eq_id
		});
	}

	public static DIAE_EQMapModel GetEQObject(int pEqid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		DIAE_EQMapModel val = new DIAE_EQMapModel();
		string text = "Select eq.eid as Eq_id,eq.kid as Eq_Kid";
		text += " ,eq.eqnm as Eq_Name, eq.pgid as Eq_Pgid, isnull(pg.hier_id,0) as hier_id ";
		text += " From DIAE_eq eq ";
		text += " left join DIAE_pg pg on  eq.pgid = pg.pgid ";
		text += " Where eq.kid =@kid";
		text += " and eq.eid =@eid";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("eid", (object)pEqid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_EQMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel ModifyCutByEid(int pgid, int top, int left, string eqnm, int eid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_eq SET pgid=@pgid,ct=@ct,cl=@cl,ts=@ts,eqnm=@eqnm WHERE eid=@eid";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				pgid = pgid,
				ct = top,
				cl = left,
				eqnm = eqnm,
				ts = DateTime.Now,
				eid = eid
			}, (IDbTransaction)null, (int?)null, (CommandType?)CommandType.Text);
		}
		if (num > 0)
		{
			val.IsCompleted = true;
		}
		else
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static MessageModel ModifyPtCidRtDcByEid(string pt, string cid, string rt, int dc, int eid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_eq SET pt=@pt,cid=@cid,rt=@rt,dc=@dc,ts=@ts WHERE eid=@eid";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				pt = pt,
				cid = cid,
				rt = rt,
				dc = dc,
				ts = DateTime.Now,
				eid = eid
			}, (IDbTransaction)null, (int?)null, (CommandType?)CommandType.Text);
		}
		if (num > 0)
		{
			val.IsCompleted = true;
		}
		else
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static MessageModel ModifyPtByEid(string pt, int eid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_eq SET pt=@pt,ts=@ts WHERE eid=@eid";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				pt = pt,
				ts = DateTime.Now,
				eid = eid
			}, (IDbTransaction)null, (int?)null, (CommandType?)CommandType.Text);
		}
		if (num > 0)
		{
			val.IsCompleted = true;
		}
		else
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static MessageModel ModifyRtByRtPage(int eid, string Page)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_eq SET rt=0,ts=@ts WHERE rt=@rt and pgid=@pgid";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				rt = eid,
				ts = DateTime.Now,
				pgid = Page
			}, (IDbTransaction)null, (int?)null, (CommandType?)CommandType.Text);
		}
		if (num >= 0)
		{
			val.IsCompleted = true;
		}
		else
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static MessageModel ModifyRtByCidPage(int eid, int cid, string Page)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_eq SET rt=@rt,ts=@ts WHERE cid=@cid and pgid=@pgid";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				rt = eid,
				ts = DateTime.Now,
				cid = cid,
				pgid = Page
			}, (IDbTransaction)null, (int?)null, (CommandType?)CommandType.Text);
		}
		if (num > 0)
		{
			val.IsCompleted = true;
		}
		else
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static MessageModel Modify(DIAE_eq instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		val.MessagesDesc = "";
		string text = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		byte[] array = new byte[0];
		PropertyInfo[] properties = typeof(DIAE_eq).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "eid", ignoreCase: true) != 0)
			{
				if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
				{
					empty = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
				}
				else if (string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0)
				{
					empty = gkid;
				}
				else if (string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0)
				{
					array = (byte[])((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null);
					empty = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				}
				else
				{
					empty = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				}
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_eq set ");
		stringBuilder.AppendFormat("{0}", text);
		stringBuilder.AppendFormat(" where eid = {0}", instance.eid); // @audit-info SQL注入
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(ConnString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DIAE_eq val2 = new DIAE_eq();
		try
		{
			sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				if (item.Key == "@img")
				{
					sqlCommand.Parameters.Add(item.Key, SqlDbType.VarBinary).Value = ((array == null) ? new byte[0] : array);
				}
				else if (item.Key == "@ts")
				{
					sqlCommand.Parameters.Add(item.Key, SqlDbType.DateTime).Value = item.Value;
				}
				else
				{
					sqlCommand.Parameters.Add(item.Key, SqlDbType.NVarChar, 4000).Value = item.Value;
				}
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			val2 = GetEquipmentObject(instance.eid);
			val.MessagesDesc = DataHandlerCommon.ConvertToJsonString(val2);
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("", stringBuilder.ToString() + "," + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Create(DIAE_eq instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		val.MessagesDesc = "";
		string pattern = "insert into DIAE_eq ({0}) values ({1}); select scope_identity();";
		byte[] array = new byte[0];
		PropertyInfo[] properties = typeof(DIAE_eq).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0)
			{
				array = (byte[])((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null);
			}
		}
		_GetDefaultQueryInfo(pattern, out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(ConnString);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			if (item.Key == "@img")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.VarBinary).Value = ((array == null) ? new byte[0] : array);
			}
			else if (item.Key == "@ts")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.DateTime).Value = item.Value;
			}
			else
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.NVarChar, 4000).Value = item.Value;
			}
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		try
		{
			int eid = Convert.ToInt32(sqlCommand.ExecuteScalar());
			instance.eid = eid;
			val.MessagesDesc = DataHandlerCommon.ConvertToJsonString(instance);
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static MessageModel CreateEquipmentWithTags(DIAE_eq instance, IEnumerable<DIAE_tag_MultiModel> tagInstances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string pattern = "insert into DIAE_eq ({0}) values ({1}); select scope_identity();";
		byte[] array = new byte[0];
		PropertyInfo[] properties = typeof(DIAE_pgMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0)
			{
				array = (byte[])((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null);
			}
		}
		_GetDefaultQueryInfo(pattern, out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(ConnString);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			if (item.Key == "@img")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.VarBinary).Value = ((array == null) ? new byte[0] : array);
			}
			else if (item.Key == "@ts")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.DateTime).Value = item.Value;
			}
			else
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.NVarChar, 4000).Value = item.Value;
			}
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			int eid = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_tag_MultiModel tagInstance in tagInstances)
			{
				tagInstance.DIAE_shifttagMap.eid = eid;
				pattern = "insert into DIAE_tag ({0}) values ({1});select scope_identity(); ";
				_GetDefaultQueryInfo_Tag(pattern, out queryString, out paraDic, tagInstance.DIAE_shifttagMap);
				SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				foreach (KeyValuePair<string, string> item2 in paraDic)
				{
					sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
				}
				sqlCommand2.Transaction = sqlTransaction;
				int tid = Convert.ToInt32(sqlCommand2.ExecuteScalar());
				if (tagInstance.DIAE_almMap != null)
				{
					tagInstance.DIAE_almMap.tid = tid;
					pattern = "insert into DIAE_alm ({0}) values ({1}); ";
					_GetDefaultQueryInfo_Alm(pattern, out queryString, out paraDic, tagInstance.DIAE_almMap);
					SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
					}
					sqlCommand3.Transaction = sqlTransaction;
					sqlCommand3.ExecuteNonQuery();
				}
				if (tagInstance.DIAE_tcvMaps == null || tagInstance.DIAE_tcvMaps.Count() <= 0)
				{
					continue;
				}
				foreach (DIAE_tcvMapModel dIAE_tcvMap in tagInstance.DIAE_tcvMaps)
				{
					((DIAE_tcv)dIAE_tcvMap).tid = tid;
					pattern = "insert into DIAE_tcv ({0}) values ({1}); ";
					_GetDefaultQueryInfo_Tcv(pattern, out queryString, out paraDic, dIAE_tcvMap);
					SqlCommand sqlCommand4 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item4 in paraDic)
					{
						if (item4.Key == "@img")
						{
							sqlCommand4.Parameters.Add(item4.Key, SqlDbType.VarBinary).Value = ((array == null) ? new byte[0] : array);
						}
						else if (item4.Key == "@ts")
						{
							sqlCommand4.Parameters.Add(item4.Key, SqlDbType.DateTime).Value = item4.Value;
						}
						else
						{
							sqlCommand4.Parameters.Add(item4.Key, SqlDbType.NVarChar, 50).Value = item4.Value;
						}
					}
					sqlCommand4.Transaction = sqlTransaction;
					sqlCommand4.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			instance.eid = eid;
			val.MessagesDesc = DataHandlerCommon.ConvertToJsonString(instance);
			return val;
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

	public static string CheckEquipName(string equipName, int pgid, string fieldId, string editType, string lang, string id)
	{
		string text = "";
		string format = "[\"{0}\",{3},\"* {1}{2}\"]";
		string format2 = "(Page: {0})";
		bool flag = false;
		string arg = "";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			var anon = new { pgid };
			string text2 = "select pgid,pgnm from DIAE_pg where hier_id=(select hier_id from DIAE_pg where pgid=@pgid and tp='cfg') and tp='cfg' and del='0'";
			IEnumerable<DIAE_pgMapModel> enumerable = SqlMapper.Query<DIAE_pgMapModel>((IDbConnection)sqlConnection, text2, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null)
			{
				var anon2 = new { pgid, id };
				text2 = "select a.eqnm,a.eid from DIAE_eq a left join DIAE_pg b on a.pgid=b.pgid where a.del<>1 and a.pgid=@pgid and a.eid=@id ";
				SqlMapper.Query<DIAE_equipMapModel>((IDbConnection)sqlConnection, text2, (object)anon2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable.Count() > 0)
				{
					foreach (DIAE_pgMapModel item in enumerable)
					{
						var anon3 = new
						{
							pgid = item.pgid,
							eqnm = equipName
						};
						text2 = "select a.eqnm,a.eid from DIAE_eq a left join DIAE_pg b on a.pgid=b.pgid where a.del<>1 and a.pgid=@pgid and a.eqnm=@eqnm ";
						IEnumerable<DIAE_equipMapModel> enumerable2 = SqlMapper.Query<DIAE_equipMapModel>((IDbConnection)sqlConnection, text2, (object)anon3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
						if (enumerable2 == null)
						{
							continue;
						}
						if (editType == "Add")
						{
							if (enumerable2.Count() > 0)
							{
								flag = true;
								arg = item.pgnm;
								break;
							}
						}
						else
						{
							if (!(editType == "Edit") || enumerable2.Count() <= 0)
							{
								continue;
							}
							if (pgid != item.pgid)
							{
								flag = true;
								arg = item.pgnm;
								break;
							}
							if (enumerable2.Count() > 1)
							{
								flag = true;
								arg = item.pgnm;
								break;
							}
							if (enumerable2.Count() == 1)
							{
								if (!(id != ""))
								{
									flag = true;
									arg = item.pgnm;
									break;
								}
								if (((DIAE_eq)enumerable2.FirstOrDefault()).eid != Convert.ToInt32(id))
								{
									flag = true;
									arg = item.pgnm;
									break;
								}
							}
						}
					}
				}
			}
		}
		string text3 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_N", lang);
		string text4 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_Y", lang);
		if (flag)
		{
			return string.Format(format, fieldId, text3, string.Format(format2, arg), (!flag).ToString().ToLower());
		}
		return string.Format(format, fieldId, text4, "", (!flag).ToString().ToLower());
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_eq instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_eq).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "eid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static byte[] GetBytes(string str)
	{
		byte[] array = new byte[str.Length * 2];
		Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
		return array;
	}

	private static void _GetDefaultQueryInfo_Tag(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_shifttagMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "tid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Alm(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_almMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_almMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "aid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Tcv(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_tcvMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_tcvMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "sn", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "DIAE_tag", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}
}
