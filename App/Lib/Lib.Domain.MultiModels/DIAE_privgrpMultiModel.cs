using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_privgrpMultiModel
{
	public DIAE_privgrpMapModel DIAE_privgrpMap { get; set; }

	public IEnumerable<DIAE_privfuncmapMapModel> DIAE_privfuncmapMaps { get; set; }

	public IEnumerable<DIAE_privgrphiermapMapModel> DIAE_privgrphiermapMaps { get; set; }
}
