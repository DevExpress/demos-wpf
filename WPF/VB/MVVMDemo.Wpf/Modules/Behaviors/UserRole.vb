Imports DevExpress.Mvvm.DataAnnotations
Imports System.ComponentModel.DataAnnotations

Namespace MVVMDemo.Behaviors
    Public Enum UserRole
        <Image("user_best")>
        <Display(Name:="Admin", Description:="High level of access")>
        Administrator

        <Image("user_lock")>
        <Display(Description:="Average level of access")>
        Moderator

        <Image("user")>
        <Display(Description:="Low level of access")>
        User
    End Enum
End Namespace
