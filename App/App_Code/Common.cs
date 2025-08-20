using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using DiaConst;
using Lib.Domain.MapModels;

public class Common
{
	public static string ConnConfig = DaoConst.ConnString;

	private static string error = "";

	public static OPCUAEndpointMapModel convertToEndpoint(string server)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OPCUAEndpointMapModel val = new OPCUAEndpointMapModel();
		string[] array = HttpUtility.UrlDecode(server).Split('[');
		string appName = ((array.Length == 3) ? array[0] : "");
		string[] array2 = ((array.Length == 3) ? array[1].Replace("]", "") : "").Split(':');
		val.AppName = appName;
		val.secM = array2[1];
		val.secU = array2[1];
		return val;
	}

	public static bool GetDaysOfWeeks(int year, int index, out DateTime first, out DateTime last)
	{
		first = DateTime.MinValue;
		last = DateTime.MinValue;
		if (year >= 1700 && year <= 9999)
		{
			if (index >= 1 && index <= 53)
			{
				DateTime dateTime = new DateTime(year, 1, 1);
				DateTime dateTime2 = new DateTime(year + 1, 1, 1).AddMilliseconds(-1.0);
				int num = 0;
				if (Convert.ToInt32(dateTime.DayOfWeek.ToString("d")) > 0)
				{
					num = Convert.ToInt32(dateTime.DayOfWeek.ToString("d"));
				}
				if (num == 7)
				{
					num = 0;
				}
				if (index == 1)
				{
					first = dateTime;
					if (num == 6)
					{
						last = first;
					}
					else
					{
						last = dateTime.AddDays(6 - num);
					}
				}
				else
				{
					first = dateTime.AddDays(7 - num + (index - 2) * 7);
					last = first.AddDays(6.0);
					if (last > dateTime2)
					{
						last = dateTime2;
					}
				}
				if (first > dateTime2)
				{
					return false;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public static int GetWeekAmount(int year)
	{
		DateTime time = new DateTime(year, 12, 31);
		return new GregorianCalendar().GetWeekOfYear(time, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
	}

	public static int GetWeekNum(DateTime st)
	{
		return new GregorianCalendar().GetWeekOfYear(st, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Sunday);
	}

	public static DataTable ConvertToDataTable<t>(List<t> data, string strTableName)
	{
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(t));
		DataTable dataTable = new DataTable();
		foreach (PropertyDescriptor item in properties)
		{
			dataTable.Columns.Add(item.Name, Nullable.GetUnderlyingType(item.PropertyType) ?? item.PropertyType);
		}
		foreach (t datum in data)
		{
			DataRow dataRow = dataTable.NewRow();
			foreach (PropertyDescriptor item2 in properties)
			{
				dataRow[item2.Name] = item2.GetValue(datum) ?? DBNull.Value;
			}
			dataTable.Rows.Add(dataRow);
		}
		dataTable.TableName = strTableName;
		return dataTable;
	}

	public static string GetSelectList(ListBox v_lb_obj, string v_type)
	{
		string text = "";
		for (int i = 0; i < v_lb_obj.Items.Count; i++)
		{
			if (v_lb_obj.Items[i].Selected)
			{
				text = ((!v_type.Equals("ID")) ? (text + v_lb_obj.Items[i].Text + ",") : (text + v_lb_obj.Items[i].Value + ","));
			}
		}
		if (text.Length > 0)
		{
			text = text.Remove(text.Length - 1);
		}
		return text;
	}

	public static string GetCheckedList(CheckBoxList v_lb_obj, string v_type)
	{
		string text = "";
		for (int i = 0; i < v_lb_obj.Items.Count; i++)
		{
			if (v_lb_obj.Items[i].Selected)
			{
				text = ((!v_type.Equals("ID")) ? (text + v_lb_obj.Items[i].Text + ";") : (text + v_lb_obj.Items[i].Value + ";"));
			}
		}
		if (text.Length > 0)
		{
			text = text.Remove(text.Length - 1);
		}
		return text;
	}

	public static string _GetEquipName(string EID)
	{
		string pSql = "select eqnm from DIAE_eq where eid=" + _Addquotation(EID);
		return ADODBInterface.GetData(ConnConfig, pSql, out error);
	}

	public static bool ByteArrayCompare(byte[] a1, byte[] a2)
	{
		if (a1.Length != a2.Length)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < a1.Length)
			{
				if (a1[num] != a2[num])
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static string GetWebPort(out string pError)
	{
		string result = "";
		pError = "";
		try
		{
			DirectoryEntry directoryEntry = new DirectoryEntry("IIS://localhost/W3SVC");
			if (directoryEntry != null)
			{
				foreach (DirectoryEntry child in directoryEntry.Children)
				{
					writeLog("GetWebPort", child.SchemaClassName + "-" + child.Name);
					if (child.SchemaClassName == "IIsWebServer" && child.Name == "1")
					{
						result = child.Properties["ServerBindings"].Value.ToString().Split(':')[1];
					}
				}
			}
		}
		catch (Exception ex)
		{
			pError = ex.Message;
			writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
		return result;
	}

	public static void SetWebPort(string pPort, out string pError)
	{
		pError = "";
		try
		{
			string webPort = GetWebPort(out pError);
			DirectoryEntry directoryEntry = new DirectoryEntry("IIS://localhost/W3SVC");
			if (directoryEntry == null)
			{
				return;
			}
			foreach (DirectoryEntry child in directoryEntry.Children)
			{
				if (child.SchemaClassName == "IIsWebServer")
				{
					string text = child.Properties["ServerBindings"].Value.ToString();
					char[] separator = new char[1] { ':' };
					string[] array = text.Split(separator);
					if (array[1] == webPort)
					{
						child.Properties["ServerBindings"].Value = array[0] + ":" + pPort + ":" + array[2];
						child.CommitChanges();
					}
				}
			}
		}
		catch (Exception ex)
		{
			pError = ex.Message;
			writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
	}

	public static string _GetEQNM(string EQID)
	{
		string pSql = "select eqnm from DIAE_eq where del <>'1' and eid =" + _Addquotation(EQID);
		return ADODBInterface.GetData(ConnConfig, pSql, out error);
	}

	public static string _GetWorkDate(string strDate, int i)
	{
		int num = i;
		DateTime dateTime = Convert.ToDateTime(strDate);
		while (ADODBInterface.GetData(ConnConfig, "select ts from DIAE_hd where ts between " + _Addquotation(dateTime.AddDays(num).ToString("yyyy/MM/dd") + " 00:00:00") + " and " + _Addquotation(dateTime.AddDays(num).ToString("yyyy/MM/dd") + " 23:59:59"), out error) != "")
		{
			num--;
		}
		return dateTime.AddDays(num).ToString("yyyy/MM/dd");
	}

	public static int _GetMonthHolidayDays(string year, string month)
	{
		int num = 0;
		num = DateTime.DaysInMonth(Convert.ToInt16(year), Convert.ToInt16(month));
		string pSql = "select * from DIAE_hd where ts between '" + year + "-" + month.PadLeft(2, '0') + "-01 00:00:00' and '" + year + "-" + month.PadLeft(2, '0') + "-" + num + " 23:59:59' ";
		return ADODBInterface.OpenDataTable(ConnConfig, pSql, out error).Rows.Count;
	}

	public static string _Power_Unit(string fieldname)
	{
		string text = "";
		return fieldname switch
		{
			"thdia" => "%", 
			"thdic" => "%", 
			"thdib" => "%", 
			"sc" => "KVA", 
			"sb" => "KVA", 
			"sa" => "KVAR", 
			"ie" => "I", 
			"ib" => "I", 
			"ia" => "I", 
			"thdvc" => "%", 
			"ic" => "I", 
			"thdva" => "%", 
			"thdvb" => "%", 
			"vc" => "V", 
			"va" => "V", 
			"pet_exp" => "KWH", 
			"vb" => "V", 
			"pc" => "KW", 
			"st" => "KVA", 
			"pa" => "KW", 
			"pb" => "KW", 
			"pfb" => "NULL", 
			"pfc" => "NULL", 
			"qt" => "KVAR", 
			"pfa" => "NULL", 
			"pft" => "NULL", 
			"pt" => "KW", 
			"qb" => "KVAR", 
			"qa" => "KVA", 
			"pet_imp" => "KWH", 
			"qc" => "KVAR", 
			_ => "NULL", 
		};
	}

	public static int _Power_SC(string fieldname)
	{
		int num = 0;
		return fieldname switch
		{
			"thdia" => 0, 
			"thdic" => 0, 
			"thdib" => 0, 
			"sc" => 0, 
			"sb" => 0, 
			"sa" => 0, 
			"ie" => 0, 
			"ib" => 0, 
			"ia" => 0, 
			"thdvc" => 0, 
			"ic" => 0, 
			"thdva" => 0, 
			"thdvb" => 0, 
			"vc" => 0, 
			"va" => 0, 
			"pet_exp" => 0, 
			"vb" => 0, 
			"pc" => 0, 
			"st" => 0, 
			"pa" => 0, 
			"pb" => 0, 
			"pfb" => 0, 
			"pfc" => 0, 
			"qt" => 0, 
			"pfa" => 0, 
			"pft" => 0, 
			"pt" => 0, 
			"qb" => 0, 
			"qa" => 0, 
			"pet_imp" => 0, 
			"qc" => 0, 
			_ => 0, 
		};
	}

	public static string[] _POWER_MD()
	{
		return new string[1] { "DPM-C530A" };
	}

	public static string[] _GetCHName()
	{
		return new string[3] { "LAN/#6699CC", "Series/#cc9900", "QLink/#0087DC" };
	}

	public static string[] _GetEQName()
	{
		return new string[30]
		{
			"EMS/icon-server", "ICS/icon-ics", "DVP/icon-dvp", "VFD/icon-vfd", "Meter/icon-meter", "IFD/icon-ifd", "MeterSND/icon-meterSND", "MeterARCH/icon-meterARCH", "MeterACREL/icon-meterACREL", "MeterPM3000/icon-meterPM3000",
			"MeterOth/icon-meterOth", "MeterSFR/icon-meterSFR", "MeterACU/icon-meterACU", "HMI/icon-hmi", "WaterEMS/icon-waterEMS", "MeterSOCOMEC/icon-meterSOCOMEC", "MeterYW/icon-meterYW", "MeterAPP/icon-meterAPP", "Visual/icon-none", "Modbus/icon-none",
			"OPCC/icon-none", "Robot/icon-none", "ServCNC/icon-none", "DeltaCNC/icon-none", "DB/icon-none", "DIALink/icon-none", "DIALDev/icon-none", "MeterWifi/icon-meter", "DIACloud/icon-none", "OPCUAC/icon-none"
		};
	}

	public static string[] _GetEmp(string _input)
	{
		string[] array = new string[7];
		string text = "";
		DataTable dataTable = new DataTable();
		text = "select unm,pw,cnm,mp,em,ul from DIAE_us where unm =" + _Addquotation(_input);
		dataTable = ADODBInterface.OpenDataTable(ConnConfig, text, out error);
		if (dataTable.Rows.Count > 0)
		{
			array[0] = dataTable.Rows[0]["UNM"].ToString();
			array[1] = dataTable.Rows[0]["PW"].ToString();
			array[2] = dataTable.Rows[0]["CNM"].ToString();
			array[3] = dataTable.Rows[0]["MP"].ToString();
			array[4] = dataTable.Rows[0]["EM"].ToString();
			array[5] = dataTable.Rows[0]["UL"].ToString();
		}
		return array;
	}

	public static void writeLog(string ProgramName, string _Message)
	{
		try
		{
			int num = DateTime.Now.Year * 10000 + DateTime.Now.Month * 100 + DateTime.Now.Day;
			string logpath = DiaAppConfMgr.Logpath;
			string text = DiaAppConfMgr.Webversion;
			if (text == "XXXX")
			{
				text = "Test";
			}
			string path = logpath + text + "_" + ProgramName + num + ".log";
			StreamWriter streamWriter = (File.Exists(path) ? File.AppendText(path) : new StreamWriter(path));
			streamWriter.WriteLine(DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + " " + _Message);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			_ = ex.Message;
		}
	}

	public static string _Addquotation(string _Temp)
	{
		return "'" + _Temp.Replace("'", "''") + "'";
	}

	public void EmphasizeColumn(WebControl v_obj)
	{
		v_obj.Focus();
		v_obj.BackColor = Color.LightYellow;
		if (v_obj.ToString().EndsWith("TextBox"))
		{
			((TextBox)v_obj).Text = "";
		}
		else if (v_obj.ID.EndsWith("DropDownList"))
		{
			((DropDownList)v_obj).SelectedIndex = -1;
		}
		else if (v_obj.ID.EndsWith("ListBox"))
		{
			((ListBox)v_obj).SelectedIndex = -1;
		}
	}

	public static bool _ChkAuth(string _NTAccount)
	{
		bool flag = false;
		if (_GetEmp(_NTAccount)[0] == null)
		{
			return false;
		}
		return true;
	}

	public static bool _SendEmail(string _FromEmail, string _FromName, string _ToEmail, string _ToName, string _Subject, string _EmailBody, bool _IsBodyHtml, string[] _Attachments, string _EmailServer, string _LoginName, string _LoginPassword, string _CCName, string _CCEmail, bool _enableSSL, string _port, out string error)
	{
		string[] array = _ToEmail.Split(';');
		error = "";
		try
		{
			MailMessage mailMessage = new MailMessage();
			mailMessage.From = new MailAddress(_FromEmail, _FromName);
			for (int i = 0; i <= array.Length - 1; i++)
			{
				mailMessage.To.Add(new MailAddress(array[i], array[i]));
				mailMessage.CC.Add(new MailAddress(array[i], array[i]));
			}
			mailMessage.Subject = _Subject;
			mailMessage.Body = _EmailBody;
			mailMessage.IsBodyHtml = _IsBodyHtml;
			if (_Attachments != null && _Attachments.Length != 0)
			{
				foreach (string fileName in _Attachments)
				{
					mailMessage.Attachments.Add(new Attachment(fileName));
				}
			}
			SmtpClient smtpClient = new SmtpClient(_EmailServer);
			smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			NetworkCredential credentials = new NetworkCredential(_LoginName, _LoginPassword);
			smtpClient.UseDefaultCredentials = false;
			smtpClient.EnableSsl = _enableSSL;
			smtpClient.Port = Convert.ToInt16((_port == "") ? "25" : _port);
			smtpClient.Credentials = credentials;
			smtpClient.Send(mailMessage);
			mailMessage.Dispose();
		}
		catch (Exception ex)
		{
			error = ex.Message;
			writeLog("SendMail", error);
			return false;
		}
		return true;
	}

	public static string _AsrtMsgFmt_(string sql, string info = "")
	{
		if (string.IsNullOrEmpty(sql))
		{
			return "";
		}
		return $"[SQL]: {sql}\n[INFO]: {info}";
	}
}
