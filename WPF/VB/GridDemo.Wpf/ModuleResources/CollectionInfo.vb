Imports System.Collections

Namespace GridDemo
    Public Class CollectionInfo
        Private _Collection As System.Collections.IEnumerable, _Description As String
        Public Sub New(collection As IEnumerable, description As String)
            Me.Collection = collection
            Me.Description = description
        End Sub

        Public Property Collection As IEnumerable
            Get
                Return _Collection
            End Get
            Private Set(value As IEnumerable)
                _Collection = value
            End Set
        End Property

        Public Property Description As String
            Get
                Return _Description
            End Get
            Private Set(value As String)
                _Description = value
            End Set
        End Property
    End Class
End Namespace
