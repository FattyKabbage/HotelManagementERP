using HotelManagementERP.Data;
using HotelManagementERP.ViewModel.AuditTrail;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AuditTrailController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuditTrailController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string searchTerm = "",
            string module = "All",
            string auditAction = "All",
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1)
        {
            const int pageSize = 10;

            page = page <= 0 ? 1 : page;

            searchTerm = searchTerm?.Trim() ?? "";
            module = string.IsNullOrWhiteSpace(module) ? "All" : module;
            auditAction = string.IsNullOrWhiteSpace(auditAction) ? "All" : auditAction;

            var query = _context.AuditLogs
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x =>
                    x.UserName.Contains(searchTerm) ||
                    x.UserRole.Contains(searchTerm) ||
                    x.Module.Contains(searchTerm) ||
                    x.Action.Contains(searchTerm) ||
                    x.Description.Contains(searchTerm) ||
                    x.EntityName.Contains(searchTerm));
            }

            if (module != "All")
                query = query.Where(x => x.Module == module);

            if (auditAction != "All")
                query = query.Where(x => x.Action == auditAction);

            if (fromDate.HasValue)
                query = query.Where(x => x.CreatedAt.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(x => x.CreatedAt.Date <= toDate.Value.Date);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            var logs = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AuditTrailItemViewModel
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    UserRole = x.UserRole,
                    Action = x.Action,
                    Module = x.Module,
                    EntityName = x.EntityName,
                    EntityId = x.EntityId,
                    Description = x.Description,
                    ChangedColumns = x.ChangedColumns,
                    IpAddress = x.IpAddress,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            var model = new AuditTrailIndexViewModel
            {
                Logs = logs,
                SearchTerm = searchTerm,
                Module = module,
                Action = auditAction,
                FromDate = fromDate,
                ToDate = toDate,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CreatedCount = await _context.AuditLogs.CountAsync(x => x.Action == "Created"),
                UpdatedCount = await _context.AuditLogs.CountAsync(x => x.Action == "Updated"),
                DeletedCount = await _context.AuditLogs.CountAsync(x => x.Action == "Deleted"),
                TodayCount = await _context.AuditLogs.CountAsync(x => x.CreatedAt.Date == DateTime.Today),
                Modules = await _context.AuditLogs
                    .AsNoTracking()
                    .Select(x => x.Module)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToListAsync(),
                Actions = await _context.AuditLogs
                    .AsNoTracking()
                    .Select(x => x.Action)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var log = await _context.AuditLogs
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new AuditTrailItemViewModel
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    UserRole = x.UserRole,
                    Action = x.Action,
                    Module = x.Module,
                    EntityName = x.EntityName,
                    EntityId = x.EntityId,
                    Description = x.Description,
                    ChangedColumns = x.ChangedColumns,
                    OldValues = x.OldValues,
                    NewValues = x.NewValues,
                    IpAddress = x.IpAddress,
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (log == null)
                return NotFound();

            return View(log);
        }
    }
}