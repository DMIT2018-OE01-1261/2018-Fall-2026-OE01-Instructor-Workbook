using Microsoft.AspNetCore.Components.Authorization;

namespace OLTPWebApp.Data
{
    // Gives a page the logged-in employee's ID, to pass to any service method that saves.
    //  The user never types their own ID in.
    //
    // In a page's code behind:
    //      [Inject]
    //      protected EmployeeAccessor EmployeeAccessor { get; set; } = default!;
    //      ...
    //      int employeeID = await EmployeeAccessor.GetEmployeeIDAsync();
    public class EmployeeAccessor(AuthenticationStateProvider authStateProvider)
    {
        // Returns 0 when nobody is logged in
        public async Task<int> GetEmployeeIDAsync()
        {
            var state = await authStateProvider.GetAuthenticationStateAsync();
            return int.TryParse(state.User.FindFirst("EmployeeID")?.Value, out int employeeID)
                ? employeeID
                : 0;
        }
    }
}
