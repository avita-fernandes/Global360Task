using Microsoft.Playwright;

namespace Global360Task.Pages
{
    internal class AssetListPage : PageBase
    {
        public AssetListPage(IPage page) : base(page)
        {
        }

        public ILocator SearchBox => Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search" });

        public ILocator RefreshButton => Page.GetByRole(AriaRole.Button, new() { Name = "Refresh" });

        public ILocator TableHeaderCell(int tableColumn) => Page.Locator($"//*[@id='assetsListingTable']/thead/tr[1]/th[{tableColumn}]");

        public ILocator TableCell(int tableRow, int tableColumn) => Page.Locator($"//*[@id='assetsListingTable']/tbody/tr[{tableRow}]/td[{tableColumn}]");

        public ILocator CellContainingLink(string cellContents) => Page.GetByRole(AriaRole.Link).Filter(new()
        {
            HasText = cellContents,
        });

    }
}
