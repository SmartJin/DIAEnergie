using System.Collections.Generic;
using System.Linq;
using Lib.Domain;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class DIAE_eqService
{
	public IEnumerable<DIAE_eq> GetCollectionby(DIAE_EQQbeModel qbe)
	{
		return DIAE_eqSQLRepository.GetCollectionby(qbe);
	}

	public DIAE_eq GetEquipmentObject(string hid, int pgid)
	{
		return DIAE_eqSQLRepository.GetObjectByHidAndPgid(hid, pgid);
	}

	public MessageModel CopyEquipmentWithTags(string htmlId, int pgId, string newHtmlId, int curPgId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DIAE_eq equipObj = DIAE_eqSQLRepository.GetEquipmentObjectByHtmlId(htmlId, pgId);
		if (equipObj == null)
		{
			val.IsCompleted = false;
			val.MessagesDesc = "Can't find the equipment";
			return val;
		}
		IEnumerable<DIAE_tag_MultiModel> tagCollection = DIAE_tagSQLRepository.GetTagCollection(equipObj.eid);
		IEnumerable<DIAE_eq> collectionby = DIAE_eqSQLRepository.GetCollectionby(new DIAE_EQQbeModel
		{
			eqnm = equipObj.eqnm + "- Copy1",
			pgid = curPgId
		});
		if (collectionby == null)
		{
			equipObj.eqnm += "- Copy1";
		}
		else
		{
			IEnumerable<DIAE_eq> enumerable = collectionby.Where((DIAE_eq a) => a.eqnm.Contains(equipObj.eqnm + "- Copy1("));
			string.Format(equipObj.eqnm + "- Copy1({0})", enumerable.Count() + 1);
			if (enumerable == null)
			{
				equipObj.eqnm += "- Copy1(1)";
			}
			else if (enumerable.Count() == 0)
			{
				equipObj.eqnm += "- Copy1(1)";
			}
			else
			{
				int num = 0;
				int index = 1;
				bool flag = false;
				while (!flag)
				{
					if (num == 0)
					{
						if (enumerable.Where((DIAE_eq a) => a.eqnm.Equals(equipObj.eqnm + "- Copy1(" + index + ")")).Count() == 0)
						{
							num++;
							flag = true;
						}
						else
						{
							index++;
						}
					}
					else
					{
						flag = true;
					}
				}
				equipObj.eqnm = equipObj.eqnm + "- Copy1(" + index + ")";
			}
		}
		DIAE_eq obj = equipObj;
		obj.ct += 20;
		DIAE_eq obj2 = equipObj;
		obj2.cl += 20;
		equipObj.hid = newHtmlId;
		equipObj.pgid = curPgId;
		equipObj.cm = "";
		equipObj.cid = 0;
		equipObj.rt = "";
		if (equipObj.tp != "DIACloud")
		{
			equipObj.pt = "9999;;502;0";
		}
		equipObj.tpt = "";
		return DIAE_eqSQLRepository.CreateEquipmentWithTags(equipObj, tagCollection);
	}

	public MessageModel CopyEquipment(string htmlId, int pgId, string newHtmlId, int curPgId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		DIAE_eq equipObj = DIAE_eqSQLRepository.GetEquipmentObjectByHtmlId(htmlId, pgId);
		if (equipObj == null)
		{
			val.IsCompleted = false;
			val.MessagesDesc = "Can't find the equipment";
			return val;
		}
		IEnumerable<DIAE_eq> collectionby = DIAE_eqSQLRepository.GetCollectionby(new DIAE_EQQbeModel
		{
			eqnm = equipObj.eqnm + "- Copy1",
			pgid = curPgId
		});
		if (collectionby == null)
		{
			equipObj.eqnm += "- Copy1";
		}
		else
		{
			IEnumerable<DIAE_eq> enumerable = collectionby.Where((DIAE_eq a) => a.eqnm.Contains(equipObj.eqnm + "- Copy1("));
			string.Format(equipObj.eqnm + "- Copy1({0})", enumerable.Count() + 1);
			if (enumerable == null)
			{
				equipObj.eqnm += "- Copy1(1)";
			}
			else if (enumerable.Count() == 0)
			{
				equipObj.eqnm += "- Copy1(1)";
			}
			else
			{
				int num = 0;
				int index = 1;
				bool flag = false;
				while (!flag)
				{
					if (num == 0)
					{
						if (enumerable.Where((DIAE_eq a) => a.eqnm.Equals(equipObj.eqnm + "- Copy1(" + index + ")")).Count() == 0)
						{
							num++;
							flag = true;
						}
						else
						{
							index++;
						}
					}
					else
					{
						flag = true;
					}
				}
				equipObj.eqnm = equipObj.eqnm + "- Copy1(" + index + ")";
			}
		}
		DIAE_eq obj = equipObj;
		obj.ct += 20;
		DIAE_eq obj2 = equipObj;
		obj2.cl += 20;
		equipObj.pgid = curPgId;
		equipObj.hid = newHtmlId;
		equipObj.cm = "";
		equipObj.cid = 0;
		equipObj.pt = "9999;;502;0";
		equipObj.tpt = "";
		equipObj.rt = "";
		DIAE_tagSQLRepository.GetTagCollection(equipObj.eid);
		return DIAE_eqSQLRepository.Create(equipObj);
	}
}
