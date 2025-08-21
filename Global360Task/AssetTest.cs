using Microsoft.Playwright.NUnit;
using Global360Task.Pages;

namespace Global360Task
{
    public class Tests : PageTest
    {
        private LoginPage LoginPage => new LoginPage(Page);
        private DashboardPage DashboardPage => new DashboardPage(Page);
        private NewAssetPage NewAssetPage => new NewAssetPage(Page);
        private AssetListPage AssetListPage => new AssetListPage(Page);
        private AssetDetailsPage AssetDetailsPage => new AssetDetailsPage(Page);

        [Test]
        public async Task CreateAndVerifyAssert()
        { 
            // Login to the snipeit demo at https://demo.snipeitapp.com/login
            await LoginPage.Login("admin", "password");
            await Expect(DashboardPage.UserMenu).ToBeVisibleAsync();

            // Create a new Macbook Pro 13" asset with the ready to deploy status and checked out to a random user
            await DashboardPage.CreateNewDropdown.ClickAsync();
            await DashboardPage.Asset.ClickAsync();

            var guid = Guid.NewGuid().ToString();
            await NewAssetPage.Serial.FillAsync(guid);

            await NewAssetPage.Model.PressAsync("Enter");
            var laptopModel = "Macbook Pro 13";
            await NewAssetPage.ModelDropdownItem(laptopModel).ClickAsync();

            await NewAssetPage.Status.PressAsync("Enter");
            await NewAssetPage.StatusDropdownItem("Ready to Deploy").ClickAsync();

            await Expect(NewAssetPage.CheckoutToRadio).ToBeVisibleAsync();
   
            await NewAssetPage.CheckoutTo.PressAsync("Enter");
            await NewAssetPage.CheckoutToDropdownItem(1).ClickAsync();
            var checkedOutTo = await NewAssetPage.CheckoutTo.TextContentAsync();
            var splitValues = checkedOutTo?.Replace("Select a User", string.Empty).Replace(",", string.Empty).Trim().Split(" ");
            var targetUser = splitValues?[1] + " " + splitValues?[0];

            string formattedDate = DateTime.Now.ToString("ddd MMM dd, yyyy", System.Globalization.CultureInfo.InvariantCulture);
            await NewAssetPage.SaveTopButton.ClickAsync();

            // Find the asset you just created in the assets list to verify it was created successfully
            await AssetListPage.SearchBox.FillAsync(guid);
            await AssetListPage.RefreshButton.ClickAsync();

            await Expect(AssetListPage.TableHeaderCell(5)).ToHaveTextAsync("Serial");
            await Expect(AssetListPage.TableHeaderCell(6)).ToHaveTextAsync("Model");
            await Expect(AssetListPage.TableHeaderCell(8)).ToHaveTextAsync("Status");
            await Expect(AssetListPage.TableHeaderCell(9)).ToHaveTextAsync("Checked Out To");

            await Expect(AssetListPage.TableCell(1, 5)).ToHaveTextAsync(guid);
            await Expect(AssetListPage.TableCell(1, 6)).ToContainTextAsync(laptopModel);
            await Expect(AssetListPage.TableCell(1, 8)).ToContainTextAsync("Ready to Deploy");
            await Expect(AssetListPage.TableCell(1, 9)).ToContainTextAsync(targetUser);

            // Navigate to the asset Page from the list and validate relevant details from the asset creation
            await AssetListPage.CellContainingLink(guid).ClickAsync();

            await Expect(AssetDetailsPage.InfoTab.Status).ToContainTextAsync("Ready to Deploy");
            await Expect(AssetDetailsPage.InfoTab.Status).ToContainTextAsync(targetUser);
            await Expect(AssetDetailsPage.InfoTab.Serial).ToHaveTextAsync(guid);
            await Expect(AssetDetailsPage.InfoTab.Model).ToContainTextAsync(laptopModel);
            await Expect(AssetDetailsPage.InfoTab.CreatedAt).ToContainTextAsync(formattedDate);

            //Validate the details in the "History" tab on the asset Page
            await AssetDetailsPage.HistoryTabLink.ClickAsync();

            await Expect(AssetDetailsPage.HistoryTab.TableHeaderCell(2)).ToHaveTextAsync("Created At");
            await Expect(AssetDetailsPage.HistoryTab.TableHeaderCell(3)).ToHaveTextAsync("Created By");
            await Expect(AssetDetailsPage.HistoryTab.TableHeaderCell(4)).ToHaveTextAsync("Action");
            await Expect(AssetDetailsPage.HistoryTab.TableHeaderCell(5)).ToContainTextAsync("Item");
            await Expect(AssetDetailsPage.HistoryTab.TableHeaderCell(6)).ToContainTextAsync("Target");

            await Expect(AssetDetailsPage.HistoryTab.TableCell(1, 2)).ToContainTextAsync(formattedDate);
            await Expect(AssetDetailsPage.HistoryTab.TableCell(1, 3)).ToHaveTextAsync("Admin User");
            await Expect(AssetDetailsPage.HistoryTab.TableCell(1, 4)).ToHaveTextAsync("create new");
            await Expect(AssetDetailsPage.HistoryTab.TableCell(1, 5)).ToContainTextAsync(laptopModel);

            await Expect(AssetDetailsPage.HistoryTab.TableCell(2, 2)).ToContainTextAsync(formattedDate);
            await Expect(AssetDetailsPage.HistoryTab.TableCell(2, 3)).ToHaveTextAsync("Admin User");
            await Expect(AssetDetailsPage.HistoryTab.TableCell(2, 4)).ToHaveTextAsync("checkout");
            await Expect(AssetDetailsPage.HistoryTab.TableCell(2, 5)).ToContainTextAsync(laptopModel);
            await Expect(AssetDetailsPage.HistoryTab.TableCell(2, 6)).ToContainTextAsync(targetUser);
        }
    }
}
