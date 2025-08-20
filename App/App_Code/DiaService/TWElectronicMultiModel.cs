using System.Collections.Generic;

namespace DiaService;

public class TWElectronicMultiModel
{
	public TWElectronicHeadModel master { get; set; }

	public IEnumerable<TWElectronicBodyModel> detail { get; set; }
}
