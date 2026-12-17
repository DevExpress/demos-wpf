Imports System
Imports System.Collections.ObjectModel
Imports System.IO
Imports System.Linq
Imports System.Text
Imports CommonDemo.Helpers
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Security
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Dialogs
Imports DialogsDemo.Helpers

Namespace DialogsDemo
    Public Class FileDialogsViewModel
        Const MaxFileSize As Integer = 10 * 1024 * 1024 ' 10 MB
        Private ReadOnly Property DefaultPhotoGalleryPath As String
            Get
                Return GetPhotosPath("Photos")
            End Get
        End Property
        Public ReadOnly Property AdditionalPhotosPath As String
            Get
                Return GetPhotosPath("AdditionalPhotos")
            End Get
        End Property
        Private ReadOnly Property DefaultPhotoExtension As String
            Get
                Return ".jpg"
            End Get
        End Property

        <BindableProperty>
        Public Overridable Property Photos As ObservableCollection(Of PhotoData)
        <BindableProperty>
        Public Overridable Property CurrentPhoto As PhotoData

        <BindableProperty>
        Public Overridable Property DefaultExt As String
        <BindableProperty>
        Public Overridable Property GalleryDirectory As String

        Public ReadOnly Property Filters As Filters
            Get
                Return PhotoFilters
            End Get
        End Property
        Public Property Extensions As String()

        Public Sub New()
            UpdateExtensions()
            UpdateGallery(DefaultPhotoGalleryPath)
        End Sub

        Private Sub UpdateExtensions()
            Extensions = New String() {"JPG", "PNG", "BMP", "JPEG"}
            DefaultExt = Extensions.FirstOrDefault()
        End Sub
        Private Sub UpdateGallery(path As String)
            GalleryDirectory = IO.Path.GetFullPath(path)
            Photos = New ObservableCollection(Of PhotoData)(GetJPGPhotos(GalleryDirectory))
            CurrentPhoto = Photos.FirstOrDefault()
        End Sub

        Public Sub ChangeGalleryDirectory()
            Dim folderBrowser = GetFolderBrowserDialog()
            If folderBrowser.ShowDialog().Value Then
                UpdateGallery(folderBrowser.FileName)
            End If
        End Sub
        Public Sub UploadPhotos()
            Dim openDialog = GetOpenDialog()
            If openDialog.ShowDialog().Value Then
                For Each file In openDialog.FileNames
                    If Not CheckUploadingFile(file) Then
                        ShowMessage("Error", String.Format("The file '{0}' is not valid.", file))
                        Continue For
                    End If

                    Photos.Add(GetJPGPhoto(file))
                    Dim fileInGalleryPath = Path.Combine(GalleryDirectory, Path.GetFileName(file))
                    If SafePath.IsRooted(GalleryDirectory, fileInGalleryPath) Then CopyPhoto(file, fileInGalleryPath, uploading:=True)
                Next
            End If
        End Sub

        Private Function CheckUploadingFile(file As String) As Boolean
            ' Normalize Unicode
            Dim decoded = Uri.UnescapeDataString(file)
            decoded = decoded.Normalize(NormalizationForm.FormC)

            ' Check for UNC path
            If decoded.StartsWith("//") OrElse decoded.StartsWith("\\") Then Return False

            ' Check decoded name and check if file exists
            If decoded.Length = 0 OrElse Not IO.File.Exists(decoded) Then Return False

            ' Check extension
            Dim ext = Path.GetExtension(decoded)
            If String.IsNullOrEmpty(ext) OrElse Not Extensions.Contains(ext.Substring(1).ToUpperInvariant()) Then Return False

            ' Check file size
            If New FileInfo(decoded).Length > MaxFileSize Then Return False

            Return True
        End Function

        Public Sub DownloadPhoto()
            Dim saveDialog = GetSaveDialog()
            If saveDialog.ShowDialog().Value Then
                Dim file = saveDialog.FileName
                CopyPhoto(Path.Combine(GalleryDirectory, CurrentPhoto.PhotoName & DefaultPhotoExtension), file, uploading:=False)
            End If
        End Sub
        Public Function CanDownloadPhoto() As Boolean
            Return CurrentPhoto IsNot Nothing
        End Function

        Private Sub CopyPhoto(sourceFilePath As String, destFileName As String, uploading As Boolean)
            Try
                Dim path = If(uploading, destFileName, sourceFilePath)
                If Not SafePath.IsRooted(GalleryDirectory, path) Then Throw New UnauthorizedAccessException("Access to the specified path is denied.")
                File.Copy(sourceFilePath, destFileName, True)
            Catch e As Exception
                ShowMessage("Error", e.Message)
            End Try
        End Sub

        Private Sub ShowMessage(title As String, message As String)
            ThemedMessageBox.Show(title, message)
        End Sub

#Region "dialogs"
        Private Function GetOpenDialog() As DXOpenFileDialog
            Return New DXOpenFileDialog() With {
                .InitialDirectory = AdditionalPhotosPath,
                .Filter = Filters.GetFilterString(),
                .Title = "DX Open Dialog",
                .Multiselect = True
            }
        End Function
        Private Function GetSaveDialog() As DXSaveFileDialog
            Return New DXSaveFileDialog() With {
                .InitialDirectory = AdditionalPhotosPath,
                .DefaultExt = DefaultExt,
                .Title = "DX Save Dialog"
            }
        End Function
        Private Function GetFolderBrowserDialog() As DXOpenFileDialog
            Return New DXOpenFileDialog() With {
                .InitialDirectory = GetPhotosPath(String.Empty),
                .Title = "DX Open folder Dialog",
                .OpenFileDialogMode = OpenFileDialogMode.Folders
            }
        End Function
#End Region
    End Class
End Namespace
