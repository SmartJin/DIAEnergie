using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_carbonMultiModel
{
	public DIAE_carbonMapModel DIAE_CarbonMap { get; set; }

	public IEnumerable<DIAE_carbonDetailMapModel> DIAE_CarbonDetailMaps { get; set; }
}
