using MudBlazor;

namespace OLTPWebApp.Components.Pages.SamplePages
{
    public partial class StepperBasics
    {
        private string customerName = string.Empty;
        private int quantity;
        private string errorMessage = string.Empty;

        private Task CheckStep(StepperInteractionEventArgs arg)
        {
            errorMessage = string.Empty;
            if(arg.Action == StepAction.Complete)
            {
                if(arg.StepIndex == 0 && string.IsNullOrWhiteSpace(customerName))
                {
                    errorMessage = "Please enter your name";
                    arg.Cancel = true;
                }
                else if(arg.StepIndex == 1 && quantity <= 0)
                {
                    errorMessage = "Please order at least one pizza.";
                    arg.Cancel = true;
                }
            }
            StateHasChanged();
            return Task.CompletedTask;
        }
    }
}
