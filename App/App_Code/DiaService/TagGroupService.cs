using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ViewModels.WebApi;

namespace DiaService;

public class TagGroupService
{
	private static string KidValue = DaoConst.KidValue;

	public TagGroupViewModel GetTagGroupDetail(int tagGroupId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		DIAE_tag_group byId = DIAE_tag_groupSQLRepository.GetById(tagGroupId);
		TagGroupViewModel val = new TagGroupViewModel
		{
			tgid = tagGroupId,
			name = byId.name
		};
		foreach (DIAE_tag_group_map item in byId.DIAE_tag_group_map)
		{
			TagGroupMapViewModel mapModel = new TagGroupMapViewModel
			{
				tag = DIAE_tagSQLRepository.GetObject(item.tid, KidValue)
			};
			mapModel.id = DIAE_tag_group_mapSQLRepository.GetByGroupId(tagGroupId).First((DIAE_tag_group_map x) => x.tid == mapModel.tag.Tag_id).id;
			short num = mapModel.tag.Tag_HierId;
			if (mapModel.tag.Tag_Eqid > 0)
			{
				mapModel.device = DIAE_eqSQLRepository.GetObject(mapModel.tag.Tag_Eqid);
				num = DIAE_pgSQLRepository.GetObject(mapModel.device.Eq_Pgid, KidValue).hier;
				mapModel.tag.Tag_HierId = num;
			}
			if (num > 0)
			{
				mapModel.tag.Hierarchy_Path = string.Join("\\", new HierarchyService().GetHierarchyStructList(num));
			}
			val.tags.Add(mapModel);
		}
		return val;
	}

	public IEnumerable<DIAE_tag_group> GetAllTagGroups()
	{
		return DIAE_tag_groupSQLRepository.GetAll();
	}

	public void CreateTagGroup(DIAE_tag_group tagGroup)
	{
		List<int> tidList = (from x in tagGroup.DIAE_tag_group_map.ToList()
			select x.tid).ToList();
		DIAE_tag_groupSQLRepository.Create(tagGroup.name, tidList);
	}

	public void DeleteTagGroupByName(string name)
	{
		DIAE_tag_groupSQLRepository.Delete(name);
	}

	public void UpdateTagGroup(int groupId, DIAE_tag_group tagGroup)
	{
		List<int> list = (from x in DIAE_tag_group_mapSQLRepository.GetByGroupId(groupId).ToList()
			select x.tid).ToList();
		List<int> list2 = (from x in tagGroup.DIAE_tag_group_map.ToList()
			select x.tid).ToList();
		IEnumerable<int> source = list2.Except(list);
		IEnumerable<int> enumerable = list.Except(list2);
		using TransactionScope transactionScope = new TransactionScope();
		foreach (int item in enumerable)
		{
			DIAE_tag_group_mapSQLRepository.Delete(groupId, item);
		}
		DIAE_tag_group_mapSQLRepository.Create(groupId, source.ToList());
		transactionScope.Complete();
	}
}
