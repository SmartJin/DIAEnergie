using System.Collections.Generic;
using System.Linq;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class HierarchyService
{
	public List<string> GetHierarchyStructList(int hierarchyId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int pTotal;
		List<DIAE_hierarchyMapModel> source = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
		{
			OrderBy = "hier_id"
		}, out pTotal).ToList();
		Dictionary<int, DIAE_hierarchyMapModel> allHierarchyNode = new Dictionary<int, DIAE_hierarchyMapModel>();
		foreach (DIAE_hierarchyMapModel item in source.Where((DIAE_hierarchyMapModel node) => !allHierarchyNode.ContainsKey(node.hier_id)))
		{
			allHierarchyNode.Add(item.hier_id, item);
		}
		if (!allHierarchyNode.TryGetValue(hierarchyId, out var value))
		{
			return null;
		}
		DIAE_hierarchyMapModel value2 = value;
		List<string> list = new List<string>();
		while (value2.parent >= 0)
		{
			list.Add(value2.name);
			if (!allHierarchyNode.TryGetValue(value2.parent, out value2))
			{
				break;
			}
		}
		list.Reverse();
		return list;
	}
}
