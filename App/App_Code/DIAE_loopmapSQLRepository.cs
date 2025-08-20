using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_loopmapSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	public static MessageModel Delete(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("loop_id", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "delete from DIAE_loopmap where loop_id = @loop_id";
			SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception)
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static IEnumerable<DIAE_loopmapMapModel> GetCollectionby(DIAE_loopmapQbeModel pQbe, out int pTotal)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		IEnumerable<DIAE_loopmapMapModel> enumerable = null;
		string text = "select loop_id,is_loop,egy_id,hier_id,eid,tid,kid,ts ";
		text += " From DIAE_loopmap ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 += " And kid=@kid";
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.egy_id != 0)
			{
				text2 += " And egy_id =@egy_id";
				val.Add("kid", (object)pQbe.egy_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hier_id != 0)
			{
				text2 += " And  hier_id =@hier_id";
				val.Add("hier_id", (object)pQbe.hier_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.eid != 0)
			{
				text2 += " And  eid =@eid";
				val.Add("eid", (object)pQbe.eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.tid != 0)
			{
				text2 += " And  tid =@tid";
				val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			text2 = text2 + " And  is_loop =" + (pQbe.is_loop ? "1" : "0");
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_loopmapMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static DIAE_loopmapMapModel GetObject(short pHier, short pCate, string pKid, bool pIsLoop)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		string text = "Select * ";
		text += " From DIAE_loopmap a";
		text += " where a.hier_id =@hier_id and a.egy_id =@egy_id and a.kid =@kid and a.is_loop=@is_loop ";
		val.Add("hier_id", (object)pHier, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("egy_id", (object)pCate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("is_loop", (object)(pIsLoop ? 1 : 0), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_loopmapMapModel val2 = new DIAE_loopmapMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_loopmapMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static bool IsHasLoop(DIAE_udloopmapMapModel pLoop, string pType, bool pisLoop)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		bool result = false;
		int pTotal = 0;
		GetCollectionby(new DIAE_loopmapQbeModel
		{
			kid = pLoop.kid,
			egy_id = pLoop.egy_id,
			hier_id = pLoop.hier_id,
			is_loop = pisLoop,
			OrderBy = "kid"
		}, out pTotal);
		if (pTotal != 0)
		{
			result = true;
		}
		return result;
	}

	public static IEnumerable<DIAE_loopmapMapModel> GetLoopTreeList(IList<DIAE_udloopmapMapModel> pLoops, string pType)
	{
		IList<DIAE_loopmapMapModel> list = new List<DIAE_loopmapMapModel>();
		IList<DIAE_udloopmapMapModel> pNotLoops = new List<DIAE_udloopmapMapModel>();
		IList<DIAE_udloopmapMapModel> list2 = new List<DIAE_udloopmapMapModel>();
		foreach (DIAE_udloopmapMapModel pLoop in pLoops)
		{
			if (!IsHasLoop(pLoop, pType, pisLoop: true))
			{
				list = new List<DIAE_loopmapMapModel>(list.Concat(getChildrenList(pLoop, pType, pIsLoop: true, out pNotLoops)));
				list2 = new List<DIAE_udloopmapMapModel>(list2.Concat(pNotLoops));
			}
			else
			{
				DIAE_loopmapMapModel item = GetObject(pLoop.hier_id, pLoop.egy_id, pLoop.kid, pIsLoop: true);
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			pNotLoops = new List<DIAE_udloopmapMapModel>();
			foreach (DIAE_udloopmapMapModel item3 in list2)
			{
				if (!IsHasLoop(item3, pType, pisLoop: false))
				{
					list = new List<DIAE_loopmapMapModel>(list.Concat(getChildrenList(item3, pType, pIsLoop: false, out pNotLoops)));
					continue;
				}
				DIAE_loopmapMapModel item2 = GetObject(item3.hier_id, item3.egy_id, item3.kid, pIsLoop: false);
				list.Add(item2);
			}
		}
		return list;
	}

	public static IList<DIAE_loopmapMapModel> getChildrenList(DIAE_udloopmapMapModel pLoop, string pType, bool pIsLoop, out IList<DIAE_udloopmapMapModel> pNotLoops)
	{
		IList<DIAE_loopmapMapModel> list = new List<DIAE_loopmapMapModel>();
		IList<DIAE_udloopmapMapModel> list2 = new List<DIAE_udloopmapMapModel>();
		IList<DIAE_udloopmapMapModel> pMaps = new List<DIAE_udloopmapMapModel>();
		IList<DIAE_udloopmapMapModel> pNotLoops2 = new List<DIAE_udloopmapMapModel>();
		pNotLoops = new List<DIAE_udloopmapMapModel>();
		list2.Clear();
		list2.Add(pLoop);
		int num = 0;
		while (list2.Count() != 0 && num <= 500)
		{
			IList<DIAE_loopmapMapModel> childNode = getChildNode(list2, pType, pIsLoop, out pMaps, out pNotLoops2);
			if (childNode.Count > 0)
			{
				list = new List<DIAE_loopmapMapModel>(list.Concat(childNode));
			}
			list2 = new List<DIAE_udloopmapMapModel>();
			list2 = new List<DIAE_udloopmapMapModel>(list2.Concat(pMaps));
			if (pIsLoop)
			{
				pNotLoops = new List<DIAE_udloopmapMapModel>(pNotLoops.Concat(pNotLoops2));
			}
			num++;
		}
		return list;
	}

	public static IList<DIAE_loopmapMapModel> getChildNode(IList<DIAE_udloopmapMapModel> pLoops, string pType, bool pLoop, out IList<DIAE_udloopmapMapModel> pMaps, out IList<DIAE_udloopmapMapModel> pNotLoops)
	{
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		IList<DIAE_loopmapMapModel> list = new List<DIAE_loopmapMapModel>();
		int pTotal = 0;
		pMaps = new List<DIAE_udloopmapMapModel>();
		pNotLoops = new List<DIAE_udloopmapMapModel>();
		foreach (DIAE_udloopmapMapModel pLoop2 in pLoops)
		{
			if (pType == "Hier")
			{
				IEnumerable<DIAE_hierarchyMapModel> collectionby = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
				{
					parent = pLoop2.hier_id,
					kid = pLoop2.kid,
					OrderBy = "name"
				}, out pTotal);
				if (pTotal == 0)
				{
					continue;
				}
				int num = 0;
				foreach (DIAE_hierarchyMapModel item in collectionby)
				{
					DIAE_loopmapQbeModel val = new DIAE_loopmapQbeModel
					{
						hier_id = item.hier_id,
						egy_id = pLoop2.egy_id,
						kid = pLoop2.kid,
						is_loop = pLoop,
						OrderBy = "kid"
					};
					int pTotal2 = 0;
					IEnumerable<DIAE_loopmapMapModel> collectionby2 = GetCollectionby(val, out pTotal2);
					if (pTotal2 != 0)
					{
						list = new List<DIAE_loopmapMapModel>(list.Concat(collectionby2));
					}
					else
					{
						DIAE_udloopmapMapModel val2 = new DIAE_udloopmapMapModel();
						val2.egy_id = pLoop2.egy_id;
						val2.hier_id = item.hier_id;
						val2.kid = pLoop2.kid;
						if (!isLeaf(pType, item.hier_id, pLoop2.kid))
						{
							pMaps.Add(val2);
						}
						else
						{
							pNotLoops.Add(val2);
						}
					}
					num++;
				}
				if (num == pNotLoops.Count)
				{
					pNotLoops = new List<DIAE_udloopmapMapModel>();
					DIAE_udloopmapMapModel val3 = new DIAE_udloopmapMapModel();
					val3.egy_id = pLoop2.egy_id;
					val3.hier_id = pLoop2.hier_id;
					val3.kid = pLoop2.kid;
					pNotLoops.Add(val3);
				}
				continue;
			}
			IEnumerable<DIAE_energytypeMapModel> collectionby3 = DIAE_energytypeSQLRepository.GetCollectionby(new DIAE_energytypeQbeModel
			{
				parent = pLoop2.egy_id,
				kid = pLoop2.kid,
				OrderBy = "name"
			}, out pTotal);
			if (pTotal == 0)
			{
				continue;
			}
			int num2 = 0;
			foreach (DIAE_energytypeMapModel item2 in collectionby3)
			{
				DIAE_loopmapQbeModel val4 = new DIAE_loopmapQbeModel
				{
					hier_id = pLoop2.hier_id,
					egy_id = item2.egy_id,
					kid = pLoop2.kid,
					is_loop = pLoop,
					OrderBy = "kid"
				};
				int pTotal3 = 0;
				IEnumerable<DIAE_loopmapMapModel> collectionby4 = GetCollectionby(val4, out pTotal3);
				if (pTotal3 != 0)
				{
					list = new List<DIAE_loopmapMapModel>(list.Concat(collectionby4));
				}
				else
				{
					DIAE_udloopmapMapModel val5 = new DIAE_udloopmapMapModel();
					val5.egy_id = item2.egy_id;
					val5.hier_id = pLoop2.hier_id;
					val5.kid = pLoop2.kid;
					if (!isLeaf(pType, item2.egy_id, pLoop2.kid))
					{
						pMaps.Add(val5);
					}
					else
					{
						pNotLoops.Add(val5);
					}
				}
				num2++;
			}
			if (num2 == pNotLoops.Count)
			{
				pNotLoops = new List<DIAE_udloopmapMapModel>();
				DIAE_udloopmapMapModel val6 = new DIAE_udloopmapMapModel();
				val6.egy_id = pLoop2.egy_id;
				val6.hier_id = pLoop2.hier_id;
				val6.kid = pLoop2.kid;
				pNotLoops.Add(val6);
			}
		}
		return list;
	}

	public static bool isLeaf(string pType, short pId, string pKid)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		int pTotal = 0;
		bool result = false;
		if (pType == "Hier")
		{
			DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
			{
				parent = pId,
				kid = pKid,
				OrderBy = "name"
			}, out pTotal);
		}
		else
		{
			DIAE_energytypeSQLRepository.GetCollectionby(new DIAE_energytypeQbeModel
			{
				parent = pId,
				kid = pKid,
				OrderBy = "name"
			}, out pTotal);
		}
		if (pTotal == 0)
		{
			result = true;
		}
		return result;
	}
}
