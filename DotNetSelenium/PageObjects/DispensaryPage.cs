using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;

namespace DotNetSelenium.PageObjects
{
    public class DispensaryPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private readonly CommonEvents commonEvents;

        public DispensaryPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            commonEvents = new CommonEvents(driver);
        }

        // Write the required locators here     

        /// <summary>
        /// Test Case 1 : Logs in using the provided credentials and retrieves the page title and URL.
        /// </summary>
        /// <param name="credentials">Dictionary with keys "username" and "password".</param>
        /// <returns>
        /// A tuple containing:
        /// - bool: True if "Registered Patient" text is displayed,
        /// - string: Title of the page,
        /// - string: URL of the page.
        /// </returns>
        public (bool isLoggedIn, string pageTitle, string pageUrl) LoginAndVerifyPageInfo(Dictionary<string, string> credentials)
        {
            bool isTextDisplayed = false;
            string pageTitle = string.Empty;
            string pageUrl = string.Empty;

            // Write your logic here.

            return (isTextDisplayed, pageTitle, pageUrl);
        }

        /// <summary>
        /// Test Case 2 : Verifies whether the Dispensary module is present by waiting for and clicking the Dispensary link.
        /// </summary>
        /// <returns>True if the Dispensary module is displayed; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if any issue occurs during the interaction.</exception>
        /// <remarks>
        /// Logs steps to the console for traceability during execution.
        /// </remarks>

        public bool VerifyDispensaryModuleIsPresentOrNot()
        {
            bool dispensaryModuleIsDisplayed = false;

            // Write your logic here

            return dispensaryModuleIsDisplayed;
        }

        /// <summary>
        /// Test Case 3 : Verifies that all submodules under the Dispensary module are displayed and navigates to the Dispensary module.
        /// </summary>
        /// <returns>
        /// True if all submodules are present and the Dispensary module is clicked successfully; otherwise, false.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if any error occurs during element interactions or module verification.
        /// </exception>
        /// <remarks>
        /// Highlights and validates the visibility of each submodule: Prescription, Sale, Stock, Counter, Reports, and Patient Consumption.
        /// </remarks>

        public bool VerifyAllSubModulesArePresentAndClickOnDispensary()
        {
            bool patientConsumptionSubModuleIsDisplayed = false;

        //    Write your logic here
           
            return patientConsumptionSubModuleIsDisplayed;
        }

        
        /// <summary>
        /// Test Case 4 : This method performs a keyboard operation (Alt + N) to open the "Add New Patient" popup 
        /// and retrieves its title.
        /// Description: Simulates the Alt + N keyboard shortcut, verifies if the "Add New Patient" 
        /// popup is displayed, and fetches the title of the popup.
        /// </summary>
        /// <returns>Returns the title of the "Add New Patient" page.</returns>
        /// <exception cref="Exception">Throws exception if any issue occurs during execution.</exception>
        /// <author>Yaksha</author>
        public string PerformKeyboardOperationToOpenPopup()
        {
            string pageName = string.Empty;
            
            // Write your logic here

            return pageName;
        }
        /// <summary>
        /// Test Case 5 : Validates and retrieves the error message displayed in the First Name text field after clicking the OK button.
        /// </summary>
        /// <returns>
        /// A string containing the error message text. Returns an empty string if no message is found.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if an error occurs during interaction with the elements.
        /// </exception>
        /// <remarks>
        /// Highlights the OK button and error field, performs the click, and extracts the error text if present.
        /// </remarks>

        public string ValidateErrorMessageInFirstnameTextfield()
        {
            string errorMessageText = string.Empty;

            // Write your logic here
            
            return errorMessageText;
        }

        /// <summary>
        /// Test Case 6: Fills out and verifies new patient information fields: First Name, Middle Name, Last Name, Age, and Contact Number.
        /// </summary>
        /// <param name="expectedData">
        /// A dictionary containing expected values with keys: "firstName", "middleName", "lastName", "age", and "contact".
        /// </param>
        /// <returns>
        /// A tuple with the entered values: (FirstName, MiddleName, LastName, Age, ContactNumber).
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if any interaction with form fields fails.
        /// </exception>
        /// <remarks>
        /// Each field is clicked, filled, and its value is retrieved for verification.
        /// </remarks>


        public (string FirstName, string MiddleName, string LastName, string Age, string ContactNumber)
        FillAndVerifyNewPatientInfo(Dictionary<string, string> expectedData)
        {
            string firstNameValue = string.Empty;
            string middleNameValue = string.Empty;
            string lastNameValue = string.Empty;
            string ageValue = string.Empty;
            string contactValue = string.Empty;

            // Write your logic here

            return (firstNameValue, middleNameValue, lastNameValue, ageValue, contactValue);
        }

    }
}
