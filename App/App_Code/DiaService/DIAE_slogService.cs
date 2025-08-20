using Lib.Domain;
using Lib.Domain.MessageModels;

namespace DiaService;

public class DIAE_slogService
{
	public MessageModel Create(DIAE_slog pInstance)
	{
		return DIAE_slogSQLRepository.Create(pInstance);
	}
}
