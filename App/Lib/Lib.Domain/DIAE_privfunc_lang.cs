using System;

namespace Lib.Domain;

public class DIAE_privfunc_lang
{
	public short func_lang_id { get; set; }

	public short func_id { get; set; }

	public string lang_id { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_privfunc DIAE_privfunc { get; set; }
}
