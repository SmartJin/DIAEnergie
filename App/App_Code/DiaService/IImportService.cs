using System.Collections.Generic;
using System.Data;

namespace DiaService;

public interface IImportService
{
	Dictionary<string, DataTable> GetSheetTables();

	void Import(string user, string lang);

	void BackupBeforeImport();
}
