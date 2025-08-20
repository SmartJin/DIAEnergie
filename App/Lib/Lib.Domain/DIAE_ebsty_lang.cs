using System;

namespace Lib.Domain;

public class DIAE_ebsty_lang
{
	public int ebstylang_id { get; set; }

	public int ebsty_id { get; set; }

	public string lang_id { get; set; }

	public DateTime ts { get; set; }

	public string name { get; set; }

	public virtual DIAE_ebsty DIAE_ebsty { get; set; }
}
