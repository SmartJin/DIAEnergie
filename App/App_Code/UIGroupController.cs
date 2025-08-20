using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain.MapModels;

public class UIGroupController : DiaApiBase
{
	private string errMsgTemplate = "[DiaSettings - {0}] Invalid Json String";

	[HttpGet]
	public HttpResponseMessage GetGroupListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DataHandlerCommon.ConvertToJsonObject<DIAE_udgroupdetailMapModel>(details);
		IEnumerable<DIAE_udgroupMapModel> all = DIAE_udgroupSQLRepository.GetAll();
		IEnumerable<DIAE_udgroupMapModel> source = all.Select((DIAE_udgroupMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(new UIGrpGrid_Res<DIAE_udgroupMapModel>
		{
			current = current,
			rowCount = rowCount,
			total = all.Count(),
			rows = new List<DIAE_udgroupMapModel>(),
			rows = source.ToList()
		});
		return convertSuccessJson(jsonFormat);
	}

	public string Get(int id)
	{
		return "value";
	}

	public void Post([FromBody] string value)
	{
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	public void Delete(int id)
	{
	}
}
