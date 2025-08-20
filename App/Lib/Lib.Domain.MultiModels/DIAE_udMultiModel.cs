using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_udMultiModel
{
	public DIAE_udMapModel DIAE_udMap { get; set; }

	public IEnumerable<DIAE_udmapmapMapModel> DIAE_udmapmapMaps { get; set; }

	public IEnumerable<DIAE_udctrlprivmapMapModel> DIAE_udctrlprivmapMaps { get; set; }

	public IEnumerable<DIAE_udgroupmapMapModel> DIAE_udgroupmapMaps { get; set; }
}
