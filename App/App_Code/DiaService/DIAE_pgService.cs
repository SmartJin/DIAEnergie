using System.Collections.Generic;
using System.Linq;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class DIAE_pgService
{
	public IEnumerable<DIAE_pgMapModel> getPageListbyUser(string user, string type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_pgQbeModel val = new DIAE_pgQbeModel();
		((GenericQbeModel)val).OrderBy = "pgnm";
		val.tp = type;
		IList<short> list = new List<short>();
		list = DIAE_privgrpSQLRepository.GetHierList(user, DaoConst.KidValue);
		IEnumerable<DIAE_pgMapModel> result = new List<DIAE_pgMapModel>();
		if (list.Count() > 0)
		{
			val.hier_id = list;
			int pTotal = 0;
			result = DIAE_pgSQLRepository.GetCollectionby(val, out pTotal);
		}
		return result;
	}

	public IEnumerable<DIAE_pgMapModel> getPageListbyHier(short pHier)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		DIAE_pgQbeModel val = new DIAE_pgQbeModel
		{
			OrderBy = "pgnm",
			hier_id = new List<short> { pHier }
		};
		int pTotal = 0;
		return DIAE_pgSQLRepository.GetCollectionby(val, out pTotal);
	}

	public IEnumerable<DIAE_pg> getPageInfobyPageIds(List<int> pgids)
	{
		if (pgids.Count == 0)
		{
			return null;
		}
		return DIAE_pgSQLRepository.GetCollection(pgids);
	}
}
