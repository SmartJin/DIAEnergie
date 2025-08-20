using System;

namespace Lib.Domain;

public class DIAE_slog
{
	public long sid { get; set; }

	public string kid { get; set; }

	public string msg { get; set; }

	public int tp { get; set; }

	public DateTime ts { get; set; }
}
