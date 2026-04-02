using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeManagement.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        public string? Username { get; set; }
        
        public IActionResult OnGet()
        {
             
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                // Not logged in → redirect to login
                return RedirectToPage("/Login");
            }

            // Optional: you can decode token later to get username
            Username = HttpContext.Session.GetString("UserName");

            

            return Page();
        }

    }
}
