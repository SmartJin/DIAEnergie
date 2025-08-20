using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class HandlerUDFile : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		string text = context.Request.QueryString["api"] ?? string.Empty;
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text2 = DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies.Get("token").Value);
		string text3 = context.Request.QueryString["HtmlId"] ?? string.Empty;
		string pJsonString = context.Request.QueryString["data"] ?? string.Empty;
		string text4 = context.Request.QueryString["csrftoken"] ?? string.Empty;
		string value = HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken").Value;
		if (!"SaveVideoFile;SaveFlashFile;SaveButtonFile;SaveMapFile;SavePerformanceExcel".Contains(text))
		{
			string[] array = text4.Split(':');
			AntiForgery.Validate(array[0], array[1]);
		}
		else if (value != text4)
		{
			throw new Exception("csrf token invalid");
		}
		if (text3.Trim() != "")
		{
			string[] array2 = text3.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('_');
				string message = string.Format("{0} : {1}", DaoConst.invalidParameter, "htmlid");
				if (array3.Length == 2)
				{
					if (!(array3[0].ToLower() != "resize"))
					{
						int result = 0;
						if (!int.TryParse(array3[1], out result))
						{
							throw new Exception(message);
						}
						continue;
					}
					throw new Exception(message);
				}
				throw new Exception(message);
			}
		}
		string kidValue = DaoConst.KidValue;
		if (text2 == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		HttpFileCollection files = context.Request.Files;
		MessageModel val = new MessageModel();
		ErrorMessageModel val2 = new ErrorMessageModel();
		string text5 = "";
		string text6 = "";
		string pError = "";
		string text7 = DataHandlerCommon.GetWebConfigSetting("APPath", out pError);
		string text8 = "";
		switch (text)
		{
		case "SavePerformanceExcel":
		{
			text5 = "csv|CSV|xls|XLS|xlsx|XLSX";
			if (files.Count > 0 && files[0].ContentLength > 0)
			{
				text6 = Path.GetExtension(files[0].FileName).Replace(".", "");
				if (!text5.Split('|').Contains(text6))
				{
					throw new Exception(" Invalid extension");
				}
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			HttpPostedFile httpPostedFile = files.Get(0);
			string fileName = Path.GetFileName(httpPostedFile.FileName);
			string text9 = DataHandlerCommon.GetWebConfigSetting("APPath", out pError) + "UploadFile\\CSV\\";
			_ = text9 + fileName;
			if (!Directory.Exists(text9))
			{
				Directory.CreateDirectory(text9);
			}
			httpPostedFile.SaveAs(text9 + fileName);
			val2.msg = httpPostedFile.FileName;
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val2));
			context.Response.End();
			break;
		}
		case "SaveMapFile":
		{
			DIAE_udMapModel val3 = DataHandlerCommon.ConvertToJsonObject<DIAE_udMapModel>(pJsonString);
			if (val3 == null)
			{
				context.Response.End();
			}
			val.IsCompleted = true;
			val.MessagesDesc = "";
			text5 = "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG";
			if (files.Count > 0 && files[0].ContentLength > 0)
			{
				text6 = Path.GetExtension(files[0].FileName).Replace(".", "");
				if (!text5.Split('|').Contains(text6))
				{
					throw new Exception(" Invalid extension");
				}
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			text8 = "";
			string html = "";
			if (files.Count > 0)
			{
				foreach (string file in context.Request.Files)
				{
					_ = context.Request.Files[file];
					text8 = Path.GetFileName(files[0].FileName);
					if (!(files[0].FileName != ""))
					{
						continue;
					}
					text7 = text7 + "UploadFile\\IMG\\" + val3.hid + text8;
					html = "url(\"UploadFile/IMG/" + val3.hid + text8 + "\")";
					try
					{
						if (File.Exists(text7))
						{
							File.Delete(text7);
						}
						files[0].SaveAs(text7);
					}
					catch (Exception ex2)
					{
						val.IsCompleted = false;
						val.MessagesDesc = ex2.Message.ToString();
					}
				}
			}
			if (files.Count > 0)
			{
				val.MessagesDesc = files[0].ContentLength.ToString();
			}
			DIAE_udMapModel val4 = DIAE_udSQLRepository.GetObject(val3.hid, kidValue);
			if (val4 != null)
			{
				if (val4.hid != "")
				{
					val4.tid = val3.tid;
					val4.udnm = val3.udnm;
					val4.cm = val3.cm;
					val4.ts = DateTime.Now;
					val4.udtp = val3.udtp;
					if (val4.html != "")
					{
						val4.html = html;
					}
					val = DIAE_udSQLRepository.Modify(val4);
				}
			}
			else
			{
				val4 = new DIAE_udMapModel();
				val4.hid = val3.hid;
				val4.pgid = val3.pgid;
				val4.tp = val3.tp;
				val4.maphtml = "";
				val4.udtp = val3.udtp;
				val4.kid = kidValue;
				val4.iz = val3.iz;
				val4.iw = val3.iw;
				val4.ih = val3.ih;
				val4.ft = 0;
				val4.fc = 0;
				val4.ct = val3.ct;
				val4.cl = val3.cl;
				val4.tid = val3.tid;
				val4.udnm = val3.udnm;
				val4.cm = val3.cm;
				val4.ts = DateTime.Now;
				val4.udtp = val3.udtp;
				val4.html = html;
				val4.fre = 0;
				val4.kl = "";
				val = DIAE_udSQLRepository.Create(val4);
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
			break;
		}
		case "SaveButtonFile":
			val.IsCompleted = true;
			val.MessagesDesc = "";
			text5 = "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF";
			if (files.Count > 0 && files[0].ContentLength > 0)
			{
				text6 = Path.GetExtension(files[0].FileName).Replace(".", "");
				if (!text5.Split('|').Contains(text6))
				{
					throw new Exception(" Invalid extension");
				}
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			foreach (string file2 in context.Request.Files)
			{
				_ = context.Request.Files[file2];
				text8 = Path.GetFileName(files[0].FileName);
				if (!(files[0].FileName != ""))
				{
					continue;
				}
				text7 = text7 + "UploadFile\\IMG\\" + text3 + text8;
				try
				{
					if (File.Exists(text7))
					{
						File.Delete(text7);
					}
					files[0].SaveAs(text7);
				}
				catch (Exception ex3)
				{
					val.IsCompleted = false;
					val.MessagesDesc = ex3.Message.ToString();
				}
			}
			if (files.Count > 0)
			{
				val.MessagesDesc = files[0].ContentLength.ToString();
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
			break;
		case "SaveNoteFile":
			val.IsCompleted = true;
			val.MessagesDesc = "";
			text5 = "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF";
			if (files.Count > 0 && files[0].ContentLength > 0)
			{
				text6 = Path.GetExtension(files[0].FileName).Replace(".", "");
				if (!text5.Split('|').Contains(text6))
				{
					throw new Exception(" Invalid extension");
				}
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			foreach (string file3 in context.Request.Files)
			{
				_ = context.Request.Files[file3];
				text8 = Path.GetFileName(files[0].FileName);
				if (!(files[0].FileName != ""))
				{
					continue;
				}
				text7 = text7 + "UploadFile\\IMG\\" + text3 + text8;
				try
				{
					if (File.Exists(text7))
					{
						File.Delete(text7);
					}
					files[0].SaveAs(text7);
				}
				catch (Exception ex4)
				{
					val.IsCompleted = false;
					val.MessagesDesc = ex4.Message.ToString();
				}
			}
			if (files.Count > 0)
			{
				val.MessagesDesc = files[0].ContentLength.ToString();
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
			break;
		case "SaveFlashFile":
			val.IsCompleted = true;
			val.MessagesDesc = "";
			text5 = "SWF|swf";
			if (files.Count > 0 && files[0].ContentLength > 0)
			{
				text6 = Path.GetExtension(files[0].FileName).Replace(".", "");
				if (!text5.Split('|').Contains(text6))
				{
					throw new Exception(" Invalid extension");
				}
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			foreach (string file4 in context.Request.Files)
			{
				_ = context.Request.Files[file4];
				text8 = Path.GetFileName(files[0].FileName);
				if (!(files[0].FileName != ""))
				{
					continue;
				}
				text7 = text7 + "UploadFile\\SWF\\" + text3 + text8;
				try
				{
					if (File.Exists(text7))
					{
						File.Delete(text7);
					}
					files[0].SaveAs(text7);
				}
				catch (Exception ex5)
				{
					val.IsCompleted = false;
					val.MessagesDesc = ex5.Message.ToString();
				}
			}
			if (files.Count > 0)
			{
				val.MessagesDesc = files[0].ContentLength.ToString();
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
			break;
		case "SaveVideoFile":
			val.IsCompleted = true;
			val.MessagesDesc = "";
			text5 = "MPEG-4|mp4";
			if (files.Count > 0 && files[0].ContentLength > 0)
			{
				text6 = Path.GetExtension(files[0].FileName).Replace(".", "");
				if (!text5.Split('|').Contains(text6))
				{
					throw new Exception(" Invalid extension");
				}
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			foreach (string file5 in context.Request.Files)
			{
				_ = context.Request.Files[file5];
				text8 = Path.GetFileName(files[0].FileName);
				if (!(files[0].FileName != ""))
				{
					continue;
				}
				text7 = text7 + "UploadFile\\MP4\\" + text3 + text8;
				try
				{
					if (File.Exists(text7))
					{
						File.Delete(text7);
					}
					files[0].SaveAs(text7);
				}
				catch (Exception ex)
				{
					val.IsCompleted = false;
					val.MessagesDesc = ex.Message.ToString();
				}
			}
			if (files.Count > 0)
			{
				val.MessagesDesc = files[0].ContentLength.ToString();
			}
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
			break;
		}
	}
}
