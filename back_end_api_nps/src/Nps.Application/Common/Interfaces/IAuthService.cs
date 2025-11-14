using Nps.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nps.Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<(string AccessToken, RefreshToken RefreshToken)> LoginAsync(string username, string password);
        Task<User> RegisterAsync(string username, string password, string role = "Votante");
        Task<bool> ValidateUserAsync(string username, string password);
    }
}
