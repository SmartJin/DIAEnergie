using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;

public class DiaMediaController : DiaApiBase
{
	private string errMsgTemplate = "[DiaMedia - {0}] Invalid Json String";

	public HttpResponseMessage GetImageFileList()
	{
		string pError = string.Empty;
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("APPath", out pError);
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(webConfigSetting))
		{
			return convertFailJson(pError);
		}
		try
		{
			string[] files = Directory.GetFiles(Path.Combine(webConfigSetting, "UploadFile\\IMG\\"));
			for (int i = 0; i < files.Length; i++)
			{
				list.Add(new FileInfo(files[i]).Name);
			}
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(list);
		return convertSuccessJson(jsonFormat);
	}
}
