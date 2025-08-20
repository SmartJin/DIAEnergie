using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class UIAFDDController : DiaApiBase
{
	[HttpGet]
	public HttpResponseMessage GetAFDDListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		UIAFDDModel pQbes = DataHandlerCommon.ConvertToJsonObject<UIAFDDModel>(details);
		IEnumerable<DIAE_rltMapModel> enumerable = null;
		new List<UIAFDDModel>();
		IEnumerable<AFDDDataModel> enumerable2 = null;
		DIAE_shifttagQbeModel vQbe = new DIAE_shifttagQbeModel();
		if (pQbes != null)
		{
			IEnumerable<UIAFDDDetailModel> enumerable3 = DataHandlerCommon.ConvertToJsonObject<IEnumerable<UIAFDDDetailModel>>(pQbes.details);
			if (enumerable3 != null && enumerable3.Count() > 0)
			{
				vQbe = new DIAE_shifttagQbeModel();
				vQbe.tids = enumerable3.Select((UIAFDDDetailModel a) => a.tid).ToArray();
				enumerable = DIAE_rltSQLRepository.GetByTids(string.Join(",", vQbe.tids), "rlt");
				if (enumerable != null)
				{
					vQbe.tids = (from a in enumerable
						where ((DIAE_rlt)a).result == Convert.ToDouble(pQbes.aVal)
						select ((DIAE_rlt)a).tid).ToArray();
					if (vQbe.tids.Count() > 0)
					{
						enumerable2 = from a in DIAE_tagSQLRepository.GetTags(vQbe)
							join b in enumerable3 on a.tid equals b.tid
							where vQbe.tids.Contains(a.tid)
							orderby b.id
							select new AFDDDataModel
							{
								id = b.id,
								classification = a.AFDDClassfication,
								abnormal = a.AFDDAbnormal,
								suggestion = a.AFDDSuggestion
							};
					}
				}
			}
		}
		IEnumerable<AFDDDataModel> source = new List<AFDDDataModel>().AsEnumerable();
		if (enumerable2 != null)
		{
			source = enumerable2.Select((AFDDDataModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		}
		UIAFDD_Res<AFDDDataModel> uIAFDD_Res = new UIAFDD_Res<AFDDDataModel>();
		uIAFDD_Res.current = current;
		uIAFDD_Res.rowCount = rowCount;
		uIAFDD_Res.total = enumerable2?.Count() ?? 0;
		uIAFDD_Res.rows = new List<AFDDDataModel>();
		uIAFDD_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(uIAFDD_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage GetAFDDAllList([FromBody] UIAFDDModel pQbes)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		DIAE_shifttagQbeModel vQbe = new DIAE_shifttagQbeModel();
		IEnumerable<DIAE_rltMapModel> enumerable = null;
		new List<UIAFDDModel>();
		IEnumerable<AFDDDataValueModel> enumerable2 = null;
		if (pQbes != null)
		{
			IEnumerable<UIAFDDDetailModel> enumerable3 = DataHandlerCommon.ConvertToJsonObject<IEnumerable<UIAFDDDetailModel>>(pQbes.details);
			if (enumerable3 != null && enumerable3.Count() > 0)
			{
				vQbe = new DIAE_shifttagQbeModel();
				vQbe.tids = enumerable3.Select((UIAFDDDetailModel a) => a.tid).ToArray();
				enumerable = DIAE_rltSQLRepository.GetByTids(string.Join(",", vQbe.tids), "rlt");
				if (enumerable != null)
				{
					vQbe.tids = (from a in enumerable
						where ((DIAE_rlt)a).result == Convert.ToDouble(pQbes.aVal)
						select ((DIAE_rlt)a).tid).ToArray();
					if (vQbe.tids.Count() > 0)
					{
						enumerable2 = from a in DIAE_tagSQLRepository.GetTags(vQbe)
							join b in enumerable3 on a.tid equals b.tid
							where vQbe.tids.Contains(a.tid)
							orderby b.id
							select new AFDDDataValueModel
							{
								id = b.id
							};
					}
				}
			}
		}
		UIAFDD_Val<AFDDDataValueModel> uIAFDD_Val = new UIAFDD_Val<AFDDDataValueModel>
		{
			total = (enumerable2?.Count() ?? 0),
			rows = new List<AFDDDataValueModel>()
		};
		if (enumerable2 != null)
		{
			uIAFDD_Val.rows = enumerable2.ToList();
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(uIAFDD_Val);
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
