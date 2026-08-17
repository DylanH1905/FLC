using BusinessObjects.Enums;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessObjects.Seeders
{
    public static class WalletSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            var usersWithoutWallet = await context.Users
                .Where(u => (u.RoleId == (int)RoleEnum.EMPLOYER
                          || u.RoleId == (int)RoleEnum.FREELANCER)
                         && !context.Wallets.Any(w => w.UserId == u.Id))
                .Select(u => u.Id)
                .ToListAsync();

            if (usersWithoutWallet.Any())
            {
                var wallets = usersWithoutWallet.Select(userId => new Wallet
                {
                    UserId = userId,
                    Balance = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }).ToList();

                context.Wallets.AddRange(wallets);
                await context.SaveChangesAsync();
            }
        }
    }
}
