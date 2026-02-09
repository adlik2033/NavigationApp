using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace NavigationApp
{
    public sealed partial class Page3 : Page
    {
        public Page3()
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
            Frame.Navigate(typeof(MainPage), "Возврат со страницы 3");
        }

        private void BtnToPage1_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Page1), "Переход со страницы 3");
        }

        private void BtnToPage2_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Page2), "Переход со страницы 3");
        }
    }
}