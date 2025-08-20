using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class DiaPgplayController : DiaApiBase
{
	public HttpResponseMessage Get()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		try
		{
			DIAE_pgplayQbeModel qbeObj = new DIAE_pgplayQbeModel
			{
				kid = currentKid,
				OrderBy = "uid, idx"
			};
			IEnumerable<DIAE_pgplay> collectionBy = new DIAE_pgplaySQLRepository().GetCollectionBy((GenericQbeModel)(object)qbeObj);
			return convertSuccessJson(JsonConvert.SerializeObject((object)collectionBy));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	public HttpResponseMessage GetJsonByUserID(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		try
		{
			DIAE_pgplayQbeModel qbeObj = new DIAE_pgplayQbeModel
			{
				kid = currentKid,
				uid = id,
				OrderBy = "idx"
			};
			IEnumerable<DIAE_pgplay> collectionBy = new DIAE_pgplaySQLRepository().GetCollectionBy((GenericQbeModel)(object)qbeObj);
			return convertSuccessJson(JsonConvert.SerializeObject((object)collectionBy));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	public HttpResponseMessage GetJsonByUserName(string id)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		try
		{
			DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(id);
			if (val == null)
			{
				return convertSuccessJson(defaultEmptyJson);
			}
			if (val.uid == 0)
			{
				return convertSuccessJson(defaultEmptyJson);
			}
			DIAE_pgplayQbeModel qbeObj = new DIAE_pgplayQbeModel
			{
				kid = currentKid,
				uid = val.uid,
				OrderBy = "idx"
			};
			IEnumerable<DIAE_pgplay> collectionBy = new DIAE_pgplaySQLRepository().GetCollectionBy((GenericQbeModel)(object)qbeObj);
			return convertSuccessJson(JsonConvert.SerializeObject((object)collectionBy));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	public void Post([FromBody] string value)
	{
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	public void Delete(int id)
	{
	}
}
