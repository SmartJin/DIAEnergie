using System;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

namespace DiaService;

public class UIInternlInputService
{
	private static void _requiredParamsCheck(ChartInternalSaveModel model)
	{
		if (model.tid == 0)
		{
			throw new ArgumentNullException("UIInternlInputSaveName");
		}
	}

	public MessageModel UIInternlInput_SaveName(ChartInternalSaveModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DIAE_shifttagMapModel val2 = DIAE_tagSQLRepository.GetObject(model.tid);
		string text = "";
		string text2 = "";
		if (val2 != null)
		{
			DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(val2.eid);
			string format = "Data Source={0};Initial Catalog={1};Persist Security Info=True;User ID = {2};Password = {3}";
			string format2 = "update {1} set {0} = @value,ts=getdate() {2}";
			string text3 = "update DIAE_rlt set result=@value,ts=getdate() where tid=@tid";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			bool flag = true;
			if (equipmentObject != null)
			{
				string[] array = equipmentObject.pt.Split(';');
				string[] array2 = equipmentObject.fc.Split(';');
				if (array.Length == 3 && array2.Length == 3)
				{
					text4 = ((array2[2] == "") ? array2[1] : (array2[1] + "," + array2[2]));
					text5 = equipmentObject.md;
					text6 = array[1];
					text7 = array[2];
				}
				else
				{
					flag = false;
					val.IsCompleted = false;
				}
				if (flag)
				{
					string[] array3 = val2.reg.Split(';');
					DynamicParameters val3 = new DynamicParameters();
					val3.Add("value", (object)Math.Round(model.value, val2.sc), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val.MessagesDesc = Math.Round(model.value, val2.sc).ToString();
					if (array3.Length == 2 && !DataHandlerCommon.checkFileName_Special(array3[1]))
					{
						text = string.Format(format2, array3[1], array3[0], val2.iuid);
						using (SqlConnection sqlConnection = new SqlConnection(string.Format(format, text4, text5, text6, text7)))
						{
							try
							{
								if (SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, (int?)null, (CommandType?)null) > 0)
								{
									val.IsCompleted = true;
								}
							}
							catch (Exception ex)
							{
								val.MessagesDesc = ex.Message.ToString();
								val.IsCompleted = false;
							}
						}
						if (val.IsCompleted)
						{
							text2 = text3;
							val3 = new DynamicParameters();
							val3.Add("value", (object)Math.Round(model.value, val2.sc), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
							val3.Add("tid", (object)model.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
							val.MessagesDesc = Math.Round(model.value, val2.sc).ToString();
							using SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString);
							try
							{
								if (SqlMapper.Execute((IDbConnection)sqlConnection2, text2, (object)val3, (IDbTransaction)null, (int?)null, (CommandType?)null) > 0)
								{
									val.IsCompleted = true;
								}
							}
							catch (Exception ex2)
							{
								val.MessagesDesc = ex2.Message.ToString();
								val.IsCompleted = false;
							}
						}
					}
				}
				else
				{
					val.IsCompleted = false;
				}
			}
		}
		return val;
	}
}
