using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_paralistmapSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	private const string FIELD_SN = "sn";

	private const string FIELD_TID = "tid";

	private const string FIELD_TYPE = "type";

	private const string FIELD_TARGET = "target";

	private const string FIELD_INDEX = "index";

	private const string TABLE_NAME = "DIAE_paralistmap";

	public static MessageModel Create(DIAE_paralistmap instance)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(string.Format("@{0}", "sn"), instance.sn.ToString());
		dictionary.Add(string.Format("@{0}", "tid"), instance.tid.ToString());
		dictionary.Add(string.Format("@{0}", "type"), instance.type.ToString());
		dictionary.Add(string.Format("@{0}", "target"), instance.target.ToString());
		string queryString = string.Format("insert into {0} ({1}, {2}, {3}, {4}) values (@{1}, @{2}, @{3}, @{4})", "DIAE_paralistmap", "sn", "tid", "type", "target");
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		try
		{
			int num = ADODB_MSSQL.ExecuteSqlWithParameters(connString, queryString, dictionary);
			val.MessagesDesc = $"Affected Rows: {num}";
			val.IsCompleted = true;
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static IEnumerable<DIAE_paralistmap> GetCollectionsBy(DIAE_paralistmapQbeModel qbeObject)
	{
		string text = string.Format("SELECT [{0}], {1}, {2}, {3}, {4} FROM {5} WHERE 1=1 ", "index", "sn", "tid", "type", "target", "DIAE_paralistmap");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_paralistmapQbeModel).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObject).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObject, null);
			if (value != null)
			{
				if (string.Compare(propertyInfo.Name, "type", ignoreCase: true) == 0)
				{
					if ((short)value < 0)
					{
						continue;
					}
				}
				else if ((int)value < 0)
				{
					continue;
				}
				text = ((string.Compare(propertyInfo.Name, "index", ignoreCase: true) != 0) ? (text + string.Format(" AND {0}=@{0}", propertyInfo.Name)) : (text + string.Format(" AND [{0}]=@{0}", propertyInfo.Name)));
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)qbeObject).OrderBy))
			{
				text += $" ORDER BY {((GenericQbeModel)qbeObject).OrderBy}";
			}
		}
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_paralistmap>)((DataRow row) => new DIAE_paralistmap
			{
				index = row.Field<int>("index"),
				sn = row.Field<int>("sn"),
				tid = row.Field<int>("tid"),
				type = row.Field<short>("type"),
				target = row.Field<int>("target")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}
}
