using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using mur.Context;
using mur.Models;
using System.Threading.Tasks;

namespace mur
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ZhukovContext context = new ZhukovContext();

            if (LoginBox.Text != null && PassworBox.Text != null)
            {
                
                var user = await context.Users
                    .Include(x => x.Role)
                    .FirstOrDefaultAsync(x => x.Login == LoginBox.Text && x.Password == PassworBox.Text);

                if (user != null)
                {
                  
                    ProductWindow productWindow = new ProductWindow(user);
                    productWindow.Show();
                    this.Close();
                }
                else
                {
                    var message = MessageBoxManager.GetMessageBoxStandard("Уведомление",
                        "Не верный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Error);
                    await message.ShowAsync();
                }
            }
        }
    }
}