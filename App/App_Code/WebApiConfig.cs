using System.Web.Http;
using System.Web.Http.Filters;

public class WebApiConfig
{
	public static void Register(HttpConfiguration config)
	{
		config.Filters.Add((IFilter)(object)new JwtAuthFilter());
		config.Filters.Add((IFilter)(object)new BasicAuthenticationFilter());
	}
}
