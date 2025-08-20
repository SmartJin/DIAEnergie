using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Newtonsoft.Json.Linq;

public class DIAEs_reg_indSQLRepository
{
	public static IEnumerable<DIAE_reg_indMapModel> GetCollectionby(int reg_id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<DIAE_reg_indMapModel> enumerable = null;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			DynamicParameters val = new DynamicParameters();
			string text = "SELECT * FROM DIAE_reg_ind WHERE DIAE_reg_ind.reg_id = @reg_id ";
			val.Add("reg_id", (object)reg_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			enumerable = SqlMapper.Query<DIAE_reg_indMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		IList<DIAE_reg_indMapModel> list = new List<DIAE_reg_indMapModel>();
		if (enumerable.Count() > 0)
		{
			foreach (DIAE_reg_indMapModel item in enumerable)
			{
				IHICT_History iHICT_History = new HICT_Tag(item.tagid, item.kid);
				if (item.tagtp.Trim() == "LOOP")
				{
					iHICT_History = new HICT_Loop(item.tagid.ToString(), item.kid, "");
				}
				foreach (JObject item2 in ((JToken)JArray.Parse(iHICT_History._GetConf())).Children<JObject>())
				{
					item.xname = ((object)item2["tagnm"]).ToString();
				}
				list.Add(item);
			}
		}
		return list.AsEnumerable();
	}
}
