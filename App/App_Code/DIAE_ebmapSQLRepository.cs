using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_ebmapSQLRepository
{
	public static IEnumerable<DIAE_ebmapMapModel> GetCollectionBy(DIAE_ebmapQbeModel pQbe, out int pTotal)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_ebmapMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "select a.ebmapid,a.ebstyid,a.ebtyid,b.name as ebstyname,c.name as ebtyname from DIAE_ebmap a left ";
		text += "join diae_ebsty_lang b on a.ebstyid = b.ebsty_id left  join DIAE_ebty_lang c on a.ebtyid = c.ebty_id Where 1=1 ";
		if (pQbe != null)
		{
			if (pQbe.ebstyid != 0)
			{
				val.Add("ebstyid", (object)pQbe.ebstyid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And a.ebstyid= @ebstyid ";
			}
			if (pQbe.ebtyid != 0)
			{
				val.Add("ebtyid", (object)pQbe.ebtyid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And a.ebtyid= @ebtyid ";
			}
			if (!string.IsNullOrEmpty(pQbe.lang))
			{
				val.Add("lang", (object)pQbe.lang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And b.lang_id=@lang and c.lang_id=@lang ";
			}
			if (!string.IsNullOrEmpty(pQbe.ebstyname))
			{
				val.Add("ebstyname", (object)pQbe.ebstyname, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And b.name=@ebstyname ";
			}
			if (!string.IsNullOrEmpty(pQbe.ebtyname))
			{
				val.Add("ebtyname", (object)pQbe.ebtyname, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " And c.name=@ebtyname ";
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
			{
				text += $" order by {((GenericQbeModel)pQbe).OrderBy} ";
			}
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_ebmapMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null)
			{
				pTotal = enumerable.Count();
			}
		}
		return enumerable;
	}
}
