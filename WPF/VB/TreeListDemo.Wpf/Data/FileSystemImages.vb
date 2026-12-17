Imports System.Collections.Generic
Imports System.Windows.Media
Imports DevExpress.IconLibrary

Namespace TreeListDemo.Data
    Public Class FileSystemImages
        Private Shared ReadOnly images As Dictionary(Of String, ImageSource) = New Dictionary(Of String, ImageSource)()

        Private Shared Function ImageGet(name As String, Optional palette As IconPalette = IconPalette.Default) As ImageSource
            Dim image As ImageSource = Nothing
            If images.TryGetValue(name, image) Then Return image
            image = GetImage(name, palette)
            images.Add(name, image)
            Return image
        End Function

        Public Shared ReadOnly Property FileImage As ImageSource
            Get
                Return ImageGet("document", IconPalette.Neutral)
            End Get
        End Property
        Public Shared ReadOnly Property DiskImage As ImageSource
            Get
                Return ImageGet("data_storage")
            End Get
        End Property

        Public Shared ReadOnly Property ClosedFolderImage As ImageSource
            Get
                Return ImageGet("folder")
            End Get
        End Property
        Public Shared ReadOnly Property OpenedFolderImage As ImageSource
            Get
                Return ImageGet("folder_open")
            End Get
        End Property
    End Class
End Namespace
