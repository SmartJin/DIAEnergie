using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Lib.Domain.ViewModels.WebApi;
using Newtonsoft.Json.Linq;

namespace DiaService;

public class SrcSwitchButtonService
{
	private const string NameFieldName = "name";

	private const string UsbgTableName = "DIAE_ud_src_btn_group";

	private static readonly string KidValue = DaoConst.KidValue;

	public SrcSwitchButtonViewModel GetDetail(string hid)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		DIAE_ud_src_btn_group_map val = DIAE_ud_src_btn_group_map_SQLRepository.GetByHid(hid).FirstOrDefault();
		if (val == null)
		{
			return null;
		}
		DIAE_ud_src_btn_group byId = DIAE_ud_src_btn_groupSQLRepository.GetById(val.bgid);
		SrcSwitchButtonViewModel val2 = new SrcSwitchButtonViewModel
		{
			btnGroupId = val.bgid,
			btnGroupName = byId.name,
			componentId = hid,
			tagGroupId = val.tgid,
			tagGroupName = DIAE_tag_groupSQLRepository.GetById(val.tgid).name,
			isActive = (byId.active_tgid == val.tgid)
		};
		foreach (DIAE_TAGMapModel item in from mapItem in DIAE_tag_group_mapSQLRepository.GetByGroupId(val.tgid)
			select DIAE_tagSQLRepository.GetObject(mapItem.tid, KidValue))
		{
			val2.bindingTags.Add(item);
		}
		return val2;
	}

	public IEnumerable<DIAE_udMapModel> GetUiComponentsCtrlBySrcButton(string buttonHid)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		DIAE_ud_src_btn_group_map val = DIAE_ud_src_btn_group_map_SQLRepository.GetByHid(buttonHid).FirstOrDefault();
		if (val == null)
		{
			return null;
		}
		int bgid = val.bgid;
		int pTotal;
		return DIAE_udSQLRepository.GetCollectionby(new DIAE_udQbeModel
		{
			udtp = "SrcSwitchButton",
			tid = bgid.ToString()
		}, out pTotal);
	}

	private static void _requiredParamsCheck(SrcSwitchButtonViewModel srcBtn)
	{
		if (srcBtn.btnGroupId == 0 || srcBtn.tagGroupId == 0)
		{
			throw new ArgumentNullException("srcBtn");
		}
	}

	public void CreateSrcSwitchButton(SrcSwitchButtonViewModel srcBtn)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		_requiredParamsCheck(srcBtn);
		IEnumerable<DIAE_ud_src_btn_group_map> byBgid = DIAE_ud_src_btn_group_map_SQLRepository.GetByBgid(srcBtn.btnGroupId);
		if (byBgid == null || !byBgid.Any())
		{
			srcBtn.isActive = true;
		}
		using TransactionScope transactionScope = new TransactionScope();
		DIAE_ud_src_btn_group_map_SQLRepository.Create(new DIAE_ud_src_btn_group_map
		{
			bgid = srcBtn.btnGroupId,
			tgid = srcBtn.tagGroupId,
			btn_hid = srcBtn.componentId
		});
		if (srcBtn.isActive)
		{
			DIAE_ud_src_btn_groupSQLRepository.Update(new DIAE_ud_src_btn_group
			{
				bgid = srcBtn.btnGroupId,
				active_tgid = srcBtn.tagGroupId,
				name = DIAE_ud_src_btn_groupSQLRepository.GetById(srcBtn.btnGroupId).name
			});
		}
		transactionScope.Complete();
	}

	public void UpdateSrcSwitchButton(SrcSwitchButtonViewModel srcBtn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		_requiredParamsCheck(srcBtn);
		using TransactionScope transactionScope = new TransactionScope();
		DIAE_ud_src_btn_group_map mapObj = new DIAE_ud_src_btn_group_map
		{
			bgid = srcBtn.btnGroupId,
			tgid = srcBtn.tagGroupId,
			btn_hid = srcBtn.componentId
		};
		string name = (string.IsNullOrEmpty(srcBtn.btnGroupName) ? DIAE_ud_src_btn_groupSQLRepository.GetById(srcBtn.btnGroupId).name : srcBtn.btnGroupName);
		DIAE_ud_src_btn_group val = new DIAE_ud_src_btn_group
		{
			bgid = srcBtn.btnGroupId,
			active_tgid = srcBtn.tagGroupId,
			name = name
		};
		DIAE_ud_src_btn_group_map_SQLRepository.Update(mapObj);
		DIAE_ud_src_btn_groupSQLRepository.Update(val);
		transactionScope.Complete();
	}

	public void UpdateSrcSwitchActiveState(string udComponentId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		DIAE_ud_src_btn_group_map val = DIAE_ud_src_btn_group_map_SQLRepository.GetByHid(udComponentId).FirstOrDefault();
		if (val != null)
		{
			DIAE_ud_src_btn_group byId = DIAE_ud_src_btn_groupSQLRepository.GetById(val.bgid);
			byId.active_tgid = val.tgid;
			DIAE_ud_src_btn_groupSQLRepository.Update(byId);
			DIAE_udMapModel val2 = DIAE_udSQLRepository.GetObject(udComponentId, DaoConst.KidValue);
			DIAE_udQbeModel val3 = new DIAE_udQbeModel
			{
				CurrentPage = val2.pgid,
				udtp = "SrcSwitchButton",
				tid = val.bgid.ToString()
			};
			List<DIAE_tag_group_map> list = DIAE_tag_group_mapSQLRepository.GetByGroupId(byId.active_tgid).ToList();
			int num = list.Count();
			int pTotal;
			IEnumerable<DIAE_udMapModel> collectionby = DIAE_udSQLRepository.GetCollectionby(val3, out pTotal);
			if (pTotal <= 0)
			{
				return;
			}
			IList<DIAE_udMapModel> obj = (collectionby as IList<DIAE_udMapModel>) ?? collectionby.ToList();
			List<string> list2 = new List<string>();
			HashSet<string> hashSet = new HashSet<string>();
			bool flag = false;
			List<string> list3 = new List<string>();
			{
				JToken val5 = default(JToken);
				foreach (DIAE_udMapModel item in obj)
				{
					JObject val4 = JObject.Parse(item.html);
					if (!val4.TryGetValue("dataclrs", ref val5))
					{
						continue;
					}
					flag = ((object)val4["sertp"]).ToString().IndexOf("stack") > -1;
					if (list2.Count <= 0)
					{
						for (int i = 0; i < num; i++)
						{
							if (flag)
							{
								list3.Add(DIAE_tagSQLRepository.GetObject(list[i].tid, KidValue).Tag_Name);
							}
							DiaCommUtil diaCommUtil = new DiaCommUtil();
							string randomRbgaColorString = diaCommUtil.GetRandomRbgaColorString();
							while (hashSet.Contains(randomRbgaColorString))
							{
								randomRbgaColorString = diaCommUtil.GetRandomRbgaColorString();
							}
							hashSet.Add(randomRbgaColorString);
							list2.Add(randomRbgaColorString);
						}
					}
					string text = string.Format("[{0}]", string.Join(",", list2.Select((string x) => $"\"{x}\"")));
					val4["dataclrs"] = JToken.Parse(text);
					if (flag)
					{
						text = string.Format("[{0}]", string.Join(",", list3.Select((string x) => string.Format("\"{0}\"", " "))));
						val4["stacks"] = JToken.Parse(text);
						val4["grps"] = JToken.Parse("\" \"");
					}
					item.html = ((object)val4).ToString();
					DIAE_udSQLRepository.Modify(item);
				}
				return;
			}
		}
		throw new ArgumentException();
	}
}
