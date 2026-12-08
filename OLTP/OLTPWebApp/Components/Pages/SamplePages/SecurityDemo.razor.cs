using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using OLTPWebApp.Data;

namespace OLTPWebApp.Components.Pages.SamplePages
{
    public partial class SecurityDemo
    {
        #region Fields
        private string fullName = string.Empty;
        private string roles = string.Empty;
        private int employeeID;
        private bool isManager;

        private string feedbackMessage = string.Empty;
        // general error message
        private string errorMessage = string.Empty;
        // collect error details
        private List<string> errorDetails = [];
        #endregion

        #region Properties
        // Who is logged in, and their claims
        [Inject]
        protected AuthenticationStateProvider AuthStatProvider { get; set; } = default!;

        // The logged-in employee's ID, for any service method that saves
        [Inject]
        protected EmployeeAccessor EmployeeAccessor { get; set; } = default!;
        #endregion

        //Must be async when using authorization
        protected override async Task OnInitializedAsync()
        {
            // The logged-in user and the claims
            ClaimsPrincipal user = (await AuthStatProvider.GetAuthenticationStateAsync()).User;

            // Use the claims to find the info
            fullName = user.FindFirst("FullName")?.Value ?? string.Empty;
            roles = string.Join(", ", user.FindAll(ClaimTypes.Role).Select(r => r.Value));
            isManager = user.IsInRole("Manager");

            // The same ID a page passes to a service when it saves (or returns data in the case of invoices)
            employeeID = await EmployeeAccessor.GetEmployeeIDAsync();
        }

        private async Task SaveSomething()
        {
            ClearMessages();

            // A real page would call a service here
            int id = await EmployeeAccessor.GetEmployeeIDAsync();
            feedbackMessage = $"This save would record employee {id}. The user never types it in.";
        }

        private void ManagerOnlyAction()
        {
            ClearMessages();
            // The button is disabled for other roles, but we should always
            //  check again here. never trust that a disabled button cannot be clicked.
            if(!isManager)
            {
                errorMessage = "Only a manager can do this.";
                return;
            }
            feedbackMessage = "A manager did the manager-only action, go manager!";
        }

        private void ClearMessages()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;
        }
    }
}
