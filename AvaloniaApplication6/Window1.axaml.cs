using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication6.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using AvaloniaApplication6.Models;
using Microsoft.VisualBasic;
using Tmds.DBus.Protocol;


namespace AvaloniaApplication6;

public partial class Window1 : Window
{
    public int new_box;
    public string photos;
    public int recomend;
    
    public Window1()
    {
        InitializeComponent();
    }

    public Window1(string names, string roles, string images)
    {
        InitializeComponent();
        wind_order();
        adminbox();
        if (roles == "Старший смены")
        {
            Button_chek.IsVisible = true;
        }
        
        nams.Text = names;
        rols.Text = roles;

        photos = images;
        DataContext = this;
        if (!string.IsNullOrWhiteSpace(photos))
        {
            asdg.Source = new Bitmap(photos);
        }

        if (roles == "Продавец" || roles == "Старший смены")
        {
            salerka.IsVisible = true;

        }
        else if (roles == "Администратор")
        {
            adminka.IsVisible = true;
        }
        else
        {
            adminka.IsVisible = false;
            salerka.IsVisible = false;
        }

        using (var bd = new PostgresContext())
        {
             var numorder = bd.Orders.Max(o => o.NumberOrder);
            
             recomend = numorder + 1;
            BoxOfNumberOrder.Watermark = string.Concat(recomend);
        }
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();

        }
        private void Button_OnClick(object? sender, RoutedEventArgs e)
        {
                if (BoxOfNumberOrder == null)
                {
                    error_num_order.Text = "Введите номер";
                }
                using (var bed = new PostgresContext())
                {
                    if (!int.TryParse(BoxOfNumberOrder.Text, out new_box))
                    {
                        error_num_order.Text = "Введите цифры";
                        return;
                    }
                    else if (BoxOfNumberOrder.Text.Length > 900000000)
                    {
                        error_num_order.Text = "Слишком большой номер";
                        return;
                    }
                    
                    bool stack = bed.Orders.Any(o => o.NumberOrder == new_box);
                    if (stack)
                    {
                        error_num_order.Text = "Введите не повторяющийся номер";
                        
                    }
                    
                    else
                    {
                        int numord = int.Parse(BoxOfNumberOrder.Text);
                        var window2 = new Window2(numord);
                        window2.ShowDialog(this);
                    }
                }
        }

        private void BoxOfNumberOrder_OnTextInput(object? sender, TextInputEventArgs e)
        {
            if (e.Source is TextBox textBox)
            {
                
                if (!string.IsNullOrEmpty(e.Text) && e.Text.Any(c => !char.IsDigit(c)))
                {
                    e.Handled = true; 
                }
            }
        }

        private void wind_order()
        {
            using (var bed = new PostgresContext())
            {
                Boxofvis.ItemsSource = bed.Orders.Include(m => m.Client).ThenInclude(c => c.Main).Include(o => o.Status).Select(m => new viewer_order
                {
                    order_id = m.OrderId,
                    num_ord = m.NumberOrder,
                    clients = m.Client.Main.Name,
                    status = m.Status.Name,
                    time_rent = m.TimeRent
                }).ToList();
            }
        
         
        }
        public class viewer_order
        {
            public int order_id;
            public int num_ord;
            public string clients;
            public string status;
            public string time_rent;
            
            public override string ToString()
            {
                return $"{num_ord} | {clients} | {status} | {time_rent:g}";
            }
        }

        private void Create_people_OnClick(object? sender, RoutedEventArgs e)
        {
            var Window3 = new Window3();
            Window3.ShowDialog(this);
        }

        private void Button_chek_OnClick(object? sender, RoutedEventArgs e)
        {
            if (Boxofvis.SelectedItem is not viewer_order selectedViewer)
            {
                error_num_order.Text = "Выберите заказ для изменения состояния";
                return;
            }
            
            using (var bd = new PostgresContext())
            {
                var orders = bd.Orders.Include(m => m.Status).FirstOrDefault(o => o.OrderId == selectedViewer.order_id);
                if (orders == null || orders.StatusId != 1)
                {
                    error_num_order.Text = "Выберите заказ для изменения состояния";
                    return;
                }

                orders.StatusId = 2;
                bd.SaveChanges();
                wind_order();
                
            }
            
        }

        private void Button_close_OnClick(object? sender, RoutedEventArgs e)
        {
            if (Boxofvis.SelectedItem is not viewer_order selectedViewer)
            {
                error_num_order.Text = "Выберите правельный заказ для изменения состояния";
                return;
            }
            
            using (var bd = new PostgresContext())
            {
                var orders = bd.Orders.Include(m => m.Status).FirstOrDefault(o => o.OrderId == selectedViewer.order_id);
                if (orders == null || orders.StatusId != 2)
                {
                    error_num_order.Text = "Выберите правельный заказ для изменения состояния";
                    return;
                }

                orders.StatusId = 3;
                bd.SaveChanges();
                wind_order();
                
            }
        }

        private void adminbox()
        {
            using (var bed = new PostgresContext())
            {
                Boxofinsert.ItemsSource = bed.Users.Include(m => m.Main).Select(m => new viewer_admin
                {
                    name = m.Main.Name,
                    time = m.Login
                }).ToList();
            }

           
           

        }

        public class viewer_admin
        {
            public string name;
            public DateTime? time;
            
            public override string ToString()
            {
                return $"{name} | {time}";
            }
        }
}
