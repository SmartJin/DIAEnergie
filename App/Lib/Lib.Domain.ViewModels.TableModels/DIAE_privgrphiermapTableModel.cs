using System.Collections.Generic;
using Lib.Domain.ViewModels.TableModels.TBodyModels;
using Lib.Domain.ViewModels.TableModels.THeadModels;

namespace Lib.Domain.ViewModels.TableModels;

public class DIAE_privgrphiermapTableModel
{
	public DIAE_privgrphiermapTHeadModel HeadStruct { get; set; }

	public IEnumerable<DIAE_privgrphiermapTBodyModel> BodyStruct { get; set; }

	public string Pager { get; set; }

	public DIAE_privgrphiermapTableModel()
	{
		HeadStruct = new DIAE_privgrphiermapTHeadModel();
	}
}
