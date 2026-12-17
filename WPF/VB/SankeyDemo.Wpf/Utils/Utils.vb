Imports System
Imports System.Data
Imports System.IO
Imports System.Windows
Imports System.Xml
Imports System.Xml.Linq
Imports DevExpress.Utils

Namespace SankeyDemo
    Public Module Utils
        Public Function GetRelativePath(name As String) As String
            name = "Data\" & name
            Dim dir As DirectoryInfo = New DirectoryInfo(DevExpress.DemoData.Helpers.DataFilesHelper.DataDirectory)
            For i = 0 To 10
                Dim filePath = Path.Combine(dir.FullName, name)
                If File.Exists(filePath) Then Return filePath
                dir = Directory.GetParent(dir.FullName)
            Next
            Return String.Empty
        End Function
        Public Function CreateDataSet(xmlFileName As String) As DataTable
            Dim filePath = GetRelativePath(xmlFileName)
            If Not String.IsNullOrWhiteSpace(filePath) Then
                Dim dataSet As DataSet = New DataSet()
                dataSet.ReadXml(filePath)
                If dataSet.Tables.Count > 0 Then Return dataSet.Tables(0)
            End If
            Return Nothing
        End Function
        Public Function GetFileUri(fileName As String) As Uri
            Return New Uri("/SankeyDemo;component/Data/" & fileName, UriKind.RelativeOrAbsolute)
        End Function
        Public Sub SetDatabasePath()
            Const dbName = "nwind.mdb"
            Const pathToDbTag = "|pathToDb|"
            Dim path = GetRelativePath(dbName)
            If String.IsNullOrEmpty(path) Then Return
            Dim connectionString As String = TryCast(Properties.Settings.Default("nwindConnectionString"), String)
            If String.IsNullOrEmpty(connectionString) Then Return
            connectionString = connectionString.Replace(pathToDbTag, path)
            Properties.Settings.Default("nwindConnectionString") = connectionString
        End Sub
    End Module
    Public Module DataLoader
        Private Function GetStream(fileName As String) As Stream
            Dim uri = GetResourceUri(fileName)
            Return Application.GetResourceStream(uri).Stream
        End Function
        Public Function GetResourceUri(fileName As String) As Uri
            fileName = "/SankeyDemo;component" & fileName
            Return New Uri(fileName, UriKind.RelativeOrAbsolute)
        End Function
        Public Function LoadXDocumentFromResources(fileName As String) As XDocument
            Try
                Return SafeXml.CreateXDocument(GetStream(fileName))
            Catch
                Return Nothing
            End Try
        End Function
        Public Function LoadXmlDocumentFromResources(fileName As String) As XmlDocument
            Try
                Return SafeXml.CreateDocument(GetStream(fileName))
            Catch
                Return Nothing
            End Try
        End Function
    End Module
    Public Class Export
        Public Property Exporter As String
        Public Property Importer As String
        Public Property Sum As Double

        Public Sub New(from As String, [to] As String, weight As Double)
            Exporter = from
            Importer = [to]
            Sum = weight
        End Sub
    End Class
End Namespace
