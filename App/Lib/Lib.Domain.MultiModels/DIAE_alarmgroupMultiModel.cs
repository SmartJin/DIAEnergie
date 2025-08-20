using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_alarmgroupMultiModel
{
	public string updateUser { get; set; }

	public int isLog { get; set; }

	public DIAE_alarmgroupMapModel DIAE_alarmgroupMap { get; set; }

	public IEnumerable<DIAE_agtagmapMapModel> DIAE_agtagmapMaps { get; set; }

	public IEnumerable<DIAE_alarmGroupNotifyPeriodMapModel> DIAE_alarmGroupNotifyPeriods { get; set; }

	public IEnumerable<DIAE_agouttagmapMapModel> DIAE_agouttagmapMaps { get; set; }

	public IEnumerable<DIAE_agusmapMapModel> DIAE_agusmapMaps { get; set; }

	public IEnumerable<DIAE_agslogmapMapModel> DIAE_agslogmapMaps { get; set; }

	public IEnumerable<DIAE_alarmgroupLineMapModel> DIAE_alarmgroupLineMaps { get; set; }
}
