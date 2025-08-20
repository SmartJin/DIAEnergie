using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class Handler_TCV : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.Form["TID"] ?? string.Empty;
		string s = context.Request.Form["EQID"] ?? string.Empty;
		if (context.Request.Form["TABLEID"] != null)
		{
		}
		string tagnm = context.Request.Form["TAGNM"] ?? string.Empty;
		if (context.Request.Form["KID"] != null)
		{
		}
		string text2 = context.Request.Form["MSG"] ?? string.Empty;
		string text3 = context.Request.Form["VAL"] ?? string.Empty;
		string value = context.Request.Form["TYPE"] ?? string.Empty;
		string text4 = context.Request.Form["ACTION"] ?? string.Empty;
		int result = 0;
		int result2 = 0;
		int num = 0;
		DataHandlerDBCommon.GetDeviceID();
		if (!(text4 == "Write"))
		{
			if (text4 == "Read" && text != "")
			{
				if (!int.TryParse(text, out result))
				{
					throw new Exception("Error");
				}
				IEnumerable<DIAE_tcvMapModel> collections = DIAE_tcvSQLRepository.GetCollections(result);
				context.Response.Write(DataHandlerCommon.ConvertToJsonString(collections));
			}
			return;
		}
		string[] array = ((text2.IndexOf(';') != -1) ? text2.Split(';') : ((!(text2 != "")) ? new string[0] : new string[1] { text2 }));
		string[] array2 = ((text3.IndexOf(';') != -1) ? text3.Split(';') : ((!(text3 != "")) ? new string[0] : new string[1] { text3 }));
		if (!int.TryParse(s, out result2))
		{
			throw new Exception("Error");
		}
		if (text == "")
		{
			text = DIAE_tagSQLRepository.getObjectByEidAndTagname(result2, tagnm).tid.ToString();
		}
		else if (!int.TryParse(text, out result))
		{
			throw new Exception("Error");
		}
		if ((DIAE_tcvSQLRepository.GetCollections(result)?.Count() ?? 0) > 0)
		{
			num = DIAE_tcvSQLRepository.Delete(result);
			new MessageModel();
			if (num != -999 && (array.Length != 0 || array2.Length != 0))
			{
				for (int i = 0; i < array.Length; i++)
				{
					DIAE_tcvSQLRepository.Create(new DIAE_tcvMapModel
					{
						tid = result,
						eid = result2,
						kid = DaoConst.KidValue,
						val = array2[i],
						msg = array[i],
						del = "0",
						ts = DateTime.Now,
						img = new byte[0],
						tp = Convert.ToInt32(value)
					});
				}
			}
		}
		else if (array.Length != 0 || array2.Length != 0)
		{
			for (int j = 0; j < array.Length; j++)
			{
				DIAE_tcvSQLRepository.Create(new DIAE_tcvMapModel
				{
					tid = result,
					eid = result2,
					kid = DaoConst.KidValue,
					val = array2[j],
					msg = array[j],
					del = "0",
					ts = DateTime.Now,
					img = new byte[0],
					tp = Convert.ToInt32(value)
				});
			}
		}
		context.Response.Write(num);
	}
}
