using Global360Task.Pages;
using Microsoft.Playwright;

namespace Global360Task.Pages
{
    internal class AssetDetailsPage : PageBase
    {
        public AssetDetailsPage(IPage page) : base(page)
        {
        }

        public InfoTab InfoTab => new InfoTab(Page);

        public HistoryTab HistoryTab => new HistoryTab(Page);

        public ILocator HistoryTabLink => Page.GetByRole(AriaRole.Link, new() { Name = "History" });
    }
}

internal class InfoTab : AssetDetailsPage
{
    public InfoTab(IPage page) : base(page)
    {
    }

    public ILocator Status => Page.Locator("//strong[normalize-space(text())='Status']/parent::*/following-sibling::div");

    public ILocator Serial => Page.Locator("//strong[normalize-space(text())='Serial']/parent::*/following-sibling::div/span");

    public ILocator Model => Page.Locator("//strong[normalize-space(text())='Model']/parent::*/following-sibling::div/a");

    public ILocator ModelNumber => Page.Locator("//strong[normalize-space(text())='Model No.']/parent::*/following-sibling::div");

    public ILocator CreatedAt => Page.Locator("//strong[normalize-space(text())='Created At']/parent::*/following-sibling::div");
}

internal class HistoryTab : AssetDetailsPage
{
    public HistoryTab(IPage page) : base(page)
    {
    }

    public ILocator TableHeaderCell(int tableColumn) => Page.Locator($"//*[@id='assetHistory']/thead/tr[1]/th[{tableColumn}]");

    public ILocator TableCell(int tableRow, int tableColumn) => Page.Locator($"//*[@id='assetHistory']/tbody/tr[{tableRow}]/td[{tableColumn}]");

}