using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Windows.Services.Store;
using System.Runtime.InteropServices;

// Glass button generator:
// http://www.holshousersoftware.com/glass/

namespace FSS
{
    public partial class DonateForm : Form
    {
        SettingsForm SettingsForm;

        // I named the addon 9P9WSPB7JZQR_DONATE but the Store ID for the addon are 9MZ8C7S1CRC4.
        protected string StoreId_Donate = "9MZ8C7S1CRC4";

        StoreContext context = null;
        StoreProduct product = null; // The donate addon.

        public DonateForm(SettingsForm settingsForm)
        {
            InitializeComponent();

            SettingsForm = settingsForm;

            context = SettingsForm.SetupStore();
            FetchStatus();
        }

        /**
         * Fetch the donate addon and fill in its title and description to the forms fields.
         * Check if already owned.
         */
        public async void FetchStatus()
        {
            lblTitle.Text = "Contacting store...";

            StoreResult result = await SettingsForm.FetchDonateAddonFromStore(context);

            if (result.Product != null)
            {
                product = result.Product;

                lblTitle.Text = product.Title;
                txtBoxResult.Text = product.Description + Environment.NewLine;
                //txtBoxResult.Text += product.StoreId + Environment.NewLine;

                if (product.IsInUserCollection)
                {
                    // Already purchased.
                    txtBoxResult.Text += Environment.NewLine;
                    txtBoxResult.Text += "You have already donated, thank you for your donation!" + Environment.NewLine;

                    btnDonate.Visible = false;
                    panelDonated.Visible = true;

                    //tmp
                    btnDonate.Visible = true;
                }
                else
                {
                    // Not yet purchased.
                    btnDonate.Visible = true;
                    panelDonated.Visible = false;
                }
            }
            else
            {
                txtBoxResult.Text += result.ErrorMessage + Environment.NewLine;

                txtBoxResult.Text += Environment.NewLine;
                txtBoxResult.Text += "Please try again later, there seem to be some problems with the store or your internet connection." + Environment.NewLine;
            }
        }

        private async void BtnDonate_Click(object sender, EventArgs e)
        {
            txtBoxResult.Text = "Contacting store..." + Environment.NewLine;

            /*var result = await context.GetStoreProductForCurrentAppAsync();

            if (result.ExtendedError != null)
            {
                txtBoxResult.Text += result.ExtendedError + Environment.NewLine;
                return;
            }

            if (result.Product == null)
            {
                txtBoxResult.Text += "No product, error" + Environment.NewLine;
                return;
            }*/

            //GetAvailableAddons(context);

            // Buy the addon.
            var purchase = await context.RequestPurchaseAsync(StoreId_Donate);

            if (purchase.ExtendedError != null)
            {
                txtBoxResult.Text += purchase.ExtendedError + Environment.NewLine;
                return;
            }

            txtBoxResult.Text = product.Description + Environment.NewLine;

            if (purchase.Status == StorePurchaseStatus.Succeeded)
            {
                txtBoxResult.Text += Environment.NewLine;
                txtBoxResult.Text += "Thank you for your donation!" + Environment.NewLine;

                btnDonate.Visible = false;
                panelDonated.Visible = true;
            }
            else if(purchase.Status == StorePurchaseStatus.NetworkError || purchase.Status == StorePurchaseStatus.ServerError)
            {
                txtBoxResult.Text += Environment.NewLine;
                txtBoxResult.Text += "Please try again later, there seem to be some problems with the store or your internet connection." + Environment.NewLine;
            }

            // Different versions (for different markets, so not versions in the normal sense) of the Product are listed in this array.
            // result.Product.Skus
        }

        /**
         * Returns true if user has already donated.
         * 
         */
        public async Task<bool> CheckIfOwned(StoreContext context)
        {
            // Specify the kinds of add-ons to retrieve.
            string[] productKinds = { "Durable" };
            List<String> filterList = new List<string>(productKinds);

            StoreProductQueryResult queryResult = await context.GetUserCollectionAsync(filterList);

            if (queryResult.ExtendedError != null)
            {
                // The user may be offline or there might be some other server failure.
                txtBoxResult.Text += $"ExtendedError: {queryResult.ExtendedError.Message}" + Environment.NewLine;
                return false;
            }

            //txtBoxResult.Text += "Owned addons:" + Environment.NewLine;
            foreach (KeyValuePair<string, StoreProduct> item in queryResult.Products)
            {
                StoreProduct product = item.Value;

                //txtBoxResult.Text += product.Title + " " + product.StoreId + Environment.NewLine;
                //txtBoxResult.Text += product.Description + Environment.NewLine;

                if (product.StoreId == StoreId_Donate)
                {
                    // Already donated.
                    txtBoxResult.Text = "You have already donated, thank you for your donation!" + Environment.NewLine;

                    return true;
                }
            }

            return false;
        }

        /**
         * Lists available addons. (No, lists the addons defined in the array storeIds to be specific)
         * 
         * https://docs.microsoft.com/en-us/windows/uwp/monetize/get-product-info-for-apps-and-add-ons
         */
        public async void GetAvailableAddons(StoreContext context)
        {
            // Specify the kinds of add-ons to retrieve.
            string[] productKinds = { "Durable" };
            List<String> filterList = new List<string>(productKinds);

            // Specify the Store IDs of the products to retrieve.
            string[] storeIds = new string[] { "9MZ8C7S1CRC4" };

            StoreProductQueryResult queryResult =
                await context.GetStoreProductsAsync(filterList, storeIds);

            if (queryResult.ExtendedError != null)
            {
                // The user may be offline or there might be some other server failure.
                txtBoxResult.Text += $"ExtendedError: {queryResult.ExtendedError.Message}" + Environment.NewLine;
                return;
            }

            // TODO: Add them into some array, and return them.
            foreach (KeyValuePair<string, StoreProduct> item in queryResult.Products)
            {
                // Access the Store info for the product.
                StoreProduct product = item.Value;

                bool owned = product.IsInUserCollection;

                lblTitle.Text = product.Title;
                txtBoxResult.Text += product.Title + " " + product.StoreId + Environment.NewLine;
                txtBoxResult.Text += product.Description + Environment.NewLine;
            }
        }
    }
}
