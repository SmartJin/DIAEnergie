using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;
using DiaConst;
using Lib.Domain.MessageModels;
using Lib.Domain.TimeModels;

public class DiaApiBase : ApiController
{
	protected string currentKid = DaoConst.KidValue;

	protected string defaultEmptyJson = "{}";

	protected string defaultEmptyArray = "[]";

	protected string defaultTimeFormat = "yyyy-MM-dd HH:mm:ss";

	private string jsonHeader = "application/json";

	private string textHeader = "text/html";

	protected HttpResponseMessage convertSuccessJson(string jsonFormat)
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
		httpResponseMessage.Content = new StringContent(jsonFormat);
		httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue(jsonHeader);
		return httpResponseMessage;
	}

	protected HttpResponseMessage convertSuccessText(string jsonFormat)
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
		httpResponseMessage.Content = new StringContent(jsonFormat);
		httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue(textHeader);
		return httpResponseMessage;
	}

	protected HttpResponseMessage convertFailJson(string exceptionMessage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		MessageModel pValue = new MessageModel
		{
			IsCompleted = false,
			MessagesDesc = exceptionMessage
		};
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
		httpResponseMessage.Content = new StringContent(DataHandlerCommon.ConvertToJsonString(pValue));
		httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue(jsonHeader);
		return httpResponseMessage;
	}

	protected HttpResponseMessage GetSucceHttpResponseMessage<T>(T giverObjs)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		return new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = (HttpContent)(object)new ObjectContent<T>(giverObjs, (MediaTypeFormatter)new JsonMediaTypeFormatter())
		};
	}

	protected HttpResponseMessage GetFailHttpResponseMessage(HttpStatusCode statusCode, string msg)
	{
		return new HttpResponseMessage(statusCode)
		{
			Content = new StringContent(msg)
		};
	}

	protected HttpResponseMessage GetCurrentTime()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		try
		{
			TimeModel pValue = new TimeModel
			{
				currentTime = DataHandlerDBCommon.GetCurrentTime().ToString(defaultTimeFormat)
			};
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}
}
