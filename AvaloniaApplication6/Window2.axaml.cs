using System;
using System.Diagnostics.Metrics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AvaloniaApplication6.Context;
using AvaloniaApplication6.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApplication6;

public partial class Window2 : Window
{
    public int ordnum;
    public Window2()
    {
        InitializeComponent();
        
    }
    public Window2(int boxoforder)
    {
        ordnum = boxoforder;
        InitializeComponent();
        infos();
    }

    private void infos()
    {
        using (var bed = new PostgresContext())
        {
            DataContext = this;
            box_name.ItemsSource = bed.Mains.Select(m => m.Name).ToList();
            box_usluga.ItemsSource = bed.Services.Select(m => m.Name).ToList();
        }
    }
    
    

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        error_name.Text = "";
        error_time.Text = "";
        error_uslugi.Text = "";
        
        bool error = false;
        var basd = new PostgresContext();
        
        if (string.IsNullOrEmpty(box_name.Text) || basd.Mains.FirstOrDefaultAsync(m=> m.Name == box_name.Text).Result == null)
        {
            error_name.Text = "Введите имя";
            error = true;
        }
        else if (timer_aren.Text == null || !int.TryParse(timer_aren.Text, out int timeValue) || timeValue >= 73 || timeValue <= 1)
        {
            error_time.Text = "Введите время аренды не превышающее 72 часа";
            error = true;
        }
        else if (box_usluga.SelectedItems == null || box_usluga.SelectedItems.Count == 0)
        {
            error_uslugi.Text = "Выберите услуги";
            error = true;
        }

        if (error == true)
        {
            return;
        }

        using (var db = new PostgresContext())
        {
            var order = new Order();
            {
                var name_id = db.Mains.FirstOrDefault(m => m.Name == box_name.Text);
                var id_name = db.Clients.FirstOrDefault(m => m.MainId == name_id.MainId);
                order.NumberOrder = ordnum;
                order.DataCreate = DateTime.Now;
                order.TimeRent = Convert.ToString(timer_aren.Text) + ":00:00";
                order.ClientId = id_name.ClientId;
                order.StatusId = 1;
                db.Orders.Add(order);
                db.SaveChanges();
                
            }
            foreach (var item in box_usluga.SelectedItems)
            {
                var serviceName = item.ToString();
                var service = db.Services.FirstOrDefault(s => s.Name == serviceName);
                if (service != null)
                {
                    var service1 = new Service1
                    {
                        OrderId = order.OrderId,
                        ServiceId = service.ServiceId
                    };
                    db.Services1.Add(service1);
                }
            }
            db.SaveChanges();
            this.Close();
        }  
    }
}