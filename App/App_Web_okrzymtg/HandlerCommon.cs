using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class HandlerCommon : IHttpHandler, IRequiresSessionState
{
	public class Tree
	{
		public int NodeID { get; set; }

		public int ParentID { get; set; }

		public string NodeName { get; set; }

		public string NodePara1 { get; set; }

		public string NodePara2 { get; set; }

		public string NodePara3 { get; set; }

		public string isPage { get; set; }

		public string isDevice { get; set; }

		public string isTop { get; set; }
	}

	public class DB
	{
		public static IList<Tree> returnParentTree(string ftype, string tkid, IList<short> pHiers)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			IList<Tree> list = new List<Tree>();
			string text = "";
			DynamicParameters val = new DynamicParameters();
			if (pHiers.Contains(1))
			{
				switch (ftype)
				{
				case "ecc_mapping":
					text = "select eccid as hier_id,name,'0' as parent from DIAE_eccoefficient   order by eccid";
					break;
				case "mapping_visual_h":
				case "mapping_visual_d":
				case "config_page":
				case "ui_pagemenu":
				case "mapping_visual_d_new":
				case "config_pagemenu":
				case "mapping_sidemenu":
				case "script_hierarchy":
					text = "select * from DIAE_hierarchy where parent=0 ";
					break;
				}
			}
			else if (pHiers.Count() > 0)
			{
				switch (ftype)
				{
				case "mapping_visual_h":
				case "mapping_visual_d":
				case "mapping_visual_d_new":
				case "config_page":
				case "script_hierarchy":
				case "ui_pagemenu":
				case "config_pagemenu":
				case "mapping_sidemenu":
					text = "select * from DIAE_hierarchy where hier_id in @hiers ";
					val.Add("hiers", (object)pHiers, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					break;
				}
			}
			else
			{
				switch (ftype)
				{
				case "mapping_visual_h":
				case "mapping_visual_d":
				case "mapping_visual_d_new":
				case "config_page":
				case "script_hierarchy":
				case "ui_pagemenu":
				case "config_pagemenu":
				case "mapping_sidemenu":
					text = "select * from DIAE_hierarchy where parent=0 ";
					break;
				}
			}
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				IEnumerable<DIAE_hierarchyMapModel> enumerable = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (DIAE_hierarchyMapModel item in enumerable)
					{
						Tree tree = new Tree();
						tree.NodeID = item.hier_id;
						tree.NodeName = HttpUtility.HtmlEncode(item.name);
						tree.ParentID = item.parent;
						tree.isTop = "Y";
						list.Add(tree);
					}
				}
			}
			return list;
		}

		public static bool isHaveChild(int id, string ftype, string tkid)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			DynamicParameters val = new DynamicParameters();
			bool result = false;
			string text = "";
			switch (ftype)
			{
			case "mapping_visual_h":
			case "mapping_visual_d":
			case "mapping_visual_d_new":
			case "config_page":
			case "script_hierarchy":
			case "ui_pagemenu":
			case "config_pagemenu":
			case "mapping_sidemenu":
				text = "select hier_id,name from DIAE_hierarchy where parent=@parent";
				val.Add("parent", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				break;
			}
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				IEnumerable<DIAE_hierarchyMapModel> enumerable = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null && enumerable.Count() > 0)
				{
					result = true;
				}
			}
			return result;
		}

		public static IList<Tree> getChild(string id, string ftype, string tp, string tkid)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Expected O, but got Unknown
			DynamicParameters val = new DynamicParameters();
			IList<Tree> list = new List<Tree>();
			string text = "";
			switch (ftype)
			{
			case "mapping_visual_h":
			case "mapping_visual_d":
			case "mapping_visual_d_new":
			case "config_page":
			case "script_hierarchy":
			case "ui_pagemenu":
			case "config_pagemenu":
			case "mapping_sidemenu":
				text = "select hier_id,name from DIAE_hierarchy where parent=@parent";
				val.Add("parent", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				break;
			}
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				IEnumerable<DIAE_hierarchyMapModel> enumerable = SqlMapper.Query<DIAE_hierarchyMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null)
				{
					foreach (DIAE_hierarchyMapModel item in enumerable)
					{
						Tree tree = new Tree();
						tree.NodeID = item.hier_id;
						tree.NodeName = item.name;
						tree.ParentID = item.parent;
						tree.isPage = "";
						list.Add(tree);
					}
				}
				switch (ftype)
				{
				case "config_pagemenu":
				case "mapping_sidemenu":
				case "mapping_visual_d_new":
				case "mapping_visual_d":
				case "ui_pagemenu":
				{
					val = new DynamicParameters();
					text = "select * from DIAE_pg where tp=@tp and hier_id=@id and del='0' ";
					text += " order by pgnm ";
					val.Add("id", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val.Add("tp", (object)tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					IEnumerable<DIAE_pgMapModel> enumerable2 = SqlMapper.Query<DIAE_pgMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
					if (enumerable2 == null)
					{
						break;
					}
					foreach (DIAE_pgMapModel item2 in enumerable2)
					{
						Tree tree2 = new Tree();
						tree2.NodeID = item2.pgid;
						tree2.NodeName = item2.pgnm;
						tree2.ParentID = item2.hier_id;
						tree2.NodePara1 = item2.pw.ToString();
						tree2.NodePara2 = item2.ph.ToString();
						tree2.isPage = "Y";
						list.Add(tree2);
					}
					break;
				}
				}
			}
			return list;
		}
	}

	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string ftype = context.Request.QueryString["ftype"] ?? string.Empty;
		if (context.Request.QueryString["dTable"] != null)
		{
		}
		string text2 = context.Request.QueryString["tkid"] ?? string.Empty;
		string text3 = context.Request.QueryString["pPgid"] ?? string.Empty;
		string pUser = DataHandlerCommon.tokenToUser((context.Request.Headers["Authorization"] ?? string.Empty).Replace("Bearer ", ""));
		new List<DIAE_hierarchyMapModel>();
		IList<short> list = new List<short>();
		int pTotal = 0;
		switch (text)
		{
		case "GetHierarchy":
		{
			new List<DIAE_hierarchyMapModel>();
			IList<DIAE_hierarchyMapModel> list2 = new List<DIAE_hierarchyMapModel>();
			IList<DIAE_hierarchyMapModel> list3 = new List<DIAE_hierarchyMapModel>();
			if (text2.Trim().Length == 0)
			{
				text2 = DaoConst.KidValue;
			}
			list = DIAE_privgrpSQLRepository.GetHierList(pUser, text2);
			IEnumerable<DIAE_hierarchyMapModel> collectionby2 = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
			{
				parent = -1,
				kid = text2
			}, out pTotal);
			if (collectionby2.Count() > 0)
			{
				IEnumerable<DIAE_hierarchyMapModel> hierTreeList = DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
				{
					hiers = collectionby2.Select((DIAE_hierarchyMapModel a) => a.hier_id).ToList(),
					OrderBy = "hier_id"
				}, out pTotal).ToList());
				IEnumerable<DIAE_hd_cldMapModel> collectionby3 = DIAE_hd_cldSQLRepository.GetCollectionby(new DIAE_hd_cldQbeModel
				{
					ids = hierTreeList.Select((DIAE_hierarchyMapModel a) => a.id_cld).ToList()
				}, out pTotal);
				IList<DIAE_hierarchyMapModel> list4 = new List<DIAE_hierarchyMapModel>();
				foreach (DIAE_hierarchyMapModel hier in hierTreeList)
				{
					DIAE_hierarchyMapModel val2 = new DIAE_hierarchyMapModel();
					val2.hier_id = hier.hier_id;
					val2.leaf = hierTreeList.Where((DIAE_hierarchyMapModel a) => a.parent == hier.hier_id).Count();
					list4.Add(val2);
				}
				foreach (DIAE_hierarchyMapModel item in (IEnumerable<DIAE_hierarchyMapModel>)(from a in hierTreeList
					join b in collectionby3 on a.id_cld equals b.id
					select new { a, b }).Join((IEnumerable<DIAE_hierarchyMapModel>)list4, _003C_003Eh__TransparentIdentifier0 => _003C_003Eh__TransparentIdentifier0.a.hier_id, (Func<DIAE_hierarchyMapModel, short>)((DIAE_hierarchyMapModel c) => c.hier_id), (_003C_003Eh__TransparentIdentifier0, DIAE_hierarchyMapModel c) => new DIAE_hierarchyMapModel
				{
					hier_id = _003C_003Eh__TransparentIdentifier0.a.hier_id,
					name = _003C_003Eh__TransparentIdentifier0.a.name,
					descr = _003C_003Eh__TransparentIdentifier0.a.descr,
					parent = _003C_003Eh__TransparentIdentifier0.a.parent,
					dmdctrl_en = _003C_003Eh__TransparentIdentifier0.a.dmdctrl_en,
					cr_id = _003C_003Eh__TransparentIdentifier0.a.cr_id,
					kid = _003C_003Eh__TransparentIdentifier0.a.kid,
					hd_name = _003C_003Eh__TransparentIdentifier0.b.name,
					contract = _003C_003Eh__TransparentIdentifier0.a.contract,
					leaf = c.leaf
				}).ToList())
				{
					if (list.Contains(item.hier_id))
					{
						list2.Add(item);
					}
				}
				foreach (DIAE_hierarchyMapModel vhier in list2)
				{
					IEnumerable<DIAE_hierarchyMapModel> source = list2.Where((DIAE_hierarchyMapModel a) => a.hier_id == vhier.parent);
					vhier.parent = ((source.Count() == 0) ? Convert.ToInt16("0") : vhier.parent);
					list3.Add(vhier);
				}
			}
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(list3));
			context.Response.End();
			break;
		}
		case "GetPageTree":
			if (text2 == "")
			{
				text2 = DaoConst.KidValue;
			}
			list = (from a in DIAE_hierarchySQLRepository.getHierbyUser(pUser, text2)
				select a.hier_id).ToList();
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(JsonConvert.SerializeObject((object)GetJson(ftype, text2, list), (Formatting)1));
			context.Response.End();
			break;
		case "GetFullTree":
		{
			if (text2 == "")
			{
				text2 = DaoConst.KidValue;
			}
			else if (text2 != DaoConst.KidValue)
			{
				throw new Exception("tkid is invalid");
			}
			if (text3 != "")
			{
				DIAE_pgMapModel val = DIAE_pgSQLRepository.GetObject(Convert.ToInt16(text3), text2);
				list.Add(val.hier);
			}
			else
			{
				list = (from a in DIAE_hierarchySQLRepository.getHierbyUser(pUser, text2)
					select a.hier_id).ToList();
			}
			string json = GetJson(ftype, text2, list);
			json = JsonConvert.SerializeObject((object)json, (Formatting)1);
			context.Response.Write(json);
			break;
		}
		case "GetTreeRoot":
		{
			IEnumerable<DIAE_hierarchyMapModel> collectionby = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
			{
				parent = 0
			}, out pTotal);
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(collectionby));
			break;
		}
		case "GetKidList":
		{
			IEnumerable<DropDownMapModel> pValue = null;
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				string text4 = "SELECT kid AS value ,nm AS text FROM DIAE_hasp WHERE sn IN (SELECT MIN(sn) FROM DIAE_hasp where del<>'1')";
				pValue = SqlMapper.Query<DropDownMapModel>((IDbConnection)sqlConnection, text4, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
			break;
		}
		case "Page_Kid":
			context.Response.Write(DaoConst.KidValue);
			break;
		}
	}

	public static string GetJson(string ftype, string tkid, IList<short> pHiers)
	{
		string text = "[";
		IList<Tree> list = DB.returnParentTree(ftype, tkid, pHiers);
		foreach (Tree item in list)
		{
			text = ((item == list[list.Count - 1]) ? (text + GetJsonByModel(item, ftype, tkid)) : (text + GetJsonByModel(item, ftype, tkid) + ","));
		}
		text += "]";
		return text.Replace("'", "\"");
	}

	public static string GetJsonByModel(Tree t, string ftype, string tkid)
	{
		string result = "";
		string text = "";
		string text2 = "flase";
		string text3 = "";
		bool flag;
		switch (ftype)
		{
		case "config_pagemenu":
			text = t.NodeID.ToString();
			if (t.isPage == "Y")
			{
				text = "page_" + t.NodeID;
				flag = false;
				text3 = "set/icon16b_paper.png";
			}
			else
			{
				flag = true;
			}
			break;
		case "ui_pagemenu":
			text = t.NodeID.ToString();
			if (t.isPage == "Y")
			{
				text = "page_" + t.NodeID;
				flag = false;
				text3 = "set/icon16b_paper.png";
			}
			else
			{
				flag = true;
			}
			break;
		case "ecc_mapping":
			text = t.NodeID.ToString();
			flag = false;
			break;
		default:
			text = t.NodeID.ToString();
			flag = t.NodeID == -999 || DB.isHaveChild(t.NodeID, ftype, tkid);
			break;
		case "mapping_visual_h":
		case "config_page":
			text = t.NodeID.ToString();
			flag = true;
			break;
		case "mapping_sidemenu":
		case "mapping_visual_d":
		case "mapping_visual_d_new":
			if (t.isPage == "Y")
			{
				text = "page_" + t.NodeID;
				flag = true;
				text2 = "true";
				text3 = "set/icon16b_paper.png";
			}
			else
			{
				text = t.NodeID.ToString();
				flag = true;
				text2 = "false";
			}
			break;
		}
		switch (ftype)
		{
		case "ecc_mapping":
			result = "{'key':'" + text + "','title':'" + HttpUtility.HtmlEncode(t.NodeName) + "','isFolder':false,'isLazy':false,'icon':false";
			result += "}";
			break;
		case "ui_pagemenu":
		{
			result = "{'key':'" + text + "','title':'" + HttpUtility.HtmlEncode(t.NodeName) + "','pw':'" + t.NodePara1 + "','ph':'" + t.NodePara2 + "','tooltip':'" + t.NodeID + "','isFolder':" + flag.ToString().ToLower() + ",'isLazy':false,'icon':'" + text3 + "'";
			if (!flag)
			{
				result += "}";
				break;
			}
			result += ",'children':[";
			IList<Tree> child3 = DB.getChild(text, ftype, "", tkid);
			foreach (Tree item in child3)
			{
				result = ((item == child3[child3.Count - 1]) ? (result + GetJsonByModel(item, ftype, tkid)) : (result + GetJsonByModel(item, ftype, tkid) + ","));
			}
			result += "]}";
			break;
		}
		case "config_pagemenu":
		{
			result = "{'key':'" + text + "','title':'" + HttpUtility.HtmlEncode(t.NodeName) + "','isFolder':" + flag.ToString().ToLower() + ",'isLazy':false,'icon':'" + text3 + "'";
			if (!flag)
			{
				result += "}";
				break;
			}
			result += ",'children':[";
			IList<Tree> child2 = DB.getChild(text, ftype, "cfg", tkid);
			foreach (Tree item2 in child2)
			{
				result = ((item2 == child2[child2.Count - 1]) ? (result + GetJsonByModel(item2, ftype, tkid)) : (result + GetJsonByModel(item2, ftype, tkid) + ","));
			}
			result += "]}";
			break;
		}
		case "mapping_visual_d":
		case "mapping_visual_d_new":
		case "mapping_sidemenu":
		{
			result = "{'key':'" + text + "','title':'" + HttpUtility.HtmlEncode(t.NodeName) + "','isTop':'" + t.isTop + "','isFolder':" + flag.ToString().ToLower() + ",'isLazy':" + text2 + ",'icon':'" + text3 + "'";
			if (text2 == "true")
			{
				result += "}";
				break;
			}
			result += ",'children':[";
			IList<Tree> child4 = DB.getChild(text, ftype, "cfg", tkid);
			foreach (Tree item3 in child4)
			{
				result = ((item3 == child4[child4.Count - 1]) ? (result + GetJsonByModel(item3, ftype, tkid)) : (result + GetJsonByModel(item3, ftype, tkid) + ","));
			}
			result += "]}";
			break;
		}
		case "mapping_visual_h":
		case "config_page":
		case "script_hierarchy":
		{
			string text4 = "null";
			result = "{'key':'" + t.NodeID + "','title':'" + HttpUtility.HtmlEncode(t.NodeName) + "','icon':" + text4 + ",'isFolder':" + flag.ToString().ToLower() + ",'isLazy':false";
			if (!flag)
			{
				result += "}";
				break;
			}
			result += ",'children':[";
			IList<Tree> child = DB.getChild(text, ftype, "", tkid);
			foreach (Tree item4 in child)
			{
				result = ((item4 == child[child.Count - 1]) ? (result + GetJsonByModel(item4, ftype, tkid)) : (result + GetJsonByModel(item4, ftype, tkid) + ","));
			}
			result += "]}";
			break;
		}
		}
		return result;
	}
}
