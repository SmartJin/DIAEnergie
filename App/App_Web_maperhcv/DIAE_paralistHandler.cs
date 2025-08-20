using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_paralistHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (!DataHandlerCommon.checkTokenWithAuth(context, 47, 2))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string s = string.Empty;
		switch (context.Request.HttpMethod)
		{
		case "GET":
		{
			string strA = context.Request.QueryString["api"] ?? "";
			StringComparison comparisonType = StringComparison.OrdinalIgnoreCase;
			if (string.Compare(strA, "GetDeviceByEg", StringComparison.OrdinalIgnoreCase) == 0)
			{
				s = _GetDeviceByEg(context);
				val = null;
			}
			else if (string.Compare(strA, "GetDeviceByTag", comparisonType) == 0)
			{
				s = _GetEqName(context);
				val = null;
			}
			else if (string.Compare(strA, "GetParas", comparisonType) == 0)
			{
				s = _GetParasByScid(context);
				val = null;
			}
			break;
		}
		case "POST":
			val = _Create(context);
			break;
		}
		if (val != null)
		{
			s = DataHandlerCommon.ConvertToJsonString(val);
		}
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(s);
		context.Response.End();
	}

	private string _GetParasByScid(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string value = context.Request.QueryString["scid"];
		if (string.IsNullOrEmpty(value))
		{
			return DataHandlerCommon.ConvertToJsonString(val);
		}
		string pValue = string.Empty;
		try
		{
			pValue = DataHandlerCommon.ConvertToJsonString(DIAE_paralistSQLRepository.GetCollectionBy(new DIAE_paralistQbeModel
			{
				scid = Convert.ToInt32(value)
			}));
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return DataHandlerCommon.ConvertToJsonString(pValue);
	}

	private MessageModel _Create(HttpContext context)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		string text = context.Request.Form["data"];
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		if (string.IsNullOrEmpty(text))
		{
			return val;
		}
		try
		{
			val = DIAE_paralistmapSQLRepository.Create(DataHandlerCommon.ConvertToJsonObject<DIAE_paralistmap>(text));
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return val;
	}

	private string _GetDeviceByEg(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		if (string.IsNullOrEmpty(context.Request.QueryString["hier_id"]))
		{
			return DataHandlerCommon.ConvertToJsonString(val);
		}
		string value = context.Request.QueryString["hier_id"];
		HierEnergyTree hierEnergyTree = new HierEnergyTree();
		hierEnergyTree.NodeId = Convert.ToInt32(value);
		try
		{
			return DIAE_paralistSQLRepository.GetDeviceAndTagByEnergyId(_GetEnergyNodesString(hierEnergyTree));
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return DataHandlerCommon.ConvertToJsonString(val);
	}

	private string _GetEqName(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string value = context.Request.QueryString["tid"];
		if (string.IsNullOrEmpty(value))
		{
			return DataHandlerCommon.ConvertToJsonString(val);
		}
		try
		{
			return DIAE_paralistSQLRepository.GetEqnmByTid(Convert.ToInt32(value));
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return DataHandlerCommon.ConvertToJsonString(val);
	}

	private string _GetEnergyNodesString(HierEnergyTree tree)
	{
		string text = "";
		string text2 = "";
		new List<HierEnergyTree>();
		if (tree.IsHaveChild())
		{
			IList<HierEnergyTree> child = tree.GetChild();
			text += tree.NodeId;
			foreach (HierEnergyTree item in child)
			{
				text2 = _GetEnergyNodesString(item);
				if (text2 != "")
				{
					text = text + "," + text2;
				}
			}
		}
		else
		{
			text += tree.NodeId;
		}
		return text;
	}
}
