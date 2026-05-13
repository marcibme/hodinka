using Microsoft.Live;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hódinka
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window, IRefreshTokenHandler
    {

        private const string ClientID = "0000000048122D4E";
        //private LiveAuthForm authForm;
        private LiveAuthClient liveAuthClient;
        private LiveConnectClient liveConnectClient;
        private RefreshTokenInfo refreshTokenInfo;
        string[] scopes = new[] { "wl.basic", "wl.signin", "wl.skydrive_update" };

        public LoginWindow()
        {
            InitializeComponent();

        }


        private async Task upload()
        {
            LiveConnectClient client;
            var auth = new LiveAuthClient("000000004813D68C");
            var result = await auth.InitializeAsync(scopes);

            // If you're not connected yet, that means you'll have to log in.
            if (result.Status != LiveConnectSessionStatus.Connected)
            {
                string loginString = auth.GetLoginUrl(scopes);
                Uri loginUrl = new Uri(loginString);
                loginBrowser.Navigate(loginUrl);
                
                // This will automatically show the login screen
                //result = await auth.GetLoginUrl(new[] { "wl.basic", "wl.signin", "wl.skydrive_update" });
            }

            if (result.Status == LiveConnectSessionStatus.Connected)
            {
                client = new LiveConnectClient(result.Session);
            }
        }

        Task IRefreshTokenHandler.SaveRefreshTokenAsync(RefreshTokenInfo tokenInfo)
        {
            // Note: 
            // 1) In order to receive refresh token, wl.offline_access scope is needed.
            // 2) Alternatively, we can persist the refresh token.
            return Task.Factory.StartNew(() =>
            {
                this.refreshTokenInfo = tokenInfo;
            });
        }

        Task<RefreshTokenInfo> IRefreshTokenHandler.RetrieveRefreshTokenAsync()
        {
            return Task.Factory.StartNew<RefreshTokenInfo>(() =>
            {
                return this.refreshTokenInfo;
            });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            upload();
        }
    }
}
