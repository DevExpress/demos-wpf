
Namespace GridDemo
    Public Class IssueData
        Public Sub New(id As Integer, subject As String, userId As Integer, created As Date, votes As Integer, priority As Priority)
            Me.Id = id
            Me.Subject = subject
            Me.UserId = userId
            Me.Created = created
            Me.Votes = votes
            Me.Priority = priority
        End Sub
        Public ReadOnly Id As Integer
        Public Property Subject As String
        Public Property UserId As Integer
        Public Property Created As Date
        Public Property Votes As Integer
        Public Property Priority As Priority

        Public Function Clone() As IssueData
            Return New IssueData(Id, Subject, UserId, Created, Votes, Priority)
        End Function
    End Class
End Namespace
