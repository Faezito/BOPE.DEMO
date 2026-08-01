using Microsoft.AspNetCore.Mvc;
using Z5.API.Services;

namespace Z5.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BackupController : ControllerBase
    {
        private readonly ILogger<BackupController> _logger;
        private readonly IBackupServices _backupServices;

        public BackupController(ILogger<BackupController> logger, IBackupServices backupServices)
        {
            _logger = logger;
            _backupServices = backupServices;
        }

        [HttpPost("/backup")]
        public async Task<IActionResult> Backup()
        {
            await _backupServices.ExecutarBackup();

            return Ok();
        }
    }
}
