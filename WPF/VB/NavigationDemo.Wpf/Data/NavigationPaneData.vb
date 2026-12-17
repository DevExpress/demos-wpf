Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Media
Imports DevExpress.Data.Utils
Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.DemoBase.DataClasses

Namespace NavigationDemo
    Public Module NavigationPaneData
        Public rnd As NonCryptographicRandom = NonCryptographicRandom.Default
        Private users As String() = New String() {"Peter Dolan", "Ryan Fischer", "Richard Fisher", "Tom Hamlett", "Mark Hamilton", "Steve Lee", "Jimmy Lewis", "Jeffrey W McClain", "Andrew Miller", "Dave Murrel", "Bert Parkins", "Mike Roller", "Ray Shipman", "Paul Bailey", "Brad Barnes", "Carl Lucas", "Jerry Campbell"}
        Private subject As String() = New String() {"Implementing DevExpress MasterView control into Accounting System.", "Web Edition: Data Entry Page. The issue with date validation.", "Payables Due Calculator. It is ready for testing.", "Web Edition: Search Page. It is ready for testing.", "Main Menu: Duplicate Items. Somebody has to review all menu items in the system.", "Receivables Calculator. Where can I found the complete specs", "Ledger: Inconsistency. Please fix it.", "Receivables Printing. It is ready for testing.", "Screen Redraw. Somebody has to look at it.", "Email System. What library we are going to use?", "Adding New Vendors Fails. This module doesn't work completely!", "History. Will we track the sales history in our system?", "Main Menu: Add a File menu. File menu is missed!!!", "Currency Mask. The current currency mask in completely inconvinience.", "Drag & Drop. In the schedule module drag & drop is not available.", "Data Import. What competitors databases will we support?", "Reports. The list of incomplete reports.", "Data Archiving. This features is still missed in our application", "Email Attachments. How to add the multiple attachment? I did not find a way to do it.", "Check Register. We are using different paths for different modules.", "Data Export. Our customers asked for export into Excel"}

        Private Function GetBoolean() As Boolean
            Dim ret = rnd.Next(7)
            Return ret > 4
        End Function
        Private Function GetIsRead() As Boolean
            Dim ret = rnd.Next(7)
            Return ret > 1
        End Function
        Private Function GetImportance() As Integer
            Dim ret = rnd.Next(7)
            If ret > 2 Then ret = 1
            Return ret
        End Function
        Private Function GetSent() As Date
            Dim ret = Date.Now
            Dim r = rnd.Next(12)
            If r > 1 Then ret = ret.AddDays(-rnd.Next(50))
            ret = ret.AddMinutes(-rnd.Next(ret.Minute + ret.Hour * 60 + 360))
            Return ret
        End Function
        Private Function GetReceived(sent As Date) As Date
            Return sent.AddMinutes(10 + rnd.Next(120))
        End Function
        Private Function GetSubject() As String
            Return subject(rnd.Next(subject.Length - 1))
        End Function
        Private Function GetRandomUser() As String
            Return users(rnd.Next(users.Length - 2))
        End Function
        Private Function GetFixedUser() As String
            Return users(users.Length - 1)
        End Function

        Public ReadOnly Property JournalData As IList(Of JournalItem)
            Get
                Return journalDataField
            End Get
        End Property
        Public ReadOnly Property NotesData As IList(Of NotesItem)
            Get
                Return notesDataField
            End Get
        End Property
        Public ReadOnly Property TasksData As IList(Of TasksItem)
            Get
                Return tasksDataField
            End Get
        End Property
        Public ReadOnly Property ContactsData As IList(Of ContactItem)
            Get
                Return contactsDataField
            End Get
        End Property
        Public ReadOnly Property MailData As IDictionary(Of NavigationId, IList(Of MailItem))
            Get
                Return mailDataField
            End Get
        End Property

        Private ReadOnly icons As Dictionary(Of String, ImageSource) = New Dictionary(Of String, ImageSource)()
        Private journalDataField As IList(Of JournalItem) = CreateJournalData()
        Private notesDataField As IList(Of NotesItem) = CreateNotesData()
        Private tasksDataField As IList(Of TasksItem) = CreateTasksData()
        Private contactsDataField As IList(Of ContactItem) = CreateContactsData()
        Private mailDataField As Dictionary(Of NavigationId, IList(Of MailItem)) = CreateMailData()

        Private Function CreateJournalData() As IList(Of JournalItem)
            Dim result = New List(Of JournalItem)()
            For i = 0 To 9
                result.Add(New JournalItem(GetSent(), GetSubject()))
            Next
            Return result
        End Function
        Private Function CreateNotesData() As IList(Of NotesItem)
            Dim result = New List(Of NotesItem)()
            For i = 0 To 9
                result.Add(New NotesItem(GetRandomUser(), GetSubject()))
            Next
            Return result
        End Function
        Private Function CreateTasksData() As IList(Of TasksItem)
            Dim result = New List(Of TasksItem)()
            For i = 0 To 9
                result.Add(New TasksItem(GetIcon("Tasks"), GetBoolean(), GetSubject(), GetSent()))
            Next
            Return result
        End Function
        Private Function CreateMailData() As Dictionary(Of NavigationId, IList(Of MailItem))
            Dim result = New Dictionary(Of NavigationId, IList(Of MailItem))()
            result.Add(NavigationId.Inbox, CreateMailCollection())
            result.Add(NavigationId.Outbox, CreateEmptyMailCollection())
            result.Add(NavigationId.SentItems, CreateMailCollection(allItemsRead:=True, fromFixedUser:=True))
            result.Add(NavigationId.DeletedItems, CreateMailCollection(allItemsRead:=True))
            result.Add(NavigationId.Drafts, CreateEmptyMailCollection())
            Return result
        End Function
        Private Function CreateMailCollection(Optional allItemsRead As Boolean? = Nothing, Optional fromFixedUser As Boolean = False) As IList(Of MailItem)
            Dim result = New List(Of MailItem)()
            For i = 0 To 79
                Dim sent As Date = GetSent()
                result.Add(New MailItem(GetImportance(), GetBoolean(), If(allItemsRead, GetIsRead()), GetSubject(), If(fromFixedUser, GetFixedUser(), GetRandomUser()), If(fromFixedUser, GetRandomUser(), GetFixedUser()), sent, GetReceived(sent)))
            Next
            Return result
        End Function
        Private Function CreateContactsData() As IList(Of ContactItem)
            Return New List(Of ContactItem)(EmployeesWithPhotoData.DataSource.Take(15).[Select](Function(x) New ContactItem() With {
.FirstName = x.FirstName,
.LastName = x.LastName,
.Email = x.EmailAddress
}))
        End Function
        Private Function CreateEmptyMailCollection() As IList(Of MailItem)
            Return New List(Of MailItem)()
        End Function
        Public Function GetIcon(id As String) As ImageSource
            Dim icon As ImageSource
            If Not icons.TryGetValue(id, icon) Then
                icon = CreateIcon(id)
                icons.Add(id, icon)
            End If
            Return icon
        End Function
        Private Function CreateIcon(id As String) As ImageSource
            Select Case id
                Case "Calendar"
                    Return DXImageExtension.CreateImageSource("calendar", palette:=IconPalette.Neutral)
                Case "Contacts"
                    Return DXImageExtension.CreateImageSource("contact_card")
                Case "DeletedItems"
                    Return DXImageExtension.CreateImageSource("table_row_delete")
                Case "Drafts"
                    Return DXImageExtension.CreateImageSource("layout_view_draft")
                Case "FolderList"
                    Return DXImageExtension.CreateImageSource("folder_open")
                Case "Inbox"
                    Return DXImageExtension.CreateImageSource("mail_inbox", palette:=IconPalette.Neutral)
                Case "Journal"
                    Return DXImageExtension.CreateImageSource("book")
                Case "Mail"
                    Return DXImageExtension.CreateImageSource("mail")
                Case "Notes"
                    Return DXImageExtension.CreateImageSource("notepad", palette:=IconPalette.Neutral)
                Case "Outbox"
                    Return DXImageExtension.CreateImageSource("document_sent")
                Case "PersonalFolders"
                    Return DXImageExtension.CreateImageSource("home")
                Case "SentItems"
                    Return DXImageExtension.CreateImageSource("send", palette:=IconPalette.Neutral)
                Case "Shortcuts"
                    Return DXImageExtension.CreateImageSource("document_settings")
                Case "Tasks"
                    Return DXImageExtension.CreateImageSource("clipboard_task_list")
                Case "TextBox"
                    Return DXImageExtension.CreateImageSource("text_box")
                Case Else
                    Return Nothing
            End Select
        End Function
    End Module
    Public Class JournalItem
        Public Sub New()
            [Date] = Date.Now
            Time = Date.Now
        End Sub
        Public Sub New(dateTime As Date, description As String)
            [Date] = dateTime
            Time = dateTime
            Me.Description = description
        End Sub
        Public Property [Date] As Date
        Public Property Time As Date

        Public Property Description As String
    End Class
    Public Class NotesItem
        Public Sub New()
        End Sub
        Public Sub New(name As String, description As String)
            Me.Name = name
            Me.Description = description
        End Sub
        Public Property Name As String
        Public Property Description As String
    End Class
    Public Class TasksItem
        Public Sub New()
            Image = GetIcon("Tasks")
            [Date] = Date.Now
        End Sub
        Public Sub New(image As ImageSource, check As Boolean, subject As String, [date] As Date)
            Me.Image = image
            Me.Check = check
            Me.Subject = subject
            Me.Date = [date]
        End Sub
        Public Property Image As ImageSource
        Public Property Check As Boolean
        Public Property Subject As String
        Public Property [Date] As Date
    End Class

    Public Class MailItem
        Public Sub New(importance As Integer, hasAttachment As Boolean, isRead As Boolean, subject As String, from As String, [to] As String, sent As Date, receive As Date)
            Me.Importance = importance
            Me.HasAttachment = hasAttachment
            Me.IsRead = isRead
            Image = GetIcon(If(Me.IsRead, "TextBox", "Mail"))
            Me.Subject = subject
            Me.From = from
            Me.To = [to]
            Me.Sent = sent
            Me.Receive = receive
        End Sub
        Public Property Importance As Integer
        Public Property HasAttachment As Boolean
        Public Property IsRead As Boolean
        Public Property Image As ImageSource
        Public Property Subject As String
        Public Property From As String
        Public Property [To] As String
        Public Property Sent As Date
        Public Property Receive As Date
    End Class
    Public Class ContactItem
        Public Property FirstName As String
        Public Property LastName As String
        Public Property Email As String
    End Class
End Namespace
