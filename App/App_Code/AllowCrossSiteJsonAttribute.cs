using System.Web.Http.Filters;

public class AllowCrossSiteJsonAttribute : ActionFilterAttribute
{
	public override void OnActionExecuted(HttpActionExecutedContext actionExcutedContext)
	{
		if (actionExcutedContext.Response != null)
		{
			actionExcutedContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
		}
		((ActionFilterAttribute)this).OnActionExecuted(actionExcutedContext);
	}
}
