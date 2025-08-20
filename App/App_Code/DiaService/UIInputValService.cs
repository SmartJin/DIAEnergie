using API;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;

namespace DiaService;

public class UIInputValService
{
	public string SetTagState(int tid, string kid, string tidst)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		string text = "";
		API val = new API();
		DIAE_pmtMapModel val2 = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
		string text2 = "";
		if (val2 != null)
		{
			string text3 = DataHandlerCommon.aesEncryptBase64($"{tid};{tidst}", val2.vl);
			text2 = val.CommandDCS(text3).ToString();
		}
		DIAE_rltMapModel val3 = DIAE_rltSQLRepository.GetObject(tid);
		if (val3 != null)
		{
			text = ((DIAE_rlt)val3).result.ToString();
		}
		return text + ";" + text2;
	}
}
