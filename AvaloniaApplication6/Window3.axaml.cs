using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AvaloniaApplication6.Context;
using AvaloniaApplication6.Models;

namespace AvaloniaApplication6;

public partial class Window3 : Window
{
    public int serial;
    public int num;
    public Window3()
    {
        InitializeComponent();
    }


    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        error.Text = "";
        if (Box_name.Text == null || Box_name.Text.Length >= 50)
        {
            error.Text = "Введите имя";
            return;
        }
        else if (Box_mail.Text == null || Box_mail.Text.Length >= 50)
        {
            error.Text = "Введите почту";
            return;
        }
        else if (Box_password.Text == null || Box_password.Text.Length >= 50 || Box_password.Text.Length <= 4)
        {   
            error.Text = "Введите пароль";
            return;
        }
        else if(Box_birth.SelectedDate == null )
        {
            error.Text = "Введите день рождение";
            return;
        }
        else if(Box_serial == null || !int.TryParse(Box_serial.Text, out int serial) || Box_serial.Text.Length != 4)
        {
            error.Text = "Введите правильную серию паспорта";
            return;
        }
        else if(Box_number == null || !int.TryParse(Box_number.Text, out int number) || Box_number.Text.Length != 6)
        {
            error.Text = "Введите номер паспорта";
            return;
        }
        else if (Box_addres == null) 
        {
            error.Text = "Введите адрес";
            return;
        }
        
        using (var bed = new PostgresContext())
        {
            var email = new Mail();
            
                email.Mail1 = Box_mail.Text;
                bed.Mail.Add(email);

                var main = new Main();
            
                main.Name = Box_name.Text;
                main.Password = Box_password.Text;
                main.MailId = bed.Mail.Max(m => m.MailId);
                bed.Mains.Add(main);
                
                var addr = new Addre();

                addr.Addres = Box_addres.Text;
                bed.Addres.Add(addr);

                var client = new Client();

                client.Birthday = DateOnly.FromDateTime(Box_birth.SelectedDate.Value.DateTime);
                client.PasSerial = Int32.Parse(Box_serial.Text);
                client.PasNum = int.Parse(Box_number.Text);
                client.MainId = bed.Mains.Max(m => m.MainId);
                client.AddresId = bed.Addres.Max(m => m.AddresId);
                
               
               
                bed.Clients.Add(client);
                bed.SaveChanges();
        }
    }
}