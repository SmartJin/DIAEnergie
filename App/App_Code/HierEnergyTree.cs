using System;
using System.Collections.Generic;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class HierEnergyTree
{
	public int NodeId { get; set; }

	public int ParentId { get; set; }

	public string NodeName { get; set; }

	public bool IsHaveChild()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		bool result = false;
		int pTotal = 0;
		DIAE_energytypeSQLRepository.GetCollectionby(new DIAE_energytypeQbeModel
		{
			parent = Convert.ToInt16(NodeId),
			OrderBy = "name"
		}, out pTotal);
		if (pTotal > 0)
		{
			result = true;
		}
		return result;
	}

	public IList<HierEnergyTree> GetChild()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		IList<HierEnergyTree> list = new List<HierEnergyTree>();
		int pTotal = 0;
		foreach (DIAE_energytypeMapModel item in DIAE_energytypeSQLRepository.GetCollectionby(new DIAE_energytypeQbeModel
		{
			parent = Convert.ToInt16(NodeId),
			OrderBy = "name"
		}, out pTotal))
		{
			HierEnergyTree hierEnergyTree = new HierEnergyTree();
			hierEnergyTree.NodeId = item.egy_id;
			hierEnergyTree.NodeName = item.name;
			hierEnergyTree.ParentId = item.parent;
			list.Add(hierEnergyTree);
		}
		return list;
	}

	public bool IsHaveChild_H()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bool result = false;
		int pTotal = 0;
		DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
		{
			parent = Convert.ToInt16(NodeId)
		}, out pTotal);
		if (pTotal > 0)
		{
			result = true;
		}
		return result;
	}

	public IList<HierEnergyTree> GetChild_H()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		IList<HierEnergyTree> list = new List<HierEnergyTree>();
		int pTotal = 0;
		foreach (DIAE_hierarchyMapModel item in DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
		{
			parent = Convert.ToInt16(NodeId)
		}, out pTotal))
		{
			HierEnergyTree hierEnergyTree = new HierEnergyTree();
			hierEnergyTree.NodeId = item.hier_id;
			hierEnergyTree.NodeName = item.name;
			hierEnergyTree.ParentId = item.parent;
			list.Add(hierEnergyTree);
		}
		return list;
	}
}
