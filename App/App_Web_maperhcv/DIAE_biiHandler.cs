using System;
using System.Web;
using DiaConst;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_biiHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new MessageModel();
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string httpMethod = context.Request.HttpMethod;
		switch (httpMethod)
		{
		default:
			_ = httpMethod == "DELETE";
			break;
		case "GET":
		{
			string strA = context.Request.QueryString["api"] ?? "";
			if (string.Compare(strA, "GetItemsByType", StringComparison.OrdinalIgnoreCase) == 0)
			{
				_GetItemsByType(context);
			}
			else if (string.Compare(strA, "GetItemById", ignoreCase: true) == 0)
			{
				_GetItemById(context);
			}
			else if (string.Compare(strA, "GetItemsByHier", ignoreCase: true) == 0)
			{
				_GetBiiItemsByHierId(context);
			}
			else if (string.Compare(strA, "GetAllBiiTypes", ignoreCase: true) == 0)
			{
				_GetAllBiiTypes(context);
			}
			break;
		}
		case "PUT":
			break;
		}
	}

	private void _GetAllBiiTypes(HttpContext context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		string responseWrite = string.Empty;
		try
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString(DIAE_biiSQLRepository.GetCollectionsBy(new DIAE_biiQbeModel
			{
				bii_type = 0
			}));
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _GetBiiItemsByHierId(HttpContext context)
	{
		string value = context.Request.QueryString["hier_id"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			_DecorateContext(context, "hier_id not found");
			return;
		}
		string responseWrite = string.Empty;
		try
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString(DIAE_biiSQLRepository.GetBiiItemsBy(Convert.ToInt32(value)));
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			responseWrite = ex.Message;
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _GetItemById(HttpContext context)
	{
		string value = context.Request.QueryString["bii_id"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			_DecorateContext(context, "bii_id not found");
			return;
		}
		string responseWrite = string.Empty;
		try
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString(DIAE_biiSQLRepository.GetObject(Convert.ToInt32(value)));
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			responseWrite = ex.Message;
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _GetItemsByType(HttpContext context)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		string value = context.Request.QueryString["type"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			_DecorateContext(context, "type not found");
			return;
		}
		string responseWrite = string.Empty;
		try
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString(DIAE_biiSQLRepository.GetCollectionsBy(new DIAE_biiQbeModel
			{
				bii_type = Convert.ToInt32(value),
				kid = DataHandlerDBCommon.GetDeviceID()
			}));
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			responseWrite = ex.Message;
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _DecorateContext(HttpContext context, string responseWrite)
	{
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(responseWrite);
		context.Response.End();
	}
}
