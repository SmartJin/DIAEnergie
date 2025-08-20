using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_line_message_settingsController : DiaApiBase
{
	private string errMsgTemplate = "[DiaSettings - {0}] Invalid Json String";

	[HttpGet]
	[ApiBasicAuthenticationFilter(55, 2)]
	public HttpResponseMessage GetDIAE_line_message_settingsListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_line_message_settingsQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_line_message_settingsQbeModel>(details);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		IEnumerable<DIAE_line_message_settingsMapModel> collectionby = DIAE_line_message_settingsSQLRepository.GetCollectionby(val);
		IEnumerable<DIAE_line_message_settingsMapModel> source = collectionby.Select((DIAE_line_message_settingsMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_line_message_settings_Res<DIAE_line_message_settingsMapModel> dIAE_line_message_settings_Res = new DIAE_line_message_settings_Res<DIAE_line_message_settingsMapModel>();
		dIAE_line_message_settings_Res.current = current;
		dIAE_line_message_settings_Res.rowCount = rowCount;
		dIAE_line_message_settings_Res.total = collectionby.Count();
		dIAE_line_message_settings_Res.rows = new List<DIAE_line_message_settingsMapModel>();
		dIAE_line_message_settings_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_line_message_settings_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetLineMessageSettingCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_line_message_settingsSQLRepository.GetCollectionby(new DIAE_line_message_settingsQbeModel
		{
			OrderBy = "Name"
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(55, 2)]
	public HttpResponseMessage GetLineMessageSetting(int id)
	{
		DIAE_line_message_settingsMapModel val = DIAE_line_message_settingsSQLRepository.GetObject(id);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(55, 1)]
	public HttpResponseMessage PutLineMessageSetting([FromBody] DIAE_line_message_settingsMapModel instance)
	{
		try
		{
			if (instance == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutLineMessageSetting"));
			}
			if (instance.Id == 0)
			{
				instance.Created = DateTime.Now;
				instance.Updated = DateTime.Now;
			}
			else
			{
				instance.Updated = DateTime.Now;
			}
			MessageModel obj = ((instance.Id > 0) ? DIAE_line_message_settingsSQLRepository.Modify(instance) : DIAE_line_message_settingsSQLRepository.Create(instance));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage CheckLineUsed([FromUri] string ids)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		string[] ids2 = ids.Split(';');
		if (ids == "")
		{
			return convertFailJson("fail");
		}
		new MessageModel();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_alarmgroupSQLRepository.CheckLineUserd(ids2));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(55, 1)]
	public HttpResponseMessage DeleteLineMessageSetting([FromUri] string ids)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		string[] array = ids.Split(';');
		int result = 0;
		MessageModel val = new MessageModel();
		if (array.Count() > 1)
		{
			val = DIAE_line_message_settingsSQLRepository.DeleteMulti(ids);
		}
		else
		{
			if (!int.TryParse(array[0], out result))
			{
				return convertFailJson("fail");
			}
			val = DIAE_line_message_settingsSQLRepository.Delete(result);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}
}
