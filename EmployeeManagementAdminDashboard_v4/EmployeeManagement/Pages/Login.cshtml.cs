using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace EmployeeManagement.Pages
{
    
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                var loginData = new
                {
                    username = Username,
                    password = Password
                };

                var content = new StringContent(JsonSerializer.Serialize(loginData),Encoding.UTF8,"application/json");

                // Call API Controller
                var response = await client.PostAsync("/api/auth/login",content);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();

                    var json = JsonSerializer.Deserialize<JsonElement>(result);

                    var token = json.GetProperty("token").GetString();

                    // Store token in session
                    HttpContext.Session.SetString("JWToken", token);
                    HttpContext.Session.SetString("UserName", loginData.username);
                    // Redirect to Dashboard
                    return RedirectToPage("/Admin/Dashboard");
                }

                ErrorMessage = "Invalid Username or Password";
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Something went wrong.";
                return Page();
            }
        }
    }
}