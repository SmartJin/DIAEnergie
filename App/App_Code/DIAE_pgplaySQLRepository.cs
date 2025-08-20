using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_pgplaySQLRepository : DiaSqlRepositoryBase<DIAE_pgplay>
{
	private const string tableNAME = "DIAE_pgplay";

	private const string fieldPGID = "pgid";

	private const string fieldUID = "uid";

	private const string fieldIDX = "idx";

	private const string fieldITV = "itv";

	private const string fieldKID = "kid";

	public override IEnumerable<DIAE_pgplay> GetCollectionBy(GenericQbeModel qbeObj)
	{
		string text = string.Format("SELECT {0}, {1}, {2}, {3}, {4} FROM {5} WHERE 1=1", "pgid", "uid", "idx", "itv", "kid", "DIAE_pgplay");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>(new string[2] { "uid", "idx" });
		PropertyInfo[] properties = typeof(DIAE_pgplayQbeModel).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObj).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObj, null);
			if (value != null && (-1 == list.IndexOf(propertyInfo.Name.ToLower()) || Convert.ToInt32(value) != 0))
			{
				text += string.Format(" AND {0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		if (!string.IsNullOrEmpty(qbeObj.OrderBy))
		{
			text += $" ORDER BY {qbeObj.OrderBy}";
		}
		return ADODB_MSSQL.GetDataWithParameters(DiaSqlRepositoryBase<DIAE_pgplay>.connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_pgplay>)((DataRow row) => new DIAE_pgplay
		{
			pgid = row.Field<int>("pgid"),
			uid = row.Field<int>("uid"),
			idx = row.Field<int>("idx"),
			itv = row.Field<int>("itv"),
			kid = row.Field<string>("kid")
		}));
	}

	public static IEnumerable<DIAE_pgplayMapModel> GetCollection(GenericQbeModel qbeObj)
	{
		string text = string.Format("SELECT {0}, {1}, {2}, {3}, {4} FROM {5} WHERE 1=1", "pgid", "uid", "idx", "itv", "kid", "DIAE_pgplay");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>(new string[2] { "uid", "idx" });
		PropertyInfo[] properties = typeof(DIAE_pgplayQbeModel).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObj).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObj, null);
			if (value != null && (-1 == list.IndexOf(propertyInfo.Name.ToLower()) || Convert.ToInt32(value) != 0))
			{
				text += string.Format(" AND {0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		if (!string.IsNullOrEmpty(qbeObj.OrderBy))
		{
			text += $" ORDER BY {qbeObj.OrderBy}";
		}
		return ADODB_MSSQL.GetDataWithParameters(DiaSqlRepositoryBase<DIAE_pgplay>.connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_pgplayMapModel>)((DataRow row) => new DIAE_pgplayMapModel
		{
			pgid = row.Field<int>("pgid"),
			uid = row.Field<int>("uid"),
			idx = row.Field<int>("idx"),
			itv = row.Field<int>("itv"),
			kid = row.Field<string>("kid")
		}));
	}
}
