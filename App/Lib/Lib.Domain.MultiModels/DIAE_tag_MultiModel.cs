using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_tag_MultiModel
{
	public DIAE_shifttagMapModel DIAE_shifttagMap { get; set; }

	public DIAE_almMapModel DIAE_almMap { get; set; }

	public IEnumerable<DIAE_tcvMapModel> DIAE_tcvMaps { get; set; }
}
