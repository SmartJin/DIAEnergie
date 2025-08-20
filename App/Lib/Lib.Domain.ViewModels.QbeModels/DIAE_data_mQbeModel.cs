using System;
using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_data_mQbeModel
{
	public int tid { get; set; }

	public IList<int> tids { get; set; }

	public DateTime stime { get; set; }

	public DateTime etime { get; set; }
}
