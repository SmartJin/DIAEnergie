using System.Collections.Generic;
using System.Linq;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class MappingService
{
	public IEnumerable<MappingList> GetCollectionBy(MappingQbe pQbe)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		IList<MappingList> list = new List<MappingList>();
		DIAE_EQMapModel val = DIAE_eqSQLRepository.GetObject(pQbe.eid);
		if (val != null)
		{
			int pTotal = 0;
			DIAE_TAGQbeModel val2 = new DIAE_TAGQbeModel();
			val2.Tag_Eqid = pQbe.eid;
			val2.Tag_It = "1";
			val2.Tag_Del = "0";
			val2.Tag_Kid = DaoConst.KidValue;
			((GenericQbeModel)val2).OrderBy = "tagnm";
			if (pQbe.tp == "TWElectricity")
			{
				List<string> tag_Tps = DataHandlerCommon.GetTagType(pQbe.tp.ToUpper()).Replace("'", "").Split(',')
					.ToList();
				val2.Tag_Tps = tag_Tps;
			}
			else if (pQbe.tp == "ConnectionStatus")
			{
				val2.Tag_It = "4";
			}
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val2, out pTotal);
			string eq_Dc = val.Eq_Dc;
			if (collectionby != null && collectionby.Count() > 0)
			{
				int num = pTotal / pQbe.pgnm;
				if (pTotal % pQbe.pgnm > 0)
				{
					num++;
				}
				MappingList mappingList = new MappingList();
				int num2 = 0;
				string stid = "";
				IEnumerable<DIAE_TAGMapModel> enumerable = collectionby.Select((DIAE_TAGMapModel a) => a).Skip((pQbe.pgid - 1) * pQbe.pgnm).Take(pQbe.pgnm);
				if (enumerable.Count() > 0)
				{
					foreach (DIAE_TAGMapModel item in enumerable)
					{
						mappingList = new MappingList();
						num2 = 0;
						if (int.TryParse(item.Tag_Reg, out num2))
						{
							DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(num2, item.Tag_Kid);
							if (val3 != null)
							{
								stid = val3.Tag_Name;
							}
						}
						mappingList.tid = item.Tag_id;
						mappingList.tagnm = item.Tag_Name;
						mappingList.reg = item.Tag_Reg;
						mappingList.tp = item.Tag_Tp;
						mappingList.sc = item.Tag_Sc;
						mappingList.un = item.Tag_Unit;
						mappingList.ae = item.Tag_Ae;
						mappingList.rw = item.Tag_Rw;
						mappingList.cm = item.Tag_Desc;
						mappingList.dc = eq_Dc;
						mappingList.ts = "---";
						mappingList.rlt = "---";
						mappingList.getpage = num;
						mappingList.stid = stid;
						list.Add(mappingList);
					}
				}
			}
		}
		return list.AsEnumerable();
	}
}
