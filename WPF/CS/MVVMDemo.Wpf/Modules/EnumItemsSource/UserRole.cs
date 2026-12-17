using System.ComponentModel.DataAnnotations;
using DevExpress.Mvvm.DataAnnotations;

namespace MVVMDemo.EnumItemsSource {
    public enum UserRole {
        [Image("user_best")]
        [Display(Name = "Admin", Description = "High level of access")]
        Administrator,

        [Image("user_lock")]
        [Display(Description = "Average level of access")]
        Moderator,

        [Image("user")]
        [Display(Description = "Low level of access")]
        User
    }
}
