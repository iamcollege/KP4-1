using System;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace ktotoevent_kp.Pages
{
 public class EntityEditor : Window
 {
  public EntityEditor(object item)
  {
    Title="Редактирование записи"; Width=420; Height=500; WindowStartupLocation=WindowStartupLocation.CenterOwner;
   var panel=new StackPanel { Margin=new Thickness(15) }; var fields=item.GetType().GetProperties().Where(p=>p.CanWrite && (p.PropertyType==typeof(string)||p.PropertyType==typeof(int)||p.PropertyType==typeof(decimal)||p.PropertyType==typeof(DateTime))).ToList();
   foreach(var p in fields){ if(p.Name.StartsWith("ID_")) continue; var label=new TextBlock{Text=FieldName(p.Name)}; var box=new TextBox{Text=p.GetValue(item)?.ToString()??"",Margin=new Thickness(0,0,0,8)}; panel.Children.Add(label); panel.Children.Add(box); box.Tag=p; }
   var save=new Button{Content="Сохранить",Height=32}; save.Click+=(s,e)=>{foreach(var box in panel.Children.OfType<TextBox>()){var p=(PropertyInfo)box.Tag; try{p.SetValue(item,Convert.ChangeType(box.Text,p.PropertyType));}catch{MessageBox.Show("Проверьте значения полей.");return;}} DialogResult=true;}; panel.Children.Add(save); Content=panel;
  }
  private static string FieldName(string name)
  {
   var names = new Dictionary<string, string>
   {
    { "StageName", "Название артиста" }, { "ID_Genre", "Жанр" }, { "Fee", "Гонорар" },
    { "Phone", "Телефон" }, { "VenueName", "Название площадки" }, { "Address", "Адрес" },
    { "Capacity", "Вместимость" }, { "RentalCost", "Стоимость аренды" }, { "ClientName", "Клиент" },
    { "Email", "Электронная почта" }, { "GenreName", "Название жанра" }, { "StatusName", "Название статуса" },
    { "FullName", "ФИО" }, { "Position", "Должность" }, { "Login", "Логин" },
    { "Password", "Пароль" }, { "Role", "Роль" }, { "Title", "Название концерта" },
    { "EventDate", "Дата мероприятия" }, { "TicketPrice", "Цена билета" },
    { "ID_Status", "Статус" }, { "ID_Artist", "Артист" }, { "ID_Venue", "Площадка" },
    { "ID_Client", "Клиент" }, { "ID_Employee", "Сотрудник" }
   };
   return names.ContainsKey(name) ? names[name] : name;
  }
 }
 public class ArtistEditor : EntityEditor { public ArtistEditor(object item):base(item){} }
}
