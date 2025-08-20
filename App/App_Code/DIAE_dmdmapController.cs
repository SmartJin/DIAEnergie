using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_dmdmapController : DiaApiBase
{
	private string errMsgTemplate = "[DiaDIAE_dmdmap - {0}] Invalid Json String";

	[HttpGet]
	public HttpResponseMessage GET_DMD_CTRL_STRATEGY([FromUri] short hier_id, short load_type, int demand_tag)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		if (hier_id == 0)
		{
			return convertFailJson("fail");
		}
		DIAE_dmdmapQbeModel qbeObj = new DIAE_dmdmapQbeModel
		{
			kid = DaoConst.KidValue,
			hier_id = hier_id,
			load_type = load_type,
			demand_tag = demand_tag,
			OrderBy = "A.seq",
			del = "0"
		};
		string empty = string.Empty;
		try
		{
			empty = DataHandlerCommon.ConvertToJsonString(((IEnumerable<DIAE_demand_mapping>)new DIAE_dmdmapSQLRepository().GetCollectionBy((GenericQbeModel)(object)qbeObj)).ToList());
		}
		catch (Exception ex)
		{
			empty = ex.Message.ToString();
			return convertFailJson(empty);
		}
		return convertSuccessJson(empty);
	}

	[HttpGet]
	public HttpResponseMessage GET_DMD_SCALE_SETTING([FromUri] short hier_id, short ds_type, string order_by)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		if (hier_id == 0)
		{
			return convertFailJson("fail");
		}
		string[] array = DaoConst.specialCharactors.Split(',');
		bool flag = false;
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (order_by.Contains(value))
			{
				flag = true;
			}
		}
		if (flag)
		{
			throw new Exception(DaoConst.invalidParameter);
		}
		DIAE_dmdsetQbeModel qbeObj = new DIAE_dmdsetQbeModel
		{
			kid = currentKid,
			hier_id = hier_id,
			ds_type = ds_type,
			OrderBy = "ds_value " + order_by
		};
		string empty = string.Empty;
		try
		{
			empty = DataHandlerCommon.ConvertToJsonString(new DIAE_dmdsetSQLRepository().GetCollectionBy((GenericQbeModel)(object)qbeObj).ToList());
		}
		catch (Exception ex)
		{
			empty = ex.Message.ToString();
			return convertFailJson(empty);
		}
		return convertSuccessJson(empty);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(51, 1)]
	public HttpResponseMessage UPDATE_DMD_CTRL_STRATEGY([FromBody] DIAE_dmdmapMultiModel model)
	{
		string empty = string.Empty;
		if (model == null)
		{
			return convertFailJson("fail");
		}
		if (model.DIAE_demand_mappingMaps == null)
		{
			return convertFailJson("fail");
		}
		try
		{
			DIAE_dmdmapSQLRepository.UpdateCtrlStrategy(model.DIAE_demand_mappingMaps);
		}
		catch (Exception ex)
		{
			return convertFailJson("fail" + ex.Message.ToString());
		}
		return convertSuccessJson(empty);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(51, 1)]
	public HttpResponseMessage SAVE_DMD_SCALE_SETTING([FromBody] DIAE_demand_settingMultiModel model)
	{
		string empty = string.Empty;
		if (model == null)
		{
			return convertFailJson("fail");
		}
		if (model.DIAE_demand_settingMaps == null)
		{
			return convertFailJson("fail");
		}
		try
		{
			DIAE_dmdsetSQLRepository.SaveDemandSetting(model.DIAE_demand_settingMaps);
		}
		catch (Exception ex)
		{
			return convertFailJson("fail" + ex.Message.ToString());
		}
		return convertSuccessJson(empty);
	}
}
