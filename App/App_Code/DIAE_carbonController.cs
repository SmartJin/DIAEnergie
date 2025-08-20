using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain.ViewModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_carbonController : DiaApiBase
{
	[HttpGet]
	[ApiBasicAuthenticationFilter(57, 2)]
	public HttpResponseMessage GetDIAE_carbonListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_carbonQbeModel obj = DataHandlerCommon.ConvertToJsonObject<DIAE_carbonQbeModel>(details);
		new List<DIAE_carbonViewModel>();
		if (obj == null)
		{
			throw new Exception("invalid parameter");
		}
		IEnumerable<DIAE_carbonViewModel> collectinBy = DIAE_carbonSQLRepository.GetCollectinBy(obj);
		IEnumerable<DIAE_carbonViewModel> source = collectinBy.Select((DIAE_carbonViewModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_carbon_Res<DIAE_carbonViewModel> dIAE_carbon_Res = new DIAE_carbon_Res<DIAE_carbonViewModel>();
		dIAE_carbon_Res.current = current;
		dIAE_carbon_Res.rowCount = rowCount;
		dIAE_carbon_Res.total = collectinBy.Count();
		dIAE_carbon_Res.rows = new List<DIAE_carbonViewModel>();
		dIAE_carbon_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_carbon_Res);
		return convertSuccessJson(jsonFormat);
	}

	public string Get(int id)
	{
		return "value";
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	public void Delete(int id)
	{
	}
}
