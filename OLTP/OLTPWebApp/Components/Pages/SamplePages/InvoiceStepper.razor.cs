using OLTPWebApp.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using OLTPSystem.BLL;
using OLTPSystem.Helpers;
using OLTPSystem.ViewModels;
using OLTPWebApp.Data;

namespace OLTPWebApp.Components.Pages.SamplePages
{
    public partial class InvoiceStepper
    {
        #region Fields
        //The stepper itself, so code can move it (ResetAsync)
        private MudStepper stepper = default!;
        //Which step is showing: 0 = Customer, 1 = Parts, 2 = Review and Save
        private int activeStep;

        //The parent, with its children in invoice.InvoiceLines.
        //  It stays here for the whole page, whatever step is showing.
        private InvoiceView invoice = new();

        //Step 1: customer search
        private string lastName = string.Empty;
        private string phone = string.Empty;
        private List<CustomerSearchView> customers = [];

        //Step 2: parts
        private List<InvoicePartView> parts = [];
        private List<(int CategoryID, string CategoryName)> categories = [];
        private int? categoryID;
        private InvoicePartView? selectedPart;
        private int quantity;

        //The logged-in employee
        private int employeeID;
        private string employeeName = string.Empty;

        private string feedbackMessage = string.Empty;
        private string errorMessage = string.Empty;
        private List<string> errorDetails = [];
        #endregion

        #region Properties
        [Inject]
        protected CustomerService CustomerService { get; set; } = default!;
        [Inject]
        protected InvoiceService InvoiceService { get; set; } = default!;
        [Inject]
        protected PartService PartService { get; set; } = default!;
        [Inject]
        protected IDialogService DialogService { get; set; } = default!;
        [Inject]
        protected EmployeeAccessor EmployeeAccessor { get; set; } = default!;
        [Inject]
        protected AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

        private List<InvoiceLineView> ActiveLines => invoice.InvoiceLines
            .Where(x => !x.RemoveFromViewFlag)
            .ToList();

        //Parts in the selected category that are not already on the invoice
        private List<InvoicePartView> PartsToAdd => parts
            .Where(x => x.PartCategoryID == categoryID
                && !ActiveLines.Select(l => l.PartID).Contains(x.PartID))
            .ToList();

        //true once the invoice is saved: the page is then read-only
        private bool IsSaved => invoice.InvoiceID > 0;
        #endregion

