using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Newtonsoft.Json;

public class HandlerEnergyType : IHttpHandler
{
	public class Tree
	{
		public int NodeID { get; set; }

		public int ParentID { get; set; }

		public string NodeName { get; set; }
	}

	public class DB
	{
		public static IList<Tree> returnParentTree(string ftype)
		{
			IList<Tree> list = new List<Tree>();
			string text = "";
			if (!(ftype == "config_page"))
			{
				if (ftype == "EnergyType")
				{
					text = "select egy_id as id , name,parent from DIAE_energytype where parent=0";
				}
			}
			else
			{
				text = "select hier_id as id , name,parent from DIAE_hierarchy where parent=0";
			}
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				IEnumerable<FullTreeModel> enumerable = SqlMapper.Query<FullTreeModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (FullTreeModel item in enumerable)
					{
						Tree tree = new Tree();
						tree.NodeID = item.id;
						tree.NodeName = HttpUtility.HtmlEncode(item.name);
						tree.ParentID = item.parent;
						list.Add(tree);
					}
				}
			}
			return list;
		}

		public static bool isHaveChild(int id, string ftype)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			bool result = false;
			string text = "";
			DynamicParameters val = new DynamicParameters();
			val.Add("parent", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			if (!(ftype == "config_page"))
			{
				if (ftype == "EnergyType")
				{
					text = "select egy_id as id from DIAE_energytype where parent=@parent";
				}
			}
			else
			{
				text = "select hier_id as id from DIAE_hierarchy where parent=@parent";
			}
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				IEnumerable<FullTreeModel> enumerable = SqlMapper.Query<FullTreeModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null && enumerable.Count() > 0)
				{
					result = true;
				}
			}
			return result;
		}

		public static IList<Tree> getChild(int id, string ftype)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			IList<Tree> list = new List<Tree>();
			string text = "";
			DynamicParameters val = new DynamicParameters();
			val.Add("parent", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			if (!(ftype == "config_page"))
			{
				if (ftype == "EnergyType")
				{
					text = "select egy_id as id ,name,parent from DIAE_energytype where parent=@parent";
				}
			}
			else
			{
				text = "select hier_id as id ,name, parent from DIAE_hierarchy where parent=@parent";
			}
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				IEnumerable<FullTreeModel> enumerable = SqlMapper.Query<FullTreeModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (FullTreeModel item in enumerable)
					{
						Tree tree = new Tree();
						tree.NodeID = item.id;
						tree.NodeName = HttpUtility.HtmlEncode(item.name);
						tree.ParentID = item.parent;
						list.Add(tree);
					}
				}
			}
			return list;
		}
	}

	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string ftype = context.Request.QueryString["ftype"] ?? string.Empty;
		if (context.Request.QueryString["dTable"] != null)
		{
		}
		if (text == "GetFullTree")
		{
			context.Response.Write(JsonConvert.SerializeObject((object)GetJson(ftype), (Formatting)1));
		}
	}

	public static string GetJson(string ftype)
	{
		string text = "[";
		IList<Tree> list = DB.returnParentTree(ftype);
		foreach (Tree item in list)
		{
			text = ((item == list[list.Count - 1]) ? (text + GetJsonByModel(item, ftype)) : (text + GetJsonByModel(item, ftype) + ","));
		}
		text += "]";
		return text.Replace("'", "\"");
	}

	public static string GetJsonByModel(Tree t, string ftype)
	{
		string text = "";
		bool flag = DB.isHaveChild(t.NodeID, ftype);
		text = "{'key':'" + t.NodeID + "','title':'" + t.NodeName + "','icon':false,'isFolder':" + flag.ToString().ToLower();
		if (!flag)
		{
			return text + "}";
		}
		text += ",'children':[";
		IList<Tree> child = DB.getChild(t.NodeID, ftype);
		foreach (Tree item in child)
		{
			text = ((item == child[child.Count - 1]) ? (text + GetJsonByModel(item, ftype)) : (text + GetJsonByModel(item, ftype) + ","));
		}
		return text + "]}";
	}
}
