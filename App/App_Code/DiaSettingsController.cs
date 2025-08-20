using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using DiaConst;
using DiaService;
using Jose;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;
using Lib.Domain.LogModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.TreeModels;
using Lib.Domain.ViewModels;
using Lib.Domain.ViewModels.QbeModels;
using MSScriptControl;
using Opc.Ua;

public class DiaSettingsController : DiaApiBase
{
	private string errMsgTemplate = "[DiaSettings - {0}] Invalid Json String";

	private readonly DIAE_pgService _DIAE_pgService;

	private readonly DIAE_usService _DIAE_usService;

	private readonly DIAE_hierarchyService _DIAE_hierarchyService;

	private readonly AuthService _AuthService;

	private readonly DIAE_alarmGroupService _DIAE_alarmGroupService;

	private readonly DIAE_slogService _DIAE_slogService;

	private readonly DIAE_eqService _DIAE_eqService;

	private string kid = "";

	private List<string> ArrayNode = new List<string>();

	public DiaSettingsController()
	{
		_DIAE_pgService = new DIAE_pgService();
		_DIAE_usService = new DIAE_usService();
		_DIAE_hierarchyService = new DIAE_hierarchyService();
		_DIAE_alarmGroupService = new DIAE_alarmGroupService();
		_DIAE_slogService = new DIAE_slogService();
		_DIAE_eqService = new DIAE_eqService();
		_AuthService = new AuthService();
		kid = currentKid;
	}

