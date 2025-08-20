using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain;
using Lib.Domain.MessageModels;

namespace WebApi;

public class MappingController : DiaApiBase
{
	private readonly MappingService _MappingService;

	public MappingController()
	{
		_MappingService = new MappingService();
	}

	[HttpGet]
	public HttpResponseMessage Get(string id)
	{
		MappingQbe pQbe = DataHandlerCommon.ConvertToJsonObject<MappingQbe>(id);
		try
		{
			IEnumerable<MappingList> collectionBy = _MappingService.GetCollectionBy(pQbe);
			return GetSucceHttpResponseMessage(collectionBy);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "Get Error");
		}
	}

	[HttpGet]
	public HttpResponseMessage GetDIAE_stsObject()
	{
		try
		{
			DIAE_sts giverObjs = DIAE_stsSQLRepository.GetObject();
			return GetSucceHttpResponseMessage<DIAE_sts>(giverObjs);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "GetDIAE_stsObject Error");
		}
	}

	[HttpGet]
	public HttpResponseMessage SetDIAE_stsObject()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		try
		{
			MessageModel val = new MessageModel();
			val.IsCompleted = false;
			val = DIAE_stsSQLRepository.Modify(new DIAE_sts
			{
				tin = "0"
			});
			return GetSucceHttpResponseMessage<MessageModel>(val);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "SetDIAE_stsObject Error");
		}
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	public void Delete(int id)
	{
	}
}
