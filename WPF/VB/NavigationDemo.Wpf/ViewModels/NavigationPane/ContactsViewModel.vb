Imports DevExpress.Mvvm
Imports System.Collections.Generic

Namespace NavigationDemo
    Public Class ContactsViewModel
        Inherits ViewModelBase
        Public Overridable Property FirstName As String
        Public Overridable Property LastName As String
        Public Overridable Property Email As String

        Public Overridable Sub AddContact()
            Dim viewModel = CType(Parameter, ContactsNavigationViewModel)
            Dim contacts = New List(Of ContactItem)(viewModel.Contacts)
            contacts.Add(New ContactItem() With {
                .FirstName = FirstName,
                .LastName = LastName,
                .Email = Email
            })
            viewModel.Contacts = contacts
            FirstName = String.Empty
            LastName = String.Empty
            Email = String.Empty
        End Sub
        Public Overridable Function CanAddContact() As Boolean
            Return Not (String.IsNullOrEmpty(FirstName) OrElse String.IsNullOrEmpty(FirstName))
        End Function
    End Class
End Namespace
