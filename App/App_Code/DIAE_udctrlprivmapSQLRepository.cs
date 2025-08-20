using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udctrlprivmapSQLRepository
{
	private static string vConnStr = DaoConst.ConnString;

	public static IEnumerable<DIAE_udctrlprivmapMapModel> GetCollectionby(DIAE_udctrlprivmapQbeModel pQbe, out int pTotal)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		IEnumerable<DIAE_udctrlprivmapMapModel> enumerable = null;
		string text = "select a.* From DIAE_udctrlprivmap a where 1=1 ";
		DynamicParameters val = new DynamicParameters();
		if (pQbe != null)
		{
			if (pQbe.udgrpid != 0)
			{
				val.Add("udgrpid", (object)pQbe.udgrpid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And a.udgrpid =@udgrpid ";
			}
			if (pQbe.grp_id != 0)
			{
				val.Add("grp_id", (object)pQbe.grp_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And a.grp_id =@grp_id ";
			}
			if (!string.IsNullOrEmpty(pQbe.hid))
			{
				val.Add("hid", (object)pQbe.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And a.hid =@hid ";
			}
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_udctrlprivmapMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static MessageModel MultiCreate(IList<DIAE_udctrlprivmapMapModel> pCtrls)
	{//@audit-issue 存在SQL注入
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		val.MessagesDesc = "";
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		string text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Delete from DIAE_udctrlprivmap where hid='{0}' and kid='{1}'", pCtrls[0].hid, pCtrls[0].kid);
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			for (int i = 0; i <= pCtrls.Count - 1; i++)
			{
				if (pCtrls[i].grp_id != 0)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("Insert into DIAE_udctrlprivmap(hid,grp_id,kid,ts)values(");
					stringBuilder.AppendFormat("'{0}','{1}',N'{2}','{3}')", pCtrls[i].hid, pCtrls[i].grp_id, pCtrls[i].kid, text);
					SqlCommand sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
					sqlCommand2.CommandType = CommandType.Text;
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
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
}
