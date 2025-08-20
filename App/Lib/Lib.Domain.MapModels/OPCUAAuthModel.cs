namespace Lib.Domain.MapModels;

public class OPCUAAuthModel
{
	public int eid { get; set; }

	public string server { get; set; }

	public string IdType { get; set; }

	public string AppName { get; set; }

	public string SecU { get; set; }

	public string SecM { get; set; }

	public string User { get; set; }

	public string Password { get; set; }

	public string Cert { get; set; }

	public string CertPassword { get; set; }

	public string url { get; set; }

	public string IP { get; set; }

	public int Port { get; set; }

	public int BrowseTimeout { get; set; }
}
