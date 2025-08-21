using Microsoft.Playwright;

namespace Global360Task.Pages
{
    internal class PageBase
    {
        internal readonly IPage Page;

        public PageBase(IPage page)
        {
            Page = page;
        }
    }
}
