Imports System.Windows

Namespace MVVMDemo.Behaviors
    Public Class CompositeCommandBehaviorViewModel
        Public Sub Register(userName As String)
            MessageBox.Show("Registered: " & userName)
        End Sub
        Public Function CanRegister(userName As String) As Boolean
            Return Not String.IsNullOrEmpty(userName)
        End Function

        Private logEntryIndex As Integer
        Public Sub Log(pLog As String)
            LogText = String.Format("Log entry {0}: {1}", System.Math.Min(System.Threading.Interlocked.Increment(logEntryIndex), logEntryIndex - 1), pLog)
        End Sub
        Public Overridable Property LogText As String
    End Class
End Namespace
