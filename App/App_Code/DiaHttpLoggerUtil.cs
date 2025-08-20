using System;
using System.Web;

public class DiaHttpLoggerUtil : IHttpModule
{
	private HttpApplication _httpApp;

	public void Dispose()
	{
	}

	public void Init(HttpApplication httpApp)
	{
		_httpApp = httpApp;
		httpApp.BeginRequest += contextBeginRequest;
	}

	private void contextBeginRequest(object sender, EventArgs e)
	{
		string[] allKeys = _httpApp.Request.Form.AllKeys;
		for (int i = 0; i < allKeys.Length; i++)
		{
		}
	}
}
