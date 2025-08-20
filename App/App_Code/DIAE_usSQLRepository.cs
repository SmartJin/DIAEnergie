using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Lib.Domain.ViewModels.WebApi;

public class DIAE_usSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string vKid = DataHandlerDBCommon.GetDeviceID();

	private const string TABLE_NAME = "DIAE_us";

	private const string FIELD_UID = "uid";

	private const string FIELD_UNM = "unm";

	private const string FIELD_PW = "pw";

	private const string FIELD_DEPT = "dept";

	private const string FIELD_EM = "em";

	private const string FIELD_MP = "mp";

	private const string FIELD_KID = "kid";

	private const string FIELD_CNM = "cnm";

	private const string FIELD_CM = "cm";

	private const string FIELD_LOG_PG = "log_pg";

	private const string FIELD_TS = "ts";

	private const string FIELD_GRP_ID = "grp_id";

	private const string FIELD_PGID = "pgid";

	private const string FIELD_ITV = "itv";

	private const string FIELD_IDX = "idx";

	public static IEnumerable<DIAE_usMapModel> GetCollectionby(DIAE_usQbeModel pQbe, string pLang, out int pTotal)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_usMapModel> enumerable = null;
		string text = "select a.kid,a.uid,a.unm,a.cnm,a.em,a.mp ,a.dept,coalesce(a.cm,'') as cm , a.ts,a.log_pg,coalesce(e.pgid,0) as hm_pg ,coalesce(b.pgnm,'') as hm_name,d.name as log_name ";
		text += " From DIAE_us a ";
		text += " left join DIAE_privfunc c on a.log_pg = c.func_id and a.kid = c.kid ";
		text += " left join DIAE_privfunc_lang d on c.func_id = d.func_id and c.kid = d.kid ";
		text += " left join DIAE_uspgmap e on a.uid=e.uid and a.kid =e.kid";
		text += " left join DIAE_pg b on e.pgid = b.pgid and  e.kid = b.kid ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		DynamicParameters val = new DynamicParameters();
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.mp))
			{
				text2 += " And COALESCE(a.mp,'')=@mp";
				val.Add("mp", (object)pQbe.mp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.unm))
			{
				text2 += " And a.unm=@unm";
				val.Add("unm", (object)pQbe.unm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cnm))
			{
				text2 += " And a.cnm =@cnm";
				val.Add("cnm", (object)pQbe.cnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cm))
			{
				text2 += " And a.cm=@cm";
				val.Add("cm", (object)pQbe.cm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.dept))
			{
				text2 += " And a.dept =@dept";
				val.Add("dept", (object)pQbe.dept, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.em))
			{
				text2 += " And a.em =@em";
				val.Add("em", (object)pQbe.em, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 += " And a.kid =@kid";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hm_pg != 0)
			{
				text2 += " And e.pgid =@pgid";
				val.Add("pgid", (object)pQbe.hm_pg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.log_pg != 0)
			{
				text2 += " And a.log_pg =@log_pg";
				val.Add("log_pg", (object)pQbe.log_pg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.grp_id != null && pQbe.grp_id.Count() > 0)
			{
				text2 += " And a.uid in ( select uid from DIAE_privusergrp where grp_id in @grp_id and kid =@kid )";
				val.Add("kid", (object)DaoConst.KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val.Add("grp_id", (object)pQbe.grp_id.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			text2 += " And d.lang_id =@lang_id";
			val.Add("lang_id", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			if (((GenericQbeModel)pQbe).AuthUser != "")
			{
				IList<short> list = new List<short>();
				list = DIAE_privgrpSQLRepository.GetHierList(((GenericQbeModel)pQbe).AuthUser, pQbe.kid);
				if (list.Count > 0)
				{
					text2 += "   And a.uid in ( select uid from DIAE_privusergrp where grp_id in  ( select grp_id from DIAE_privgrphiermap where hier_id in @hier_id ))";
					text2 += "  And a.uid in ( select uid from DIAE_privusergrp where grp_id not in (select grp_id from DIAE_privgrphiermap where hier_id not in @hier_id ) )";
					val.Add("hier_id", (object)list.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static IEnumerable<DIAE_usMapModel> GetCollectionby(DIAE_usQbeModel pQbe, out int pTotal)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_usMapModel> enumerable = null;
		string text = "select a.kid,a.uid,a.unm,a.cnm,a.em,a.mp ,a.dept,coalesce(a.cm,'') as cm , a.ts,a.log_pg,coalesce(e.pgid,0) as hm_pg ,coalesce(b.pgnm,'') as hm_name,d.name as log_name ";
		text += " From DIAE_us a ";
		text += " left join DIAE_privfunc c on a.log_pg = c.func_id and a.kid = c.kid ";
		text += " left join DIAE_privfunc_lang d on c.func_id = d.func_id and c.kid = d.kid ";
		text += " left join DIAE_uspgmap e on a.uid=e.uid and a.kid =e.kid";
		text += " left join DIAE_pg b on e.pgid = b.pgid and  e.kid = b.kid ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		DynamicParameters val = new DynamicParameters();
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.mp))
			{
				text2 += " And COALESCE(a.mp,'')=@mp";
				val.Add("mp", (object)pQbe.mp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.unm))
			{
				text2 += " And a.unm=@unm";
				val.Add("unm", (object)pQbe.unm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cnm))
			{
				text2 += " And a.cnm =@cnm";
				val.Add("cnm", (object)pQbe.cnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cm))
			{
				text2 += " And a.cm=@cm";
				val.Add("cm", (object)pQbe.cm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.dept))
			{
				text2 += " And a.dept =@dept";
				val.Add("dept", (object)pQbe.dept, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.em))
			{
				text2 += " And a.em =@em";
				val.Add("em", (object)pQbe.em, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 += " And a.kid =@kid";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hm_pg != 0)
			{
				text2 += " And e.pgid =@pgid";
				val.Add("pgid", (object)pQbe.hm_pg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.log_pg != 0)
			{
				text2 += " And a.log_pg =@log_pg";
				val.Add("log_pg", (object)pQbe.log_pg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.grp_id != null && pQbe.grp_id.Count() > 0)
			{
				text2 += " And a.uid in ( select uid from DIAE_privusergrp where grp_id in @grp_id and kid =@kid )";
				val.Add("grp_id", (object)pQbe.grp_id.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).Lang))
			{
				text2 += " And d.lang_id =@lang_id";
				val.Add("lang_id", (object)((GenericQbeModel)pQbe).Lang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (((GenericQbeModel)pQbe).AuthUser != "")
			{
				IList<short> list = new List<short>();
				list = DIAE_privgrpSQLRepository.GetHierList(((GenericQbeModel)pQbe).AuthUser, pQbe.kid);
				if (list.Count > 0)
				{
					text2 += "   And a.uid in ( select uid from DIAE_privusergrp where grp_id in  ( select grp_id from DIAE_privgrphiermap where hier_id in @hier_id ) and kid=@kid)";
					text2 += "  And a.uid in ( select uid from DIAE_privusergrp where grp_id not in (select grp_id from DIAE_privgrphiermap where hier_id not in @hier_id  ) and kid=@kid)";
					val.Add("hier_id", (object)list.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
		}
		string text3 = "";
		if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).Lang))
		{
			text3 = $" order by   {((GenericQbeModel)pQbe).OrderBy}";
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static IEnumerable<DIAE_usMapModel> GetCollection(DIAE_usQbeModel pQbe)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		string text = "select * from  diae_us where 1=1 ";
		IEnumerable<DIAE_usMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		if (!string.IsNullOrEmpty(pQbe.mp))
		{
			text += " And COALESCE(mp,'')=@mp";
			val.Add("mp", (object)pQbe.mp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.unm))
		{
			text += " And unm=@unm";
			val.Add("unm", (object)pQbe.unm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.cnm))
		{
			text += " And cnm =@cnm";
			val.Add("cnm", (object)pQbe.cnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.cm))
		{
			text += " And cm=@cm";
			val.Add("cm", (object)pQbe.cm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.dept))
		{
			text += " And dept =@dept";
			val.Add("dept", (object)pQbe.dept, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.em))
		{
			text += " And em =@em";
			val.Add("em", (object)pQbe.em, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.kid))
		{
			text += " And kid =@kid";
			val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.log_pg != 0)
		{
			text += " And log_pg =@log_pg";
			val.Add("log_pg", (object)pQbe.log_pg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.grp_id != null && pQbe.grp_id.Count() > 0)
		{
			text += " And uid in ( select uid from DIAE_privusergrp where grp_id in @grp_id and kid = @kid)";
			val.Add("grp_id", (object)pQbe.grp_id.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).Lang))
		{
			text += $" order by   {((GenericQbeModel)pQbe).OrderBy}";
		}
		return SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_usMapModel GetObject(string pUser)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_usMapModel val = new DIAE_usMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "Select a.uid,a.unm,a.cnm,a.mp,a.em, coalesce(a.dept,'') as dept, coalesce(a.cm,'') as cm , a.ts,a.pw,a.log_pg,coalesce(b.pgid,0) as hm_pg ";
		text += " From DIAE_us a";
		text += " left join DIAE_uspgmap b on a.uid=b.uid and a.kid=b.kid ";
		text += " where a.unm =@unm";
		text += " and a.kid =@kid";
		return SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, text, (object)new
		{
			unm = pUser,
			kid = vKid
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static int getIsShwMenu(int pUid)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		int result = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			new List<DIAE_privusergrpMapModel>();
			string text = "Select b.menu ";
			text += " From DIAE_privusergrp a ";
			text += "left join DIAE_privgrp b on a.grp_id=b.grp_id ";
			text += " where a.uid =@uid";
			DynamicParameters val = new DynamicParameters();
			val.Add("uid", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			foreach (DIAE_privusergrpMapModel item in SqlMapper.Query<DIAE_privusergrpMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null))
			{
				if (item.menu == 1)
				{
					result = 1;
					break;
				}
			}
		}
		return result;
	}

	public static DIAE_usMultiModel GetMultiObject(int pUid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		DIAE_usMultiModel val = new DIAE_usMultiModel();
		DIAE_usMapModel val2 = new DIAE_usMapModel();
		new DIAE_privusergrpMapModel();
		new List<DIAE_privusergrpMapModel>();
		IList<DIAE_privusergrpMapModel> list = new List<DIAE_privusergrpMapModel>();
		new DIAE_pgplayMapModel();
		IEnumerable<DIAE_pgplayMapModel> enumerable = new List<DIAE_pgplayMapModel>();
		DynamicParameters val3 = new DynamicParameters();
		string text = "Select a.uid,a.unm,a.cnm,a.mp,a.em, coalesce(a.dept,'') as dept, coalesce(a.cm,'') as cm , a.ts,a.pw,a.log_pg,coalesce(b.pgid,0) as hm_pg ";
		text += " From DIAE_us a ";
		text += " left join DIAE_uspgmap b on a.uid=b.uid and a.kid=b.kid ";
		text += " where a.uid =@uid";
		text += " and a.kid =@kid";
		val3.Add("uid", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		val2 = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		text = "Select a.usergrp_id,a.uid,a.grp_id,a.kid, a.ts,b.name,b.menu ";
		text += " From DIAE_privusergrp a ";
		text += "left join DIAE_privgrp b on a.grp_id=b.grp_id ";
		text += " where a.uid =@uid";
		val3 = new DynamicParameters();
		val3.Add("uid", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		foreach (DIAE_privusergrpMapModel item in SqlMapper.Query<DIAE_privusergrpMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null))
		{
			item.unm = val2.unm;
			list.Add(item);
		}
		val3 = new DynamicParameters();
		text = "select a.upgid,a.pgid,a.uid,a.itv,a.idx,b.pgnm,a.kid from DIAE_pgplay a ";
		text += " left join DIAE_pg b on a.pgid=b.pgid and a.kid =b.kid ";
		text += " where a.uid =@uid";
		val3.Add("uid", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		enumerable = SqlMapper.Query<DIAE_pgplayMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		val.DIAE_usMap = val2;
		val.DIAE_privusergrpMaps = list.AsEnumerable();
		val.DIAE_pgplayMaps = enumerable.AsEnumerable();
		return val;
	}

	public static MessageModel Create(DIAE_usMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		new SqlCommand();
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		string value = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(pInstance.DIAE_usMap.pw, "md5"));
		string value2 = Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Insert into DIAE_us(unm,cnm,mp,em,dept,cm,pw,ts,log_pg,kid)values(@unm,@cnm,@mp,@em,@dept,@cm,@pw,@ts,@log_pg,@kid)");
		stringBuilder.Append("select scope_identity();");
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.Parameters.AddWithValue("unm", pInstance.DIAE_usMap.unm);
			sqlCommand.Parameters.AddWithValue("cnm", pInstance.DIAE_usMap.cnm);
			sqlCommand.Parameters.AddWithValue("mp", pInstance.DIAE_usMap.mp);
			sqlCommand.Parameters.AddWithValue("em", pInstance.DIAE_usMap.em);
			sqlCommand.Parameters.AddWithValue("dept", pInstance.DIAE_usMap.dept);
			sqlCommand.Parameters.AddWithValue("cm", pInstance.DIAE_usMap.cm);
			sqlCommand.Parameters.AddWithValue("pw", value2);
			sqlCommand.Parameters.AddWithValue("ts", value);
			sqlCommand.Parameters.AddWithValue("log_pg", pInstance.DIAE_usMap.log_pg);
			sqlCommand.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in pInstance.DIAE_privusergrpMaps)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("Insert into DIAE_privusergrp(uid,grp_id,kid,ts)values(");
				stringBuilder.Append("@uid,@grp_id,@kid,@ts)");
				SqlCommand sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.Parameters.AddWithValue("uid", num);
				sqlCommand2.Parameters.AddWithValue("grp_id", dIAE_privusergrpMap.grp_id);
				sqlCommand2.Parameters.AddWithValue("kid", dIAE_privusergrpMap.kid);
				sqlCommand2.Parameters.AddWithValue("ts", value);
				sqlCommand2.ExecuteNonQuery();
			}
			foreach (DIAE_uspgmapMapModel dIAE_uspgmapMap in pInstance.DIAE_uspgmapMaps)
			{
				if (dIAE_uspgmapMap.pgid != 0)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("Insert into DIAE_uspgmap(uid,pgid,kid,ts)values(");
					stringBuilder.Append("@uid,@pgid,@kid,@ts)");
					SqlCommand sqlCommand3 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
					sqlCommand3.CommandType = CommandType.Text;
					sqlCommand3.Transaction = sqlTransaction;
					sqlCommand3.Parameters.AddWithValue("ts", value);
					sqlCommand3.Parameters.AddWithValue("kid", dIAE_uspgmapMap.kid);
					sqlCommand3.Parameters.AddWithValue("uid", num);
					sqlCommand3.Parameters.AddWithValue("pgid", dIAE_uspgmapMap.pgid);
					sqlCommand3.ExecuteNonQuery();
				}
			}
			foreach (DIAE_pgplayMapModel dIAE_pgplayMap in pInstance.DIAE_pgplayMaps)
			{
				if (dIAE_pgplayMap.pgid != 0)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("Insert into DIAE_pgplay(uid,pgid,kid,itv,idx)values(");
					stringBuilder.Append("@uid,@pgid,@kid,@itv,@idx)");
					SqlCommand sqlCommand4 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
					sqlCommand4.CommandType = CommandType.Text;
					sqlCommand4.Transaction = sqlTransaction;
					sqlCommand4.Parameters.AddWithValue("itv", dIAE_pgplayMap.itv);
					sqlCommand4.Parameters.AddWithValue("idx", dIAE_pgplayMap.idx);
					sqlCommand4.Parameters.AddWithValue("kid", dIAE_pgplayMap.kid);
					sqlCommand4.Parameters.AddWithValue("uid", num);
					sqlCommand4.Parameters.AddWithValue("pgid", dIAE_pgplayMap.pgid);
					sqlCommand4.ExecuteNonQuery();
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

	public static MessageModel Modify(DIAE_usMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string value = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		new SqlCommand();
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(pInstance.DIAE_usMap.pw, "md5"));
		string value2 = Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_us set cnm=@cnm,em=@em,mp=@mp,dept=@dept,ts=@ts,cm=@cm,log_pg=@log_pg ");
		if (GetMultiObject(pInstance.DIAE_usMap.uid).DIAE_usMap.pw != pInstance.DIAE_usMap.pw)
		{
			stringBuilder.Append(" ,pw=@pw");
		}
		stringBuilder.Append(" where uid=@uid and kid=@kid");
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.Parameters.AddWithValue("cnm", pInstance.DIAE_usMap.cnm);
			sqlCommand.Parameters.AddWithValue("em", pInstance.DIAE_usMap.em);
			sqlCommand.Parameters.AddWithValue("mp", pInstance.DIAE_usMap.mp);
			sqlCommand.Parameters.AddWithValue("dept", pInstance.DIAE_usMap.dept);
			sqlCommand.Parameters.AddWithValue("ts", value);
			sqlCommand.Parameters.AddWithValue("cm", pInstance.DIAE_usMap.cm);
			sqlCommand.Parameters.AddWithValue("log_pg", pInstance.DIAE_usMap.log_pg);
			sqlCommand.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
			sqlCommand.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
			sqlCommand.Parameters.AddWithValue("pw", value2);
			sqlCommand.ExecuteNonQuery();
			stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete from DIAE_privusergrp where uid=@uid and kid=@kid");
			SqlCommand sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand2.CommandType = CommandType.Text;
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
			sqlCommand2.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
			sqlCommand2.ExecuteNonQuery();
			foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in pInstance.DIAE_privusergrpMaps)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("Insert into DIAE_privusergrp(uid,grp_id,kid,ts)values(@uid,@grp_id,@kid,@ts)");
				SqlCommand sqlCommand3 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
				sqlCommand3.CommandType = CommandType.Text;
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
				sqlCommand3.Parameters.AddWithValue("grp_id", dIAE_privusergrpMap.grp_id);
				sqlCommand3.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
				sqlCommand3.Parameters.AddWithValue("ts", value);
				sqlCommand3.ExecuteNonQuery();
			}
			stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete from DIAE_uspgmap where uid=@uid and kid=@kid");
			SqlCommand sqlCommand4 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand4.CommandType = CommandType.Text;
			sqlCommand4.Transaction = sqlTransaction;
			sqlCommand4.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
			sqlCommand4.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
			sqlCommand4.ExecuteNonQuery();
			foreach (DIAE_uspgmapMapModel dIAE_uspgmapMap in pInstance.DIAE_uspgmapMaps)
			{
				if (dIAE_uspgmapMap.pgid != 0)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("Insert into DIAE_uspgmap(uid,pgid,kid,ts)values(@uid,@pgid,@kid,@ts)");
					SqlCommand sqlCommand5 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
					sqlCommand5.CommandType = CommandType.Text;
					sqlCommand5.Transaction = sqlTransaction;
					sqlCommand5.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
					sqlCommand5.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
					sqlCommand5.Parameters.AddWithValue("pgid", dIAE_uspgmapMap.pgid);
					sqlCommand5.Parameters.AddWithValue("ts", value);
					sqlCommand5.ExecuteNonQuery();
				}
			}
			stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete from DIAE_pgplay where uid=@uid and kid=@kid");
			SqlCommand sqlCommand6 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand6.CommandType = CommandType.Text;
			sqlCommand6.Transaction = sqlTransaction;
			sqlCommand6.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
			sqlCommand6.Parameters.AddWithValue("kid", pInstance.DIAE_usMap.kid);
			sqlCommand6.ExecuteNonQuery();
			foreach (DIAE_pgplayMapModel dIAE_pgplayMap in pInstance.DIAE_pgplayMaps)
			{
				if (dIAE_pgplayMap.pgid != 0)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("Insert into DIAE_pgplay(uid,pgid,kid,itv,idx)values(@uid,@pgid,@kid,@itv,@idx)");
					SqlCommand sqlCommand7 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
					sqlCommand7.CommandType = CommandType.Text;
					sqlCommand7.Transaction = sqlTransaction;
					sqlCommand7.Parameters.AddWithValue("itv", dIAE_pgplayMap.itv);
					sqlCommand7.Parameters.AddWithValue("idx", dIAE_pgplayMap.idx);
					sqlCommand7.Parameters.AddWithValue("kid", dIAE_pgplayMap.kid);
					sqlCommand7.Parameters.AddWithValue("uid", pInstance.DIAE_usMap.uid);
					sqlCommand7.Parameters.AddWithValue("pgid", dIAE_pgplayMap.pgid);
					sqlCommand7.ExecuteNonQuery();
				}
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

	public static MessageModel DeleteMulti(string pUid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.MessagesDesc = "";
		val.IsCompleted = true;
		string[] array = pUid.Split(';');
		int result = 0;
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		try
		{
			for (int i = 0; i <= array.Length - 1; i++)
			{
				sqlCommand.Parameters.Clear();
				if (int.TryParse(array[i], out result))
				{
					text = string.Format("DELETE FROM {0}  WHERE {1}=@{1} AND {2}=@{2}", "DIAE_us", "uid", "kid");
					sqlCommand = new SqlCommand(text, sqlConnection);
					sqlCommand.Parameters.AddWithValue("uid", result);
					sqlCommand.Parameters.AddWithValue("kid", vKid);
					sqlCommand.Transaction = sqlTransaction;
					sqlCommand.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("", text.ToString() + "--" + ex.StackTrace);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static int Delete(int pUid)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Delete from  DIAE_us where uid=@uid and kid=@kid");
		int num = 0;
		DynamicParameters val = new DynamicParameters();
		val.Add("uid", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_usMapModel> GetAll()
	{
		IEnumerable<DIAE_usMapModel> enumerable = null;
		string text = "select a.uid,a.unm,a.cnm,a.em,a.mp ,a.dept,a.cm ,a.log_pg,b.pgid as hm_pg ";
		text += " From DIAE_us ";
		text += " left join DIAE_uspgmap b on a.uid=b.uid and a.kid=b.kid ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  order by  unm ") : (text + " Where 1=1   order by  unm "));
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel UpdatePassword(string pUser, string Password)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " UPDATE DIAE_us SET pw=@pw,ts=@ts WHERE unm=@unm";
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)new
			{
				pw = Password,
				unm = pUser,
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

	public static bool CheckAuth(LoginViewModel loginModel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		bool flag = true;
		DIAE_usMapModel val = new DIAE_usMapModel();
		DIAE_usMapModel val2 = new DIAE_usMapModel();
		string text = FormsAuthentication.HashPasswordForStoringInConfigFile(loginModel.password, "md5");
		SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(text);
		string pw = Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, "Select uid From DIAE_us where unm =@unm and pw=@pw", (object)new
			{
				unm = loginModel.account,
				pw = pw
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val != null)
		{
			return true;
		}
		using (SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection2, "Select uid From DIAE_us where unm =@unm and pw=@pw", (object)new
			{
				unm = loginModel.account,
				pw = text
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 != null)
		{
			return true;
		}
		return false;
	}

	public static DIAE_usMultiModel ValidateUser(string pUser, string pPw)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		DIAE_usMultiModel val = new DIAE_usMultiModel();
		new DIAE_usMapModel();
		new DIAE_privusergrpMapModel();
		new List<DIAE_privusergrpMapModel>();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			DIAE_usMapModel val2 = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, "Select uid,unm,cnm,mp,em, dept,  cm , ts,pw,log_pg From DIAE_us where unm =@unm and pw=@pw", (object)new
			{
				unm = pUser,
				pw = pPw
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val2 != null)
			{
				IEnumerable<DIAE_privusergrpMapModel> dIAE_privusergrpMaps = SqlMapper.Query<DIAE_privusergrpMapModel>((IDbConnection)sqlConnection, "Select a.usergrp_id,a.uid,a.grp_id,a.kid, a.ts,b.name From DIAE_privusergrp a left join DIAE_privgrp b on a.grp_id=b.grp_id where a.uid =@uid", (object)new { val2.uid }, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				val.DIAE_usMap = val2;
				val.DIAE_privusergrpMaps = dIAE_privusergrpMaps;
			}
			else
			{
				SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
				byte[] bytes = Encoding.Default.GetBytes(pPw);
				string pw = Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
				DIAE_usMapModel val3 = SqlMapper.Query<DIAE_usMapModel>((IDbConnection)sqlConnection, "Select uid,unm,cnm,mp,em, dept,  cm , ts,pw,log_pg From DIAE_us where unm =@unm and pw=@pw", (object)new
				{
					unm = pUser,
					pw = pw
				}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
				if (val3 != null)
				{
					IEnumerable<DIAE_privusergrpMapModel> dIAE_privusergrpMaps2 = SqlMapper.Query<DIAE_privusergrpMapModel>((IDbConnection)sqlConnection, "Select a.usergrp_id,a.uid,a.grp_id,a.kid, a.ts,b.name From DIAE_privusergrp a left join DIAE_privgrp b on a.grp_id=b.grp_id where a.uid =@uid", (object)new { val3.uid }, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
					val.DIAE_usMap = val3;
					val.DIAE_privusergrpMaps = dIAE_privusergrpMaps2;
				}
			}
		}
		return val;
	}

	public static MessageModel UpdateDefaultPage(string pUser, int pPgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DIAE_usMapModel val2 = GetObject(pUser);
		string text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
		int num = ((val2 != null) ? val2.uid : 0);
		DIAE_usMultiModel multiObject = GetMultiObject(num);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		new SqlCommand();
		new SqlCommand();
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		string kidValue = DaoConst.KidValue;
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand($"update diae_us set log_pg={3} where uid={num}", sqlConnection);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			if (multiObject.DIAE_usMap.hm_pg != 0)
			{
				SqlCommand sqlCommand2 = new SqlCommand($"update diae_uspgmap set pgid={pPgid} where uid={num}", sqlConnection);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			else
			{
				SqlCommand sqlCommand3 = new SqlCommand($"insert into diae_uspgmap (uid,pgid,kid,ts)values({num},{pPgid},'{kidValue}','{text}')", sqlConnection);
				sqlCommand3.CommandType = CommandType.Text;
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}
}
