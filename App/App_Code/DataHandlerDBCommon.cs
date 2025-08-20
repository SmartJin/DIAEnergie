using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DataHandlerDBCommon
{
	private static string vDBtype = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static string GetDeviceID()
	{
		string text = "";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "SELECT top 1 kid FROM DIAE_hasp WHERE del<>'1' order by sn asc ";
		return SqlMapper.Query<DIAE_HASPMapModel>((IDbConnection)sqlConnection, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault().Kid;
	}

	public static MessageModel checkDBConnection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(vConnStr);
			if (sqlConnection.State == ConnectionState.Closed)
			{
				sqlConnection.Open();
			}
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		return val;
	}

	public static string GetSeq(string pSeqName, string pSeqProg, string pDBType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		string pError = "";
		IList<DIAE_SeqQbeModel> list = new List<DIAE_SeqQbeModel>();
		DIAE_SeqQbeModel val = new DIAE_SeqQbeModel();
		val.Para_Name = "SeqName";
		val.Para_Value = pSeqName;
		val.Para_InOut = "In";
		val.Para_Type = "Varchar";
		val.Para_Size = 128;
		list.Add(val);
		val = new DIAE_SeqQbeModel();
		val.Para_Name = "SeqKid";
		val.Para_Value = DaoConst.KidValue;
		val.Para_InOut = "In";
		val.Para_Type = "Varchar";
		val.Para_Size = 128;
		list.Add(val);
		val = new DIAE_SeqQbeModel();
		val.Para_Name = "MaxSeq";
		val.Para_InOut = "Out";
		val.Para_Type = "Int";
		val.Para_Size = 128;
		list.Add(val);
		return ADODB_MSSQL.ExecSP(vConnStr, pSeqProg, list, out pError);
	}

	public static string CurTimeFromDB(string pDBType)
	{
		string[] array = new string[2] { "MSSQL", "ORACLE" };
		return (new string[2] { "getdate()", "sysdate" })[Array.IndexOf(array, pDBType)];
	}

	public static DateTime GetDBTime(string pDBType)
	{
		DateTime result = DateTime.Now;
		string pError = "";
		string format = "select {0}  ";
		DateTime.TryParse(ADODBInterface.GetData(vConnStr, string.Format(format, CurTimeFromDB(pDBType)), out pError), out result);
		return result;
	}

	public static DataTable GetDeviceList(string vType)
	{
		new DataTable();
		string text = "";
		string pError = "";
		text = ((!(vType == "ICS")) ? "SELECT kid AS value ,nm AS text FROM DIAE_hasp WHERE del<>'1' ORDER BY sn" : "SELECT kid AS value ,nm AS text FROM DIAE_hasp WHERE sn IN (SELECT MIN(sn) FROM DIAE_hasp where del<>'1')");
		DataTable result = ADODBInterface.OpenDataTable(vConnStr, text, out pError);
		if (pError != "")
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, text + "--" + pError);
		}
		return result;
	}

	public static string _GetPMTValue(string pPnm, string pKid)
	{
		DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject(pPnm, pKid);
		if (val != null)
		{
			return val.vl;
		}
		return "";
	}

	public static DateTime GetCurrentTime()
	{
		string pError = "";
		string data = ADODBInterface.GetData(vConnStr, "SELECT current_timestamp", out pError);
		if (pError.Trim().Length > 0)
		{
			return DateTime.Now;
		}
		return DateTime.Parse(data);
	}
}
