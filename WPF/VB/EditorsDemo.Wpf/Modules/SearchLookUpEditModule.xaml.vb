Imports System.Collections
Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.DemoBase.DataClasses
Imports DevExpress.Xpf.Editors

Namespace EditorsDemo
    Public Partial Class SearchLookUpEditModule
        Inherits EditorsDemoModule
        Private dialogOwner As IDialogOwner
        Private control As Control

        Private ReadOnly Property ViewModel As CollectionViewViewModel
            Get
                Return CType(Resources("viewModel"), CollectionViewViewModel)
            End Get
        End Property
        Private ReadOnly Property NewItemRowID As Integer
            Get
                Return Employees.Count + 1
            End Get
        End Property
        Private ReadOnly Property Employees As IList
            Get
                Return ViewModel.Employees
            End Get
        End Property
        Private Property IsRecordValid As Boolean

        Public Sub New()
            InitializeComponent()
            options.FocusedEditor = searchLookUpEdit
            AddHandler searchLookUpEdit.ProcessNewValue, AddressOf searchLookUpEdit_ProcessNewValue
            AddHandler Unloaded, AddressOf SearchLookUpEditModule_Unloaded
        End Sub

        Private Sub SearchLookUpEditModule_Unloaded(sender As Object, e As RoutedEventArgs)
            If dialogOwner Is Nothing Then Return
            dialogOwner.CloseDialog(False)
        End Sub

        Private Sub searchLookUpEdit_ProcessNewValue(sender As DependencyObject, e As ProcessNewValueEventArgs)
            If control IsNot Nothing Then Return
            control = New ContentControl With {
                .Template = CType(Resources("addNewRecordTemplate"), ControlTemplate)
            }
            Dim row As Employee = New Employee()
            row.LastName = e.DisplayText
            row.Id = NewItemRowID
            row.BirthDate = Date.Now.AddYears(-21).Date

            control.DataContext = row
            Dim owner As FrameworkElement = TryCast(sender, FrameworkElement)
            Dim closeHandler As DialogClosedDelegate
            closeHandler = Sub(close)
                               If close IsNot Nothing AndAlso CBool(close) Then Employees.Add(control.DataContext)
                               control = Nothing
                           End Sub
            dialogOwner = FloatingContainer.ShowDialogContent(control, owner, Size.Empty, New FloatingContainerParameters() With {
                .Title = "Add New Record",
                .AllowSizing = False,
                .ClosedDelegate = closeHandler,
                .ContainerFocusable = False,
                .ShowModal = False
            })
            e.PostponedValidation = True
            e.Handled = True
            AddHandler CType(dialogOwner, FloatingContainer).Hiding, AddressOf SearchLookUpEditModule_Closing
        End Sub
        Private Sub SearchLookUpEditModule_Closing(sender As Object, e As CancelRoutedEventArgs)
            Dim result = CType(sender, FloatingContainer).DialogResult
            If result Is Nothing OrElse Not CBool(result) Then Return
            e.Cancel = Not GetRecordValid()
        End Sub
        Private Sub CloseAddNewRecordHandler(close As Boolean?)
            If close IsNot Nothing AndAlso CBool(close) Then Employees.Add(control.DataContext)
            control = Nothing
        End Sub
        Private Sub Validate(sender As Object, e As ValidationEventArgs)
            If TypeOf e.Value Is String AndAlso String.IsNullOrEmpty(TryCast(e.Value, String)) OrElse e.Value Is Nothing Then
                e.IsValid = False
                e.ErrorContent = "Please, input the field"
            End If
        End Sub
        Private Function GetRecordValid() As Boolean
            If control Is Nothing Then Return False
            Dim employee As Employee = TryCast(control.DataContext, Employee)
            If employee Is Nothing Then Return False
            Return Not Equals(employee.BirthDate, Nothing) AndAlso Not String.IsNullOrEmpty(employee.FirstName) AndAlso Not String.IsNullOrEmpty(employee.LastName) AndAlso Not String.IsNullOrEmpty(employee.JobTitle)
        End Function
    End Class
End Namespace