        #region Methods
        protected override async Task OnInitializedAsync()
        {
            ClearMessages();

            //The employee comes from the login, never from the user or the URL
            employeeID = await EmployeeAccessor.GetEmployeeIDAsync();
            var user = (await AuthStateProvider.GetAuthenticationStateAsync()).User;
            employeeName = user.FindFirst("FullName")?.Value ?? string.Empty;

            try
            {
                var partResult = PartService.GetParts();
                if (partResult.IsSuccess)
                {
                    parts = partResult.Value ?? [];
                    categories = parts
                        .Select(x => (x.PartCategoryID, x.CategoryName))
                        .Distinct()
                        .ToList();
                }
                else
                    errorDetails.AddRange(ResultHelpers.GetErrorMessages(partResult.Errors));
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        #region The stepper
        //Runs BEFORE the stepper moves. Setting arg.Cancel = true stops the move.
        //  Complete = the Next/Complete button on step arg.StepIndex
        //  Activate = clicking a step's title
        //  Reset    = the reset button (start over)
        private async Task OnStepperInteraction(StepperInteractionEventArgs arg)
        {
            ClearMessages();

            //A saved invoice is finished: only "start over" is allowed
            if (IsSaved && arg.Action != StepAction.Reset)
            {
                arg.Cancel = true;
                return;
            }

            if (arg.Action == StepAction.Complete)
            {
                switch (arg.StepIndex)
                {
                    case 0:
                        //Step 1 is finished only when a customer is selected
                        if (invoice.CustomerID == 0)
                        {
                            errorMessage = "Please select a customer before going on.";
                            arg.Cancel = true;
                        }
                        break;
                    case 1:
                        //Step 2 is finished only when there is at least one part
                        if (ActiveLines.Count == 0)
                        {
                            errorMessage = "Please add at least one part before going on.";
                            arg.Cancel = true;
                        }
                        break;
                    case 2:
                        //The last step: Complete saves the invoice. If the save fails, stay here.
                        arg.Cancel = !SaveInvoice();
                        break;
                }
            }
            else if (arg.Action == StepAction.Reset)
            {
                //Starting over loses the invoice: ask first if it is not saved
                if (!IsSaved && (invoice.CustomerID != 0 || ActiveLines.Count > 0))
                {
                    bool? answer = await DialogService.ShowMessageBoxAsync("Start Over",
                        "Are you sure you want to start over? This invoice has not been saved and will be lost.",
                        yesText: "Start Over", cancelText: "Cancel");
                    if (answer != true)
                    {
                        arg.Cancel = true;
                        return;
                    }
                }
                ClearInvoice();
            }
            //Activate (going back to an earlier step) needs no check: nothing is lost

            //The stepper calls this method itself (it is not a button click on this page),
            //  so tell the page to redraw and show any message set above
            StateHasChanged();
        }

        //The button on the completed page
        private async Task StartOver()
        {
            //Same as the stepper's reset button: OnStepperInteraction runs with StepAction.Reset
            await stepper.ResetAsync();
        }

        private void ClearInvoice()
        {
            invoice = new();
            customers = [];
            lastName = string.Empty;
            phone = string.Empty;
            categoryID = null;
            selectedPart = null;
            quantity = 0;
        }
        #endregion

        #region Step 1: customer
        private void SearchCustomers()
        {
            ClearMessages();
            try
            {
                var result = CustomerService.GetCustomers(lastName, phone);
                if (result.IsSuccess)
                    customers = result.Value ?? [];
                else
                {
                    customers = [];
                    errorDetails = ResultHelpers.GetErrorMessages(result.Errors);
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        private async Task SelectCustomer(CustomerSearchView customer)
        {
            ClearMessages();

            //Changing the customer after parts are added loses those parts: ask first
            if (ActiveLines.Count > 0)
            {
                bool? answer = await DialogService.ShowMessageBoxAsync("Change Customer",
                    "Changing the customer removes the parts already on this invoice. Continue?",
                    yesText: "Change", cancelText: "Cancel");
                if (answer != true)
                    return;
            }

            try
            {
                //InvoiceID 0 = a new, empty invoice for this customer and the logged-in employee
                var result = InvoiceService.GetInvoice(0, customer.CustomerID, employeeID);
                if (result.IsSuccess)
                    invoice = result.Value ?? new();
                else
                    errorDetails = ResultHelpers.GetErrorMessages(result.Errors);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        #endregion

        #region Step 2: parts
        private void CategoryChanged(int? newCategoryID)
        {
            categoryID = newCategoryID;
            selectedPart = null;
            quantity = 0;
        }

        private void AddPart()
        {
            if (selectedPart == null || quantity <= 0)
                return;

            invoice.InvoiceLines.Add(new InvoiceLineView
            {
                PartID = selectedPart.PartID,
                PartDescription = selectedPart.Description,
                Price = selectedPart.Price,
                Quantity = quantity,
                Taxable = selectedPart.Taxable
            });

            categoryID = null;
            selectedPart = null;
            quantity = 0;
            UpdateTotals();
        }

        private void QuantityEdited(InvoiceLineView line, int newQuantity)
        {
            line.Quantity = newQuantity;
            UpdateTotals();
        }

        //A new invoice has no saved lines, so a removed line is just taken out of the list
        private void RemoveLine(InvoiceLineView line)
        {
            invoice.InvoiceLines.Remove(line);
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            invoice.SubTotal = ActiveLines.Sum(x => x.ExtendedPrice);
            invoice.Tax = ActiveLines.Sum(x => x.Taxable ? x.ExtendedPrice * 0.05m : 0);
        }
        #endregion

        #region Step 3: save
        //Returns true when the invoice was saved, so the stepper knows whether to finish
        private bool SaveInvoice()
        {
            try
            {
                var result = InvoiceService.AddInvoice(invoice);
                if (result.IsSuccess)
                {
                    invoice = result.Value ?? new();
                    feedbackMessage = $"Invoice #{invoice.InvoiceID} was created.";
                    return true;
                }
                errorDetails = ResultHelpers.GetErrorMessages(result.Errors);
            }
            catch (Exception ex)
            {
                errorMessage = ex.GetBaseException().Message;
            }
            return false;
        }
        #endregion

        private void ClearMessages()
        {
            errorDetails.Clear();
            errorMessage = string.Empty;
            feedbackMessage = string.Empty;
        }
        #endregion
    }
}
