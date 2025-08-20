using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaBespokeException;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_carbonSQLRepository
{
	private const string FIELD_TS = "ts";

	private const string FIELD_ID = "id";

	private const string FIELD_CARBONID = "CarbonId";

	private const string FIELD_YEAR = "Year";

	private const string FIELD_MONTH = "Month";

	private const string FIELD_UNM = "Unm";

	private const string FIELD_YM = "YM";

	public static MessageModel BatchUpdate(IEnumerable<DIAE_carbonMultiModel> batchInstances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string queryString = "";
		string text = "";
		string text2 = "";
		string text3 = "";
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (DIAE_carbonMultiModel obj in batchInstances)
			{
				int num = 0;
				if (getObject(obj.DIAE_CarbonMap.Id) != null)
				{
					paraDic.Clear();
					text2 = "";
					text3 = "update DIAE_carbon set {0} where Id=@Id";
					PropertyInfo[] properties = typeof(DIAE_carbonMapModel).GetProperties();
					foreach (PropertyInfo propertyInfo in properties)
					{
						string empty = string.Empty;
						if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "Unm", ignoreCase: true) != 0)
						{
							empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)obj.DIAE_CarbonMap).GetType().GetProperty(propertyInfo.Name).GetValue(obj.DIAE_CarbonMap, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
							if (empty != null)
							{
								text2 += string.Format("{0}=@{0},", propertyInfo.Name);
								paraDic.Add($"@{propertyInfo.Name}", empty);
							}
						}
					}
					paraDic.Add(string.Format("@{0}", "Id"), obj.DIAE_CarbonMap.Id.ToString());
					text2 = text2.Remove(text2.LastIndexOf(','));
					queryString = string.Format(text3, text2);
					SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item in paraDic)
					{
						sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
					}
					sqlCommand.Transaction = sqlTransaction;
					sqlCommand.ExecuteNonQuery();
					num = obj.DIAE_CarbonMap.Id;
				}
				else
				{
					paraDic.Clear();
					text2 = "";
					text3 = "insert into DIAE_carbon ({0}) values ({1});select scope_identity(); ";
					_GetDefaultQueryInfo(text3, out queryString, out paraDic, obj.DIAE_CarbonMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					num = Convert.ToInt32(sqlCommand2.ExecuteScalar());
				}
				IEnumerable<DIAE_carbonDetailMapModel> details = GetDetails(obj.DIAE_CarbonMap.Id);
				if (details != null)
				{
					if (details.Count() > 0)
					{
						paraDic.Clear();
						foreach (DIAE_carbonDetailMapModel detail in obj.DIAE_CarbonDetailMaps)
						{
							DIAE_carbonDetailMapModel val2 = details.Where((DIAE_carbonDetailMapModel a) => a.Year == detail.Year && a.Month == detail.Month && a.CarbonId == detail.CarbonId).FirstOrDefault();
							if (val2 != null)
							{
								paraDic.Clear();
								text2 = "";
								text3 = "update DIAE_carbonDetail set {0} where CarbonId=@CarbonId and Year =@Year and Month=@Month";
								PropertyInfo[] properties = typeof(DIAE_carbonDetailMapModel).GetProperties();
								foreach (PropertyInfo propertyInfo2 in properties)
								{
									string empty2 = string.Empty;
									if (string.Compare(propertyInfo2.Name, "id", ignoreCase: true) != 0 && string.Compare(propertyInfo2.Name, "YM", ignoreCase: true) != 0 && string.Compare(propertyInfo2.Name, "Year", ignoreCase: true) != 0 && string.Compare(propertyInfo2.Name, "Month", ignoreCase: true) != 0 && string.Compare(propertyInfo2.Name, "CarbonId", ignoreCase: true) != 0)
									{
										empty2 = ((string.Compare(propertyInfo2.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)detail).GetType().GetProperty(propertyInfo2.Name).GetValue(detail, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
										if (empty2 != null)
										{
											text2 += string.Format("{0}=@{0},", propertyInfo2.Name);
											paraDic.Add($"@{propertyInfo2.Name}", empty2);
										}
									}
								}
								paraDic.Add(string.Format("@{0}", "Year"), val2.Year.ToString());
								paraDic.Add(string.Format("@{0}", "Month"), val2.Month.ToString());
								paraDic.Add(string.Format("@{0}", "CarbonId"), val2.CarbonId.ToString());
								text2 = text2.Remove(text2.LastIndexOf(','));
								queryString = string.Format(text3, text2);
								SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
								foreach (KeyValuePair<string, string> item3 in paraDic)
								{
									sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
								}
								sqlCommand3.Transaction = sqlTransaction;
								sqlCommand3.ExecuteNonQuery();
								continue;
							}
							text = "";
							paraDic.Clear();
							text3 = "insert into DIAE_carbonDetail ({0}) values ({1}); ";
							_GetDefaultQueryInfo_Detail(text3, out text, out paraDic, detail);
							SqlCommand sqlCommand4 = new SqlCommand(text, sqlConnection);
							foreach (KeyValuePair<string, string> item4 in paraDic)
							{
								sqlCommand4.Parameters.AddWithValue(item4.Key, item4.Value);
							}
							sqlCommand4.Transaction = sqlTransaction;
							sqlCommand4.ExecuteNonQuery();
						}
						continue;
					}
					foreach (DIAE_carbonDetailMapModel dIAE_CarbonDetailMap in obj.DIAE_CarbonDetailMaps)
					{
						text = "";
						paraDic.Clear();
						text3 = "insert into DIAE_carbonDetail ({0}) values ({1}); ";
						_GetDefaultQueryInfo_Detail(text3, out text, out paraDic, dIAE_CarbonDetailMap);
						SqlCommand sqlCommand5 = new SqlCommand(text, sqlConnection);
						foreach (KeyValuePair<string, string> item5 in paraDic)
						{
							if (item5.Key == "@CarbonId")
							{
								sqlCommand5.Parameters.AddWithValue(item5.Key, num);
							}
							else
							{
								sqlCommand5.Parameters.AddWithValue(item5.Key, item5.Value);
							}
						}
						sqlCommand5.Transaction = sqlTransaction;
						sqlCommand5.ExecuteNonQuery();
					}
					continue;
				}
				paraDic.Clear();
				text2 = "";
				IEnumerable<DIAE_carbonDetailMapModel> enumerable = obj.DIAE_CarbonDetailMaps.Where((DIAE_carbonDetailMapModel a) => a.CarbonId == obj.DIAE_CarbonMap.Id);
				if (enumerable == null)
				{
					continue;
				}
				foreach (DIAE_carbonDetailMapModel item6 in enumerable)
				{
					text = "";
					paraDic.Clear();
					text3 = "insert into DIAE_carbonDetail ({0}) values ({1}); ";
					_GetDefaultQueryInfo_Detail(text3, out text, out paraDic, item6);
					SqlCommand sqlCommand6 = new SqlCommand(text, sqlConnection);
					foreach (KeyValuePair<string, string> item7 in paraDic)
					{
						if (item7.Key == "@CarbonId")
						{
							sqlCommand6.Parameters.AddWithValue(item7.Key, num);
						}
						else
						{
							sqlCommand6.Parameters.AddWithValue(item7.Key, item7.Value);
						}
					}
					sqlCommand6.Transaction = sqlTransaction;
					sqlCommand6.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (InternalTagsDaoException)
		{
			val.IsCompleted = false;
			sqlTransaction?.Rollback();
			throw;
		}
		catch (Exception ex2)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex2.Message.ToString();
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex2.Message);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static IEnumerable<DIAE_carbonDetailMapModel> getDetailbyTime(DateTime stime, DateTime etime, int carbonId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected O, but got Unknown
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected O, but got Unknown
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		IEnumerable<DIAE_carbonDetailMapModel> enumerable2 = null;
		IEnumerable<DIAE_carbonDetailMapModel> enumerable3 = null;
		IList<DIAE_carbonDetailMapModel> list = new List<DIAE_carbonDetailMapModel>();
		DynamicParameters val = new DynamicParameters();
		val.Add("CarbonId", (object)carbonId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select CarbonId,Cast(Convert(varchar(4),Year)+Right('0'+Convert(varchar(2),Month),2) as int) as YM,Year,Month ,Value from DIAE_carbonDetail where CarbonId=@CarbonId ";
			enumerable = SqlMapper.Query<DIAE_carbonDetailMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		DIAE_carbonDetailMapModel val2 = new DIAE_carbonDetailMapModel();
		if (enumerable != null)
		{
			string eMonth = etime.Month.ToString().PadLeft(2, '0');
			string eYear = etime.Year.ToString();
			if (etime.Day == 1 && etime.Hour == 0 && etime.Minute == 0)
			{
				eMonth = ((etime.Month - 1 == 0) ? 12 : (etime.Month - 1)).ToString().PadLeft(2, '0');
			}
			if (etime.Month == 1 && etime.Day == 1 && etime.Hour == 0 && etime.Minute == 0)
			{
				eYear = (etime.Year - 1).ToString();
			}
			enumerable2 = from a in enumerable
				where a.YM >= Convert.ToInt32(stime.Year + stime.Month.ToString().PadLeft(2, '0')) && a.YM <= Convert.ToInt32(eYear + eMonth)
				orderby a.YM
				select a;
			if (enumerable2 != null)
			{
				if (enumerable2.Count() == 0)
				{
					enumerable3 = from a in enumerable
						where a.YM < Convert.ToInt32(stime.Year + stime.Month.ToString().PadLeft(2, '0'))
						orderby a.YM descending
						select a;
					if (enumerable3 == null)
					{
						val2 = new DIAE_carbonDetailMapModel();
						val2.CarbonId = carbonId;
						val2.Year = stime.Year;
						val2.Month = Convert.ToInt16(stime.Month);
						val2.Value = 1m;
						list.Add(val2);
					}
					else if (enumerable3.FirstOrDefault() != null)
					{
						list.Add(enumerable3.FirstOrDefault());
					}
					else
					{
						val2 = new DIAE_carbonDetailMapModel();
						val2.CarbonId = carbonId;
						val2.Year = stime.Year;
						val2.Month = Convert.ToInt16(stime.Month);
						val2.Value = 1m;
						list.Add(val2);
					}
				}
				else
				{
					foreach (DIAE_carbonDetailMapModel obj in enumerable2)
					{
						if (list.Count() == 0)
						{
							list.Add(obj);
						}
						else if ((from a in list
							where a.Value == obj.Value && a.YM <= obj.YM
							orderby a.YM descending
							select a).FirstOrDefault() == null)
						{
							list.Add(obj);
						}
					}
				}
			}
			else
			{
				enumerable3 = from a in enumerable
					where a.YM < Convert.ToInt32(stime.Year + stime.Month.ToString().PadLeft(2, '0'))
					orderby a.YM
					select a;
				if (enumerable3 == null)
				{
					val2 = new DIAE_carbonDetailMapModel();
					val2.CarbonId = carbonId;
					val2.Year = stime.Year;
					val2.Month = Convert.ToInt16(stime.Month);
					val2.Value = 1m;
					list.Add(val2);
				}
				else if (enumerable3.FirstOrDefault() != null)
				{
					list.Add(enumerable3.FirstOrDefault());
				}
				else
				{
					val2 = new DIAE_carbonDetailMapModel();
					val2.CarbonId = carbonId;
					val2.Year = stime.Year;
					val2.Month = Convert.ToInt16(stime.Month);
					val2.Value = 1m;
					list.Add(val2);
				}
			}
		}
		else
		{
			val2 = new DIAE_carbonDetailMapModel();
			val2.CarbonId = carbonId;
			val2.Year = stime.Year;
			val2.Month = Convert.ToInt16(stime.Month);
			val2.Value = 1m;
			list.Add(val2);
		}
		if (list != null)
		{
			list = list.OrderBy((DIAE_carbonDetailMapModel a) => a.YM).ToList();
		}
		return list;
	}

	public static MessageModel BatchCreate(IEnumerable<DIAE_carbonMultiModel> batchInstances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string queryString = "";
		string queryString2 = "";
		string text = "";
		string text2 = "";
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (DIAE_carbonMultiModel batchInstance in batchInstances)
			{
				int num = 0;
				DIAE_carbonMapModel val2 = getObject(batchInstance.DIAE_CarbonMap.Id);
				if (val2 != null)
				{
					text2 = "update DIAE_carbon set {0} where Id=@Id";
					PropertyInfo[] properties = typeof(DIAE_carbonMapModel).GetProperties();
					foreach (PropertyInfo propertyInfo in properties)
					{
						string empty = string.Empty;
						if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "Unm", ignoreCase: true) != 0)
						{
							empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)val2).GetType().GetProperty(propertyInfo.Name).GetValue(val2, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
							if (empty != null)
							{
								text += string.Format("{0}=@{0},", propertyInfo.Name);
								paraDic.Add($"@{propertyInfo.Name}", empty);
							}
						}
					}
					paraDic.Add(string.Format("@{0}", "Id"), val2.Id.ToString());
					text = text.Remove(text.LastIndexOf(','));
					queryString = string.Format(text2, text);
					SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item in paraDic)
					{
						sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
					}
					sqlCommand.Transaction = sqlTransaction;
					sqlCommand.ExecuteNonQuery();
				}
				else
				{
					text2 = "insert into DIAE_carbon ({0}) values ({1});select scope_identity(); ";
					_GetDefaultQueryInfo(text2, out queryString, out paraDic, batchInstance.DIAE_CarbonMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					num = Convert.ToInt32(sqlCommand2.ExecuteScalar());
				}
				IEnumerable<DIAE_carbonDetailMapModel> details = GetDetails(batchInstance.DIAE_CarbonMap.Id);
				if (details != null)
				{
					if (details.Count() != 0)
					{
						foreach (DIAE_carbonDetailMapModel detail in batchInstance.DIAE_CarbonDetailMaps)
						{
							IEnumerable<DIAE_carbonDetailMapModel> source = details.Where((DIAE_carbonDetailMapModel a) => a.Year == detail.Year && a.Month == detail.Month && a.CarbonId == detail.CarbonId);
							if (source.FirstOrDefault() != null)
							{
								text2 = "update DIAE_carbonDetail set {0} where Id=@Id ";
								PropertyInfo[] properties = typeof(DIAE_carbonDetailMapModel).GetProperties();
								foreach (PropertyInfo propertyInfo2 in properties)
								{
									string empty2 = string.Empty;
									if (string.Compare(propertyInfo2.Name, "id", ignoreCase: true) != 0 && string.Compare(propertyInfo2.Name, "YM", ignoreCase: true) != 0)
									{
										empty2 = ((string.Compare(propertyInfo2.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)detail).GetType().GetProperty(propertyInfo2.Name).GetValue(detail, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
										if (empty2 != null)
										{
											text += string.Format("{0}=@{0},", propertyInfo2.Name);
											paraDic.Add($"@{propertyInfo2.Name}", empty2);
										}
									}
								}
								paraDic.Add(string.Format("@{0}", "Id"), source.FirstOrDefault().Id.ToString());
								text = text.Remove(text.LastIndexOf(','));
								queryString = string.Format(text2, text);
								SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
								foreach (KeyValuePair<string, string> item3 in paraDic)
								{
									sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
								}
								sqlCommand3.Transaction = sqlTransaction;
								sqlCommand3.ExecuteNonQuery();
								continue;
							}
							paraDic.Clear();
							text2 = "insert into DIAE_carbonDetail ({0}) values ({1}); ";
							_GetDefaultQueryInfo_Detail(text2, out queryString2, out paraDic, detail);
							SqlCommand sqlCommand4 = new SqlCommand(queryString2, sqlConnection);
							foreach (KeyValuePair<string, string> item4 in paraDic)
							{
								if (item4.Key == "@CarbonId")
								{
									sqlCommand4.Parameters.AddWithValue(item4.Key, num);
								}
								else
								{
									sqlCommand4.Parameters.AddWithValue(item4.Key, item4.Value);
								}
							}
							sqlCommand4.Transaction = sqlTransaction;
							sqlCommand4.ExecuteNonQuery();
						}
						continue;
					}
					foreach (DIAE_carbonDetailMapModel dIAE_CarbonDetailMap in batchInstance.DIAE_CarbonDetailMaps)
					{
						paraDic.Clear();
						text2 = "insert into DIAE_carbonDetail ({0}) values ({1}); ";
						_GetDefaultQueryInfo_Detail(text2, out queryString2, out paraDic, dIAE_CarbonDetailMap);
						SqlCommand sqlCommand5 = new SqlCommand(queryString2, sqlConnection);
						foreach (KeyValuePair<string, string> item5 in paraDic)
						{
							if (item5.Key == "@CarbonId")
							{
								sqlCommand5.Parameters.AddWithValue(item5.Key, num);
							}
							else
							{
								sqlCommand5.Parameters.AddWithValue(item5.Key, item5.Value);
							}
						}
						sqlCommand5.Transaction = sqlTransaction;
						sqlCommand5.ExecuteNonQuery();
					}
					continue;
				}
				foreach (DIAE_carbonDetailMapModel dIAE_CarbonDetailMap2 in batchInstance.DIAE_CarbonDetailMaps)
				{
					paraDic.Clear();
					text2 = "insert into DIAE_carbonDetail ({0}) values ({1}); ";
					_GetDefaultQueryInfo_Detail(text2, out queryString2, out paraDic, dIAE_CarbonDetailMap2);
					SqlCommand sqlCommand6 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item6 in paraDic)
					{
						if (item6.Key == "CarbonId")
						{
							sqlCommand6.Parameters.AddWithValue(item6.Key, num);
						}
						else
						{
							sqlCommand6.Parameters.AddWithValue(item6.Key, item6.Value);
						}
					}
					sqlCommand6.Transaction = sqlTransaction;
					sqlCommand6.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (InternalTagsDaoException)
		{
			val.IsCompleted = false;
			sqlTransaction?.Rollback();
			throw;
		}
		catch (Exception ex2)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex2.Message.ToString();
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex2.Message);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static DIAE_carbonMapModel getObject(int Id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("Id", (object)Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_carbonMapModel val2 = new DIAE_carbonMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select a.*,b.unm from  DIAE_carbon as a left join DIAE_un as  b on a.unitid=b.unid where Id=@Id  ";
		return SqlMapper.Query<DIAE_carbonMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_carbonMultiModel getMultiObject(CarbonDeleteModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		DIAE_carbonMultiModel val = new DIAE_carbonMultiModel();
		DIAE_carbonMapModel dIAE_CarbonMap = new DIAE_carbonMapModel();
		IEnumerable<DIAE_carbonDetailMapModel> dIAE_CarbonDetailMaps = null;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("Id", (object)instance.Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select * from  DIAE_carbon where Id=@Id  ";
			dIAE_CarbonMap = SqlMapper.Query<DIAE_carbonMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			text = "select * from  DIAE_carbonDetail where CarbonId=@Id and Year=@Year  ";
			val2.Add("Year", (object)instance.Year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			dIAE_CarbonDetailMaps = SqlMapper.Query<DIAE_carbonDetailMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		val.DIAE_CarbonMap = dIAE_CarbonMap;
		val.DIAE_CarbonDetailMaps = dIAE_CarbonDetailMaps;
		return val;
	}

	public static MessageModel Create(DIAE_carbonMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string queryString = "";
		string queryString2 = "";
		int num = 0;
		_GetDefaultQueryInfo("insert into DIAE_carbon ({0}) values ({1});select scope_identity(); ", out queryString, out var paraDic, pInstance.DIAE_CarbonMap);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			val.MessagesDesc = num.ToString();
			if (pInstance.DIAE_CarbonDetailMaps != null && pInstance.DIAE_CarbonDetailMaps.Count() > 0)
			{
				foreach (DIAE_carbonDetailMapModel dIAE_CarbonDetailMap in pInstance.DIAE_CarbonDetailMaps)
				{
					dIAE_CarbonDetailMap.CarbonId = num;
					paraDic.Clear();
					_GetDefaultQueryInfo_Detail("insert into DIAE_carbonDetail ({0}) values ({1}); ", out queryString2, out paraDic, dIAE_CarbonDetailMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Modify(DIAE_carbonMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string text = string.Empty;
		string text2 = "";
		string format = "update DIAE_carbon set {0} where Id=@Id";
		PropertyInfo[] properties = typeof(DIAE_carbonMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "Unm", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)pInstance.DIAE_CarbonMap).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance.DIAE_CarbonMap, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					paraDic.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		paraDic.Add(string.Format("@{0}", "Id"), pInstance.DIAE_CarbonMap.Id.ToString());
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			if (pInstance.DIAE_CarbonDetailMaps != null && pInstance.DIAE_CarbonDetailMaps.Count() > 0)
			{
				text2 = string.Format("delete DIAE_carbonDetail where {0}=@{0} and {1}=@{1}", "CarbonId", "Year");
				SqlCommand sqlCommand2 = new SqlCommand(text2, sqlConnection);
				sqlCommand2.Parameters.AddWithValue("@CarbonId", pInstance.DIAE_CarbonMap.Id);
				sqlCommand2.Parameters.AddWithValue("@Year", pInstance.DIAE_CarbonDetailMaps.FirstOrDefault().Year);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
				foreach (DIAE_carbonDetailMapModel dIAE_CarbonDetailMap in pInstance.DIAE_CarbonDetailMaps)
				{
					paraDic.Clear();
					_GetDefaultQueryInfo_Detail("insert into DIAE_carbonDetail ({0}) values ({1});  ", out text2, out paraDic, dIAE_CarbonDetailMap);
					SqlCommand sqlCommand3 = new SqlCommand(text2, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand3.Transaction = sqlTransaction;
					sqlCommand3.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel DeletebyId(int Id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand("delete DIAE_carbon where Id=@Id ", sqlConnection);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		new List<int>();
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			sqlCommand.Parameters.Clear();
			sqlCommand.Parameters.AddWithValue("Id", Id);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Delete(IEnumerable<CarbonDeleteModel> ids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand("delete DIAE_carbonDetail where CarbonId=@Id and Year=@Year", sqlConnection);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		new List<int>();
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (CarbonDeleteModel id in ids)
			{
				sqlCommand.Parameters.Clear();
				sqlCommand.Parameters.AddWithValue("Id", id.Id);
				sqlCommand.Parameters.AddWithValue("Year", id.Year);
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		foreach (int item in ids.Select((CarbonDeleteModel a) => a.Id).Distinct().ToList())
		{
			IEnumerable<DIAE_carbonDetailMapModel> details = GetDetails(item);
			if (details == null)
			{
				DeletebyId(item);
			}
			else if (details.Count() == 0)
			{
				DeletebyId(item);
			}
		}
		return val;
	}

	public static IEnumerable<DIAE_carbonDetailMapModel> GetDetails(int Id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from DIAE_carbonDetail where CarbonId=@Id";
		DynamicParameters val = new DynamicParameters();
		val.Add("Id", (object)Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_carbonDetailMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_carbonDetailMapModel> GetCollectinDetailBy(DIAE_carbonQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "";
		if (qbe.Id != 0)
		{
			val.Add("Id", (object)qbe.Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Id =@Id ";
		}
		if (qbe.Class != 0)
		{
			val.Add("Class", (object)qbe.Class, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Class =@Class ";
		}
		if (!string.IsNullOrEmpty(qbe.Name))
		{
			val.Add("Name", (object)(qbe.Name + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Name like @Name ";
		}
		if (!string.IsNullOrEmpty(qbe.Reference))
		{
			val.Add("Reference", (object)(qbe.Reference + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Reference like  @Reference ";
		}
		if (!string.IsNullOrEmpty(qbe.Remark))
		{
			val.Add("Remark", (object)(qbe.Remark + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Remark like  @Remark ";
		}
		if (qbe.Year != 0)
		{
			val.Add("Year", (object)qbe.Year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And b.Year =@Year ";
		}
		if (qbe.AreaId != 0)
		{
			val.Add("AreaId", (object)qbe.AreaId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.AreaId =@AreaId ";
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "select b.* from DIAE_carbon a left join DIAE_carbonDetail b on  a.Id=b.CarbonId  where 1=1 " + text;
		return SqlMapper.Query<DIAE_carbonDetailMapModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_carbonViewModel> GetCollectin(DIAE_carbonQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_carbonViewModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "";
		if (qbe.Id != 0)
		{
			val.Add("Id", (object)qbe.Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Id =@Id ";
		}
		if (qbe.Class != 0)
		{
			val.Add("Class", (object)qbe.Class, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Class =@Class ";
		}
		if (!string.IsNullOrEmpty(qbe.Name))
		{
			val.Add("Name", (object)(qbe.Name + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Name like @Name ";
		}
		if (!string.IsNullOrEmpty(qbe.Reference))
		{
			val.Add("Reference", (object)(qbe.Reference + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Reference like  @Reference ";
		}
		if (!string.IsNullOrEmpty(qbe.Remark))
		{
			val.Add("Remark", (object)(qbe.Remark + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Remark like  @Remark ";
		}
		if (qbe.Year != 0)
		{
			val.Add("Year", (object)qbe.Year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And b.Year =@Year ";
		}
		if (qbe.AreaId != 0)
		{
			val.Add("AreaId", (object)qbe.AreaId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.AreaId =@AreaId ";
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "select distinct a.*,c.Name as AreaName from DIAE_carbon a left join DIAE_carbonDetail b on  a.Id=b.CarbonId left join DIAE_carbonArea c on a.AreaId=c.Id where 1=1 " + text;
		return SqlMapper.Query<DIAE_carbonViewModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_carbonMapModel> GetCarbons(DIAE_carbonQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_carbonMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "";
		if (qbe.Id != 0)
		{
			val.Add("Id", (object)qbe.Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Id =@Id ";
		}
		if (qbe.Class != 0)
		{
			val.Add("Class", (object)qbe.Class, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Class =@Class ";
		}
		if (!string.IsNullOrEmpty(qbe.Name))
		{
			val.Add("Name", (object)(qbe.Name + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Name like @Name ";
		}
		if (!string.IsNullOrEmpty(qbe.Reference))
		{
			val.Add("Reference", (object)(qbe.Reference + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Reference like  @Reference ";
		}
		if (!string.IsNullOrEmpty(qbe.Remark))
		{
			val.Add("Remark", (object)(qbe.Remark + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Remark like  @Remark ";
		}
		if (qbe.AreaId != 0)
		{
			val.Add("AreaId", (object)qbe.AreaId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.AreaId =@AreaId ";
		}
		if (qbe.HierId != 0)
		{
			val.Add("HierId", (object)qbe.HierId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And b.HierId =@HierId ";
		}
		if (qbe.Hiers != null && qbe.Hiers.Count() > 0)
		{
			val.Add("Hiers", (object)qbe.Hiers, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And b.HierId  in @Hiers ";
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "select distinct a.Id,a.Name from DIAE_carbon a left join DIAE_hierarchyCarbon b on a.id=b.carbonId  where 1=1 " + text;
		return SqlMapper.Query<DIAE_carbonMapModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_carbonViewModel> GetCollectinBy(DIAE_carbonQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_carbonViewModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "";
		if (qbe.Id != 0)
		{
			val.Add("Id", (object)qbe.Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Id =@Id ";
		}
		if (qbe.Class != 0)
		{
			val.Add("Class", (object)qbe.Class, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Class =@Class ";
		}
		if (!string.IsNullOrEmpty(qbe.Name))
		{
			val.Add("Name", (object)(qbe.Name + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Name like @Name ";
		}
		if (!string.IsNullOrEmpty(qbe.Reference))
		{
			val.Add("Reference", (object)(qbe.Reference + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Reference like  @Reference ";
		}
		if (!string.IsNullOrEmpty(qbe.Remark))
		{
			val.Add("Remark", (object)(qbe.Remark + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Remark like  @Remark ";
		}
		if (qbe.Year != 0)
		{
			val.Add("Year", (object)qbe.Year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And b.Year =@Year ";
		}
		if (qbe.AreaId != 0)
		{
			val.Add("AreaId", (object)qbe.AreaId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.AreaId =@AreaId ";
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "select e.*, row_number() OVER(ORDER BY Id) as RowId from  (select distinct a.*,b.Year,c.Name as AreaName from DIAE_carbon a left join DIAE_carbonDetail b on  a.Id=b.CarbonId left join DIAE_carbonArea c on a.AreaId=c.Id where 1=1 " + text + ") as e";
		return SqlMapper.Query<DIAE_carbonViewModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_carbonMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_carbonMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "Unm", ignoreCase: true) == 0)
				{
					continue;
				}
				value = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Detail(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_carbonDetailMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_carbonDetailMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "YM", ignoreCase: true) == 0)
				{
					continue;
				}
				value = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}
}
