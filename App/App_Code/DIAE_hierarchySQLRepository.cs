using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using Dapper;
using DiaConst;
using DiaService;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_hierarchySQLRepository
{
	private static string vConnStr = DaoConst.ConnString;

	private static string HierarchyTableName = "DIAE_hierarchy";

	private static string Hier_idFieldName = "hier_id";

	private static string EccHier_idFieldName = "ecchierid";

	private static string KidFieldName = "kid";

	private static string EccKidFieldName = "ecckid";

	private static string PathNameFieldName = "path_name";

	private static string HdNameFieldName = "hd_name";

	private static string LeafFieldName = "leaf";

	private static string TsFieldName = "ts";

	private static string IdFieldName = "id";

	private static string CarbonNameFieldName = "carbonName";

	private static string AreaNameFieldName = "areaName";

	private static string ReferenceNameFieldName = "Reference";

	public static bool IsHasChild(short pHier, string pKid)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		bool result = false;
		int pTotal = 0;
		if (GetCollectionby(new DIAE_hierarchyQbeModel
		{
			parent = pHier,
			OrderBy = "name"
		}, out pTotal) != null)
		{
			result = true;
		}
		return result;
	}

	public static IEnumerable<DIAE_hierarchyMapModel> GetCollectionby(DIAE_hierarchyQbeModel pQbe, out int pTotal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_hierarchyMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		pTotal = 0;
		string text = " select * from  DIAE_hierarchy a where 1=1 ";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text += " And a.kid=@kid";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hier_id != 0)
			{
				text += " And a.hier_id =@hier_id";
				val.Add("hier_id", (object)pQbe.hier_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.parent != 0)
			{
				text += " And a.parent =@parent";
				val.Add("parent", (object)((pQbe.parent != -1) ? pQbe.parent : 0), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hiers != null && pQbe.hiers.Count() > 0)
			{
				text += " And a.hier_id in @hiers ";
				val.Add("hiers", (object)pQbe.hiers.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
			{
				text = text + "  order by " + ((GenericQbeModel)pQbe).OrderBy;
			}
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}

	public static DIAE_hierarchyMultiModel GetMultiObject(short pHier, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DIAE_hierarchyMultiModel val = new DIAE_hierarchyMultiModel();
		new DIAE_ecchiermapMapModel();
		new List<DIAE_ecchiermapMapModel>();
		string text = "Select hier_id,parent,name,descr,fp_id,cr_id,contract,kid,ts ,dmdctrl_en,isnull(id_cld,0) as id_cld From DIAE_hierarchy where hier_id =@hier_id and kid=@kid";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		val.DIAE_hierarchyMap = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)new
		{
			hier_id = pHier,
			kid = pKid
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		text = "select ecchierid,eccid,ecckid From DIAE_ecchiermap where hier_id =@hier_id and kid=@kid";
		val.DIAE_ecchiermapMaps = SqlMapper.Query<DIAE_ecchiermapMapModel>((IDbConnection)sqlConnection, text, (object)new
		{
			hier_id = pHier,
			kid = pKid
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = "select a.*,b.Name as areaName ,c.Name as carbonName from DIAE_hierarchyCarbon a left join DIAE_CarbonArea b on a.areaId=b.Id left join DIAE_Carbon c on a.carbonId=c.Id where hierId=@hierId";
		val.DIAE_hierarchyCarbonMaps = SqlMapper.Query<DIAE_hierarchyCarbonMapModel>((IDbConnection)sqlConnection, text, (object)new
		{
			hierId = pHier
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		return val;
	}

	public static DIAE_hierarchyMapModel GetObject(short pHier, string pKid)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		DIAE_hierarchyMapModel val = new DIAE_hierarchyMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			stringBuilder.AppendFormat("Select * from {0}  where @{1} ={1} and @{2}={2}  ", HierarchyTableName, KidFieldName, Hier_idFieldName);
			DynamicParameters val2 = new DynamicParameters();
			val2.Add(Hier_idFieldName, (object)pHier, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add(KidFieldName, (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val != null && val.hier_id != 0)
			{
				List<string> list = new HierarchyService().GetHierarchyStructList(val.hier_id);
				if (list == null)
				{
					list = new List<string>();
				}
				if (list.Count > 0)
				{
					val.path_name = string.Join("\\", list);
				}
			}
		}
		return val;
	}

	public static short getParentNode(short pHier, string pKid)
	{
		return GetObject(pHier, pKid).parent;
	}

	public static IList<short> getParentList(short pHier, string pKid)
	{
		IList<short> list = new List<short>();
		short num = pHier;
		short num2 = 0;
		while (num != 0)
		{
			num2 = getParentNode(num, pKid);
			list.Add(num2);
			num = num2;
		}
		return list;
	}

	public static IEnumerable<short> GetHierTreeList(IList<short> pHiers, string pKid)
	{
		IList<short> first = new List<short>();
		IList<short> list = new List<short>();
		foreach (short pHier in pHiers)
		{
			list = getParentList(pHier, pKid);
			if (list.Count > 0)
			{
				first = new List<short>(first.Concat(list));
			}
		}
		first = new List<short>(first.Concat(pHiers));
		return first.Distinct();
	}

	public static IEnumerable<DIAE_hierarchyMapModel> GetHierTreeList1(IList<DIAE_hierarchyMapModel> pHiers)
	{
		IList<DIAE_hierarchyMapModel> list = new List<DIAE_hierarchyMapModel>();
		new List<DIAE_hierarchyMapModel>();
		foreach (DIAE_hierarchyMapModel pHier in pHiers)
		{
			if (IsHasChild(pHier.hier_id, pHier.kid))
			{
				list = new List<DIAE_hierarchyMapModel>(list.Concat(getChildrenList(pHier)));
			}
			else if (!list.Contains(pHier))
			{
				list.Add(pHier);
			}
		}
		return list.Distinct();
	}

	public static IList<DIAE_hierarchyMapModel> getChildrenList(DIAE_hierarchyMapModel pHier)
	{
		IList<DIAE_hierarchyMapModel> list = new List<DIAE_hierarchyMapModel>();
		IList<DIAE_hierarchyMapModel> list2 = new List<DIAE_hierarchyMapModel>();
		list2.Clear();
		list2.Add(pHier);
		list.Add(pHier);
		while (list2.Count() != 0)
		{
			IList<DIAE_hierarchyMapModel> childNode = getChildNode(list2);
			list = new List<DIAE_hierarchyMapModel>(list.Concat(childNode));
			list2 = childNode;
		}
		return list;
	}

	public static IList<DIAE_hierarchyMapModel> getChildNode(IList<DIAE_hierarchyMapModel> pHier)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		IList<DIAE_hierarchyMapModel> list = new List<DIAE_hierarchyMapModel>();
		foreach (DIAE_hierarchyMapModel item in pHier)
		{
			DIAE_hierarchyQbeModel val = new DIAE_hierarchyQbeModel
			{
				parent = item.hier_id,
				kid = item.kid,
				OrderBy = "hier_id"
			};
			int pTotal = 0;
			IEnumerable<DIAE_hierarchyMapModel> collectionby = GetCollectionby(val, out pTotal);
			list = new List<DIAE_hierarchyMapModel>(list.Concat(collectionby.ToList()));
		}
		return list;
	}

	public static IList<DIAE_hierarchyMapModel> getHierbyUser(string pUser, string pKid)
	{
		IEnumerable<DIAE_hierarchyMapModel> enumerable = null;
		string text = "select * from DIAE_hierarchy ";
		text += " where exists (select * from  DIAE_privgrphiermap ";
		text += " where  grp_id in (select grp_id from DIAE_privusergrp where uid in ";
		text += "(select uid from DIAE_us where unm=@unm )) ";
		text += " and DIAE_privgrphiermap.kid =DIAE_hierarchy.kid ";
		text += " and DIAE_privgrphiermap.hier_id =DIAE_hierarchy.hier_id )";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)new
			{
				unm = pUser,
				kid = pKid
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		return ((enumerable != null) ? enumerable.Distinct() : enumerable)?.ToList();
	}

	public static MessageModel Modify(DIAE_hierarchyMultiModel pInstance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlCommand sqlCommand3 = new SqlCommand();
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		string cmdText = "update DIAE_hierarchy set parent=@parent ,name=@name,cr_id=@cr_id,contract=@contract,descr=@descr,dmdctrl_en=@dmdctrl_en,id_cld=@id_cld where hier_id=@hier_id and kid=@kid ";
		paraDic.Add("@parent", pInstance.DIAE_hierarchyMap.parent.ToString());
		paraDic.Add("@name", pInstance.DIAE_hierarchyMap.name);
		paraDic.Add("@cr_id", pInstance.DIAE_hierarchyMap.cr_id.ToString());
		paraDic.Add("@contract", pInstance.DIAE_hierarchyMap.contract.ToString());
		paraDic.Add("@descr", pInstance.DIAE_hierarchyMap.descr);
		paraDic.Add("@dmdctrl_en", pInstance.DIAE_hierarchyMap.dmdctrl_en);
		paraDic.Add("@id_cld", pInstance.DIAE_hierarchyMap.id_cld.ToString());
		paraDic.Add("@hier_id", pInstance.DIAE_hierarchyMap.hier_id.ToString());
		paraDic.Add("@kid", pInstance.DIAE_hierarchyMap.kid);
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(cmdText, sqlConnection);
			foreach (KeyValuePair<string, string> item in paraDic)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			cmdText = "Delete from DIAE_ecchiermap where hier_id=@hier_id and kid=@kid";
			paraDic.Clear();
			paraDic.Add("@hier_id", pInstance.DIAE_hierarchyMap.hier_id.ToString());
			paraDic.Add("@kid", pInstance.DIAE_hierarchyMap.kid);
			sqlCommand2 = new SqlCommand(cmdText, sqlConnection);
			foreach (KeyValuePair<string, string> item2 in paraDic)
			{
				sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
			}
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			if (pInstance.DIAE_ecchiermapMaps.Count() > 0)
			{
				string queryString = "";
				foreach (DIAE_ecchiermapMapModel dIAE_ecchiermapMap in pInstance.DIAE_ecchiermapMaps)
				{
					if (dIAE_ecchiermapMap.eccid == 0)
					{
						continue;
					}
					dIAE_ecchiermapMap.hier_id = pInstance.DIAE_hierarchyMap.hier_id;
					paraDic.Clear();
					_GetDefaultQueryInfo_ecchiermap("insert into DIAE_ecchiermap ({0}) values ({1}) ", out queryString, out paraDic, dIAE_ecchiermapMap);
					SqlCommand sqlCommand4 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand4.Parameters.AddWithValue(item3.Key, item3.Value);
					}
					sqlCommand4.Transaction = sqlTransaction;
					sqlCommand4.ExecuteNonQuery();
				}
			}
			cmdText = "Delete from DIAE_hierarchyCarbon where hierId=@hierId and kid=@kid";
			paraDic.Clear();
			paraDic.Add("@hierId", pInstance.DIAE_hierarchyMap.hier_id.ToString());
			paraDic.Add("@kid", pInstance.DIAE_hierarchyMap.kid);
			sqlCommand3 = new SqlCommand(cmdText, sqlConnection);
			foreach (KeyValuePair<string, string> item4 in paraDic)
			{
				sqlCommand3.Parameters.AddWithValue(item4.Key, item4.Value);
			}
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			if (pInstance.DIAE_hierarchyCarbonMaps.Count() > 0)
			{
				string queryString2 = "";
				foreach (DIAE_hierarchyCarbonMapModel dIAE_hierarchyCarbonMap in pInstance.DIAE_hierarchyCarbonMaps)
				{
					if (dIAE_hierarchyCarbonMap.carbonId == 0)
					{
						continue;
					}
					dIAE_hierarchyCarbonMap.hierId = pInstance.DIAE_hierarchyMap.hier_id;
					paraDic.Clear();
					_GetDefaultQueryInfo_hierarchyCarbon("insert into DIAE_hierarchyCarbon ({0}) values ({1}) ", out queryString2, out paraDic, dIAE_hierarchyCarbonMap);
					SqlCommand sqlCommand5 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item5 in paraDic)
					{
						sqlCommand5.Parameters.AddWithValue(item5.Key, item5.Value);
					}
					sqlCommand5.Transaction = sqlTransaction;
					sqlCommand5.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Create(DIAE_hierarchyMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string queryString = "";
		string queryString2 = "";
		short num = 0;
		_GetDefaultQueryInfo("insert into DIAE_hierarchy ({0}) values ({1});select scope_identity(); ", out queryString, out var paraDic, pInstance.DIAE_hierarchyMap);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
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
			num = Convert.ToInt16(sqlCommand.ExecuteScalar());
			if (pInstance.DIAE_ecchiermapMaps.Count() > 0)
			{
				foreach (DIAE_ecchiermapMapModel dIAE_ecchiermapMap in pInstance.DIAE_ecchiermapMaps)
				{
					if (dIAE_ecchiermapMap.eccid == 0)
					{
						continue;
					}
					dIAE_ecchiermapMap.hier_id = num;
					paraDic.Clear();
					_GetDefaultQueryInfo_ecchiermap("insert into DIAE_ecchiermap ({0}) values ({1}) ", out queryString2, out paraDic, dIAE_ecchiermapMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
			}
			if (pInstance.DIAE_hierarchyCarbonMaps != null)
			{
				foreach (DIAE_hierarchyCarbonMapModel dIAE_hierarchyCarbonMap in pInstance.DIAE_hierarchyCarbonMaps)
				{
					if (dIAE_hierarchyCarbonMap.carbonId == 0)
					{
						continue;
					}
					dIAE_hierarchyCarbonMap.hierId = num;
					paraDic.Clear();
					_GetDefaultQueryInfo_hierarchyCarbon("insert into DIAE_hierarchyCarbon ({0}) values ({1}) ", out queryString2, out paraDic, dIAE_hierarchyCarbonMap);
					SqlCommand sqlCommand3 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
					}
					sqlCommand3.Transaction = sqlTransaction;
					sqlCommand3.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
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

	public static MessageModel Delete(short pHier, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string cmdText = "Delete from  DIAE_hierarchy where hier_id=@hier_id and kid=@kid";
		dictionary.Add("@hier_id", pHier.ToString());
		dictionary.Add("@kid", pKid);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(cmdText, sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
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

	public static MessageModel Exec_DIAE_GetEccHier()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		new SqlCommand();
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand("DIAE_GetEccHier", sqlConnection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("DIAE_GetEccHier", ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_hierarchyMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_hierarchyMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, Hier_idFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, HdNameFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, PathNameFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, LeafFieldName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) == 0) ? DaoConst.KidValue : ((string.Compare(propertyInfo.Name, TsFieldName, ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}"));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_ecchiermap(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_ecchiermapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_ecchiermapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, EccHier_idFieldName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) == 0) ? DaoConst.KidValue : ((string.Compare(propertyInfo.Name, EccKidFieldName, ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_hierarchyCarbon(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_hierarchyCarbonMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_hierarchyCarbonMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, IdFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, CarbonNameFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, AreaNameFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, ReferenceNameFieldName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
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
