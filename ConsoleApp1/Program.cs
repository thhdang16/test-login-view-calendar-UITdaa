using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

class Program
{
    static void Main(string[] args)
    {
        ChromeOptions options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        IWebDriver driver = new ChromeDriver(options);

        try
        {
            // 1. Truy cập trang đăng nhập DAA UIT
            string url = "https://daa.uit.edu.vn/content/cong-thong-tin-dao-tao";
            driver.Navigate().GoToUrl(url);

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            /* ============================
             * 2. ĐIỀN USERNAME
             * ============================ */
            IWebElement usernameInput = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("edit-name"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            usernameInput.Clear();
            usernameInput.SendKeys("23520236");
            Console.WriteLine("✔ Đã điền username");


            /* ============================
             * 3. ĐIỀN PASSWORD
             * ============================ */
            IWebElement passwordInput = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("edit-pass"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            passwordInput.Clear();
            passwordInput.SendKeys("@Thhdang16032005");
            Console.WriteLine("✔ Đã điền password");


            /* ============================
             * 4. XỬ LÝ CAPTCHA TIẾNG ANH
             * ============================ */

            // 4.1 Lấy label chứa CAPTCHA
            IWebElement captchaLabel = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.CssSelector("label[for='edit-english-captcha-answer']"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            string captchaText = captchaLabel.Text;
            Console.WriteLine("CAPTCHA label: " + captchaText);

            // 4.2 Tách nội dung trong ngoặc đơn ( )
            string answer = "";
            int start = captchaText.IndexOf("(");
            int end = captchaText.IndexOf(")");

            if (start != -1 && end != -1 && end > start)
            {
                answer = captchaText.Substring(start + 1, end - start - 1).Trim();
            }

            Console.WriteLine("CAPTCHA answer: " + answer);

            // 4.3 Điền CAPTCHA
            IWebElement captchaInput = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("edit-english-captcha-answer"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            captchaInput.Clear();
            captchaInput.SendKeys(answer);

            Console.WriteLine("✔ Đã điền CAPTCHA");


            /* ============================
             * 5. (TÙY CHỌN) CLICK ĐĂNG NHẬP
             * ============================ */

            IWebElement loginButton = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("edit-submit--2"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            loginButton.Click();
            Console.WriteLine("✔ Đã click nút Đăng nhập");

            /* ============================
             * 6. ĐIỀU HƯỚNG ĐẾN THỜI KHÓA BIỂU
             * ============================ */
            try
            {
                // 6.1 Click menu "Sinh viên"
                IWebElement sinhVienMenu = wait.Until(d =>
                {
                    try
                    {
                        var el = d.FindElement(By.CssSelector("a[title='Lý lịch sinh viên.']"));
                        return el.Displayed ? el : null;
                    }
                    catch { return null; }
                });
                sinhVienMenu.Click();
                Console.WriteLine("✔ Đã click menu Sinh viên");

                // 6.2 Click submenu "Tra cứu"
                IWebElement traCuuMenu = wait.Until(d =>
                {
                    try
                    {
                        var el = d.FindElement(By.XPath("//span[text()='Tra cứu']"));
                        return el.Displayed ? el : null;
                    }
                    catch { return null; }
                });
                Actions actions = new Actions(driver);
                actions.MoveToElement(traCuuMenu).Perform();
                Console.WriteLine("✔ Đã click submenu Tra cứu");

                // 6.3 Click mục "Lịch TKB - Lịch thi"
                IWebElement tkbLink = wait.Until(d =>
                {
                    try
                    {
                        var el = d.FindElement(By.XPath("//li[@class='leaf']/a[contains(text(),'Lịch TKB')]"));
                        return el.Displayed ? el : null;
                    }
                    catch { return null; }
                });
                tkbLink.Click();
                Console.WriteLine("✔ Đã vào trang Thời khóa biểu");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi điều hướng TKB: " + ex.Message);
            }



        }
        catch (Exception ex)
        {
            Console.WriteLine("Lỗi: " + ex.Message);
        }
        //finally
        //{
        //    Console.WriteLine("\nĐang đóng trình duyệt...");
        //    System.Threading.Thread.Sleep(2000);
        //    driver.Quit();
        //}
    }
}
