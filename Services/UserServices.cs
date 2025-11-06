using BlazorDesktopApp.Data;
using Microsoft.EntityFrameworkCore;
using BlazorDesktopApp.Models;
using BlazorDesktopApp.Dtos.User;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace BlazorDesktopApp.Services
{
    public class UserServices
    {
        private readonly DatabaseContext _context;
        private readonly PrimaveraAuthService _primaveraService;

        public UserServices(DatabaseContext context, PrimaveraAuthService primaveraService)
        {
            _context = context;
            _primaveraService = primaveraService;
        }
    }
}
