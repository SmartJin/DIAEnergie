using System;

namespace Lib.Domain;

public class DIAE_ebty_lang
{
	public int ebtylang_id { get; set; }

	public int ebty_id { get; set; }

	public string lang_id { get; set; }

	public DateTime ts { get; set; }

	public string name { get; set; }

	public virtual DIAE_ebty DIAE_ebty { get; set; }
}
