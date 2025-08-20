using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class AM_Handler : IHttpHandler, IRequiresSessionState
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception("No Authority");
		}
		switch (context.Request.HttpMethod)
		{
		case "DELETE":
			DELETE(context);
			break;
		case "PUT":
			PUT(context);
			break;
		case "GET":
			switch (context.Request.QueryString["ttype"] ?? string.Empty)
			{
			default:
				GET(context);
				break;
			case "GetBiiTypes":
				_GetBiiTypes(context);
				break;
			case "GetBiiItems":
				_GetBiiItems(context);
				break;
			case "GetItlCalcTagList":
			case "GetItlDmdTagList":
				_GetCalcTagList(context);
				break;
			case "GetEqpList":
				_GetEqpList(context);
				break;
			}
			break;
		case "POST":
			POST(context);
			break;
		}
	}

	private void POST(HttpContext pContext)
	{
	}

	private void _GetEqpList(HttpContext context)
	{
		string text = context.Request.QueryString["kid"] ?? string.Empty;
		string s = context.Request.QueryString["hid"] ?? "0";
		string text2 = context.Request.QueryString["tp"] ?? "";
		short result = 0;
		if (!short.TryParse(s, out result))
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		if (text != "" && text != DaoConst.KidValue)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		string[] array = DaoConst.specialCharactors.Split(',');
		bool flag = false;
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (text2.Contains(value))
			{
				flag = true;
			}
		}
		if (flag)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		DataTable eqListByHid = new DiaAM().GetEqListByHid(result.ToString(), text, text2);
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(JsonConvert.SerializeObject((object)eqListByHid, (Formatting)1));
	}

	private void _GetTagList(HttpContext context)
	{
		string text = context.Request.QueryString["kid"] ?? string.Empty;
		string text2 = context.Request.QueryString["eid"] ?? "0";
		int result = 0;
		if (!int.TryParse(text2, out result))
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		if (text != "" && text != DaoConst.KidValue)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		DataTable tagListByCondition = new DiaAM().GetTagListByCondition(text, text2, bUnit: true);
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(JsonConvert.SerializeObject((object)tagListByCondition, (Formatting)1));
	}

	private void _GetItlTagList(HttpContext context)
	{
		string text = context.Request.QueryString["kid"] ?? string.Empty;
		string text2 = context.Request.QueryString["hid"] ?? "0";
		string text3 = context.Request.QueryString["tp"] ?? "";
		if (text != "" && text != DaoConst.KidValue)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		string[] array = DaoConst.specialCharactors.Split(',');
		bool flag = false;
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (text3.Contains(value))
			{
				flag = true;
			}
		}
		if (flag)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		short result = 0;
		if (!short.TryParse(text2, out result))
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		DataTable eqListByHid = new DiaAM().GetEqListByHid(text2, text, text3);
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(JsonConvert.SerializeObject((object)eqListByHid, (Formatting)1));
	}

	private void _GetCalcTagList(HttpContext context)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		string text = context.Request.QueryString["kid"] ?? string.Empty;
		if (text.Trim().Length == 0)
		{
			text = DataHandlerDBCommon.GetDeviceID();
		}
		string text2 = context.Request.QueryString["hiers"] ?? string.Empty;
		string text3 = context.Request.QueryString["type"] ?? string.Empty;
		string text4 = context.Request.QueryString["ttype"] ?? string.Empty;
		string text5 = string.Empty;
		MessageModel val = new MessageModel();
		if (text != "" && text != DaoConst.KidValue)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		string[] array = DaoConst.specialCharactors.Split(',');
		bool flag = false;
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (text3.Contains(value))
			{
				flag = true;
			}
		}
		if (flag)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		try
		{
			DIAE_TAGQbeModel val2 = new DIAE_TAGQbeModel();
			val2.Tag_Hiers = Array.ConvertAll(text2.Split(','), short.Parse).ToList();
			((GenericQbeModel)val2).OrderBy = "tagnm";
			val2.Tag_Search = "1";
			DIAE_TAGQbeModel val3 = val2;
			string text6 = "DEMAND,SCRIPT,WEATHER,";
			if (text4 == "GetItlDmdTagList")
			{
				if (text3.ToUpper() == "DEMAND")
				{
					if (text3.Trim().Length > 0)
					{
						val3.Tag_Tp = text3;
					}
				}
				else
				{
					val.IsCompleted = false;
					val.MessagesDesc = "Invalid Parameter";
					text5 = DataHandlerCommon.ConvertToJsonString(val);
					context.Response.ContentType = "application/json";
					context.Response.Charset = "utf-8";
					context.Response.Write(text5);
					context.Response.End();
				}
			}
			else if (text6.Split(',').Contains(text3.ToUpper()))
			{
				if (text3.Trim().Length > 0)
				{
					val3.Tag_Tp = text3;
				}
			}
			else if (text3 != "")
			{
				val.IsCompleted = false;
				val.MessagesDesc = "Invalid Parameter";
				text5 = DataHandlerCommon.ConvertToJsonString(val);
				context.Response.ContentType = "application/json";
				context.Response.Charset = "utf-8";
				context.Response.Write(text5);
				context.Response.End();
			}
			if (text3.Trim().Length > 0)
			{
				val3.Tag_Tp = text3;
			}
			int pTotal = 0;
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val3, out pTotal);
			List<string> itlList = new OverallStdRules().GetItlTagsTypeColl();
			text5 = DataHandlerCommon.ConvertToJsonString(from a in collectionby
				where itlList.IndexOf(a.Tag_Tp.ToUpper()) > -1
				select new ComboItemModel<int, string>
				{
					Text = $"{a.Tag_Name} ({a.Tag_Unit})",
					Value = a.Tag_id
				});
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex, MethodBase.GetCurrentMethod().Name);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message;
			text5 = DataHandlerCommon.ConvertToJsonString(val);
		}
		finally
		{
			_DecorateContext(context, text5);
		}
	}

	private void _GetBiiTypes(HttpContext context)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		string response = string.Empty;
		try
		{
			string text = context.Request.QueryString["kid"] ?? string.Empty;
			string obj = context.Request.QueryString["hid"] ?? string.Empty;
			if (text != "" && text != DaoConst.KidValue)
			{
				throw new Exception(DaoConst.invalidParameter);
			}
			short result = 0;
			if (!short.TryParse(obj, out result))
			{
				throw new Exception(DaoConst.invalidParameter);
			}
			DIAE_biimapQbeModel val = new DIAE_biimapQbeModel();
			val.kid = text;
			if (obj.Trim().Length > 0)
			{
				val.hier_id = result;
			}
			response = DataHandlerCommon.ConvertToJsonString(from a in DIAE_biimapSQLRepository.GetCollectionsBy(val)
				select new ComboItemModel<int, string>
				{
					Text = a.name,
					Value = a.bii_id
				});
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
		}
		finally
		{
			_DecorateContext(context, response);
		}
	}

	private void _GetBiiItems(HttpContext context)
	{
		string text = context.Request.QueryString["lang"];
		if (string.IsNullOrEmpty(text))
		{
			context.Response.StatusCode = 400;
			_DecorateContext(context, "Lang required.");
		}
		else
		{
			DataTable biiItemList = new DiaAM().GetBiiItemList(text);
			_DecorateContext(context, DataHandlerCommon.ConvertToJsonString(biiItemList));
		}
	}

	private void GET(HttpContext context)
	{
	}

	private void PUT(HttpContext context)
	{
	}

	private void DELETE(HttpContext context)
	{
	}

	private void _DecorateContext(HttpContext context, string response)
	{
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(response);
	}
}
