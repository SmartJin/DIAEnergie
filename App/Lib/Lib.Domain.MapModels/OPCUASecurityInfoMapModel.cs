namespace Lib.Domain.MapModels;

public class OPCUASecurityInfoMapModel
{
	public string Auth { get; set; }

	public string User { get; set; }

	public string Pwd { get; set; }

	public string Cert { get; set; }

	public string CertPwd { get; set; }

	public string Server { get; set; }

	public string IP { get; set; }

	public int Port { get; set; }
}
