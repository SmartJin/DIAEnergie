using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_scriptHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new MessageModel();
		if (!DataHandlerCommon.checkTokenWithAuth(context, 48, 2))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		switch (context.Request.HttpMethod)
		{
		case "DELETE":
			_Delete(context);
			break;
		case "GET":
		{
			string strA = context.Request.QueryString["api"] ?? "";
			StringComparison comparisonType = StringComparison.OrdinalIgnoreCase;
			if (string.Compare(strA, "GetByUser", StringComparison.OrdinalIgnoreCase) == 0)
			{
				_GetByUser(context);
			}
			else if (string.Compare(strA, "GetByName", comparisonType) == 0)
			{
				_GetByName(context);
			}
			else if (string.Compare(strA, "GetByIds", comparisonType) == 0)
			{
				_GetScripts(context);
			}
			else if (string.Compare(strA, "GetScript", comparisonType) == 0)
			{
				_GetScript(context);
			}
			break;
		}
		case "PUT":
			break;
		case "POST":
			_CreateOrUpdate(context);
			break;
		}
	}

	private void _GetScripts(HttpContext context)
	{
		string text = context.Request.QueryString["scids"];
		if (string.IsNullOrEmpty(text))
		{
			_DecorateContext(context, string.Empty);
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = text.Split(',');
		HashSet<string> hashSet = new HashSet<string>();
		string[] array2 = array;
		foreach (string item in array2)
		{
			hashSet.Add(item);
		}
		try
		{
			foreach (string item2 in hashSet)
			{
				string scriptName = DIAE_scriptSQLRepository.GetScriptName(item2);
				if (!string.IsNullOrEmpty(scriptName))
				{
					dictionary.Add(item2, scriptName);
				}
			}
		}
		catch (Exception)
		{
			dictionary = new Dictionary<string, string>();
		}
		finally
		{
			_DecorateContext(context, DataHandlerCommon.ConvertToJsonString(dictionary));
		}
	}

	private void _GetScript(HttpContext context)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		string text = context.Request.QueryString["scid"];
		string value = context.Request.QueryString["target"];
		if (string.IsNullOrEmpty(text))
		{
			_DecorateContext(context, string.Empty);
			return;
		}
		string responseWrite = string.Empty;
		try
		{
			responseWrite = (string.IsNullOrEmpty(value) ? DataHandlerCommon.ConvertToJsonString(DIAE_scriptSQLRepository.GetObject(text)) : DataHandlerCommon.ConvertToJsonString(DIAE_scriptSQLRepository.GetObject(text, Convert.ToInt32(value))));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			responseWrite = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = ex.Message
			});
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _Delete(HttpContext context)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string name = context.Request.Form["name"];
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		try
		{
			DIAE_script val2 = DIAE_scriptSQLRepository.GetObject(name, deviceID);
			if (val2 == null)
			{
				return;
			}
			int scid = val2.scid;
			DIAE_TAGQbeModel val3 = new DIAE_TAGQbeModel();
			string[] value = new string[1] { "'SCRIPT'" };
			val3.Tag_Tp = string.Join(",", value);
			val3.Tag_Kid = deviceID;
			val3.Tag_Del = "0";
			IEnumerable<DIAE_TAGMapModel> itlTagCollectionBy = DIAE_tagSQLRepository.GetItlTagCollectionBy(val3);
			if (itlTagCollectionBy != null)
			{
				IEnumerable<ComboItemModel<int, string>> enumerable = from tag in itlTagCollectionBy
					where string.Compare(tag.Tag_Reg.Split(';')[0], scid.ToString(), ignoreCase: true) == 0
					select new ComboItemModel<int, string>
					{
						Text = tag.Tag_Name,
						Value = tag.Tag_id
					};
				if (enumerable.Any())
				{
					val.IsCompleted = false;
					val.MessagesDesc = DataHandlerCommon.ConvertToJsonString(enumerable);
					context.Response.StatusCode = 409;
				}
				else
				{
					val = DIAE_scriptSQLRepository.Delete(val2.scid);
				}
			}
			else
			{
				val = DIAE_scriptSQLRepository.Delete(val2.scid);
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message;
			context.Response.StatusCode = 500;
		}
		finally
		{
			_DecorateContext(context, DataHandlerCommon.ConvertToJsonString(val));
		}
	}

	private void _Create(HttpContext context)
	{
		DIAE_script val = DataHandlerCommon.ConvertToJsonObject<DIAE_script>(_GetContextString(context));
		string responseWrite = string.Empty;
		try
		{
			if (!string.IsNullOrEmpty(val.script))
			{
				val.script = HttpUtility.HtmlDecode(val.script);
			}
			DIAE_scriptSQLRepository.Create(val);
		}
		catch (COMException ex)
		{
			context.Response.StatusCode = 400;
			responseWrite = ex.Message;
		}
		catch (Exception ex2)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex2.Message);
			context.Response.StatusCode = 500;
			responseWrite = ex2.Message;
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _CreateOrUpdate(HttpContext context)
	{
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string name = context.Request.Form["name"];
		try
		{
			DIAE_script val = DIAE_scriptSQLRepository.GetObject(name, deviceID);
			if (val != null)
			{
				DIAE_script val2 = DataHandlerCommon.ConvertToJsonObject<DIAE_script>(_GetContextString(context));
				if (!string.IsNullOrEmpty(val2.script))
				{
					val2.script = HttpUtility.HtmlDecode(val2.script);
				}
				DIAE_scriptSQLRepository.Update(val.scid.ToString(), val2);
				return;
			}
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			_DecorateContext(context, ex.Message);
		}
		_Create(context);
	}

	private void _GetByUser(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		DIAE_scriptQbeModel qbeModel = new DIAE_scriptQbeModel
		{
			kid = DataHandlerDBCommon.GetDeviceID()
		};
		string responseWrite = string.Empty;
		try
		{
			responseWrite = _GetSelectDataString(qbeModel);
		}
		catch (Exception ex)
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = ex.Message
			});
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private void _GetByName(HttpContext context)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string name = context.Request.QueryString["name"];
		string responseWrite = string.Empty;
		try
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString(DIAE_scriptSQLRepository.GetObject(name, deviceID));
		}
		catch (Exception ex)
		{
			responseWrite = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = ex.Message
			});
		}
		finally
		{
			_DecorateContext(context, responseWrite);
		}
	}

	private string _GetContextString(HttpContext context)
	{
		if (context != null && !string.IsNullOrEmpty(context.Request.Form["data"]))
		{
			return context.Request.Form["data"];
		}
		return string.Empty;
	}

	private void _DecorateContext(HttpContext context, string responseWrite)
	{
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(responseWrite);
		context.Response.End();
	}

	private string _GetSelectDataString(DIAE_scriptQbeModel qbeModel)
	{
		IEnumerable<DIAE_script> collectionBy;
		try
		{
			collectionBy = DIAE_scriptSQLRepository.GetCollectionBy(qbeModel);
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		if (collectionBy == null)
		{
			return string.Empty;
		}
		return DataHandlerCommon.ConvertToJsonString(collectionBy.ToList());
	}
}
