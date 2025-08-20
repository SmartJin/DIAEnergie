using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_carbonAreaController : DiaApiBase
{
	[HttpGet]
	[ApiBasicAuthenticationFilter(57, 2)]
	public HttpResponseMessage GetDIAE_carbonAreaListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_carbonAreaQbeModel obj = DataHandlerCommon.ConvertToJsonObject<DIAE_carbonAreaQbeModel>(details);
		new List<DIAE_carbonAreaMapModel>();
		if (obj == null)
		{
			throw new Exception("invalid parameter");
		}
		IEnumerable<DIAE_carbonAreaMapModel> collectinBy = DIAE_carbonAreaSQLRepository.GetCollectinBy(obj);
		IEnumerable<DIAE_carbonAreaMapModel> source = collectinBy.Select((DIAE_carbonAreaMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_carbonArea_Res<DIAE_carbonAreaMapModel> dIAE_carbonArea_Res = new DIAE_carbonArea_Res<DIAE_carbonAreaMapModel>();
		dIAE_carbonArea_Res.current = current;
		dIAE_carbonArea_Res.rowCount = rowCount;
		dIAE_carbonArea_Res.total = collectinBy.Count();
		dIAE_carbonArea_Res.rows = new List<DIAE_carbonAreaMapModel>();
		dIAE_carbonArea_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_carbonArea_Res);
		return convertSuccessJson(jsonFormat);
	}
}
