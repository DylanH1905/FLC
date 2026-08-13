using API.Services.Auth;
using AutoMapper;
using BusinessObjects;
using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/wallet")]
    [Authorize]
    public class WalletController : BaseController
    {
        public WalletController(AppDbContext context, IMapper mapper, IUserService user)
            : base(context, mapper, user) { }

        /// <summary>
        /// Lay so du vi hien tai
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetBalance()
        {
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == _user.UserId);

            return Ok(new WalletBalanceDto
            {
                Balance = wallet?.Balance ?? 0
            });
        }

        /// <summary>
        /// Lay lich su giao dich vi cua user hien tai
        /// </summary>
        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions([FromQuery] FilterTransactionDto filter)
        {
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == _user.UserId);

            if (wallet == null)
            {
                return Ok(new BusinessObjects.Common.PaginateResult<TransactionDto>
                {
                    Items = new List<TransactionDto>(),
                    TotalItems = 0,
                    PageNumber = filter.Page,
                    PageSize = filter.PageSize
                });
            }

            var query = _context.Transactions
                .Include(t => t.Job)
                .Where(t => t.WalletId == wallet.Id)
                .AsQueryable();

            if (filter.Type.HasValue)
            {
                query = query.Where(t => (int)t.Type == filter.Type.Value);
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(t => t.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(t => t.CreatedAt <= filter.ToDate.Value);
            }

            query = query.OrderByDescending(t => t.CreatedAt);

            var totalItems = await query.CountAsync();
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize < 1 ? 10 : filter.PageSize;

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    WalletId = t.WalletId,
                    JobId = t.JobId,
                    JobTitle = t.Job != null ? t.Job.Title : null,
                    Type = (int)t.Type,
                    TypeName = t.Type.ToString(),
                    Amount = t.Amount,
                    BalanceAfter = t.BalanceAfter,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            return Ok(new BusinessObjects.Common.PaginateResult<TransactionDto>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = pageSize
            });
        }
    }
}
