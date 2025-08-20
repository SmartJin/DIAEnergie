using System.Collections.Generic;
using Lib.Domain.ViewModels.TableModels.TBodyModels;
using Lib.Domain.ViewModels.TableModels.THeadModels;

namespace Lib.Domain.ViewModels.TableModels;

public class DIAE_privusergrpTableModel
{
	public DIAE_privusergrpTHeadModel HeadStruct { get; set; }

	public IEnumerable<DIAE_privusergrpTBodyModel> BodyStruct { get; set; }

	public string Pager { get; set; }

	public DIAE_privusergrpTableModel()
	{
		HeadStruct = new DIAE_privusergrpTHeadModel();
	}
}
