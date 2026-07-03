using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Interactions;
using System;
using System.Drawing;
using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;

namespace MobileTestAutomation
{
    public class Tests
    {
        private AndroidDriver driver;

        [SetUp]
        public void Setup()
        {
            var options = new AppiumOptions();

            options.PlatformName = "Android";
            options.DeviceName = "b9a76b69";
            options.AutomationName = "UiAutomator2";

            options.AddAdditionalAppiumOption("appPackage", "com.expandtesting.practice");
            options.AddAdditionalAppiumOption("appActivity", ".MainActivity");
            options.AddAdditionalAppiumOption("noReset", true);
            options.AddAdditionalAppiumOption("unicodeKeyboard", true);
            options.AddAdditionalAppiumOption("resetKeyboard", true);

            // Appium server URL (default local)
            var serverUri = new Uri("http://127.0.0.1:4723/");

            driver = new AndroidDriver(serverUri, options, TimeSpan.FromSeconds(60));
        }

        [Test]
        public void AppExistedCheckAndLaunch()
        {
            Assert.That(driver, Is.Not.Null);
        }


        [Test]
        public void CounterPageWithDefaultValue()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='01 COUNTER']")).Click();
            Thread.Sleep(500);
            var CounterElement = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_counter']"));
            string ActualValue = CounterElement.Text;
            string ExpectedValue = "0";
            Assert.That(ActualValue, Is.EqualTo(ExpectedValue));
        }

        [Test]
        public void IncrementAndDecrmentCounterValue()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='01 COUNTER']")).Click();
            Thread.Sleep(500);
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_increment']")).Click();
            var CounterElement = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_counter']"));
            string ActualValue = CounterElement.Text;
            string ExpectedValue = "1";
            Assert.That(ActualValue, Is.EqualTo(ExpectedValue));
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_decrement']")).Click();
            ActualValue = CounterElement.Text;
            ExpectedValue = "0";
            Assert.That(ActualValue, Is.EqualTo(ExpectedValue));
        }

        [Test]
        public void ResetTheCounterValue()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='01 COUNTER']")).Click();
            Thread.Sleep(500);
            var DefaultCounterElement = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_counter']"));
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_increment']")).Click();
            DefaultCounterElement = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_counter']"));
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_reset']")).Click();
            string ActualDefaultValue = DefaultCounterElement.Text;
            string ExpectedValue = "0";
            Assert.That(ActualDefaultValue, Is.EqualTo(ExpectedValue));
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_decrement']")).Click();
            DefaultCounterElement = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_counter']"));
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_reset']")).Click();
            ActualDefaultValue = DefaultCounterElement.Text;
            Assert.That(ActualDefaultValue, Is.EqualTo(ExpectedValue));
        }

        [Test]
        public void ScalingImageZoomIn()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='07 SCALE IMAGE']")).Click();
            // Example coordinates from Appium Inspector
            int finger1StartX = 298;
            int finger1StartY = 963;

            int finger1EndX = 136;   // move left
            int finger1EndY = 1072;   // move up

            int finger2StartX = 792;
            int finger2StartY = 1029;

            int finger2EndX = 1002;   // move right
            int finger2EndY = 1002;  // move down

            var finger1 = new PointerInputDevice(PointerKind.Touch, "finger1");
            var finger2 = new PointerInputDevice(PointerKind.Touch, "finger2");

            var finger1Sequence = new ActionSequence(finger1, 0);
            finger1Sequence.AddAction(finger1.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger1StartX,
                finger1StartY,
                TimeSpan.Zero));
            finger1Sequence.AddAction(finger1.CreatePointerDown(MouseButton.Left));
            finger1Sequence.AddAction(finger1.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger1EndX,
                finger1EndY,
                TimeSpan.FromMilliseconds(500)));
            finger1Sequence.AddAction(finger1.CreatePointerUp(MouseButton.Left));

            var finger2Sequence = new ActionSequence(finger2, 0);
            finger2Sequence.AddAction(finger2.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger2StartX,
                finger2StartY,
                TimeSpan.Zero));
            finger2Sequence.AddAction(finger2.CreatePointerDown(MouseButton.Left));
            finger2Sequence.AddAction(finger2.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger2EndX,
                finger2EndY,
                TimeSpan.FromMilliseconds(500)));
            finger2Sequence.AddAction(finger2.CreatePointerUp(MouseButton.Left));

            driver.PerformActions(new List<ActionSequence>
            {
               finger1Sequence,
               finger2Sequence
            });
        }

        [Test]
        public void ScalingImageZoomOut()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='07 SCALE IMAGE']")).Click();

            //zoomin
            // Example coordinates from Appium Inspector
            int fingers1StartX = 298;
            int fingers1StartY = 963;

            int fingers1EndX = 136;   // move left
            int fingers1EndY = 1072;   // move up

            int fingers2StartX = 792;
            int fingers2StartY = 1029;

            int fingers2EndX = 1002;   // move right
            int fingers2EndY = 1002;  // move down

            var fingers1 = new PointerInputDevice(PointerKind.Touch, "finger1");
            var fingers2 = new PointerInputDevice(PointerKind.Touch, "finger2");

            var fingers1Sequence = new ActionSequence(fingers1, 0);
            fingers1Sequence.AddAction(fingers1.CreatePointerMove(
                CoordinateOrigin.Viewport,
                fingers1StartX,
                fingers1StartY,
                TimeSpan.Zero));
            fingers1Sequence.AddAction(fingers1.CreatePointerDown(MouseButton.Left));
            fingers1Sequence.AddAction(fingers1.CreatePointerMove(
                CoordinateOrigin.Viewport,
                fingers1EndX,
                fingers1EndY,
                TimeSpan.FromMilliseconds(500)));
            fingers1Sequence.AddAction(fingers1.CreatePointerUp(MouseButton.Left));

            var fingers2Sequence = new ActionSequence(fingers2, 0);
            fingers2Sequence.AddAction(fingers2.CreatePointerMove(
                CoordinateOrigin.Viewport,
                fingers2StartX,
                fingers2StartY,
                TimeSpan.Zero));
            fingers2Sequence.AddAction(fingers2.CreatePointerDown(MouseButton.Left));
            fingers2Sequence.AddAction(fingers2.CreatePointerMove(
                CoordinateOrigin.Viewport,
                fingers2EndX,
                fingers2EndY,
                TimeSpan.FromMilliseconds(500)));
            fingers2Sequence.AddAction(fingers2.CreatePointerUp(MouseButton.Left));

            driver.PerformActions(new List<ActionSequence>
            {
               fingers1Sequence,
               fingers2Sequence
            });

            // Example coordinates (reverse of zoom in = pinch IN)
            int finger1StartX = 136;
            int finger1StartY = 1072;

            int finger1EndX = 298;
            int finger1EndY = 963;

            int finger2StartX = 1002;
            int finger2StartY = 1002;

            int finger2EndX = 792;
            int finger2EndY = 1029;

            var finger1 = new PointerInputDevice(PointerKind.Touch, "finger1");
            var finger2 = new PointerInputDevice(PointerKind.Touch, "finger2");

            var finger1Sequence = new ActionSequence(finger1, 0);
            finger1Sequence.AddAction(finger1.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger1StartX,
                finger1StartY,
                TimeSpan.Zero));
            finger1Sequence.AddAction(finger1.CreatePointerDown(MouseButton.Left));
            finger1Sequence.AddAction(finger1.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger1EndX,
                finger1EndY,
                TimeSpan.FromMilliseconds(500)));
            finger1Sequence.AddAction(finger1.CreatePointerUp(MouseButton.Left));

            var finger2Sequence = new ActionSequence(finger2, 0);
            finger2Sequence.AddAction(finger2.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger2StartX,
                finger2StartY,
                TimeSpan.Zero));
            finger2Sequence.AddAction(finger2.CreatePointerDown(MouseButton.Left));
            finger2Sequence.AddAction(finger2.CreatePointerMove(
                CoordinateOrigin.Viewport,
                finger2EndX,
                finger2EndY,
                TimeSpan.FromMilliseconds(500)));
            finger2Sequence.AddAction(finger2.CreatePointerUp(MouseButton.Left));

            driver.PerformActions(new List<ActionSequence>
            {
               finger1Sequence,
               finger2Sequence
            });
        }

        [Test]
        public void DoubleTapZoom()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='07 SCALE IMAGE']")).Click();

            var element = driver.FindElement(By.Id("com.expandtesting.practice:id/image"));

            var args = new Dictionary<string, object>
            {
             { "elementId", element.Id }
            };

            driver.ExecuteScript("mobile: doubleClickGesture", args);
        }

        [Test]
        public void EchoMessage()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='02 ECHO MESSAGE']")).Click();
            string Name = "Mahesh";
            driver.FindElement(By.XPath("//android.widget.EditText[@resource-id='com.expandtesting.practice:id/et_user_name']")).SendKeys(Name);
            driver.FindElement(By.XPath("//android.widget.Button[@text='OK']")).Click();
            string ActualEchoMessageIs = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_echo_message']")).Text;
            string EchoMessageIs = $"Welcome Back {Name}";
            Assert.That(ActualEchoMessageIs, Is.EqualTo(EchoMessageIs));
        }

        [Test]
        public void EchoMessageWithoutInput()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='02 ECHO MESSAGE']")).Click();
            driver.FindElement(By.XPath("//android.widget.Button[@text='OK']")).Click();
            string ActualEchoMessageIs = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_message']")).Text;
            string EchoMessageIs = "Please Enter Your  Name";
            Assert.That(ActualEchoMessageIs, Is.EqualTo(EchoMessageIs));
            driver.FindElement(By.XPath("//android.widget.Button[@text='OK']")).Click();
        }

        [Test]
        public void SelectLanguageType()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='03 LANGUAGES']")).Click();
            Thread.Sleep(500);
            driver.FindElement(By.XPath("//android.widget.RadioButton[@resource-id='com.expandtesting.practice:id/rb_language_3']")).Click();
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_submit']")).Click();
            string SelectedTextIs = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_result']")).Text;
            string ExpectedTextIs = "C#";
            Assert.That(SelectedTextIs, Is.EqualTo(ExpectedTextIs));
        }

        [Test]
        public void SubmitWithoutSelectingLanguageType()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='03 LANGUAGES']")).Click();
            Thread.Sleep(500);
            driver.FindElement(By.XPath("//android.widget.Button[@resource-id='com.expandtesting.practice:id/btn_submit']")).Click();
            string SelectedTextIs = driver.FindElement(By.XPath("//android.widget.TextView[@resource-id='com.expandtesting.practice:id/tv_result']")).Text;
            string ExpectedTextIs = "No answer has been selected";
            Assert.That(SelectedTextIs, Is.EqualTo(ExpectedTextIs));
        }

        [Test]
        public void ClearTheResponseAndSelectingLanguageType()
        {
            driver.FindElement(By.XPath("//android.widget.Button[@text='03 LANGUAGES']")).Click();
            driver.FindElement(By.Id("com.expandtesting.practice:id/rb_language_3")).Click();
            driver.FindElement(By.Id("com.expandtesting.practice:id/btn_submit")).Click();
            driver.FindElement(By.Id("com.expandtesting.practice:id/btn_clear")).Click();
            var result = driver.FindElement(By.Id("com.expandtesting.practice:id/tv_result")).Text;
            Assert.That(result, Is.Empty);
            var radioButton = driver.FindElement(By.Id("com.expandtesting.practice:id/rb_language_3"));
            Assert.That(bool.Parse(radioButton.GetAttribute("checked")), Is.False);
        }

        [TearDown]
        public void TearDown()
        {
            driver?.TerminateApp("com.expandtesting.practice");
        }
    }
}