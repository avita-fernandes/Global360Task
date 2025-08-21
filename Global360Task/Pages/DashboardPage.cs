using Microsoft.Playwright;

namespace Global360Task.Pages
{
    internal class DashboardPage : PageBase
    {
        public DashboardPage(IPage page) : base(page)
        {
        }

        public ILocator UserMenu => Page.Locator("//li[contains(@class, 'user-menu')]");

        public ILocator CreateNewDropdown => Page.Locator("//li/a[normalize-space(text())='Create New']");

        public ILocator Asset => Page.Locator("//li/a[normalize-space(text())='Create New']/parent::*//li/a[normalize-space(.)='Asset']");
    }
}
