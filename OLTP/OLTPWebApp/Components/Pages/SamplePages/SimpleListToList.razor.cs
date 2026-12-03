using Microsoft.AspNetCore.Components;
using OLTPSystem.BLL;
using OLTPSystem.Helpers;
using OLTPSystem.ViewModels;

namespace OLTPWebApp.Components.Pages.SamplePages
{
    public partial class SimpleListToList
    {
        #region fields
        private List<InvoicePartView> inventory = [];
        private List<InvoiceLineView> shoppingCart = [];
        private string feedbackMessage = string.Empty;
        // general error message
        private string errorMessage = string.Empty;
        // collect error details
        private List<string> errorDetails = [];
        #endregion

        #region Properties
        [Inject]
        public PartService PartService { get; set; } = default!;
        #endregion

        protected override void OnInitialized()
        {
            try
            {
                var result = PartService.GetParts();
                if (result.IsSuccess)
                    inventory = result.Value ?? [];
                else
                    errorDetails = ResultHelpers.GetErrorMessages(result.Errors.ToList());
            }
            catch (Exception ex)
            {
                errorMessage = ex.GetBaseException().Message;
            }
        }

        private void AddPartToCart(InvoicePartView part)
        {
            // Note: Not saving to the database at all
            //  We are only saving to our private fields (we save with a separate action to the database)
            if (part != null)
            {
                shoppingCart.Add(new InvoiceLineView
                {
                    PartID = part.PartID,
                    PartDescription = part.Description,
                    Price = part.Price,
                    Quantity = 1,
                    Taxable = part.Taxable
                });
            }
        }

        private void RemoveFromCart(InvoiceLineView line)
        {
            shoppingCart.Remove(line);
        }
    }
}
