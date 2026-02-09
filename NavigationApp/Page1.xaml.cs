using Windows.Devices.Enumeration;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace NavigationApp
{
    public sealed partial class Page1 : Page
    {
        public Page1()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter != null)
            {
                txtMessage.Text = "Сообщение: " + e.Parameter.ToString();
            }
        }

        private void BtnToMain_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage), "Возврат со страницы 1");
        }

        private void BtnToPage2_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Page2), "Переход со страницы 1");
        }

        private void BtnToPage3_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Page3), "Переход со страницы 1");
        }
    }
}