using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_ebty_langSQLRepository
{
	public static IEnumerable<DIAE_ebty_langMapModel> GetCollectionby(DIAE_ebty_langQbeModel pQbe, out int pTotal)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_ebty_langMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "select ebty_id,name,lang_id,ebstyid as ebsty_id,ebmapid  From DIAE_ebty_lang a left join DIAE_ebmap b  on a.ebty_id=b.ebtyid  Where 1=1 ";
		if (pQbe != null)
		{
			if (pQbe.ebty_id != 0)
			{
				text += " And ebty_id=@ebty_id";
				val.Add("ebty_id", (object)pQbe.ebty_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.lang_id))
			{
				text += " And lang_id=@lang_id";
				val.Add("lang_id", (object)pQbe.lang_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				text += " And name=@name";
				val.Add("name", (object)pQbe.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.ebsty_id != 0)
			{
				text += " And ebstyid =@ebstyid ";
				val.Add("ebstyid", (object)pQbe.ebsty_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
			{
				text += $" order by  {((GenericQbeModel)pQbe).OrderBy} ";
			}
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_ebty_langMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null)
			{
				pTotal = enumerable.Count();
			}
		}
		return enumerable;
	}
}
