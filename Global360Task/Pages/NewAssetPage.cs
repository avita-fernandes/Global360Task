using Microsoft.Playwright;

namespace Global360Task.Pages
{
    internal class NewAssetPage : PageBase
    {
        public NewAssetPage(IPage page) : base(page)
        {
        }

        public ILocator Serial => Page.GetByLabel("Serial");

        public ILocator Model => Page.GetByLabel("model_id");

        public ILocator ModelDropdownItem(string model) => Page.Locator($"//*[@id='select2-model_select_id-results']//div[contains(text(), '{model}')]");

        public ILocator Status => Page.GetByLabel("status_id");

        public ILocator StatusDropdownItem(string status) => Page.GetByRole(AriaRole.Option, new() { Name = status });

        public ILocator CheckoutTo => Page.GetByLabel("assigned_user");

        public ILocator CheckoutToDropdownItem(int userNo) => Page.Locator($"//*[@id='select2-assigned_user_select-results']/li[{userNo}]");

        public ILocator CheckoutToRadio => Page.GetByRole(AriaRole.Radio, new() { Name = "checkout_to_type", Checked = true });

        public ILocator SaveTopButton => Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).First;
    }
}
