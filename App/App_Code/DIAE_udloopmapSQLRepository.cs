using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udloopmapSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string vKid = DataHandlerDBCommon.GetDeviceID();

	public static IEnumerable<DIAE_udloopmapMapModel> GetCollectionby(DIAE_udloopmapQbeModel pQbe, out int pTotal)
	{
		IEnumerable<DIAE_udloopmapMapModel> enumerable = null;
		string pError = "";
		string text = "select a.hier_id,a.egy_id,a.kid,a.udloopmapid,a.ts,b.name as hier_name,c.name as egy_name ";
		text += " From DIAE_udloopmap a ";
		text += " left join DIAE_hierarchy b on a.hier_id =b.hier_id and a.kid=b.kid ";
		text += " left join DIAE_energytype c on a.egy_id= c.egy_id and a.kid =b.kid ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 = text2 + " And a.kid =" + Common._Addquotation(pQbe.kid);
			}
			if (pQbe.hier_id != 0)
			{
				text2 = text2 + " And a.hier_id =" + pQbe.hier_id;
			}
			if (pQbe.egy_id != 0)
			{
				text2 = text2 + " And a.egy_id =" + pQbe.egy_id;
			}
			if (pQbe.udloopmapid != 0)
			{
				text2 = text2 + " And a.udloopmapid =" + pQbe.udloopmapid;
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError, vDBType);
		if (dataTable.Rows.Count > 0)
		{
			try
			{
				enumerable = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_udloopmapMapModel>)((DataRow a) => new DIAE_udloopmapMapModel
				{
					hier_id = a.Field<short>("hier_id"),
					egy_id = a.Field<short>("egy_id"),
					hier_name = a.Field<string>("hier_name"),
					egy_name = a.Field<string>("egy_name"),
					ts = a.Field<DateTime>("ts"),
					kid = a.Field<string>("kid"),
					udloopmapid = a.Field<short>("udloopmapid")
				}));
				pTotal = enumerable.Count();
			}
			catch (Exception ex)
			{
				pTotal = 0;
				Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
			}
		}
		else
		{
			pTotal = 0;
		}
		return enumerable;
	}

	public static DIAE_udloopmapMapModel GetObject(int pUid)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		string pError = "";
		string text = "Select a.egy_id,a.hier_id,a.kid,a.udloopmapid,b.name as egy_name ,c.name as hier_name ";
		text += " From DIAE_udloopmap a";
		text += " left join DIAE_energytype b on a.egy_id=b.egy_id and a.kid=b.kid ";
		text += " left join DIAE_hierarchy c on a.hier_id=c.hier_id and a.kid=c.kid ";
		text += " where a.udloopmapid ={0}";
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, string.Format(text, pUid), out pError);
		DIAE_udloopmapMapModel result = new DIAE_udloopmapMapModel();
		if (dataTable.Rows.Count > 0)
		{
			result = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_udloopmapMapModel>)((DataRow a) => new DIAE_udloopmapMapModel
			{
				udloopmapid = a.Field<short>("udloopmapid"),
				egy_id = a.Field<short>("egy_id"),
				egy_name = a.Field<string>("egy_name"),
				hier_id = a.Field<short>("hier_id"),
				hier_name = a.Field<string>("hier_name"),
				kid = a.Field<string>("kid")
			})).FirstOrDefault();
		}
		return result;
	}

	public static DIAE_udloopmapMapModel GetObject(short hierId, short energyId)
	{
		string queryString = "select udloopmapid,hier_id,egy_id,kid,ts \r\n                from DIAE_udloopmap \r\n                where hier_id=@hier_id and egy_id=@egy_id and kid=@kid";
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				"@hier_id",
				hierId.ToString()
			},
			{
				"@egy_id",
				energyId.ToString()
			},
			{ "@kid", vKid }
		};
		DIAE_udloopmapMapModel result = null;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(vConnStr, queryString, paraDict);
			if (dataWithParameters.Rows.Count > 0)
			{
				result = dataWithParameters.AsEnumerable().Select((Func<DataRow, DIAE_udloopmapMapModel>)((DataRow row) => new DIAE_udloopmapMapModel
				{
					udloopmapid = row.Field<short>("udloopmapid"),
					hier_id = hierId,
					egy_id = energyId,
					kid = vKid,
					ts = row.Field<DateTime>("ts")
				})).FirstOrDefault();
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return result;
	}

	public static DIAE_udloopmapMultiModel GetMultiObject(int pHier, int pCate, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected O, but got Unknown
		DIAE_udloopmapMultiModel val = new DIAE_udloopmapMultiModel();
		string pError = "";
		DIAE_udloopmapMapModel val2 = new DIAE_udloopmapMapModel();
		DIAE_udlooptagmapMapModel val3 = new DIAE_udlooptagmapMapModel();
		DIAE_TAGMapModel val4 = new DIAE_TAGMapModel();
		IList<DIAE_udlooptagmapMapModel> list = new List<DIAE_udlooptagmapMapModel>();
		IList<DIAE_TAGMapModel> list2 = new List<DIAE_TAGMapModel>();
		string text = "Select a.udloopmapid,a.egy_id,a.hier_id,a.kid,b.name as egy_name,c.name as hier_name ";
		text += " From DIAE_udloopmap a  ";
		text += " left join DIAE_energytype b on a.egy_id =b.egy_id and a.kid=b.kid ";
		text += " left join DIAE_hierarchy c on a.hier_id =c.hier_id and a.kid=c.kid ";
		text += " where a.hier_id={0} and a.egy_id ={1} and a.kid ='{2}'";
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, string.Format(text, pHier, pCate, pKid), out pError);
		if (dataTable.Rows.Count > 0)
		{
			val2.hier_id = (short)dataTable.Rows[0]["hier_id"];
			val2.kid = (string)dataTable.Rows[0]["kid"];
			val2.egy_id = (short)dataTable.Rows[0]["egy_id"];
			val2.udloopmapid = (short)dataTable.Rows[0]["udloopmapid"];
			val2.egy_name = (string)dataTable.Rows[0]["egy_name"];
			val2.hier_name = (string)dataTable.Rows[0]["hier_name"];
			val.DIAE_udloopmapMap = val2;
			text = "Select a.udlooptagmapid,a.tid,a.kid ,a.tp,a.udloopmapid,b.tagnm,{1}(b.cm,'') as cm,b.sc,b.un,b.reg,convert(varchar(10),b.tp) as tag_tp ";
			text += " From DIAE_udlooptagmap a ";
			text += "left join DIAE_tag b on a.tid=b.tid and a.kid =b.kid ";
			text += " where a.udloopmapid = {0}";
			dataTable = ADODBInterface.OpenDataTable(vConnStr, string.Format(text, dataTable.Rows[0]["udloopmapid"].ToString(), DataHandlerCommon.GetNullStr(vDBType)), out pError);
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
				{
					val3 = new DIAE_udlooptagmapMapModel();
					val3.udlooptagmapid = (int)dataTable.Rows[i]["udlooptagmapid"];
					val3.tp = (byte)dataTable.Rows[i]["tp"];
					val3.tid = (int)dataTable.Rows[i]["tid"];
					val3.kid = (string)dataTable.Rows[i]["kid"];
					val3.udloopmapid = (short)dataTable.Rows[i]["udloopmapid"];
					list.Add(val3);
					val4 = new DIAE_TAGMapModel();
					val4.Tag_id = (int)dataTable.Rows[i]["tid"];
					val4.Tag_Kid = (string)dataTable.Rows[i]["kid"];
					val4.Tag_Name = (string)dataTable.Rows[i]["tagnm"];
					val4.Tag_Desc = (string)dataTable.Rows[i]["cm"];
					val4.Tag_Decimal = (int)dataTable.Rows[i]["sc"];
					val4.Tag_Reg = (string)dataTable.Rows[i]["reg"];
					val4.Tag_Tp = (string)dataTable.Rows[i]["tag_tp"];
					val4.Tag_Unit = (string)dataTable.Rows[i]["un"];
					val4.Tag_Type = dataTable.Rows[i]["tp"].ToString();
					list2.Add(val4);
				}
			}
			val.DIAE_udlooptagmapMaps = list.AsEnumerable();
			val.DIAE_tagMaps = list2;
		}
		dataTable.Dispose();
		return val;
	}

	public static MessageModel Create(DIAE_udloopmapMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		new SqlCommand();
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		string text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Insert into DIAE_udloopmap(hier_id,egy_id,kid,ts)values");
		stringBuilder.AppendFormat("('{0}',{1},N'{2}','{3}');", pInstance.DIAE_udloopmapMap.hier_id, pInstance.DIAE_udloopmapMap.egy_id, pInstance.DIAE_udloopmapMap.kid, text);
		stringBuilder.Append("select scope_identity();");
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int num = Convert.ToInt32(new SqlCommand(stringBuilder.ToString(), sqlConnection)
			{
				CommandType = CommandType.Text,
				Transaction = sqlTransaction
			}.ExecuteScalar());
			foreach (DIAE_udlooptagmapMapModel dIAE_udlooptagmapMap in pInstance.DIAE_udlooptagmapMaps)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("Insert into DIAE_udlooptagmap(tid,udloopmapid,kid,tp)values(");
				stringBuilder.AppendFormat("{0},{1},N'{2}','{3}')", dIAE_udlooptagmapMap.tid, num, dIAE_udlooptagmapMap.kid, dIAE_udlooptagmapMap.tp);
				SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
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

	public static MessageModel Modify(DIAE_udloopmapMultiModel pInstance)
	{ //@audit-issue 存在SQL注入 但无引用处
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string arg = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		new SqlCommand();
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_udloopmap ");
		stringBuilder.AppendFormat(" set ts='{0}' ", arg);
		GetMultiObject(pInstance.DIAE_udloopmapMap.hier_id, pInstance.DIAE_udloopmapMap.egy_id, pInstance.DIAE_udloopmapMap.kid);
		stringBuilder.AppendFormat(" where udloopmapid={0} ", pInstance.DIAE_udloopmapMap.udloopmapid);
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Delete from DIAE_udlooptagmap where udloopmapid={0} ", pInstance.DIAE_udloopmapMap.udloopmapid);
			SqlCommand sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand2.CommandType = CommandType.Text;
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			foreach (DIAE_udlooptagmapMapModel dIAE_udlooptagmapMap in pInstance.DIAE_udlooptagmapMaps)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("Insert into DIAE_udlooptagmap(tid,kid,udloopmapid,tp)values(");
				stringBuilder.AppendFormat("{0},N'{1}',{2},'{3}')", dIAE_udlooptagmapMap.tid, dIAE_udlooptagmapMap.kid, pInstance.DIAE_udloopmapMap.udloopmapid, dIAE_udlooptagmapMap.tp);
				SqlCommand sqlCommand3 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
				sqlCommand3.CommandType = CommandType.Text;
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			sqlTransaction.Rollback();
			Common.writeLog("", stringBuilder.ToString() + "--" + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static int Delete(int pUid)
	{
		string pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Delete from  DIAE_udloopmap where udloopmapid={0} ", pUid);
		return ADODBInterface.ExcuteSQL(vConnStr, stringBuilder.ToString(), out pError);
	}
}
