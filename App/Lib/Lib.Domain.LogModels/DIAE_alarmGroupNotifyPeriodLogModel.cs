using System.Collections.Generic;
using Lib.Domain.ViewModels;

namespace Lib.Domain.LogModels;

public class DIAE_alarmGroupNotifyPeriodLogModel : BasicLogModel
{
	public IEnumerable<DIAE_alarmGroupNotifyPeriodViewModel> DIAE_alarmGroupNotifyPeriods { get; set; }
}
