using BlazorDesktopApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlazorDesktopApp.Controllers
{
    public class ExternalController : ControllerBase
    {
        private readonly PrimaveraAuthService _authService;

        public ExternalController(PrimaveraAuthService authService)
        {
            _authService = authService;
        }

    }

}
