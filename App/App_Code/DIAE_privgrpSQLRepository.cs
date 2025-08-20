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

public class DIAE_privgrpSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vKid = DataHandlerDBCommon.GetDeviceID();

	private static string vConnStr = DaoConst.ConnString;

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	private const string CmFieldName = "cm";

	private const string TpFieldName = "tp";

	private const string GrpidFieldName = "grp_id";

	private const string HiersFieldName = "hiers";

	private const string GrpNameFieldName = "grp_name";

	private const string LevelNameFieldName = "level_name";

	private const string LevNameFieldName = "lev_name";

	private const string HierNameFieldName = "hier_name";

	private const string FuncNameFieldName = "func_name";

	private const string FuncmapidFieldName = "funcmap_id";

	private const string Grp_HieridFieldName = "grp_hier_id";

	private const string GrphieridFieldName = "grp_hier_id";

	private const string ParentFieldName = "parent";

	private const string LevelsFiledName = "levels";

	private const string FuncPageFiledName = "func_page";

	private const string FuncIconFiledName = "func_icon";

	private const string FuncEnabledFiledName = "func_enabled";

	public static IEnumerable<DIAE_privgrpMapModel> GetCollectionby(DIAE_privgrpQbeModel pQbe, out int pTotal)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		IEnumerable<DIAE_privgrpMapModel> enumerable = null;
		IList<DIAE_privgrpMapModel> list = new List<DIAE_privgrpMapModel>();
		string text = "select a.grp_id,a.name,a.kid,a.ts,a.cm ,isnull(a.menu,'0')as menu ";
		text += " From DIAE_privgrp a ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text += " And a.kid=@kid";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				text += " And a.name =@name";
				val.Add("name", (object)pQbe.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cm))
			{
				text += " And a.cm=@cm";
				val.Add("cm", (object)pQbe.cm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hier_id.Count() > 0)
			{
				text += " And a.grp_id in (select grp_id from  DIAE_privgrphiermap where hier_id in @hier_id)";
				val.Add("hier_id", (object)pQbe.hier_id.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).AuthUser))
			{
				IList<short> list2 = new List<short>();
				list2 = GetHierList(((GenericQbeModel)pQbe).AuthUser, pQbe.kid);
				if (list2.Count > 0 && !list2.Contains(1))
				{
					text += " And a.grp_id in ( select grp_id from DIAE_privgrphiermap where hier_id in @hiers  and kid = @kid)";
					text += " And a.grp_id not in (select grp_id from DIAE_privgrphiermap where hier_id not in @hiers and kid = @kid  )";
					val.Add("hiers", (object)list2.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_privgrpMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		string text2 = "";
		foreach (DIAE_privgrpMapModel item in enumerable)
		{
			text2 = GetHierarchy(item.grp_id, item.kid);
			item.hiers = text2;
			list.Add(item);
		}
		pTotal = enumerable?.Count() ?? 0;
		return list.AsEnumerable();
	}

	public static IList<short> GetHierList(string pUser, string pKid)
	{
		IList<short> result = new List<short>();
		IEnumerable<DIAE_hierarchyMapModel> enumerable = null;
		IList<DIAE_hierarchyMapModel> hierbyUser = DIAE_hierarchySQLRepository.getHierbyUser(pUser, pKid);
		if (hierbyUser != null)
		{
			enumerable = DIAE_hierarchySQLRepository.GetHierTreeList1(hierbyUser);
			if (enumerable != null)
			{
				result = enumerable.Select((DIAE_hierarchyMapModel a) => a.hier_id).Distinct().ToList();
			}
		}
		return result;
	}

	private static string GetHierarchy(short pGrp_id, string pKid)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		IEnumerable<DIAE_hierarchyMapModel> enumerable = null;
		IList<short> list = new List<short>();
		string result = "";
		string text = "select a.hier_id,b.name,b.parent from DIAE_privgrphiermap a ";
		text += " left join DIAE_hierarchy b on a.hier_id=b.hier_id ";
		text += " where a.grp_id =@grp_id";
		text += " and b.kid=@kid";
		text += " and a.kid=@kid";
		text += " order by b.parent,a.hier_id ";
		DynamicParameters val = new DynamicParameters();
		val.Add("grp_id", (object)pGrp_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null)
			{
				list = enumerable.Select((DIAE_hierarchyMapModel a) => a.hier_id).Distinct().ToList();
				result = string.Join(",", list);
			}
		}
		return result;
	}

	public static DIAE_privgrp GetObject(int pGrpId, string pKid)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		string text = "Select grp_id,name,kid, ts ,isnull(menu,'0') as menu ";
		text += " From DIAE_privgrp ";
		text += " where grp_id =@grp_id";
		text += " and kid=@kid";
		DynamicParameters val = new DynamicParameters();
		val.Add("grp_id", (object)pGrpId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_privgrp val2 = new DIAE_privgrp();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_privgrp>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IList<short> GetGrpList(string pUser, string pKid)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		IList<short> result = new List<short>();
		IEnumerable<DIAE_privusergrpMapModel> enumerable = null;
		string text = "select grp_id from DIAE_privusergrp ";
		text += " where uid in (select uid from DIAE_us where unm=@unm and kid =@kid)";
		text += " and kid =@kid";
		DynamicParameters val = new DynamicParameters();
		val.Add("unm", (object)pUser, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_privusergrpMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null)
			{
				result = enumerable.Select((DIAE_privusergrpMapModel a) => a.grp_id).ToList();
			}
		}
		return result;
	}

	public static IEnumerable<DIAE_privgrpMultiModel> GetMultiObject(string pUser, string pKid, string pLang)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected O, but got Unknown
		IList<DIAE_privgrpMultiModel> list = new List<DIAE_privgrpMultiModel>();
		DIAE_privgrpMapModel val = new DIAE_privgrpMapModel();
		new DIAE_privfuncmapMapModel();
		new DIAE_privgrphiermapMapModel();
		DIAE_usMultiModel multiObject = DIAE_usSQLRepository.GetMultiObject(DIAE_usSQLRepository.GetObject(pUser).uid);
		pKid = ((pKid == "") ? DaoConst.KidValue : pKid);
		foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in multiObject.DIAE_privusergrpMaps)
		{
			DIAE_privgrpMultiModel val2 = new DIAE_privgrpMultiModel();
			IList<DIAE_privfuncmapMapModel> source = new List<DIAE_privfuncmapMapModel>();
			IList<DIAE_privgrphiermapMapModel> source2 = new List<DIAE_privgrphiermapMapModel>();
			string text = "Select grp_id,name,kid, ts ,isnull(cm,'') as cm ,isnull(menu,'0') as menu ";
			text += " From DIAE_privgrp ";
			text += " where grp_id =@grp_id";
			text += " and kid=@kid";
			DynamicParameters val3 = new DynamicParameters();
			val3.Add("grp_id", (object)dIAE_privusergrpMap.grp_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				val = SqlMapper.Query<DIAE_privgrpMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
				val2.DIAE_privgrpMap = val;
			}
			text = "Select a.grp_id,a.func_id,a.kid ,a.lev_id ,a.ts, d.name as func_name ,c.name as grp_name ,b.parent, coalesce(b.func_page,'') as func_page ,coalesce(b.func_icon,'') as func_icon ,b.levels ";
			text += " From DIAE_privfuncmap a ";
			text += "left join DIAE_privfunc b on a.func_id=b.func_id ";
			text += "left join DIAE_privgrp c on a.grp_id=c.grp_id ";
			text += "left join DIAE_privfunc_lang d on b.func_id=d.func_id and b.kid=d.kid ";
			string text2 = " where a.grp_id = @grp_id";
			text2 += " and a.kid= @kid";
			text2 += " and b.kid= @kid";
			text2 += " and c.kid= @kid";
			text2 += " and d.kid= @kid";
			text2 += " and d.lang_id=@lang_id";
			text2 += " and b.en=1 ";
			string text3 = " order by b.func_sort ";
			val3 = new DynamicParameters();
			val3.Add("grp_id", (object)dIAE_privusergrpMap.grp_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("lang_id", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using (SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString))
			{
				source = SqlMapper.Query<DIAE_privfuncmapMapModel>((IDbConnection)sqlConnection2, text + text2 + text3, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).ToList();
			}
			val2.DIAE_privfuncmapMaps = source.AsEnumerable();
			text = "select a.grp_hier_id,a.grp_id,a.hier_id,b.name as grp_name,c.name as hier_name ";
			text += " from  DIAE_privgrphiermap a ";
			text += " left join DIAE_privgrp b on a.grp_id = b.grp_id";
			text += " left join DIAE_hierarchy  c on a.hier_id =c.hier_id ";
			text += " where a.grp_id =@grp_id";
			text += " and a.kid=@kid";
			text += " and b.kid=@kid";
			text += " and c.kid=@kid";
			val3 = new DynamicParameters();
			val3.Add("grp_id", (object)dIAE_privusergrpMap.grp_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val3.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using (SqlConnection sqlConnection3 = new SqlConnection(DaoConst.ConnString))
			{
				source2 = SqlMapper.Query<DIAE_privgrphiermapMapModel>((IDbConnection)sqlConnection3, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).ToList();
			}
			val2.DIAE_privgrphiermapMaps = source2.AsEnumerable();
			list.Add(val2);
		}
		return list.AsEnumerable();
	}

	public static bool CheckModuleAuth(int ModuleKey, int ActionType, int userId)
	{
		bool result = false;
		if (userId == 0)
		{
			return false;
		}
		IEnumerable<DIAE_privfuncmapMapModel> multiObject_FuncByUser = GetMultiObject_FuncByUser(userId);
		if (multiObject_FuncByUser != null && multiObject_FuncByUser.Where((DIAE_privfuncmapMapModel a) => a.func_id == ModuleKey && a.lev_id <= ActionType).FirstOrDefault() != null)
		{
			result = true;
		}
		return result;
	}

	public static DIAE_privgrpMultiModel GetMultiObject(int pUid, string pKid, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected O, but got Unknown
		DIAE_privgrpMultiModel val = new DIAE_privgrpMultiModel();
		DIAE_privgrpMapModel val2 = new DIAE_privgrpMapModel();
		new DIAE_privfuncmapMapModel();
		IList<DIAE_privfuncmapMapModel> source = new List<DIAE_privfuncmapMapModel>();
		new DIAE_privgrphiermapMapModel();
		IList<DIAE_privgrphiermapMapModel> source2 = new List<DIAE_privgrphiermapMapModel>();
		string text = "Select grp_id,name,isnull(cm,'')as cm,kid, ts ,isnull(menu,'0') as menu ";
		text += " From DIAE_privgrp ";
		text += " where grp_id =@grp_id";
		text += " and kid=@kid";
		DynamicParameters val3 = new DynamicParameters();
		val3.Add("grp_id", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_privgrpMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			val.DIAE_privgrpMap = val2;
		}
		text = "Select a.grp_id,a.func_id,a.kid ,a.lev_id ,a.ts, d.name as func_name ,c.name as grp_name ,b.parent, coalesce(b.func_page,'') as func_page,b.levels ";
		text += " From DIAE_privfuncmap a ";
		text += "left join DIAE_privfunc b on a.func_id=b.func_id ";
		text += "left join DIAE_privgrp c on a.grp_id=c.grp_id ";
		text += "left join DIAE_privfunc_lang d on b.func_id=d.func_id ";
		string text2 = " where a.grp_id =@grp_id";
		text2 += " and a.kid=@kid";
		text2 += " and b.kid=@kid";
		text2 += " and c.kid=@kid";
		text2 += " and d.lang_id=@lang_id";
		text2 += " and b.en=1 ";
		string text3 = " order by b.func_sort ";
		val3 = new DynamicParameters();
		val3.Add("grp_id", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("lang_id", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString))
		{
			source = SqlMapper.Query<DIAE_privfuncmapMapModel>((IDbConnection)sqlConnection2, text + text2 + text3, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).ToList();
		}
		val.DIAE_privfuncmapMaps = source.AsEnumerable();
		text = "select a.grp_hier_id,a.grp_id,a.hier_id,b.name as grp_name,c.name as hier_name ";
		text += " from  DIAE_privgrphiermap a ";
		text += " left join DIAE_privgrp b on a.grp_id = b.grp_id";
		text += " left join DIAE_hierarchy  c on a.hier_id =c.hier_id ";
		text += " where a.grp_id =@grp_id";
		text += " and a.kid=@kid";
		text += " and b.kid=@kid";
		text += " and c.kid=@kid";
		val3 = new DynamicParameters();
		val3.Add("grp_id", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection3 = new SqlConnection(DaoConst.ConnString))
		{
			source2 = SqlMapper.Query<DIAE_privgrphiermapMapModel>((IDbConnection)sqlConnection3, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).ToList();
		}
		val.DIAE_privgrphiermapMaps = source2.AsEnumerable();
		return val;
	}

	public static IEnumerable<DIAE_privfuncmapMapModel> GetMultiObject_FuncByUser(int pUser)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		IEnumerable<DIAE_privfuncmapMapModel> enumerable = null;
		string text = "select c.func_id,min(c.lev_id) as lev_id from DIAE_privusergrp a  left join DIAE_privfuncmap c on a.grp_id = c.grp_id where a.uid =@uid group by c.func_id";
		DynamicParameters val = new DynamicParameters();
		val.Add("uid", (object)pUser, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_privfuncmapMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_privgrpMultiModel GetMultiObject_Func(int pUid, string pKid, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected O, but got Unknown
		DIAE_privgrpMultiModel val = new DIAE_privgrpMultiModel();
		DIAE_privgrpMapModel val2 = new DIAE_privgrpMapModel();
		DIAE_privfuncmapMapModel val3 = new DIAE_privfuncmapMapModel();
		IEnumerable<DIAE_privfuncmapMapModel> enumerable = new List<DIAE_privfuncmapMapModel>();
		new List<DIAE_privfuncmapMapModel>();
		IList<DIAE_privfuncmapMapModel> list = new List<DIAE_privfuncmapMapModel>();
		new DIAE_privgrphiermapMapModel();
		IList<DIAE_privgrphiermapMapModel> source = new List<DIAE_privgrphiermapMapModel>();
		string text = "Select grp_id,name,isnull(cm,'')as cm,kid, ts ,isnull(menu,'0') as menu ";
		text += " From DIAE_privgrp ";
		text += " where grp_id =@grp_id";
		text += " and kid=@kid";
		DynamicParameters val4 = new DynamicParameters();
		val4.Add("grp_id", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val4.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_privgrpMapModel>((IDbConnection)sqlConnection, text, (object)val4, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			val.DIAE_privgrpMap = val2;
		}
		text = "Select  d.name as func_name ,a.parent, coalesce(a.func_page,'') as func_page,a.levels, a.func_id ";
		text += " From DIAE_privfunc a ";
		text += " Left join DIAE_privfunc_lang d on a.func_id=d.func_id ";
		string text2 = " where a.kid=@kid";
		text2 += " and d.lang_id=@lang_id";
		text2 += " and a.en=1 ";
		string text3 = " order by a.func_sort ";
		using (SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString))
		{
			string text4 = "select a.func_id,a.lev_id ,b.name as grp_name from DIAE_privfuncmap a left join DIAE_privgrp b on a.grp_id = b.grp_id where a.grp_id = @grp_id order by func_id";
			DynamicParameters val5 = new DynamicParameters();
			val5.Add("grp_id", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			enumerable = SqlMapper.Query<DIAE_privfuncmapMapModel>((IDbConnection)sqlConnection2, text4, (object)val5, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			val4 = new DynamicParameters();
			val4.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val4.Add("lang_id", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			foreach (DIAE_privfuncmapMapModel obj in SqlMapper.Query<DIAE_privfuncmapMapModel>((IDbConnection)sqlConnection2, text + text2 + text3, (object)val4, (IDbTransaction)null, true, (int?)null, (CommandType?)null))
			{
				DIAE_privfuncmapMapModel val6 = enumerable.Where((DIAE_privfuncmapMapModel a) => a.func_id == obj.func_id).FirstOrDefault();
				val3 = new DIAE_privfuncmapMapModel();
				val3.func_id = obj.func_id;
				val3.grp_id = (short)pUid;
				val3.kid = pKid;
				short lev_id = (short)((val6 == null) ? 3 : val6.lev_id);
				val3.lev_id = lev_id;
				val3.lev_name = "";
				val3.func_name = obj.func_name;
				val3.grp_name = ((val6 == null) ? "" : val6.grp_name);
				val3.parent = obj.parent;
				val3.func_page = obj.func_page;
				val3.levels = obj.levels;
				list.Add(val3);
			}
		}
		val.DIAE_privfuncmapMaps = list.AsEnumerable();
		text = "select a.grp_hier_id,a.grp_id,a.hier_id,b.name as grp_name,c.name as hier_name ";
		text += " from  DIAE_privgrphiermap a ";
		text += " left join DIAE_privgrp b on a.grp_id = b.grp_id";
		text += " left join DIAE_hierarchy  c on a.hier_id =c.hier_id ";
		text += " where a.grp_id =@grp_id";
		text += " and a.kid=@kid";
		text += " and b.kid=@kid";
		text += " and c.kid=@kid";
		val4 = new DynamicParameters();
		val4.Add("grp_id", (object)pUid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val4.Add("kid", (object)vKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection3 = new SqlConnection(DaoConst.ConnString))
		{
			source = SqlMapper.Query<DIAE_privgrphiermapMapModel>((IDbConnection)sqlConnection3, text, (object)val4, (IDbTransaction)null, true, (int?)null, (CommandType?)null).ToList();
		}
		val.DIAE_privgrphiermapMaps = source.AsEnumerable();
		return val;
	}

	public static MessageModel Create(DIAE_privgrpMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_privgrp ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, pInstance.DIAE_privgrpMap);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlCommand sqlCommand3 = new SqlCommand();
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
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_privfuncmapMapModel dIAE_privfuncmapMap in pInstance.DIAE_privfuncmapMaps)
			{
				dIAE_privfuncmapMap.grp_id = (short)num;
				_GetDefaultQueryInfo_funcmap("insert into DIAE_privfuncmap ({0}) values ({1}); ", out queryString, out paraDic, dIAE_privfuncmapMap);
				sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.Transaction = sqlTransaction;
				foreach (KeyValuePair<string, string> item2 in paraDic)
				{
					sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
				}
				sqlCommand2.ExecuteNonQuery();
			}
			foreach (DIAE_privgrphiermapMapModel dIAE_privgrphiermapMap in pInstance.DIAE_privgrphiermapMaps)
			{
				dIAE_privgrphiermapMap.grp_id = (short)num;
				_GetDefaultQueryInfo_hiermap("insert into DIAE_privgrphiermap ({0}) values ({1}); ", out queryString, out paraDic, dIAE_privgrphiermapMap);
				sqlCommand3 = new SqlCommand(queryString, sqlConnection);
				sqlCommand3.CommandType = CommandType.Text;
				sqlCommand3.Transaction = sqlTransaction;
				foreach (KeyValuePair<string, string> item3 in paraDic)
				{
					sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
				}
				sqlCommand3.ExecuteNonQuery();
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

	public static MessageModel Modify(DIAE_privgrpMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string paraString = "";
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo_update(out paraString, out paraDic, pInstance.DIAE_privgrpMap);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_privgrp set ");
		stringBuilder.AppendFormat("{0}", paraString);
		stringBuilder.AppendFormat(" where grp_id = {0}", pInstance.DIAE_privgrpMap.grp_id);
		SqlCommand sqlCommand = new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlCommand sqlCommand3 = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand3 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			foreach (KeyValuePair<string, string> item in paraDic)
			{
				sqlCommand3.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete from DIAE_privgrphiermap where grp_id=@grp_id and kid =@kid ");
			sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand2.Parameters.AddWithValue("grp_id", pInstance.DIAE_privgrpMap.grp_id);
			sqlCommand2.Parameters.AddWithValue("kid", pInstance.DIAE_privgrpMap.kid);
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			foreach (DIAE_privgrphiermapMapModel dIAE_privgrphiermapMap in pInstance.DIAE_privgrphiermapMaps)
			{
				string queryString = "";
				paraDic = new Dictionary<string, string>();
				_GetDefaultQueryInfo_hiermap("insert into DIAE_privgrphiermap ({0}) values ({1}); ", out queryString, out paraDic, dIAE_privgrphiermapMap);
				sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				foreach (KeyValuePair<string, string> item2 in paraDic)
				{
					sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
				}
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete from DIAE_privfuncmap where grp_id=@grp_id and kid =@kid ");
			sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand.Parameters.AddWithValue("grp_id", pInstance.DIAE_privgrpMap.grp_id);
			sqlCommand.Parameters.AddWithValue("kid", pInstance.DIAE_privgrpMap.kid);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			foreach (DIAE_privfuncmapMapModel dIAE_privfuncmapMap in pInstance.DIAE_privfuncmapMaps)
			{
				string queryString2 = "";
				paraDic = new Dictionary<string, string>();
				_GetDefaultQueryInfo_funcmap("insert into DIAE_privfuncmap ({0}) values ({1}); ", out queryString2, out paraDic, dIAE_privfuncmapMap);
				sqlCommand = new SqlCommand(queryString2, sqlConnection);
				foreach (KeyValuePair<string, string> item3 in paraDic)
				{
					sqlCommand.Parameters.AddWithValue(item3.Key, item3.Value);
				}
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

	public static MessageModel Delete(int pUid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = true,
			MessagesDesc = ""
		};
		string pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Delete from  DIAE_privgrp where grp_id={0} and kid ='{1}' ", pUid, vKid);
		int num = ADODBInterface.ExcuteSQL(vConnStr, stringBuilder.ToString(), out pError);
		val.MessagesDesc = pError;
		val.IsCompleted = num != -999;
		return val;
	}

	public static IEnumerable<DIAE_privgrp> GetAll()
	{
		IEnumerable<DIAE_privgrp> enumerable = null;
		string text = "select grp_id,name,kid, ts,isnull(menu,'0') as menu ";
		text += " From DIAE_privgrp ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  order by  name ") : (text + " Where 1=1   order by  name "));
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_privgrp>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_privgrpMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_privgrpMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "grp_id", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "hiers", StringComparison.OrdinalIgnoreCase) != 0)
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

	private static void _GetDefaultQueryInfo_funcmap(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_privfuncmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_privfuncmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "funcmap_id", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "grp_name", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "lev_name", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "func_name", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "parent", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "levels", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "func_page", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "func_icon", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "func_enabled", StringComparison.OrdinalIgnoreCase) != 0)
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

	private static void _GetDefaultQueryInfo_hiermap(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_privgrphiermapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_privgrphiermapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "funcmap_id", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "grp_hier_id", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "grp_name", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "hier_name", StringComparison.OrdinalIgnoreCase) != 0)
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

	private static void _GetDefaultQueryInfo_update(out string paraString, out Dictionary<string, string> paraDic, DIAE_privgrpMapModel instance)
	{
		paraString = "";
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_privgrpMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "grp_id", ignoreCase: true) != 0 && !propertyInfo.Name.Contains("reserve") && string.Compare(propertyInfo.Name, "hiers", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : vKid));
				if (empty != null)
				{
					paraString += string.Format("{0}=@{0},", propertyInfo.Name);
					paraDic.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		paraString = paraString.Remove(paraString.LastIndexOf(','));
	}
}
