using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MarsOnboarding.Tests.Pages
{
    public class LanguagePage
    {
        private readonly IWebDriver _driver;
        
        // Locators
        private By AddNewButton => By.XPath("//div[text()='Add New']");
        private By LanguageInput => By.Name("language");
        private By LevelDropdown => By.Name("level");
        private By SaveButton => By.XPath("//input[@value='Save']");
        private By LanguageTable => By.CssSelector(".language-table");
        
        public LanguagePage(IWebDriver driver)
        {
            _driver = driver;
        }
        
        public void AddLanguage(string language, string level)
        {
            _driver.FindElement(AddNewButton).Click();
            _driver.FindElement(LanguageInput).SendKeys(language);
            
            var levelSelect = new SelectElement(_driver.FindElement(LevelDropdown));
            levelSelect.SelectByText(level);
            
            _driver.FindElement(SaveButton).Click();
            
            // Wait for save to complete
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5))
                .Until(d => !d.FindElements(LanguageInput).Any(e => e.Displayed));
        }
        
        public bool IsLanguageDisplayed(string language)
        {
            return _driver.FindElements(LanguageTable)
                .Any(row => row.Text.Contains(language));
        }
    }
}