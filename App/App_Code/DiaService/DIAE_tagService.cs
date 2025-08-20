using System.Collections.Generic;
using System.Linq;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class DIAE_tagService
{
	public static MessageModel BatchCreateTWElectronicTags(TWElectronicMultiModel pMulti)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected O, but got Unknown
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Expected O, but got Unknown
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Expected O, but got Unknown
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Expected O, but got Unknown
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Expected O, but got Unknown
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Expected O, but got Unknown
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Expected O, but got Unknown
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Expected O, but got Unknown
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		int pTotal = 0;
		IList<DIAE_tag_MultiModel> list = new List<DIAE_tag_MultiModel>();
		new DIAE_shifttagMapModel();
		if (pMulti.detail.Count() > 0)
		{
			DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
			foreach (TWElectronicBodyModel item in pMulti.detail)
			{
				val2 = DIAE_tagSQLRepository.GetObject(item.source);
				val2.tbid = pMulti.master.ebmapid;
				string un = val2.un;
				string tagnm = val2.tagnm;
				DIAE_TAGQbeModel val3 = new DIAE_TAGQbeModel();
				List<string> list2 = new List<string>();
				if (pMulti.master.flow == 1)
				{
					list2.Add("TWFLOW");
				}
				if (pMulti.master.peak == 1)
				{
					list2.Add("TWPEAK");
				}
				if (pMulti.master.offpeak == 1)
				{
					list2.Add("TWOFFPEAK");
				}
				if (pMulti.master.halfpeak == 1)
				{
					list2.Add("TWHALFPEAK");
				}
				val3.Tag_Tps = list2;
				val3.Tag_It = "1";
				val3.Tag_Reg = val2.tid.ToString();
				val3.Tag_Del = "0";
				if (pMulti.master.ebmapid != 0)
				{
					val3.Tag_Tbid = pMulti.master.ebmapid.ToString();
				}
				DIAE_tagSQLRepository.GetCollectionby(val3, out pTotal);
				if (pTotal == 0)
				{
					if (pMulti.master.flow == 1)
					{
						DIAE_shifttagMapModel val4 = new DIAE_shifttagMapModel();
						val4 = val2;
						val4.tagnm = tagnm + "_流動電費";
						val4.tp = "TWFLOW";
						val4.cm = tagnm + "_流動電費";
						val4.un = "none";
						val4.it = "1";
						val4.reg = val2.tid.ToString();
						DIAE_tag_MultiModel val5 = new DIAE_tag_MultiModel();
						val5.DIAE_shifttagMap = new DIAE_shifttagMapModel();
						val5.DIAE_shifttagMap.ae = val4.ae;
						val5.DIAE_shifttagMap.cm = val4.cm;
						val5.DIAE_shifttagMap.del = val4.del;
						val5.DIAE_shifttagMap.eid = val4.eid;
						val5.DIAE_shifttagMap.hier_id = val4.hier_id;
						val5.DIAE_shifttagMap.it = val4.it;
						val5.DIAE_shifttagMap.iuid = val4.iuid;
						val5.DIAE_shifttagMap.kid = val4.kid;
						val5.DIAE_shifttagMap.offset = val4.offset;
						val5.DIAE_shifttagMap.rd = val4.rd;
						val5.DIAE_shifttagMap.re = val4.re;
						val5.DIAE_shifttagMap.recalculate = val4.recalculate;
						val5.DIAE_shifttagMap.reg = val4.reg;
						val5.DIAE_shifttagMap.rw = val4.rw;
						val5.DIAE_shifttagMap.sc = val4.sc;
						val5.DIAE_shifttagMap.scale = val4.scale;
						val5.DIAE_shifttagMap.search = val4.search;
						val5.DIAE_shifttagMap.sts = val4.sts;
						val5.DIAE_shifttagMap.su = val4.su;
						val5.DIAE_shifttagMap.tagnm = val4.tagnm;
						val5.DIAE_shifttagMap.tbid = val4.tbid;
						val5.DIAE_shifttagMap.tid = 0;
						val5.DIAE_shifttagMap.tp = val4.tp;
						val5.DIAE_shifttagMap.ts = val4.ts;
						val5.DIAE_shifttagMap.un = val4.un;
						list.Add(val5);
					}
					if (pMulti.master.peak == 1)
					{
						DIAE_shifttagMapModel val6 = new DIAE_shifttagMapModel();
						val6 = val2;
						val6.tagnm = tagnm + "_尖峰用電";
						val6.tp = "TWPEAK";
						val6.cm = tagnm + "_尖峰用電";
						val6.it = "1";
						val6.reg = val2.tid.ToString();
						DIAE_tag_MultiModel val7 = new DIAE_tag_MultiModel();
						val7.DIAE_shifttagMap = new DIAE_shifttagMapModel();
						val7.DIAE_shifttagMap.ae = val6.ae;
						val7.DIAE_shifttagMap.cm = val6.cm;
						val7.DIAE_shifttagMap.del = val6.del;
						val7.DIAE_shifttagMap.eid = val6.eid;
						val7.DIAE_shifttagMap.hier_id = val6.hier_id;
						val7.DIAE_shifttagMap.it = val6.it;
						val7.DIAE_shifttagMap.iuid = val6.iuid;
						val7.DIAE_shifttagMap.kid = val6.kid;
						val7.DIAE_shifttagMap.offset = val6.offset;
						val7.DIAE_shifttagMap.rd = val6.rd;
						val7.DIAE_shifttagMap.re = val6.re;
						val7.DIAE_shifttagMap.recalculate = val6.recalculate;
						val7.DIAE_shifttagMap.reg = val6.reg;
						val7.DIAE_shifttagMap.rw = val6.rw;
						val7.DIAE_shifttagMap.sc = val6.sc;
						val7.DIAE_shifttagMap.scale = val6.scale;
						val7.DIAE_shifttagMap.search = val6.search;
						val7.DIAE_shifttagMap.sts = val6.sts;
						val7.DIAE_shifttagMap.su = val6.su;
						val7.DIAE_shifttagMap.tagnm = val6.tagnm;
						val7.DIAE_shifttagMap.tbid = val6.tbid;
						val7.DIAE_shifttagMap.tid = 0;
						val7.DIAE_shifttagMap.tp = val6.tp;
						val7.DIAE_shifttagMap.ts = val6.ts;
						val7.DIAE_shifttagMap.un = un;
						list.Add(val7);
					}
					if (pMulti.master.offpeak == 1)
					{
						DIAE_shifttagMapModel val8 = new DIAE_shifttagMapModel();
						val8 = val2;
						val8.tagnm = tagnm + "_離峰用電";
						val8.cm = tagnm + "_離峰用電";
						val8.tp = "TWOFFPEAK";
						val8.it = "1";
						val8.reg = val2.tid.ToString();
						DIAE_tag_MultiModel val9 = new DIAE_tag_MultiModel();
						val9.DIAE_shifttagMap = new DIAE_shifttagMapModel();
						val9.DIAE_shifttagMap.ae = val8.ae;
						val9.DIAE_shifttagMap.cm = val8.cm;
						val9.DIAE_shifttagMap.del = val8.del;
						val9.DIAE_shifttagMap.eid = val8.eid;
						val9.DIAE_shifttagMap.hier_id = val8.hier_id;
						val9.DIAE_shifttagMap.it = val8.it;
						val9.DIAE_shifttagMap.iuid = val8.iuid;
						val9.DIAE_shifttagMap.kid = val8.kid;
						val9.DIAE_shifttagMap.offset = val8.offset;
						val9.DIAE_shifttagMap.rd = val8.rd;
						val9.DIAE_shifttagMap.re = val8.re;
						val9.DIAE_shifttagMap.recalculate = val8.recalculate;
						val9.DIAE_shifttagMap.reg = val8.reg;
						val9.DIAE_shifttagMap.rw = val8.rw;
						val9.DIAE_shifttagMap.sc = val8.sc;
						val9.DIAE_shifttagMap.scale = val8.scale;
						val9.DIAE_shifttagMap.search = val8.search;
						val9.DIAE_shifttagMap.sts = val8.sts;
						val9.DIAE_shifttagMap.su = val8.su;
						val9.DIAE_shifttagMap.tagnm = val8.tagnm;
						val9.DIAE_shifttagMap.tbid = val8.tbid;
						val9.DIAE_shifttagMap.tid = 0;
						val9.DIAE_shifttagMap.tp = val8.tp;
						val9.DIAE_shifttagMap.ts = val8.ts;
						val9.DIAE_shifttagMap.un = un;
						list.Add(val9);
					}
					if (pMulti.master.halfpeak == 1)
					{
						DIAE_shifttagMapModel val10 = new DIAE_shifttagMapModel();
						val10 = val2;
						val10.tagnm = tagnm + "_半尖峰用電";
						val10.tp = "TWHALFPEAK";
						val10.cm = tagnm + "_半尖峰用電";
						val10.it = "1";
						val10.reg = val2.tid.ToString();
						DIAE_tag_MultiModel val11 = new DIAE_tag_MultiModel();
						val11.DIAE_shifttagMap = new DIAE_shifttagMapModel();
						val11.DIAE_shifttagMap.ae = val10.ae;
						val11.DIAE_shifttagMap.cm = val10.cm;
						val11.DIAE_shifttagMap.del = val10.del;
						val11.DIAE_shifttagMap.eid = val10.eid;
						val11.DIAE_shifttagMap.hier_id = val10.hier_id;
						val11.DIAE_shifttagMap.it = val10.it;
						val11.DIAE_shifttagMap.iuid = val10.iuid;
						val11.DIAE_shifttagMap.kid = val10.kid;
						val11.DIAE_shifttagMap.offset = val10.offset;
						val11.DIAE_shifttagMap.rd = val10.rd;
						val11.DIAE_shifttagMap.re = val10.re;
						val11.DIAE_shifttagMap.recalculate = val10.recalculate;
						val11.DIAE_shifttagMap.reg = val10.reg;
						val11.DIAE_shifttagMap.rw = val10.rw;
						val11.DIAE_shifttagMap.sc = val10.sc;
						val11.DIAE_shifttagMap.scale = val10.scale;
						val11.DIAE_shifttagMap.search = val10.search;
						val11.DIAE_shifttagMap.sts = val10.sts;
						val11.DIAE_shifttagMap.su = val10.su;
						val11.DIAE_shifttagMap.tagnm = val10.tagnm;
						val11.DIAE_shifttagMap.tbid = val10.tbid;
						val11.DIAE_shifttagMap.tid = 0;
						val11.DIAE_shifttagMap.tp = val10.tp;
						val11.DIAE_shifttagMap.ts = val10.ts;
						val11.DIAE_shifttagMap.un = un;
						list.Add(val11);
					}
					continue;
				}
				val.IsCompleted = false;
				val.MessagesDesc = "Data Duplicated";
				break;
			}
			if (val.IsCompleted && list.Count() > 0)
			{
				val = DIAE_tagSQLRepository.BatchCreateTags(list);
			}
		}
		return val;
	}
}
