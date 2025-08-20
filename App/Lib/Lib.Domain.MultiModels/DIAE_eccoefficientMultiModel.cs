using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_eccoefficientMultiModel
{
	public DIAE_eccoefficientMapModel DIAE_EccoefficientMap { get; set; }

	public IEnumerable<DIAE_eccyearmonthlistmap> DIAE_eccyearmonthlistmapMaps { get; set; }

	public IEnumerable<DIAE_eccenergytypemapMapModel> DIAE_eccenergytypemapMaps { get; set; }
}
