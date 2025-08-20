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
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_chSQLRepository
{
	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	private static readonly string ConnString = DaoConst.ConnString;

	private const string KidField = "kid";

	private const string CidField = "cid";

	private const string TsField = "ts";

	public static IEnumerable<DIAE_chMapModel> GetCollectionby(DIAE_chQbeModel pQbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_ch where del=0 ";
		if (pQbe.cid != 0)
		{
			text += " And cid =@cid ";
			val.Add("cid", (object)pQbe.cid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.hid))
		{
			text += " And hid =@hid ";
			val.Add("hid", (object)pQbe.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.chnm))
		{
			text += " And chnm =@chnm ";
			val.Add("chnm", (object)pQbe.chnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.tp))
		{
			text += " And tp =@tp ";
			val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.pgid != 0)
		{
			text += " And pgid =@pgid ";
			val.Add("pgid", (object)pQbe.pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		return SqlMapper.Query<DIAE_chMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_chMapModel GetObject(string hid, string pgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		new DIAE_chMapModel();
		DynamicParameters val = new DynamicParameters();
		val.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_ch where del=0 and hid =@hid and pgid=@pgid";
		return SqlMapper.Query<DIAE_chMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_ch GetChannelObject(string hid, string pgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_ch val = new DIAE_ch();
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_ch where del=0 and hid =@hid and pgid=@pgid";
		return SqlMapper.Query<DIAE_ch>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_ch GetCHObject(int cid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_ch val = new DIAE_ch();
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("cid", (object)cid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_ch where del=0 and cid =@cid";
		return SqlMapper.Query<DIAE_ch>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Modify(DIAE_ch instance)
	{ 
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		val.MessagesDesc = "";
		string text = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_ch).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "cid", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_ch set ");
		stringBuilder.AppendFormat("{0}", text);
		stringBuilder.AppendFormat(" where cid = {0}", instance.cid);//@audit-info SQL注入潜在，但无引用处
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(ConnString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DIAE_ch val2 = new DIAE_ch();
		try
		{
			sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				if (item.Key == "@ts")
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
			val2 = GetCHObject(instance.cid);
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

	public static MessageModel ModifyHrbyHr(string eid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_ch SET hr=0,ts=@ts WHERE hr=@hr ";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				hr = eid,
				ts = DateTime.Now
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

	public static string CheckChName(string chName, int chid, int pgid, string fieldId, string editType, string lang)
	{
		string text = "";
		string format = "[\"{0}\",{2},\"* {1}\"]";
		bool flag = false;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			var anon = new
			{
				pgid = pgid,
				chnm = chName,
				cid = chid
			};
			string text2 = "and cid <>@cid";
			string text3 = "Select chnm from DIAE_ch where chnm =@chnm and pgid =@pgid and del = '0' ";
			if (editType == "Edit")
			{
				text3 += text2;
			}
			IEnumerable<DIAE_chMapModel> enumerable = SqlMapper.Query<DIAE_chMapModel>((IDbConnection)sqlConnection, text3, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null && enumerable.Count() > 0)
			{
				flag = true;
			}
		}
		string arg = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_N", lang);
		string arg2 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_Y", lang);
		if (flag)
		{
			return string.Format(format, fieldId, arg, (!flag).ToString().ToLower());
		}
		return string.Format(format, fieldId, arg2, (!flag).ToString().ToLower());
	}
}
