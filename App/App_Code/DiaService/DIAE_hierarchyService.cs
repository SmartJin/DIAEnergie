using System.Collections.Generic;
using System.Linq;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;

namespace DiaService;

public class DIAE_hierarchyService
{
	public MessageModel Create(DIAE_hierarchyMultiModel instance)
	{
		return DIAE_hierarchySQLRepository.Create(instance);
	}

	public MessageModel Modify(DIAE_hierarchyMultiModel instance)
	{
		return DIAE_hierarchySQLRepository.Modify(instance);
	}

	public MessageModel Delete(short hierId)
	{
		return DIAE_hierarchySQLRepository.Delete(hierId, DaoConst.KidValue);
	}

	public DIAE_hierarchyMapModel GetHierarchyObject(short pHier)
	{
		return DIAE_hierarchySQLRepository.GetObject(pHier, DaoConst.KidValue);
	}

	public DIAE_hierarchyMultiModel GetHierarchyMultiObject(short pHier)
	{
		return DIAE_hierarchySQLRepository.GetMultiObject(pHier, DaoConst.KidValue);
	}

	public IEnumerable<DIAE_hierarchyMapModel> GetHierarchyChildrenList(short pHier)
	{
		DIAE_hierarchyMapModel hierarchyObject = GetHierarchyObject(pHier);
		if (hierarchyObject == null)
		{
			return null;
		}
		return DIAE_hierarchySQLRepository.getChildrenList(hierarchyObject).AsEnumerable();
	}
}
