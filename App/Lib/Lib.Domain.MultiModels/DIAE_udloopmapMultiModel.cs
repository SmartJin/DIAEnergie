using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_udloopmapMultiModel
{
	public DIAE_udloopmapMapModel DIAE_udloopmapMap { get; set; }

	public IEnumerable<DIAE_udlooptagmapMapModel> DIAE_udlooptagmapMaps { get; set; }

	public IEnumerable<DIAE_TAGMapModel> DIAE_tagMaps { get; set; }
}
