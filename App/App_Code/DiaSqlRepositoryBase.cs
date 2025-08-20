using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using DiaConst;
using Lib.Domain.ViewModels.QbeModels;

public abstract class DiaSqlRepositoryBase<T>
{
	protected static readonly string connString = DaoConst.ConnString;

	protected static readonly string currentKid = DaoConst.KidValue;

	protected BindingFlags bindFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public;

	public DiaSqlRepositoryBase()
	{
	}

	public abstract IEnumerable<T> GetCollectionBy(GenericQbeModel qbeObj);

	protected SqlConnection GetSqlConnection()
	{
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (ConnectionState.Open == sqlConnection.State)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		return sqlConnection;
	}
}
