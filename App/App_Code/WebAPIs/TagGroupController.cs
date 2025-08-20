using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain;
using Lib.Domain.ViewModels.WebApi;

namespace WebAPIs;

public class TagGroupController : DiaApiBase
{
	private readonly TagGroupService _tagGroupService;

	public TagGroupController()
	{
		_tagGroupService = new TagGroupService();
	}

	public HttpResponseMessage Get()
	{
		try
		{
			IEnumerable<DIAE_tag_group> allTagGroups = _tagGroupService.GetAllTagGroups();
			return GetSucceHttpResponseMessage(allTagGroups);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "Get All Tag Group Error");
		}
	}

	public HttpResponseMessage Get(int id)
	{
		try
		{
			TagGroupViewModel tagGroupDetail = _tagGroupService.GetTagGroupDetail(id);
			return GetSucceHttpResponseMessage<TagGroupViewModel>(tagGroupDetail);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "Get Tag Group Error");
		}
	}

	public HttpResponseMessage Post([FromBody] DIAE_tag_group tagGroup)
	{
		if (tagGroup != null && !string.IsNullOrEmpty(tagGroup.name) && tagGroup.DIAE_tag_group_map != null && tagGroup.DIAE_tag_group_map.Count > 0)
		{
			try
			{
				_tagGroupService.CreateTagGroup(tagGroup);
			}
			catch (DuplicateNameException ex)
			{
				return GetFailHttpResponseMessage(HttpStatusCode.Conflict, ex.Message);
			}
			catch (Exception ex2)
			{
				DiaExcUtil.LogException(ex2);
				return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex2.Message);
			}
			return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
		}
		return GetFailHttpResponseMessage(HttpStatusCode.BadRequest, "Parameter Required.");
	}

	public HttpResponseMessage Put(int id, [FromBody] DIAE_tag_group tagGroup)
	{
		if (id != 0 && tagGroup != null && !string.IsNullOrEmpty(tagGroup.name) && tagGroup.DIAE_tag_group_map != null && tagGroup.DIAE_tag_group_map.Count > 0)
		{
			try
			{
				_tagGroupService.UpdateTagGroup(id, tagGroup);
			}
			catch (Exception ex)
			{
				DiaExcUtil.LogException(ex);
				return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex.Message);
			}
			return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
		}
		return GetFailHttpResponseMessage(HttpStatusCode.BadRequest, "Parameter Required.");
	}

	public HttpResponseMessage Delete(string id)
	{
		try
		{
			_tagGroupService.DeleteTagGroupByName(id);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex.Message);
		}
		return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
	}
}
