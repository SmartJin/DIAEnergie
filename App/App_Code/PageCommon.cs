using System;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Reflection;

public class PageCommon
{
	public static int updatePage_UD(string pDBType, int pPGID, string pPGHM, string pConnConfig, string pPGNM, string pCM, string pPGType, byte[] pImagebyte, int pPw, int pPh, string pKID, string pPGISFile, string phier_id, out string pError)
	{
		int result = 0;
		pError = "";
		if (pDBType == "MSSQL")
		{
			result = updatePageMSSQL_UD(pPGID, pPGHM, pConnConfig, pPGNM, pCM, pPGType, pImagebyte, pPw, pPh, pKID, pPGISFile, phier_id, out pError);
		}
		return result;
	}

	public static int updatePageMSSQL_UD(int pPGID, string pPGHM, string pConnConfig, string pPGNM, string pCM, string pPGType, byte[] pImagebyte, int pPw, int pPh, string pKID, string pPGISFile, string phier_id, out string pError)
	{
		int result = 0;
		pError = "";
		string cmdText = "";
		using (SqlConnection sqlConnection = new SqlConnection(pConnConfig))
		{
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			_ = pPGHM == "1";
			cmdText = ((pPGID != 0) ? ((!(pPGISFile != "Y")) ? "UPDATE DIAE_pg SET pgnm =@pgnm ,cm=@cm,ts =@ts,tp=@tp,pw=@pw,ph=@ph, hier_id=@hier_id where pgid =@pgid AND kid=@kid " : "UPDATE DIAE_pg SET pgnm =@pgnm , img =@img,cm=@cm,ts =@ts,tp=@tp,pw=@pw,ph=@ph ,hier_id=@hier_id where pgid =@pgid AND kid=@kid") : ((!(pPGISFile != "Y")) ? "INSERT INTO DIAE_pg (pgnm,cm,ts,tp,pw,ph,kid,hier_id)VALUES(@pgnm,@cm,@ts,@tp,@pw,@ph,@kid,@hier_id);select scope_identity();" : "INSERT INTO DIAE_pg (pgnm,img,cm,ts,tp,pw,ph,kid,hier_id)VALUES(@pgnm,@img,@cm,@ts,@tp,@pw,@ph,@kid,@hier_id);select scope_identity();"));
			sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.Clear();
			sqlCommand.Parameters.Add(new SqlParameter("@pgnm", pPGNM));
			if (pPGISFile != "Y")
			{
				sqlCommand.Parameters.Add(new SqlParameter("@img", pImagebyte));
			}
			sqlCommand.Parameters.Add(new SqlParameter("@cm", pCM));
			sqlCommand.Parameters.Add(new SqlParameter("@ts", DateTime.Now));
			sqlCommand.Parameters.Add(new SqlParameter("@tp", pPGType));
			sqlCommand.Parameters.Add(new SqlParameter("@pw", pPw));
			sqlCommand.Parameters.Add(new SqlParameter("@ph", pPh));
			sqlCommand.Parameters.Add(new SqlParameter("@hier_id", phier_id));
			if (pPGID != 0)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@pgid", pPGID));
			}
			sqlCommand.Parameters.Add(new SqlParameter("@kid", pKID));
			try
			{
				result = Convert.ToInt32(sqlCommand.ExecuteScalar());
			}
			catch (Exception ex)
			{
				pError = ex.Message;
				Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			}
			finally
			{
				sqlCommand.Dispose();
				sqlConnection.Dispose();
			}
		}
		return result;
	}

	public static int updatePage(string pDBType, int pPGID, string pPGHM, string pConnConfig, string pPGNM, string pCM, string pPGType, byte[] pImagebyte, int pPw, int pPh, string pKID, string pPGISFile, out string pError)
	{
		int result = 0;
		pError = "";
		if (pDBType == "MSSQL")
		{
			result = updatePageMSSQL(pPGID, pPGHM, pConnConfig, pPGNM, pCM, pPGType, pImagebyte, pPw, pPh, pKID, pPGISFile, out pError);
		}
		return result;
	}

	public static int updatePageMSSQL(int pPGID, string pPGHM, string pConnConfig, string pPGNM, string pCM, string pPGType, byte[] pImagebyte, int pPw, int pPh, string pKID, string pPGISFile, out string pError)
	{
		int result = 0;
		pError = "";
		string text = "";
		using (SqlConnection sqlConnection = new SqlConnection(pConnConfig))
		{
			sqlConnection.Open();
			text = ((pPGID != 0) ? ((!(pPGISFile != "Y")) ? "UPDATE DIAE_pg SET pgnm =@pgnm ,cm=@cm,ts =@ts,tp=@tp,pw=@pw,ph=@ph where pgid =@pgid AND kid=@kid" : "UPDATE DIAE_pg SET pgnm =@pgnm , img =@img,cm=@cm,ts =@ts,tp=@tp,pw=@pw,ph=@ph where pgid =@pgid AND kid=@kid") : ((!(pPGISFile != "Y")) ? "INSERT INTO DIAE_pg (pgnm,cm,ts,tp,pw,ph,kid)VALUES(@pgnm,@cm,@ts,@tp,@pw,@ph,@kid);select scope_identity();" : "INSERT INTO DIAE_pg (pgnm,img,cm,ts,tp,pw,ph,kid)VALUES(@pgnm,@img,@cm,@ts,@tp,@pw,@ph,@kid);select scope_identity();"));
			SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
			sqlCommand.Parameters.Clear();
			sqlCommand.Parameters.Add(new SqlParameter("@pgnm", pPGNM));
			if (pPGISFile != "Y")
			{
				sqlCommand.Parameters.Add(new SqlParameter("@img", pImagebyte));
			}
			sqlCommand.Parameters.Add(new SqlParameter("@cm", pCM));
			sqlCommand.Parameters.Add(new SqlParameter("@ts", DateTime.Now));
			sqlCommand.Parameters.Add(new SqlParameter("@tp", pPGType));
			sqlCommand.Parameters.Add(new SqlParameter("@pw", pPw));
			sqlCommand.Parameters.Add(new SqlParameter("@ph", pPh));
			if (pPGID != 0)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@pgid", pPGID));
			}
			sqlCommand.Parameters.Add(new SqlParameter("@kid", pKID));
			try
			{
				result = Convert.ToInt32(sqlCommand.ExecuteScalar());
			}
			catch (Exception ex)
			{
				pError = ex.Message;
				Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			}
			finally
			{
				sqlCommand.Dispose();
				sqlConnection.Dispose();
			}
		}
		return result;
	}

	public static byte[] getPageimg(string pType, string pConnStr, string pDBType, string pSql, string pPgid, string pKid, out string pError)
	{
		byte[] result = new byte[0];
		pError = "";
		if (pDBType == "MSSQL")
		{
			result = getPageimgMSSQL(pType, pConnStr, pSql, pPgid, pKid, out pError);
		}
		return result;
	}

	private static byte[] getPageimg_MSSQL(string pType, string pConnStr, string pSql, string pPgid, string pKid)
	{
		byte[] result = new byte[0];
		pSql = pSql.Replace("@pgid", "?").Replace("@kid", "?");
		using OleDbConnection oleDbConnection = new OleDbConnection(pConnStr);
		OleDbCommand oleDbCommand = new OleDbCommand(pSql, oleDbConnection);
		oleDbCommand.Parameters.Clear();
		oleDbCommand.Parameters.Add(new OleDbParameter("?", pPgid));
		oleDbCommand.Parameters.Add(new OleDbParameter("?", pKid));
		oleDbConnection.Open();
		OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
		if (oleDbDataReader.Read() && oleDbDataReader["img"] != DBNull.Value && !Common.ByteArrayCompare((byte[])oleDbDataReader["img"], new byte[0]))
		{
			result = (byte[])oleDbDataReader["img"];
		}
		oleDbDataReader.Close();
		return result;
	}

	private static byte[] getPageimgMSSQL(string pType, string pConnStr, string pSql, string pPgid, string pKid, out string pError)
	{
		byte[] result = new byte[0];
		pError = "";
		using (SqlConnection sqlConnection = new SqlConnection(pConnStr))
		{
			SqlCommand sqlCommand = new SqlCommand(pSql, sqlConnection);
			sqlCommand.Parameters.Clear();
			sqlCommand.Parameters.Add(new SqlParameter("@pgid", pPgid));
			sqlCommand.Parameters.Add(new SqlParameter("@kid", pKid));
			sqlCommand.Parameters.Add(new SqlParameter("@eid", pPgid));
			sqlConnection.Open();
			try
			{
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read() && sqlDataReader["img"] != DBNull.Value && !Common.ByteArrayCompare((byte[])sqlDataReader["img"], new byte[0]))
				{
					result = (byte[])sqlDataReader["img"];
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
				pError = ex.Message;
				Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			}
		}
		return result;
	}
}
