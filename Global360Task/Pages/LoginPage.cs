using Microsoft.Playwright;

namespace Global360Task.Pages
{
    internal class LoginPage : PageBase
    {
        public LoginPage(IPage page) : base(page)
        {
        }

        public ILocator Username => Page.GetByLabel("username");

        public ILocator Password => Page.GetByLabel("password");

        public ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });

        public async Task GoTo()
        {
            await Page.GotoAsync("https://demo.snipeitapp.com/login");
        }

        public async Task Login(string username, string password)
        {
            await this.GoTo();
            await Username.FillAsync(username);
            await Password.FillAsync(password);
            await LoginButton.ClickAsync();
        }
    }
}
