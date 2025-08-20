using System.Collections.Generic;
using Lib.Domain.ViewModels.TableModels.TBodyModels;
using Lib.Domain.ViewModels.TableModels.THeadModels;

namespace Lib.Domain.ViewModels.TableModels;

public class DIAE_privgrpTableModel
{
	public DIAE_privgrpTHeadModel HeadStruct { get; set; }

	public IEnumerable<DIAE_privgrpTBodyModel> BodyStruct { get; set; }

	public string Pager { get; set; }

	public DIAE_privgrpTableModel()
	{
		HeadStruct = new DIAE_privgrpTHeadModel();
	}
}
