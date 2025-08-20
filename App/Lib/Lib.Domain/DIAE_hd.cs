using System;

namespace Lib.Domain;

public class DIAE_hd
{
	public DateTime ts { get; set; }

	public string kid { get; set; }

	public string cm { get; set; }

	public string cty { get; set; }

	public short id_cld { get; set; }

	public virtual DIAE_hd_cld DIAE_hd_cld { get; set; }
}
