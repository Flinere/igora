using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaApplication6.Context;
using System;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using AvaloniaApplication6.Models;

namespace AvaloniaApplication6;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

    }
    
         private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
         {
            string login = Loguser.Text ?? "";
            string password = Passuser.Text ?? "";
            

            await using (var db = new PostgresContext())
            {          
                var user = await db.Mains
                    .Include(m => m.Mail)
                
               
                    .FirstOrDefaultAsync(m => m.Mail.Mail1 == login && m.Password == password);

                if (user != null)
                {
                    
                    
                    var usser = await db.Users
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.MainId == user.MainId);
                    string names = user.Name;
                    string roles = usser?.Role?.Role1 ?? "Пользователь";
                    string phote = usser?.Main?.image ?? string.Empty;

                    if (roles != "Пользователь")
                    {
                        usser.Login = DateTime.Now;
                        db.Users.Update(usser);
                        await db.SaveChangesAsync();

                    }
                    
                    var mainWindow = new Window1(names, roles,phote);
                        mainWindow.Show();
                        this.Close();
                    


                }

                else
                {
                    texter.Text = "Неправильный логин или пароль!";
                }
            }
        }

    private void ToggleButton_Checked_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Passuser.PasswordChar = '\0';
    }

    private void ToggleButton_Unchecked_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Passuser.PasswordChar = '*';
    }
}