	public HttpResponseMessage GetShiftCollection()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_shiftSQLRepository.GetCollection());
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage CheckPortStation(int port, int station)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.CheckPortStation(port, station));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetIoTHubSettingCollection()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_IoTHubSettingSQLRepository.GetCollection());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage CheckIoTHubNameExisted(int sid, string name)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_IoTHubSettingSQLRepository.CheckIoTHubNameExisted(sid, name));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage CheckIoTHubDefault(int sid)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_IoTHubSettingSQLRepository.CheckDef(sid));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetIoTHubSetting(short sid)
	{
		DIAE_IoTHubSettingMapModel val = DIAE_IoTHubSettingSQLRepository.Get(sid);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(56, 1)]
	public HttpResponseMessage PutIoTHubSetting([FromBody] DIAE_IoTHubSettingMapModel qbeModel)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		string userId = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		try
		{
			if (qbeModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutIoTHubSetting"));
			}
			DIAE_IoTHubSettingMapModel model = new DIAE_IoTHubSettingMapModel
			{
				sid = qbeModel.sid,
				name = qbeModel.name,
				connKey = ((qbeModel.connKey == null) ? "" : qbeModel.connKey),
				deviceId = qbeModel.deviceId,
				def = qbeModel.def,
				certEnable = qbeModel.certEnable,
				url = qbeModel.url,
				ts = DateTime.Now,
				userId = userId,
				certPath = ((qbeModel.certPath == null) ? "" : qbeModel.certPath),
				certPassword = ((qbeModel.certPassword == null) ? "" : qbeModel.certPassword)
			};
			MessageModel obj = ((qbeModel.sid > 0) ? DIAE_IoTHubSettingSQLRepository.Update(model) : DIAE_IoTHubSettingSQLRepository.Create(model));
			if (obj.IsCompleted)
			{
				DIAE_stsSQLRepository.triggerIoTHubSts();
			}
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(56, 1)]
	public HttpResponseMessage DeleteIoTHubSetting([FromUri] short sid)
	{
		MessageModel obj = DIAE_IoTHubSettingSQLRepository.Delete(sid);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	public HttpResponseMessage GetShift(short sid)
	{
		DIAE_shiftMapModel val = DIAE_shiftSQLRepository.Get(sid);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(53, 1)]
	public HttpResponseMessage PutShift([FromBody] DIAE_shiftQbeModel qbeModel)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		try
		{
			if (qbeModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutShift"));
			}
			short num = Convert.ToInt16(qbeModel.startHour);
			short num2 = Convert.ToInt16(qbeModel.endHour);
			if (num2 - num <= 0)
			{
				num2 += 24;
			}
			DIAE_shiftMapModel model = new DIAE_shiftMapModel
			{
				sid = qbeModel.sid,
				name = qbeModel.shiftName,
				start_time = Convert.ToInt16($"{num}{qbeModel.startMin}"),
				end_time = Convert.ToInt16($"{num2}{qbeModel.endMin}"),
				work_days = qbeModel.workDays,
				rest_days = qbeModel.restDays,
				start_date = qbeModel.startDate
			};
			MessageModel obj = ((qbeModel.sid > 0) ? DIAE_shiftSQLRepository.Update(model) : DIAE_shiftSQLRepository.Create(model));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(53, 1)]
	public HttpResponseMessage DeleteShift([FromUri] short sid)
	{
		MessageModel obj = DIAE_shiftSQLRepository.Delete(sid);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	public HttpResponseMessage GetCalendarCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		DIAE_hd_cldQbeModel val = new DIAE_hd_cldQbeModel();
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_hd_cldSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetCalendar(short cid)
	{
		DIAE_hd_cldMapModel val = DIAE_hd_cldSQLRepository.GetObject(cid);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(23, 1)]
	public HttpResponseMessage DeleteCalendar([FromUri] short cid)
	{
		MessageModel obj = DIAE_hd_cldSQLRepository.Delete(cid);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(23, 1)]
	public HttpResponseMessage PutCalendar([FromBody] DIAE_hd_cldMultiModel pModel)
	{
		string uuser = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		try
		{
			if (pModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutCalendar"));
			}
			pModel.DIAE_hd_cldMap.ts = DateTime.Now;
			pModel.DIAE_hd_cldMap.uuser = uuser;
			MessageModel obj = ((pModel.DIAE_hd_cldMap.id > 0) ? DIAE_hd_cldSQLRepository.Modify(pModel.calyear, pModel.DIAE_hd_cldMap) : DIAE_hd_cldSQLRepository.Create(pModel.calyear, pModel.DIAE_hd_cldMap));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	public HttpResponseMessage GetUDPgCollection()
	{
		string user = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_pgService.getPageListbyUser(user, "ud").Select((Func<DIAE_pgMapModel, DIAE_pgViewModel>)((DIAE_pgMapModel a) => new DIAE_pgViewModel
		{
			pgid = a.pgid,
			pgnm = a.pgnm
		})));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetUDPgIds(string uid)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(from a in _DIAE_pgService.getPageListbyUser(uid, "ud")
			select a.pgid);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetEbstyCollection(string lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		DIAE_ebsty_langQbeModel val = new DIAE_ebsty_langQbeModel
		{
			lang_id = lang
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_ebsty_langSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetEbtyCollection(int ebsty, string lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		DIAE_ebty_langQbeModel val = new DIAE_ebty_langQbeModel
		{
			lang_id = lang,
			ebsty_id = ebsty
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_ebty_langSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetEbtyCollection(string lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		DIAE_ebty_langQbeModel val = new DIAE_ebty_langQbeModel
		{
			lang_id = lang
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_ebty_langSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetTagList()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
		{
			Tag_Del = "0",
			OrderBy = "tagnm",
			Tag_Search = "1"
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetCollectionby(val, out pTotal).Select((Func<DIAE_TAGMapModel, DIAE_tagConfigurationMapModel>)((DIAE_TAGMapModel a) => new DIAE_tagConfigurationMapModel
		{
			tagId = a.Tag_id,
			tagName = a.Tag_Name,
			tagDecimal = a.Tag_Decimal,
			tagEquipId = a.Tag_Eqid,
			tagUnit = a.Tag_Unit
		})));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetTagCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
		{
			Tag_Del = "0",
			Tag_It = "0",
			OrderBy = "tagnm"
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetTagCollection(int eid, string types)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
		val.Tag_Eqid = eid;
		val.Tag_Del = "0";
		val.Tag_It = "0";
		if (!string.IsNullOrEmpty(types))
		{
			val.Tag_Tps = types.Split(',').ToList();
			val.Tag_It = "1";
		}
		((GenericQbeModel)val).OrderBy = "tagnm";
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(11, 1)]
	public HttpResponseMessage PostTWElectricityTags([FromBody] TWElectronicMultiModel pModel)
	{
		try
		{
			if (pModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PostTWElectronicTags"));
			}
			MessageModel obj = DIAE_tagService.BatchCreateTWElectronicTags(pModel);
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	public HttpResponseMessage GetUnitCollection(string lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		DIAE_unQbeModel val = new DIAE_unQbeModel
		{
			lang = lang,
			OrderBy = "unm"
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_unSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(4, 1)]
	public HttpResponseMessage DeleteUser([FromUri] string uid)
	{
		MessageModel obj = DIAE_usSQLRepository.DeleteMulti(uid);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(4, 1)]
	public HttpResponseMessage PutUser([FromBody] DIAE_usMultiModel pModel)
	{
		try
		{
			if (pModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutUs"));
			}
			pModel.DIAE_usMap.kid = DaoConst.KidValue;
			foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in pModel.DIAE_privusergrpMaps)
			{
				dIAE_privusergrpMap.kid = DaoConst.KidValue;
			}
			foreach (DIAE_uspgmapMapModel dIAE_uspgmapMap in pModel.DIAE_uspgmapMaps)
			{
				dIAE_uspgmapMap.kid = DaoConst.KidValue;
			}
			foreach (DIAE_pgplayMapModel dIAE_pgplayMap in pModel.DIAE_pgplayMaps)
			{
				dIAE_pgplayMap.kid = DaoConst.KidValue;
			}
			pModel.DIAE_usMap.ts = DateTime.Now;
			MessageModel obj = ((pModel.DIAE_usMap.uid > 0) ? DIAE_usSQLRepository.Modify(pModel) : DIAE_usSQLRepository.Create(pModel));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage GetUser(int pUid)
	{
		DIAE_usMultiModel multiObject = DIAE_usSQLRepository.GetMultiObject(pUid);
		if (multiObject == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(multiObject);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetUserCollection([FromUri] string id)
	{
		DIAE_usQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_usQbeModel>(id);
		((GenericQbeModel)val).OrderBy = "a.unm";
		val.kid = DaoConst.KidValue;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_usService.GetCollectionby(val));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetTagUsedCount()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetUsedCount());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEqUsedCount()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.GetUsedCount());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonsByHier(short hier)
	{
		if (hier == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_hierarchyCarbonSQLRepository.GetListByHier(hier));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetHierarchy(short pHier)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_hierarchyService.GetHierarchyObject(pHier));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetHierarchyChildren(short pHier)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_hierarchyService.GetHierarchyChildrenList(pHier));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(29, 1)]
	public HttpResponseMessage DeleteHierarchy([FromUri] short hierid)
	{
		MessageModel obj = _DIAE_hierarchyService.Delete(hierid);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(29, 1)]
	public HttpResponseMessage PostHierarchy([FromBody] DIAE_hierarchyMultiModel instance)
	{
		MessageModel obj = _DIAE_hierarchyService.Create(instance);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(29, 1)]
	public HttpResponseMessage PutHierarchy([FromBody] DIAE_hierarchyMultiModel instance)
	{
		if (instance.DIAE_hierarchyMap == null)
		{
			return convertFailJson("fail");
		}
		MessageModel obj = _DIAE_hierarchyService.Modify(instance);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpGet]
	public HttpResponseMessage GetStandard(string pType)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_AuthService.GetEnable(pType));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetPageListbyHier(short pHier)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_pgService.getPageListbyHier(pHier));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage GetPageInfoByPageIds(List<int> pageIds)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_pgService.getPageInfobyPageIds(pageIds));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetGroupListbyHid([FromUri] string hid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_udgroupSQLRepository.GetCollectionby(new DIAE_udgroupQbeModel
		{
			hid = hid
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetGroup([FromUri] int groupid)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_udgroupSQLRepository.GetMultiObject(groupid));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetGroupCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_udgroupSQLRepository.GetCollectionby(new DIAE_udgroupQbeModel()));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage DeleteGroup([FromUri] int groupid)
	{
		MessageModel obj = DIAE_udgroupSQLRepository.Delete(groupid);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage PutGroup([FromBody] DIAE_udgroupMultiModel pModel)
	{
		try
		{
			if (pModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutGroup"));
			}
			MessageModel obj = ((pModel.DIAE_udgroupMap.groupid > 0) ? DIAE_udgroupSQLRepository.Modify(pModel) : DIAE_udgroupSQLRepository.Create(pModel));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPut]
	public HttpResponseMessage PutDefaultPage([FromUri] int pgid)
	{
		try
		{
			string text = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
			if (pgid != 0 && !(text == ""))
			{
				MessageModel obj = DIAE_usSQLRepository.UpdateDefaultPage(text, pgid);
				string text2 = DataHandlerCommon.ConvertToJsonString(obj);
				return obj.IsCompleted ? convertSuccessJson(text2) : convertFailJson(text2);
			}
			throw new Exception(string.Format(errMsgTemplate, "PutDefaultPage"));
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage GetAlarmGroupObject([FromUri] int alarmGroupId)
	{
		if (alarmGroupId == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_alarmGroupService.GetMultiObject(alarmGroupId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(40, 1)]
	public HttpResponseMessage DeleteAlarmGroup([FromUri] int alarmGroupId)
	{
		if (alarmGroupId == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_alarmGroupService.Delete(alarmGroupId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetAlarmGroupCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_alarmgroupQbeModel val = new DIAE_alarmgroupQbeModel();
		((GenericQbeModel)val).OrderBy = "name";
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_alarmGroupService.GetCollectionby(val));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(40, 1)]
	public HttpResponseMessage PostAlarmGroup([FromBody] DIAE_alarmgroupMultiModel pInstance)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PostAlarmGroup"));
		}
		MessageModel val = _DIAE_alarmGroupService.Create(pInstance);
		if (val.IsCompleted && pInstance.isLog == 1)
		{
			DIAE_alarmGroupNotifyPeriodLogModel val2 = new DIAE_alarmGroupNotifyPeriodLogModel();
			DIAE_alarmGroupNotifyPeriodViewModel val3 = new DIAE_alarmGroupNotifyPeriodViewModel();
			List<DIAE_alarmGroupNotifyPeriodViewModel> list = new List<DIAE_alarmGroupNotifyPeriodViewModel>();
			foreach (DIAE_alarmGroupNotifyPeriodMapModel dIAE_alarmGroupNotifyPeriod in pInstance.DIAE_alarmGroupNotifyPeriods)
			{
				val3 = new DIAE_alarmGroupNotifyPeriodViewModel();
				val3.startTime = dIAE_alarmGroupNotifyPeriod.startTime;
				val3.endTime = dIAE_alarmGroupNotifyPeriod.endTime;
				list.Add(val3);
			}
			val2.DIAE_alarmGroupNotifyPeriods = list;
			((BasicLogModel)val2).updateUser = pInstance.updateUser;
			string msg = DataHandlerCommon.ConvertToJsonString(val2);
			DIAE_slog val4 = new DIAE_slog();
			val4.msg = msg;
			val4.kid = DaoConst.KidValue;
			val4.ts = DateTime.Now;
			val4.tp = 1;
			_DIAE_slogService.Create(val4);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(40, 1)]
	public HttpResponseMessage PutAlarmGroup([FromBody] DIAE_alarmgroupMultiModel pInstance)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PutAlarmGroup"));
		}
		MessageModel val = _DIAE_alarmGroupService.Modify(pInstance);
		if (val.IsCompleted && pInstance.isLog == 1)
		{
			DIAE_alarmGroupNotifyPeriodLogModel val2 = new DIAE_alarmGroupNotifyPeriodLogModel();
			DIAE_alarmGroupNotifyPeriodViewModel val3 = new DIAE_alarmGroupNotifyPeriodViewModel();
			List<DIAE_alarmGroupNotifyPeriodViewModel> list = new List<DIAE_alarmGroupNotifyPeriodViewModel>();
			foreach (DIAE_alarmGroupNotifyPeriodMapModel dIAE_alarmGroupNotifyPeriod in pInstance.DIAE_alarmGroupNotifyPeriods)
			{
				val3 = new DIAE_alarmGroupNotifyPeriodViewModel();
				val3.startTime = dIAE_alarmGroupNotifyPeriod.startTime;
				val3.endTime = dIAE_alarmGroupNotifyPeriod.endTime;
				list.Add(val3);
			}
			val2.DIAE_alarmGroupNotifyPeriods = list;
			((BasicLogModel)val2).updateUser = pInstance.updateUser;
			string msg = DataHandlerCommon.ConvertToJsonString(val2);
			DIAE_slog val4 = new DIAE_slog();
			val4.msg = msg;
			val4.kid = DaoConst.KidValue;
			val4.ts = DateTime.Now;
			val4.tp = 1;
			_DIAE_slogService.Create(val4);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(40, 2)]
	public HttpResponseMessage GetAlarmGroupNotificationPerson([FromUri] int alarmGroupId)
	{
		if (alarmGroupId == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_alarmGroupService.GetNotifyingPerson(alarmGroupId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(40, 2)]
	public HttpResponseMessage GetAlarmGroupNotificationItem([FromUri] int alarmGroupId)
	{
		if (alarmGroupId == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_alarmGroupService.GetNotifyingItem(alarmGroupId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(40, 2)]
	public HttpResponseMessage GetAlarmGroupNotificationPeriod([FromUri] int alarmGroupId)
	{
		if (alarmGroupId == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_alarmGroupService.GetNotifyingPeriod(alarmGroupId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetDatabaseEquipmentCollection(string hiers)
	{
		if (hiers.Length == 0)
		{
			return convertFailJson("fail");
		}
		string[] array = hiers.Split(',');
		List<short> list = new List<short>();
		short result = 0;
		bool flag = true;
		for (int i = 0; i < array.Count(); i++)
		{
			if (short.TryParse(array[i], out result))
			{
				list.Add(result);
			}
			else
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.GetEquipListByHierAndType(list.ToArray(), "DB"));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEquipmentCollection(int hierId, string isControl)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (hierId == 0)
		{
			return convertFailJson("fail");
		}
		DIAE_EQQbeModel val = new DIAE_EQQbeModel();
		val.EQ_Hier = hierId;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_eqService.GetCollectionby(val));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetEquipmentObject(string hid, int pgid)
	{
		if (pgid != 0 && !("" == hid))
		{
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_eqService.GetEquipmentObject(hid, pgid));
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("fail");
	}

	[HttpPost]
	public HttpResponseMessage GetEqCollection([FromBody] DIAE_EQQbeModel qbe)
	{
		if (qbe == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "GetEqCollection"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_eqService.GetCollectionby(qbe));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEqListbyHier(short hierId)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.GetEquipListByHier(hierId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEquipCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_EQQbeModel val = new DIAE_EQQbeModel();
		val.EQ_Del = "0";
		val.search = "1";
		val.tpNotIn = "'DIACloud','ICS','Router'";
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_eqService.GetCollectionby(val).Select((Func<DIAE_eq, DIAE_equipmentMapModel>)((DIAE_eq a) => new DIAE_equipmentMapModel
		{
			equipId = a.eid,
			equipName = a.eqnm,
			equipType = a.tp
		})));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetPrivgrpByUser(string lang, string user)
	{
		if ("" == lang || "" == user)
		{
			throw new Exception(string.Format(errMsgTemplate, "GetPrivgrpByUser"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_privgrpSQLRepository.GetMultiObject(user, kid, lang));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetPrivgrpIconByUser(string lang)
	{
		string parameter = ((ApiController)this).Request.Headers.Authorization.Parameter;
		if (!("" == lang) && !("" == parameter))
		{
			IEnumerable<DIAE_privgrpMultiModel> multiObject = DIAE_privgrpSQLRepository.GetMultiObject(DataHandlerCommon.tokenToUser(parameter), DaoConst.KidValue, lang);
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(((multiObject.FirstOrDefault() != null) ? multiObject.FirstOrDefault().DIAE_privfuncmapMaps : null).Where((DIAE_privfuncmapMapModel a) => a.lev_id != 3 && a.parent == 1));
			return convertSuccessJson(jsonFormat);
		}
		throw new Exception(string.Format(errMsgTemplate, "GetPrivgrpByUser"));
	}

	[HttpGet]
	public HttpResponseMessage GetRefreshTime()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DataHandlerDBCommon._GetPMTValue("RTI", DaoConst.KidValue));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetPLCModel(string Category, string Type)
	{
		string pLCModel = DataHandlerCommon.GetPLCModel(Category, Type);
		return convertSuccessJson(pLCModel);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage GetConfigurationComponentList()
	{
		string configurationComponentList = DataHandlerCommon.GetConfigurationComponentList();
		return convertSuccessJson(configurationComponentList);
	}

	[HttpPost]
	public HttpResponseMessage PostFavorite(DIAE_ft pInstance)
	{
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PostFavorite"));
		}
		string text = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		if ("" == text)
		{
			throw new Exception(string.Format(errMsgTemplate, "PutFavorite"));
		}
		pInstance.kid = DaoConst.KidValue;
		pInstance.unm = text;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(new DIAE_ftSQLRepository().InsertFavObject(pInstance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	public HttpResponseMessage PutFavorite(DIAE_ft pInstance)
	{
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PutFavorite"));
		}
		string text = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		if ("" == text)
		{
			throw new Exception(string.Format(errMsgTemplate, "PutFavorite"));
		}
		pInstance.kid = DaoConst.KidValue;
		pInstance.unm = text;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(new DIAE_ftSQLRepository().UpdateFavObject(pInstance.kid, pInstance.ftid, pInstance.fnm, pInstance.ftl));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(48, 2)]
	public HttpResponseMessage PostValidateScript([FromBody] DIAE_script instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ScriptErrorModel val = new ScriptErrorModel();
		MessageModel val2 = new MessageModel();
		val2.IsCompleted = true;
		ScriptControl val3 = (ScriptControl)new ScriptControlClass();
		((IScriptControl)val3).Language = "VBScript";
		((IScriptControl)val3).Reset();
		((IScriptControl)val3).AllowUI = false;
		try
		{
			string text = HttpUtility.HtmlDecode(instance.script);
			((IScriptControl)val3).AddCode(text);
		}
		catch (Exception)
		{
			val2.IsCompleted = false;
			Error error = ((ScriptControlClass)val3).Error;
			val.Line = ((IScriptError)error).Line;
			val.Column = ((IScriptError)error).Column;
			val.Number = ((IScriptError)error).Number;
			val.Source = ((IScriptError)error).Source;
			val.Text = ((IScriptError)error).Text;
			val.Description = ((IScriptError)error).Description;
			val2.MessagesDesc = DataHandlerCommon.ConvertToJsonString(val);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val2);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(11, 1)]
	public HttpResponseMessage DeleteTags([FromBody] List<int> tids)
	{
		MessageModel obj = DIAE_tagSQLRepository.DeleteTags(tids);
		string text = DataHandlerCommon.ConvertToJsonString(obj);
		if (!obj.IsCompleted)
		{
			return convertFailJson(text);
		}
		return convertSuccessJson(text);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(10, 1)]
	public HttpResponseMessage PostEquipmentByHtmlId(string htmlId, string isCopy, int? pgId, string newHtmlId, int? curPgId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (pgId.HasValue && !string.IsNullOrEmpty(htmlId) && !string.IsNullOrEmpty(newHtmlId) && curPgId.HasValue)
		{
			MessageModel val = new MessageModel();
			val = ((!(isCopy == "1")) ? _DIAE_eqService.CopyEquipment(htmlId, pgId.Value, newHtmlId, curPgId.Value) : _DIAE_eqService.CopyEquipmentWithTags(htmlId, pgId.Value, newHtmlId, curPgId.Value));
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
			return convertSuccessJson(jsonFormat);
		}
		throw new Exception(string.Format(errMsgTemplate, "PostEquipmentByHtmlId"));
	}

	[HttpGet]
	public HttpResponseMessage GetUDObject(string htmlId)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_udService.GetObject(htmlId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetServiceStop(string type)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DataHandlerCommon.GetStopService(type));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage ServiceStop(string type)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DataHandlerCommon.StopService(type));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage GetDIACloudList(string type)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (type != "DIACloud")
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.GetCollectionby(new DIAE_EQQbeModel
		{
			tp = type
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage GetDXListbyCloud(int eid)
	{
		DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(eid);
		if (equipmentObject == null)
		{
			return convertFailJson("fail");
		}
		string dXList = DataHandlerCommon.ConvertToJsonObject<DIACloudConfigMapModel>(equipmentObject.reserve1).DXList;
		return convertSuccessJson(dXList);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage CheckDIACloud(string type)
	{
		string jsonFormat = DIAE_eqSQLRepository.CheckDIACloud(type).ToString();
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(11, 2)]
	public HttpResponseMessage CheckDXTagList(string auth, string deviceId)
	{//@audit-issue SSRF漏洞,url可控 path不完全可控
		WebApiMapModel val = DataHandlerCommon.ConvertToJsonObject<WebApiMapModel>(auth);
		string jsonFormat = "";
		using (HttpClient httpClient = new HttpClient())
		{
			httpClient.BaseAddress = new Uri(val.url);
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", val.token);
			httpClient.DefaultRequestHeaders.Accept.Clear();
			httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			httpClient.Timeout = TimeSpan.FromMilliseconds(Convert.ToInt32(DaoConst.WebApiTimeOut));
			try
			{
				HttpResponseMessage result = httpClient.GetAsync(val.url + "/devices/" + deviceId + "/regs").Result;
				if (result.IsSuccessStatusCode)
				{
					jsonFormat = result.Content.ReadAsStringAsync().Result;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetDIACloudTagList(int eid)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.GetEquipmentObject(eid));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(10, 1)]
	public HttpResponseMessage PostEquip()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Expected O, but got Unknown
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Form["token"] ?? string.Empty) == "")
		{
			val.IsCompleted = false;
			val.MessagesDesc = "access denied";
			return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		string[] array = (HttpContext.Current.Request.Form["csrftoken"] ?? string.Empty).Split(':');
		AntiForgery.Validate(array[0], array[1]);
		new MultipartMemoryStreamProvider();
		_ = new
		{
			file = new List<object>()
		};
		HttpPostedFile httpPostedFile = ((HttpContext.Current.Request.Files.Count > 0) ? HttpContext.Current.Request.Files[0] : null);
		DeviceMapModel val2 = DataHandlerCommon.ConvertToJsonObject<DeviceMapModel>(HttpContext.Current.Request.Form["info"]);
		_ = HttpContext.Current.Request;
		byte[] array2 = new byte[0];
		if (httpPostedFile != null && httpPostedFile.ContentLength > 0)
		{
			if (!Enumerable.Contains(value: Path.GetExtension(httpPostedFile.FileName).Replace(".", ""), source: "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF".Split('|')))
			{
				val.IsCompleted = false;
				val.MessagesDesc = "invalid extension";
				return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
			}
			if (DataHandlerCommon.checkFileName_Special(httpPostedFile.FileName))
			{
				val.IsCompleted = false;
				val.MessagesDesc = "invalid file";
				return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
			}
			array2 = new byte[httpPostedFile.InputStream.Length];
			httpPostedFile.InputStream.Read(array2, 0, array2.Length);
		}
		if (val2 == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PostEquip"));
		}
		if (((DIAE_eq)val2).tp.ToUpper() == "MODBUS")
		{
			int result = 0;
			if (!int.TryParse(((DIAE_eq)val2).md, out result))
			{
				throw new Exception(string.Format(errMsgTemplate, "PostEquip"));
			}
		}
		DIAE_eq val3 = new DIAE_eq();
		DIAE_chMapModel val4 = new DIAE_chMapModel();
		int value = 0;
		if (val2.channel_htmlId != "")
		{
			val4 = DIAE_chSQLRepository.GetObject(val2.channel_htmlId, ((DIAE_eq)val2).pgid.ToString());
			value = ((val4 != null) ? val4.cid : 0);
		}
		if (((DIAE_eq)val2).eid != 0)
		{
			val3 = DIAE_eqSQLRepository.GetEquipmentObject(((DIAE_eq)val2).eid);
			if (val2.isImage)
			{
				val3.img = array2;
			}
			val3.eqnm = ((DIAE_eq)val2).eqnm;
			val3.fc = ((DIAE_eq)val2).fc;
			val3.md = ((DIAE_eq)val2).md;
			val3.pgid = ((DIAE_eq)val2).pgid;
			val3.pt = ((DIAE_eq)val2).pt;
			val3.tpt = ((DIAE_eq)val2).tpt;
			val3.reserve1 = ((DIAE_eq)val2).reserve1;
			val3.search = ((DIAE_eq)val2).search;
			val3.ct = ((DIAE_eq)val2).ct;
			val3.cl = ((DIAE_eq)val2).cl;
			val3.rt = ((DIAE_eq)val2).rt;
			val3.cid = value;
			val3.cm = ((DIAE_eq)val2).cm;
			val3.del = "0";
			val3.dc = "0";
		}
		else
		{
			val3.eqnm = ((DIAE_eq)val2).eqnm;
			val3.fc = ((DIAE_eq)val2).fc;
			val3.md = ((DIAE_eq)val2).md;
			val3.pgid = ((DIAE_eq)val2).pgid;
			val3.pt = ((DIAE_eq)val2).pt;
			val3.tpt = ((DIAE_eq)val2).tpt;
			val3.reserve1 = ((DIAE_eq)val2).reserve1;
			val3.search = ((DIAE_eq)val2).search;
			val3.ct = ((DIAE_eq)val2).ct;
			val3.cl = ((DIAE_eq)val2).cl;
			val3.rt = ((DIAE_eq)val2).rt;
			val3.hid = ((DIAE_eq)val2).hid;
			val3.cid = value;
			val3.tp = ((DIAE_eq)val2).tp;
			val3.del = "0";
			val3.dc = "0";
			if (val2.isImage)
			{
				val3.img = array2;
			}
		}
		val = ((((DIAE_eq)val2).eid == 0) ? DIAE_eqSQLRepository.Create(val3) : DIAE_eqSQLRepository.Modify(val3));
		val.MessagesDesc = ((val.MessagesDesc == null) ? "" : val.MessagesDesc);
		DIAE_eq val5 = null;
		if (((DIAE_eq)val2).eid == 0)
		{
			val5 = DataHandlerCommon.ConvertToJsonObject<DIAE_eq>(val.MessagesDesc);
		}
		else
		{
			val5 = new DIAE_eq();
			val5.eid = ((DIAE_eq)val2).eid;
		}
		string content = DataHandlerCommon.ConvertToJsonString(DataHandlerCommon.ConvertToJsonString((object)new ErrorMessageModel
		{
			msg = "",
			error = ((!val.IsCompleted) ? val.MessagesDesc : ""),
			PageId = ((val5 == null) ? "" : val5.eid.ToString())
		}));
		return new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new StringContent(content)
		};
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(10, 1)]
	public HttpResponseMessage PostImageByEquipId()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Form["token"] ?? string.Empty) == "")
		{
			val.IsCompleted = false;
			val.MessagesDesc = "access denied";
			return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		string[] array = (HttpContext.Current.Request.Form["csrftoken"] ?? string.Empty).Split(':');
		AntiForgery.Validate(array[0], array[1]);
		byte[] array2 = new byte[0];
		HttpPostedFile httpPostedFile = ((HttpContext.Current.Request.Files.Count > 0) ? HttpContext.Current.Request.Files[0] : null);
		string text = HttpContext.Current.Request.Form["hid"] ?? string.Empty;
		string text2 = HttpContext.Current.Request.Form["pgid"] ?? string.Empty;
		string text3 = "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF";
		if (string.IsNullOrEmpty(text))
		{
			val.IsCompleted = false;
			val.MessagesDesc = "parameter hid invalid";
			return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		if (string.IsNullOrEmpty(text2))
		{
			val.IsCompleted = false;
			val.MessagesDesc = "parameter pgid invalid";
			return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		if (httpPostedFile != null && httpPostedFile.ContentLength > 0)
		{
			string value = Path.GetExtension(httpPostedFile.FileName).Replace(".", "");
			if (!text3.Split('|').Contains(value))
			{
				val.IsCompleted = false;
				val.MessagesDesc = "invalid extension";
				return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
			}
			if (DataHandlerCommon.checkFileName_Special(httpPostedFile.FileName))
			{
				throw new Exception(" Invalid file name");
			}
			array2 = new byte[httpPostedFile.InputStream.Length];
			httpPostedFile.InputStream.Read(array2, 0, array2.Length);
		}
		int num = 0;
		int result = 0;
		if (!int.TryParse(text2, out result))
		{
			val.IsCompleted = false;
			val.MessagesDesc = "parameter pgid invalid";
			return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		num = DIAE_eqSQLRepository.GetEquipIdByHid(result, text);
		val = DIAE_eqSQLRepository.updateImgbyEid(num, array2);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DataHandlerCommon.ConvertToJsonString((object)new ErrorMessageModel
		{
			msg = "",
			error = ((!val.IsCompleted) ? val.MessagesDesc : ""),
			PageId = num.ToString()
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage CheckOPCUAClientExisted(int eid, string url)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		bool isCompleted = DIAE_eqSQLRepository.checkOPCUAClientExisted(eid, url);
		val.IsCompleted = isCompleted;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString((object)val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(10, 1)]
	public HttpResponseMessage PostOPCUACEquip()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Form["token"] ?? string.Empty) == "")
		{
			val.IsCompleted = false;
			val.MessagesDesc = "access denied";
			return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		string[] array = (HttpContext.Current.Request.Form["csrftoken"] ?? string.Empty).Split(':');
		AntiForgery.Validate(array[0], array[1]);
		DeviceMapModel val2 = DataHandlerCommon.ConvertToJsonObject<DeviceMapModel>(HttpContext.Current.Request.Form["info"]);
		if (val2 == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PostOPCUACEquip"));
		}
		DIAE_eq val3 = new DIAE_eq();
		DIAE_chMapModel val4 = new DIAE_chMapModel();
		int value = 0;
		if (val2.channel_htmlId != "")
		{
			val4 = DIAE_chSQLRepository.GetObject(val2.channel_htmlId, ((DIAE_eq)val2).pgid.ToString());
			value = ((val4 != null) ? val4.cid : 0);
		}
		if (((DIAE_eq)val2).eid != 0)
		{
			val3 = DIAE_eqSQLRepository.GetEquipmentObject(((DIAE_eq)val2).eid);
			val3.eqnm = ((DIAE_eq)val2).eqnm;
			val3.fc = ((DIAE_eq)val2).fc;
			val3.md = ((DIAE_eq)val2).md;
			val3.pgid = ((DIAE_eq)val2).pgid;
			val3.pt = ((DIAE_eq)val2).pt;
			val3.tpt = ((DIAE_eq)val2).tpt;
			val3.reserve1 = ((DIAE_eq)val2).reserve1;
			val3.search = ((DIAE_eq)val2).search;
			val3.ct = ((DIAE_eq)val2).ct;
			val3.cl = ((DIAE_eq)val2).cl;
			val3.rt = ((DIAE_eq)val2).rt;
			val3.cid = value;
			val3.cm = ((DIAE_eq)val2).cm;
			val3.del = "0";
			val3.dc = "0";
		}
		else
		{
			val3.eqnm = ((DIAE_eq)val2).eqnm;
			val3.fc = ((DIAE_eq)val2).fc;
			val3.md = ((DIAE_eq)val2).md;
			val3.pgid = ((DIAE_eq)val2).pgid;
			val3.pt = ((DIAE_eq)val2).pt;
			val3.tpt = ((DIAE_eq)val2).tpt;
			val3.reserve1 = ((DIAE_eq)val2).reserve1;
			val3.search = ((DIAE_eq)val2).search;
			val3.ct = ((DIAE_eq)val2).ct;
			val3.cl = ((DIAE_eq)val2).cl;
			val3.rt = ((DIAE_eq)val2).rt;
			val3.hid = ((DIAE_eq)val2).hid;
			val3.cid = value;
			val3.tp = ((DIAE_eq)val2).tp;
			val3.del = "0";
			val3.dc = "0";
		}
		val = ((((DIAE_eq)val2).eid == 0) ? DIAE_eqSQLRepository.Create(val3) : DIAE_eqSQLRepository.Modify(val3));
		val.MessagesDesc = ((val.MessagesDesc == null) ? "" : val.MessagesDesc);
		DIAE_eq val5 = null;
		if (((DIAE_eq)val2).eid == 0)
		{
			val5 = DataHandlerCommon.ConvertToJsonObject<DIAE_eq>(val.MessagesDesc);
		}
		else
		{
			val5 = new DIAE_eq();
			val5.eid = ((DIAE_eq)val2).eid;
		}
		ErrorMessageModel val6 = new ErrorMessageModel();
		val6.msg = "";
		val6.error = ((!val.IsCompleted) ? val.MessagesDesc : "");
		val6.PageId = ((val5 == null) ? "" : val5.eid.ToString());
		if (val.IsCompleted)
		{
			_ = new
			{
				file = new List<object>()
			};
			HttpPostedFile httpPostedFile = ((HttpContext.Current.Request.Files.Count > 0) ? HttpContext.Current.Request.Files[0] : null);
			_ = HttpContext.Current.Request;
			string text = "crt|der|pfx|CRT|DER|PFX";
			string pError = "";
			string text2 = DataHandlerCommon.GetWebConfigSetting("APPath", out pError) + "Cert\\opcua\\client\\usertoken\\" + val5.eid;
			if (httpPostedFile != null && httpPostedFile.ContentLength > 0)
			{
				string value2 = Path.GetExtension(httpPostedFile.FileName).Replace(".", "");
				if (!text.Split('|').Contains(value2))
				{
					throw new Exception(" Invalid file name");
				}
				if (httpPostedFile.FileName.Contains("..") || httpPostedFile.FileName.Contains("\\"))
				{
					throw new Exception(" Invalid file name");
				}
				if (DataHandlerCommon.checkFileName_Special(httpPostedFile.FileName))
				{
					throw new Exception(" Invalid file name");
				}
				try
				{
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					httpPostedFile.SaveAs(text2 + "\\" + httpPostedFile.FileName);
				}
				catch (Exception ex)
				{
					Common.writeLog("PostOPCUACEquip_CertificateSave", ex.Message.ToString());
				}
			}
		}
		string content = DataHandlerCommon.ConvertToJsonString(DataHandlerCommon.ConvertToJsonString(val6));
		return new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new StringContent(content)
		};
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage GetEquipmentStatus(int pageId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		IEnumerable<DIAE_equipmentStatusMapModel> equipmentsStatus = DIAE_eqSQLRepository.GetEquipmentsStatus(pageId);
		IEnumerable<DIAE_DIACloud_DisConnectionJobMapModel> enumerable = null;
		new DIAE_DIACloud_DisConnectionJobQbeModel();
		foreach (DIAE_equipmentStatusMapModel item in equipmentsStatus)
		{
			item.sts = "-";
			if (item.tp.ToLower() == "visual")
			{
				IEnumerable<ChartMeterViewModel> source = from x in DIAE_tagSQLRepository.GetMeterTagWithValueCollection(item.eid)
					where x.dc != 1
					select x;
				item.dc = ((source.Count() > 0) ? "0" : "1");
			}
			else if (item.tp.ToLower() == "modbus")
			{
				enumerable = DIAE_DIACloud_DisConnectionJobSQLRepository.GetCollectionby(new DIAE_DIACloud_DisConnectionJobQbeModel
				{
					eid = item.eid,
					status = 2,
					starttime = "",
					endtime = "",
					tid = 0
				});
				if (item.dc == "1")
				{
					item.dc = ((enumerable.Count() > 0) ? "2" : item.dc);
				}
				else
				{
					item.dc = ((enumerable.Count() > 0) ? "3" : item.dc);
				}
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(equipmentsStatus);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage GetDIAE_DIACloud_DisConnectionJob(string pObject)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_DIACloud_DisConnectionJobSQLRepository.GetCollectionby(DataHandlerCommon.ConvertToJsonObject<DIAE_DIACloud_DisConnectionJobQbeModel>(pObject)));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage GetDIAE_DIACloud_DisConnectionJobDetail(int Id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_DIACloud_DisConnectionJobDetailSQLRepository.GetCollectionby(new DIAE_DIACloud_DisConnectionJobDetailQbeModel
		{
			cid = Id
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage checkTokenExpired()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		bool isCompleted = true;
		string parameter = ((ApiController)this).Request.Headers.Authorization.Parameter;
		MessageModel val = new MessageModel();
		string stringKey = DaoConst.stringKey;
		if (DataHandlerCommon.IsTokenExpired(JWT.Decode<Dictionary<string, object>>(parameter.Replace("Bearer ", ""), (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null)["Exp"].ToString()))
		{
			isCompleted = false;
		}
		val.IsCompleted = isCompleted;
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}

	[HttpGet]
	public HttpResponseMessage checkAuth()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		string text = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		if (text == "")
		{
			val.IsCompleted = false;
		}
		val.MessagesDesc = text;
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}

	[HttpGet]
	public HttpResponseMessage checkAuthId()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		string text = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		if (text == "")
		{
			val.IsCompleted = false;
		}
		else
		{
			DIAE_usMapModel val2 = DIAE_usSQLRepository.GetObject(text);
			if (val2 != null)
			{
				text = val2.uid.ToString();
			}
		}
		val.MessagesDesc = text;
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}

	[HttpGet]
	public HttpResponseMessage setLanguage([FromUri] string lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		try
		{
			DiaCommUtil.SetLanguageInCookie(lang);
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(30, 2)]
	public HttpResponseMessage checkChild([FromUri] short id)
	{
		if (id == 0)
		{
			return convertSuccessJson("");
		}
		short num = 0;
		DIAE_energytypeMapModel objectByParentId = DIAE_energytypeSQLRepository.GetObjectByParentId(id);
		if (objectByParentId != null)
		{
			num = objectByParentId.egy_id;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(num);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(30, 1)]
	public HttpResponseMessage DeleteEnergyType([FromUri] short id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_energytypeSQLRepository.Delete(id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(30, 1)]
	public HttpResponseMessage PostEnergyType([FromBody] DIAE_energytypeMapModel instance)
	{
		if (instance == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_energytypeSQLRepository.Create(instance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(30, 1)]
	public HttpResponseMessage PutEnergyType([FromBody] DIAE_energytypeMapModel instance)
	{
		if (instance == null)
		{
			return convertFailJson("fail");
		}
		if (DIAE_energytypeSQLRepository.GetObject(instance.parent, DaoConst.KidValue).parent == instance.egy_id)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_energytypeSQLRepository.Update(instance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEnergyType([FromUri] short id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_energytypeSQLRepository.GetObject(id, DaoConst.KidValue));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEnergyTypeCollection()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_energytypeSQLRepository.GetCollectionby(new DIAE_energytypeQbeModel
		{
			OrderBy = "parent,egy_id desc"
		}, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(10, 2)]
	public HttpResponseMessage CheckCloudUsed([FromUri] string hid, int pgid)
	{
		if (pgid != 0 && !(hid == ""))
		{
			DIAE_eq equipmentObjectByHtmlId = DIAE_eqSQLRepository.GetEquipmentObjectByHtmlId(hid, pgid);
			if (equipmentObjectByHtmlId == null)
			{
				return convertFailJson("fail");
			}
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eqSQLRepository.CheckCloudUsed(equipmentObjectByHtmlId.eid));
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("fail");
	}

	[HttpGet]
	public HttpResponseMessage CheckEquipmentStatusTag([FromUri] int eid)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (eid == 0)
		{
			return convertFailJson("fail");
		}
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
		{
			Tag_Eqid = eid,
			Tag_It = "4"
		};
		int pTotal = 0;
		IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val, out pTotal);
		MessageModel val2 = new MessageModel();
		val2.IsCompleted = false;
		if (collectionby != null && collectionby.Count() > 0)
		{
			val2.IsCompleted = true;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val2);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage PostTag([FromBody] DIAE_tag_MultiModel obj)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			return convertFailJson("fail");
		}
		if (obj.DIAE_shifttagMap == null)
		{
			return convertFailJson("fail");
		}
		new MessageModel();
		obj.DIAE_shifttagMap.ts = DateTime.Now;
		obj.DIAE_shifttagMap.kid = DaoConst.KidValue;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.CreateTagWithAlm(obj));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetWeixinSettingCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_weixin_settingsSQLRepository.GetCollectionby(new DIAE_weixin_settingsQbeModel
		{
			OrderBy = "Name"
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetWeixinSettings(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_weixin_settingsQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_weixin_settingsQbeModel>(details);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		IEnumerable<DIAE_weixin_settingsMapModel> collectionby = DIAE_weixin_settingsSQLRepository.GetCollectionby(val);
		IEnumerable<DIAE_weixin_settingsMapModel> source = collectionby.Select((DIAE_weixin_settingsMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		UIAlarm_Res<DIAE_weixin_settingsMapModel> uIAlarm_Res = new UIAlarm_Res<DIAE_weixin_settingsMapModel>();
		uIAlarm_Res.current = current;
		uIAlarm_Res.rowCount = rowCount;
		uIAlarm_Res.total = collectionby.Count();
		uIAlarm_Res.rows = new List<DIAE_weixin_settingsMapModel>();
		uIAlarm_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(uIAlarm_Res);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetWeixinSetting(int id)
	{
		DIAE_weixin_settingsMapModel val = DIAE_weixin_settingsSQLRepository.GetObject(id);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	public HttpResponseMessage PutWeixinSetting([FromBody] DIAE_weixin_settingsMapModel instance)
	{
		try
		{
			if (instance == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutWeixinMessageSetting"));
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
			MessageModel obj = ((instance.Id > 0) ? DIAE_weixin_settingsSQLRepository.Modify(instance) : DIAE_weixin_settingsSQLRepository.Create(instance));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpDelete]
	public HttpResponseMessage DeleteWeixinSetting([FromUri] string ids)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		string[] array = ids.Split(';');
		int result = 0;
		MessageModel val = new MessageModel();
		if (array.Count() > 1)
		{
			val = DIAE_weixin_settingsSQLRepository.DeleteMulti(ids);
		}
		else
		{
			if (!int.TryParse(array[0], out result))
			{
				return convertFailJson("fail");
			}
			val = DIAE_weixin_settingsSQLRepository.Delete(result);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage CheckWeixinUsed([FromUri] string ids)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		string[] ids2 = ids.Split(';');
		if (ids == "")
		{
			return convertFailJson("fail");
		}
		new MessageModel();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_alarmgroupSQLRepository.CheckWeixinUserd(ids2));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetDBName()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		val.MessagesDesc = "";
		string[] array = DaoConst.ConnString.Split(';');
		string text = "";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Contains("Initial Catalog"))
			{
				string[] array3 = text2.Split('=');
				if (array3.Length == 2)
				{
					text = (val.MessagesDesc = array3[1]);
				}
			}
		}
		if (text == "")
		{
			val.IsCompleted = false;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetMainPageDisable()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("EnableMainPageTitle", DaoConst.KidValue);
		MessageModel val2 = new MessageModel();
		val2.IsCompleted = true;
		if (val != null)
		{
			val2.IsCompleted = !(val.vl == "0");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val2);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(41, 2)]
	public HttpResponseMessage ReadRegf([FromBody] DIAE_reg_fMapModel reg)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetCollectionF(reg.reg_id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(41, 2)]
	public HttpResponseMessage ReadRegIND([FromBody] DIAE_reg_fMapModel reg)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetCollectionIND(reg.reg_id));
		return convertSuccessJson(jsonFormat);
	}

	[ApiBasicAuthenticationFilter(41, 2)]
	[HttpPost]
	public HttpResponseMessage ReadREGbyID([FromBody] DIAE_reg_fMapModel reg)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetCollectionby(reg.reg_id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(49, 1)]
	public HttpResponseMessage PutCoefficient([FromBody] DIAE_eccoefficientMultiModel pObject)
	{
		try
		{
			if (pObject == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutCoefficient"));
			}
			if (pObject.DIAE_eccyearmonthlistmapMaps != null && pObject.DIAE_eccyearmonthlistmapMaps.Count() > 0)
			{
				foreach (DIAE_eccyearmonthlistmap dIAE_eccyearmonthlistmapMap in pObject.DIAE_eccyearmonthlistmapMaps)
				{
					dIAE_eccyearmonthlistmapMap.ts = DateTime.Now;
				}
			}
			MessageModel obj = ((pObject.DIAE_EccoefficientMap.eccid > 0) ? DIAE_eccoefficientSQLRepository.ModifyYear(pObject.DIAE_EccoefficientMap.eccid, pObject) : DIAE_eccoefficientSQLRepository.Create(pObject));
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(49, 1)]
	public HttpResponseMessage PutCoefficientYear([FromBody] DIAE_eccoefficientMultiModel pObject)
	{
		try
		{
			if (pObject == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "PutCoefficient"));
			}
			if (pObject.DIAE_eccyearmonthlistmapMaps != null && pObject.DIAE_eccyearmonthlistmapMaps.Count() > 0)
			{
				foreach (DIAE_eccyearmonthlistmap dIAE_eccyearmonthlistmapMap in pObject.DIAE_eccyearmonthlistmapMaps)
				{
					dIAE_eccyearmonthlistmapMap.ts = DateTime.Now;
				}
			}
			MessageModel obj = DIAE_eccoefficientSQLRepository.ModifyYear(pObject.DIAE_EccoefficientMap.eccid, pObject);
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage GetCoefficient(int id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.GetObject(id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCoefficientWithYear(int id, int year)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.getMultiObject(id, year));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCoefficients()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		DIAE_eccoefficientQbeModel val = new DIAE_eccoefficientQbeModel
		{
			OrderBy = "a.name"
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCoefficientYears([FromUri] int id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.GetYears(id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(49, 1)]
	public HttpResponseMessage DeleteCoefficient([FromUri] int id, int years)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.DeleteByYear(id, years));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage checkEccYearExisted(int id, int years)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.checkEccYearExisted(id, years));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage checkEccExisted(string name)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_eccoefficientSQLRepository.checkEccNameExisted(name));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEnergyTypeList()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		IEnumerable<DropDownModel> pValue = null;
		int pTotal = 0;
		IEnumerable<DIAE_energytypeMapModel> collectionby = DIAE_energytypeSQLRepository.GetCollectionby(new DIAE_energytypeQbeModel
		{
			OrderBy = "name"
		}, out pTotal);
		if (pTotal > 0)
		{
			pValue = collectionby.Select((Func<DIAE_energytypeMapModel, DropDownModel>)((DIAE_energytypeMapModel a) => new DropDownModel
			{
				value = a.egy_id.ToString(),
				text = a.name
			}));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(38, 1)]
	public HttpResponseMessage DeleteLoopMap([FromUri] int id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_loopmapSQLRepository.Delete(id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonCollectionByHierarchy([FromUri] int HierId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (HierId == 0)
		{
			return convertFailJson("HierId is 0");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.GetCarbons(new DIAE_carbonQbeModel
		{
			HierId = HierId,
			OrderBy = "a.Name"
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonCollectionByHierarchys([FromUri] string HierId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_carbonQbeModel val = new DIAE_carbonQbeModel();
		IEnumerable<DIAE_carbonMapModel> pValue = null;
		if (HierId == null)
		{
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		int[] source = Array.ConvertAll(HierId.Split(';'), int.Parse);
		val.Hiers = source.ToList();
		((GenericQbeModel)val).OrderBy = "a.Name";
		pValue = DIAE_carbonSQLRepository.GetCarbons(val);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonCollectionByArea([FromUri] int AreaId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.GetCarbons(new DIAE_carbonQbeModel
		{
			AreaId = AreaId,
			OrderBy = "a.Name"
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonObject(int Id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.getObject(Id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbon([FromUri] string obj)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.getMultiObject(DataHandlerCommon.ConvertToJsonObject<CarbonDeleteModel>(obj)));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(57, 1)]
	public HttpResponseMessage DeleteCarbon([FromBody] CarbonDeleteMapModel ids)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.Delete(ids.deletes));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(57, 1)]
	public HttpResponseMessage PostCarbon([FromBody] DIAE_carbonMultiModel pInstance)
	{
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PostCarbon"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.Create(pInstance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(57, 1)]
	public HttpResponseMessage PutCarbon([FromBody] DIAE_carbonMultiModel pInstance)
	{
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PutCarbon"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonSQLRepository.Modify(pInstance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonArea([FromUri] int Id)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonAreaSQLRepository.getObject(Id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(57, 1)]
	public HttpResponseMessage DeleteCarbonArea([FromUri] string ids)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonAreaSQLRepository.Delete((from a in ids.Split(';').ToList()
			select Convert.ToInt32(a)).ToList()));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(57, 1)]
	public HttpResponseMessage PostCarbonArea([FromBody] DIAE_carbonAreaMapModel pInstance)
	{
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PostCarbonArea"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonAreaSQLRepository.Create(pInstance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(57, 1)]
	public HttpResponseMessage PutCarbonArea([FromBody] DIAE_carbonAreaMapModel pInstance)
	{
		if (pInstance == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "PutCarbonArea"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonAreaSQLRepository.Modify(pInstance));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCarbonAreaCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_carbonAreaSQLRepository.GetCollectinBy(new DIAE_carbonAreaQbeModel
		{
			OrderBy = "Name"
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetAlarmList()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_almSQLRepository.GetAlarmList());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetAlarmCount()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_astSQLRepository.GetAlarmCount());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetEventList()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_slogSQLRepository.getEventList());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetTotalAE()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		IEnumerable<DIAE_almViewModel> alarmList = DIAE_almSQLRepository.GetAlarmList();
		IEnumerable<DIAE_slogMapModel> eventList = DIAE_slogSQLRepository.getEventList();
		IList<AlarmEventMapModel> list = new List<AlarmEventMapModel>();
		foreach (DIAE_almViewModel item in alarmList)
		{
			AlarmEventMapModel val = new AlarmEventMapModel();
			val.eqnm = item.eqnm;
			val.tagnm = item.tagnm;
			val.ts = item.ack;
			val.msg = item.msg;
			list.Add(val);
		}
		foreach (DIAE_slogMapModel item2 in eventList)
		{
			AlarmEventMapModel val2 = new AlarmEventMapModel();
			val2.eqnm = "";
			val2.tagnm = "";
			val2.ts = item2.ts;
			val2.msg = item2.msg;
			list.Add(val2);
		}
		IEnumerable<AlarmEventMapModel> pValue = null;
		if (list != null)
		{
			pValue = list.OrderByDescending((AlarmEventMapModel a) => a.ts);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(2, 2)]
	public HttpResponseMessage GetHtmlComponentListbyPage([FromUri] int pgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		int pTotal;
		IEnumerable<DIAE_udMapModel> collectionby = DIAE_udSQLRepository.GetCollectionby(new DIAE_udQbeModel
		{
			OrderBy = "udnm",
			pgid = pgid,
			tp = "tmp_Html_"
		}, out pTotal);
		IEnumerable<DropDownModel> pValue = null;
		if (collectionby != null)
		{
			pValue = collectionby.Select((Func<DIAE_udMapModel, DropDownModel>)((DIAE_udMapModel a) => new DropDownModel
			{
				text = a.udnm,
				value = a.hid
			}));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage connectToOPCUA([FromUri] string auth)
	{
		OPCUAAuthModel val = DataHandlerCommon.ConvertToJsonObject<OPCUAAuthModel>(auth);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(new OPCUAClient(val).Discovery(val.url, val.BrowseTimeout));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage BrowseOPCUAChild([FromUri] int eid, string register, string title)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Invalid comparison between Unknown and I4
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Invalid comparison between Unknown and I4
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		if (eid == 0)
		{
			throw new Exception(string.Format(errMsgTemplate, "BrowseOPCUA"));
		}
		DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(eid);
		if (equipmentObject == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "BrowseOPCUA"));
		}
		OPCUAAuthModel val = new OPCUAAuthModel();
		OPCUASecurityInfoMapModel val2 = DataHandlerCommon.ConvertToJsonObject<OPCUASecurityInfoMapModel>(equipmentObject.reserve1);
		if (val2 == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "BrowseOPCUA"));
		}
		IEnumerable<DIAE_devicetagMapModel> deviceTagCollection = DIAE_tagSQLRepository.GetDeviceTagCollection(new DIAE_TAGQbeModel
		{
			Tag_Eqid = eid
		});
		OPCUAEndpointMapModel val3 = Common.convertToEndpoint(val2.Server);
		val.url = equipmentObject.tpt.Split(';')[0];
		val.IP = val2.IP;
		val.AppName = val3.AppName;
		val.Port = val2.Port;
		val.IdType = equipmentObject.tpt.Split(';')[1];
		val.SecU = val3.secU;
		val.SecM = val3.secM;
		val.User = val2.User;
		val.eid = eid;
		val.server = val2.Server;
		val.Password = val2.Pwd;
		val.Cert = val2.Cert;
		val.CertPassword = val2.CertPwd;
		OPCUAClient oPCUAClient = new OPCUAClient(val);
		TreeFolder val4 = new TreeFolder();
		List<TreeFolder> list = new List<TreeFolder>();
		string text = register;
		if (register == "DIAEnergie")
		{
			text = "";
		}
		DataHandlerCommon.ConvertToJsonObject<NodeId>(text);
		List<OPCUAClient.NodeInformation> list2 = oPCUAClient.BrowseOPCUANode1(val, text);
		List<NodeId> list3 = new List<NodeId>();
		if (list2.Count > 0)
		{
			list3 = list2.Select((OPCUAClient.NodeInformation a) => a.NodeId).ToList();
			DataValueCollection val5 = oPCUAClient.ReadAllValue(list3);
			string text2 = string.Empty;
			bool flag = false;
			int num = 0;
			foreach (OPCUAClient.NodeInformation obj in list2)
			{
				if (obj.referenceD != null && ((int)obj.referenceD.NodeClass == 2 || (int)obj.referenceD.NodeClass == 1))
				{
					if (oPCUAClient.NodeDataType.TryGetValue(((object)obj.NodeId).ToString(), out var value))
					{
						text2 = GetDataType(((object)obj.NodeId).ToString(), value);
					}
					bool flag2 = text2 == "STRING";
					if (deviceTagCollection != null)
					{
						IEnumerable<DIAE_devicetagMapModel> enumerable = deviceTagCollection.Where((DIAE_devicetagMapModel a) => a.reg == DataHandlerCommon.ConvertToJsonString(obj.NodeId));
						if (enumerable != null && enumerable.Count() > 0)
						{
							flag2 = true;
						}
					}
					val4 = new TreeFolder();
					val4.IdType = ((object)obj.NodeId.IdType/*cast due to .constrained prefix*/).ToString();
					val4.key = obj.NodeId.Identifier.ToString();
					val4.NamespaceIndex = obj.NodeId.NamespaceIndex;
					val4.title = obj.DisplayName.ToString();
					val4.isLazy = !obj.isLeaf;
					val4.isFolder = true;
					flag = StatusCode.IsGood(((List<DataValue>)(object)val5)[num].StatusCode);
					if (obj.children.Count() > 0)
					{
						val4.hideCheckbox = false;
					}
					else
					{
						val4.hideCheckbox = (flag2 ? flag2 : (!flag));
					}
					val4.register = ((object)obj.NodeId).ToString();
					val4.isGoodStatus = flag;
					val4.dataType = text2;
					val4.isLeaf = obj.isLeaf;
					val4.register = DataHandlerCommon.ConvertToJsonString(obj.NodeId);
					list.Add(val4);
				}
				num++;
			}
		}
		string strError = "";
		oPCUAClient.unInitial(out strError);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(list);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetHierarchyMulti([FromUri] short hierId)
	{
		if (hierId == 0)
		{
			throw new Exception(string.Format(errMsgTemplate, "GetHierarchy"));
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(_DIAE_hierarchyService.GetHierarchyMultiObject(hierId));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage BrowseOPCUA([FromUri] int eid, string key)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		if (eid == 0)
		{
			throw new Exception(string.Format(errMsgTemplate, "BrowseOPCUA"));
		}
		DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(eid);
		if (equipmentObject == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "BrowseOPCUA"));
		}
		OPCUAAuthModel val = new OPCUAAuthModel();
		OPCUASecurityInfoMapModel val2 = DataHandlerCommon.ConvertToJsonObject<OPCUASecurityInfoMapModel>(equipmentObject.reserve1);
		if (val2 == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "BrowseOPCUA"));
		}
		OPCUAEndpointMapModel val3 = Common.convertToEndpoint(val2.Server);
		val.url = equipmentObject.tpt.Split(';')[0];
		val.IP = val2.IP;
		val.AppName = val3.AppName;
		val.Port = val2.Port;
		val.IdType = equipmentObject.tpt.Split(';')[1];
		val.SecU = val3.secU;
		val.SecM = val3.secM;
		val.User = val2.User;
		val.Password = val2.Pwd;
		val.Cert = val2.Cert;
		val.CertPassword = val2.CertPwd;
		val.eid = eid;
		val.server = val2.Server;
		OPCUAClient oPCUAClient = new OPCUAClient(val);
		List<OPCUAClient.NodeInformation> list = oPCUAClient.BrowseOPCUANode(val, "");
		new TreeFolder
		{
			key = "",
			title = val.AppName,
			isLazy = false,
			parent = ""
		};
		TreeFolder val4 = new TreeFolder();
		new TreeFolder();
		List<TreeFolder> list2 = new List<TreeFolder>();
		new List<TreeFolder>();
		List<NodeId> list3 = new List<NodeId>();
		if (list.Count > 0)
		{
			list3 = list.Select((OPCUAClient.NodeInformation a) => a.NodeId).ToList();
			oPCUAClient.ReadAllValue(list3);
			val4 = new TreeFolder();
			val4.IdType = "String";
			val4.key = "0";
			val4.title = "Root";
			val4.isLazy = true;
			val4.isFolder = true;
			val4.hideCheckbox = true;
			val4.isGoodStatus = true;
			val4.isLeaf = false;
			val4.register = "DIAEnergie";
			list2.Add(val4);
		}
		string strError = "";
		oPCUAClient.unInitial(out strError);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(list2);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetUser()
	{
		string jsonFormat = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(11, 1)]
	public HttpResponseMessage SaveOPCUA([FromBody] OPCUANodeMapModel node)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		if (node == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "SaveOPCUA-node"));
		}
		string[] array = DataHandlerCommon.ConvertToJsonObject<string[]>(node.NodeId);
		DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(node.eid);
		if (equipmentObject == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "SaveOPCUA-eqObj"));
		}
		OPCUAAuthModel val = new OPCUAAuthModel();
		OPCUASecurityInfoMapModel val2 = DataHandlerCommon.ConvertToJsonObject<OPCUASecurityInfoMapModel>(equipmentObject.reserve1);
		if (val2 == null)
		{
			throw new Exception(string.Format(errMsgTemplate, "SaveOPCUA"));
		}
		OPCUAEndpointMapModel val3 = new OPCUAEndpointMapModel();
		val3 = Common.convertToEndpoint(HttpUtility.UrlDecode(val2.Server));
		val.url = equipmentObject.tpt.Split(';')[0];
		val.IP = val2.IP;
		val.AppName = val3.AppName;
		val.Port = val2.Port;
		val.IdType = equipmentObject.tpt.Split(';')[1];
		val.SecU = val3.secU;
		val.SecM = val3.secM;
		val.User = val2.User;
		val.Password = val2.Pwd;
		val.Cert = val2.Cert;
		val.CertPassword = val2.CertPwd;
		string[] array2 = DataHandlerCommon.ConvertToJsonObject<string[]>(node.displayName);
		string[] array3 = DataHandlerCommon.ConvertToJsonObject<string[]>(node.dataType);
		int num = 0;
		IList<DIAE_tag_MultiModel> list = new List<DIAE_tag_MultiModel>();
		string[] array4 = array;
		foreach (string text in array4)
		{
			DIAE_tag_MultiModel val4 = new DIAE_tag_MultiModel();
			DIAE_shifttagMapModel val5 = new DIAE_shifttagMapModel();
			DataHandlerCommon.ConvertToJsonObject<NodeId>(text);
			if (array3[num] != "" && array3[num] != "STRING")
			{
				val5.tagnm = array2[num];
				val5.tp = array3[num];
				val5.sc = 3;
				val5.search = "1";
				val5.re = "1";
				val5.ae = "0";
				val5.rw = 0;
				val5.su = "0";
				val5.tbid = 0;
				val5.reg = text;
				val5.eid = equipmentObject.eid;
				val5.del = "0";
				val5.cm = array2[num];
				val5.AFDD = 0;
				val5.rd = 0;
				val5.it = "0";
				val5.un = "none";
				val5.sts = 1;
				val5.iuid = "0";
				val5.hier_id = 0;
				val5.recalculate = 1;
				val5.scale = 1.0;
				val5.offset = 0.0;
				val5.kid = DaoConst.KidValue;
				val4.DIAE_shifttagMap = val5;
				list.Add(val4);
			}
			num++;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.BatchCreateTags(list));
		return convertSuccessJson(jsonFormat);
	}

	private string GetDataType(string nodeId, Type t)
	{
		try
		{
			switch (t.ToString())
			{
			case "System.Single":
				return "Float";
			case "System.Boolean":
			case "System.DateTime":
			case "System.String":
				return "STRING";
			case "System.Double":
			case "System.Float":
			case "System.UInt16":
			case "System.UInt64":
			case "System.Int16":
			case "System.SByte":
			case "System.Int64":
			case "System.UInt32":
			case "System.Byte":
			case "System.Int32":
				return t.ToString().Split('.')[1].ToUpper();
			}
		}
		catch (Exception)
		{
		}
		return "STRING";
	}
}
