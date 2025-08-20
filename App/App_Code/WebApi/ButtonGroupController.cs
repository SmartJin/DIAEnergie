using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain;

namespace WebApi;

public class ButtonGroupController : DiaApiBase
{
	private readonly ButtonGroupService _buttonGroupService;

	public ButtonGroupController()
	{
		_buttonGroupService = new ButtonGroupService();
	}

	public HttpResponseMessage Get()
	{
		try
		{
			IEnumerable<DIAE_ud_src_btn_group> allButtonGroups = _buttonGroupService.GetAllButtonGroups();
			return GetSucceHttpResponseMessage(allButtonGroups);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "Get All SrcButton Group Error");
		}
	}

	public HttpResponseMessage Get(string id)
	{
		try
		{
			DIAE_ud_src_btn_group buttonGroupByName = _buttonGroupService.GetButtonGroupByName(id);
			return GetSucceHttpResponseMessage<DIAE_ud_src_btn_group>(buttonGroupByName);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "Get Tag Group Error");
		}
	}

	public HttpResponseMessage Post([FromBody] DIAE_ud_src_btn_group btnGroup)
	{
		try
		{
			if (string.IsNullOrEmpty(btnGroup.name))
			{
				throw new ArgumentNullException();
			}
			_buttonGroupService.CreateButtonGroup(btnGroup);
		}
		catch (DuplicateNameException ex)
		{
			return GetFailHttpResponseMessage(HttpStatusCode.Conflict, ex.Message);
		}
		catch (ArgumentNullException)
		{
			return GetFailHttpResponseMessage(HttpStatusCode.BadRequest, "Need Group Name.");
		}
		catch (Exception ex3)
		{
			DiaExcUtil.LogException(ex3);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex3.Message);
		}
		return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
	}

	public HttpResponseMessage Put(int id, [FromBody] DIAE_ud_src_btn_group tagGroup)
	{
		return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
	}

	public HttpResponseMessage Delete(int id)
	{
		try
		{
			if (id == 0)
			{
				throw new ArgumentNullException();
			}
			DIAE_ud_src_btn_groupSQLRepository.Delete(id);
		}
		catch (ArgumentNullException)
		{
			return GetFailHttpResponseMessage(HttpStatusCode.BadRequest, "Invalid Group Info.");
		}
		catch (Exception ex2)
		{
			DiaExcUtil.LogException(ex2);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex2.Message);
		}
		return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
	}
}
