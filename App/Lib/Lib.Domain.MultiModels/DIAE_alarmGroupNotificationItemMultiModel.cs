using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_alarmGroupNotificationItemMultiModel
{
	public IEnumerable<DIAE_agtagmapMapModel> DIAE_agtagmapMaps { get; set; }

	public IEnumerable<DIAE_agslogmapMapModel> DIAE_agslogmapMaps { get; set; }
}
