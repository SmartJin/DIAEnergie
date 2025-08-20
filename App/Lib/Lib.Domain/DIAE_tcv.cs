using System;

namespace Lib.Domain;

public class DIAE_tcv
{
	public int sn { get; set; }

	public int eid { get; set; }

	public int tid { get; set; }

	public string kid { get; set; }

	public string val { get; set; }

	public string msg { get; set; }

	public byte[] img { get; set; }

	public int tp { get; set; }

	public DateTime ts { get; set; }

	public string del { get; set; }

	public string reserve1 { get; set; }

	public string reserve2 { get; set; }

	public virtual DIAE_tag DIAE_tag { get; set; }
}
