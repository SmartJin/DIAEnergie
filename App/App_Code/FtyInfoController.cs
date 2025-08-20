using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class FtyInfoController : DiaApiBase
{
	private string errMsgTemplate = "[Scripting - {0}] Invalid Json String";

	[HttpGet]
	[ApiBasicAuthenticationFilter(34, 2)]
	public HttpResponseMessage GetBisByBiiAndHier([FromUri] int bii_id, int hier_id, string bi_type, int year, int month)
	{
		if (bii_id != 0 && hier_id != 0 && !string.IsNullOrEmpty(bi_type) && year != 0 && month != 0)
		{
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_biSQLRepository.GetCollectionsBy(Convert.ToInt32(bii_id), Convert.ToInt16(hier_id), Convert.ToInt32(bi_type), Convert.ToInt32(year), Convert.ToInt32(month)));
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("paras not found");
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(34, 2)]
	public HttpResponseMessage GetBiisByHierId([FromUri] short hier_id)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (hier_id == 0)
		{
			return convertFailJson("paras not found");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_biimapSQLRepository.GetCollectionsBy(new DIAE_biimapQbeModel
		{
			hier_id = hier_id,
			kid = currentKid
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(34, 1)]
	public HttpResponseMessage PostDIAE_bi([FromBody] DIAE_biMultiModel obj)
	{
		if (obj == null)
		{
			return convertFailJson("paras not found");
		}
		if (obj.DIAE_biMaps == null)
		{
			return convertFailJson("paras not found");
		}
		DIAE_biSQLRepository.Merge(obj.DIAE_biMaps);
		return convertSuccessJson("");
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(34, 1)]
	public HttpResponseMessage PostDIAE_biimap([FromBody] DIAE_biimapMultiModel obj)
	{
		if (obj == null)
		{
			return convertFailJson("paras not found");
		}
		if (obj.DIAE_biimapMaps == null)
		{
			return convertFailJson("paras not found");
		}
		if (obj.DIAE_biimapMaps.Count() > 0)
		{
			DIAE_biimapSQLRepository.Replace(obj.hier_id, obj.DIAE_biimapMaps);
		}
		return convertSuccessJson("");
	}
}
