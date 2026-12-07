using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
public class Main_Menu : MonoBehaviour
{

    private void Start()
    {
        EdgeOptions options = new EdgeOptions();

        // Path to your dedicated Bot Profile — REPLACE WITH YOUR OWN PATH
        string profilePath = @"C:\Users\<YOUR_USERNAME>\Desktop\WhatsAppBot";
        // This does the exact same thing as AddArgument
        options.AddAdditionalCapability("args", new string[] { @"user-data-dir=C:\Users\<YOUR_USERNAME>\Desktop\WhatsAppBot" });
        // Hide the "Controlled by automated software" bar
        //options.AddExcludedArgument("enable-automation");
        var excludedArgs = new List<string> { "enable-automation" };
        options.AddAdditionalCapability("excludeSwitches", excludedArgs);
        // 3. To hide the 'useAutomationExtension'
        options.AddAdditionalCapability("useAutomationExtension", false);
        // 2. Start the Edge Driver
        // Make sure msedgedriver.exe is in your debug folder or project root
        IWebDriver driver = new EdgeDriver(options);
        try
        {
            driver.Navigate().GoToUrl($"https://google.com");
        }
        catch 
        {
            Debug.Log("not working");
        }
        return;

        try
        {
            // 3. Open a specific chat directly
            string phoneNumber = "<COUNTRY_CODE><NUMBER>"; // Country code + Number — REPLACE WITH YOUR OWN
            driver.Navigate().GoToUrl($"https://web.whatsapp.com/send?phone={phoneNumber}");

            Console.WriteLine("Waiting for WhatsApp to load...");
            Thread.Sleep(15000); // 15 seconds for first-time load

            // 4. Find the hidden file input and upload
            // In C#, we use By.XPath
            var fileInput = driver.FindElement(By.XPath("//input[@type='file']"));

            string filePath = @"C:\Users\<YOUR_USERNAME>\Documents\Report_May.xlsx";
            fileInput.SendKeys(filePath);

            Console.WriteLine("File attached. Waiting for preview...");
            Thread.Sleep(3000);

            // 5. Click the Send Button
            var sendBtn = driver.FindElement(By.XPath("//span[@data-testid='send']"));
            sendBtn.Click();

            Console.WriteLine("🚀 Document sent successfully via C#!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Thread.Sleep(5000);
            // driver.Quit(); // Keep open to verify
        }
    }
}
