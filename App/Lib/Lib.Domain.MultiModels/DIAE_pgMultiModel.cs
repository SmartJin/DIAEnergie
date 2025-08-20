using System.Collections.Generic;

namespace Lib.Domain.MultiModels;

public class DIAE_pgMultiModel
{
	public DIAE_pg pg { get; set; }

	public IEnumerable<DIAE_eq> eq { get; set; }

	public IEnumerable<DIAE_ch> ch { get; set; }
}
