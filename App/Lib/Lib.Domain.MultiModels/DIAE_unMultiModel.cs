using System.Collections.Generic;

namespace Lib.Domain.MultiModels;

public class DIAE_unMultiModel
{
	public DIAE_un DIAE_unMap { get; set; }

	public IEnumerable<DIAE_un_lang> DIAE_unMaps { get; set; }
}
