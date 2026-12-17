Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.IO
Imports System.Linq
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media.Animation
Imports System.Windows.Threading
Imports DevExpress.Data.Utils
Imports DevExpress.Data.Utils.Clipboard.Wpf
Imports DevExpress.Utils
Imports DevExpress.Xpf.Grid

Namespace GridDemo
    <DevExpress.Xpf.DemoBase.CodeFile("ModuleResources/CopyPasteTemplates.xaml")>
    <DevExpress.Xpf.DemoBase.CodeFile("ModuleResources/CopyPasteClasses.(cs)")>
    Public Partial Class CopyPasteOperations
        Inherits GridDemoModule
        Public Shared ReadOnly PasteCompetedEvent As RoutedEvent

        Friend Property Counter As Integer
        Public Shared ReadOnly PastUnderFocusedRowProperty As DependencyProperty
        Public Shared ReadOnly FocusedGridProperty As DependencyProperty
        Shared Sub New()
            PastUnderFocusedRowProperty = DependencyProperty.Register("PastUnderFocusedRow", GetType(Boolean), GetType(CopyPasteOperations), New PropertyMetadata(True))
            FocusedGridProperty = DependencyProperty.Register("FocusedGrid", GetType(FocusedGrid), GetType(CopyPasteOperations), New PropertyMetadata(FocusedGrid.None, Sub(d, e) CType(d, CopyPasteOperations).UpdateAnimationTarget()))
            PasteCompetedEvent = EventManager.RegisterRoutedEvent("PasteCompeted", RoutingStrategy.Direct, GetType(RoutedEventHandler), GetType(CopyPasteOperations))
        End Sub
        Public Custom Event PasteCompeted As RoutedEventHandler
            AddHandler(value As RoutedEventHandler)
                [AddHandler](PasteCompetedEvent, value)
            End AddHandler
            RemoveHandler(value As RoutedEventHandler)
                [RemoveHandler](PasteCompetedEvent, value)
            End RemoveHandler
            RaiseEvent(sender As Object, e As RoutedEventArgs)
            End RaiseEvent
        End Event
        Public Property PastUnderFocusedRow As Boolean
            Get
                Return GetValue(PastUnderFocusedRowProperty)
            End Get
            Set(value As Boolean)
                SetValue(PastUnderFocusedRowProperty, value)
            End Set
        End Property
        Public Property FocusedGrid As FocusedGrid
            Get
                Return GetValue(FocusedGridProperty)
            End Get
            Set(value As FocusedGrid)
                SetValue(FocusedGridProperty, value)
            End Set
        End Property
        Private animationElements As Dictionary(Of Integer, RowsAnimationElement) = New Dictionary(Of Integer, RowsAnimationElement)()
        Private firstList As BindingList(Of CopyPasteOutlookData) = New BindingList(Of CopyPasteOutlookData)()
        Private secondList As BindingList(Of CopyPasteOutlookData) = New BindingList(Of CopyPasteOutlookData)()
        Private GridDictionary As Dictionary(Of FocusedGrid, GridControl) = New Dictionary(Of FocusedGrid, GridControl)()
        Public Sub New()
            Counter = 0
            InitializeComponent()
            OptionsDataContext = Me
            DemoContentGrid.DataContext = Me
            Dim list = CreateOutlookDataList(10)
            Dim objectForCopying As Object() = list.ToArray()
            For i = 0 To objectForCopying.Length - 1
                firstList.Add(CopyPasteOutlookData.ConvertOutlookDataToCopyPasteOutlookData(CType(objectForCopying(i), OutlookData), Me))
            Next
            firstGrid.ItemsSource = firstList
            secondGrid.ItemsSource = secondList
            allowCopyingtoClipboardCheckEdit.IsChecked = True
            copyHeaderCheckEdit.IsChecked = True

            AddHandler firstGrid.PreviewMouseDown, New MouseButtonEventHandler(AddressOf firstGrid_PreviewMouseDown)
            AddHandler secondGrid.PreviewMouseDown, New MouseButtonEventHandler(AddressOf secondGrid_PreviewMouseDown)
            GridDictionary.Add(FocusedGrid.First, firstGrid)
            GridDictionary.Add(FocusedGrid.Second, secondGrid)
        End Sub
        Private Sub firstGrid_PreviewMouseDown(sender As Object, e As MouseButtonEventArgs)
            FocusedGrid = FocusedGrid.First
        End Sub
        Private Sub secondGrid_PreviewMouseDown(sender As Object, e As MouseButtonEventArgs)
            FocusedGrid = FocusedGrid.Second
        End Sub
        Friend Delegate Sub Action(view As TableView, list As BindingList(Of CopyPasteOutlookData))
        Private Function CompareForDeleteList(x As Integer, y As Integer) As Integer
            If x > y Then
                Return -1
            ElseIf x < y Then
                Return 1
            End If
            Return 0
        End Function
        Protected Overrides Sub HidePopupContent()
            If secondGrid IsNot Nothing Then secondGrid.View.HideColumnChooser()
            MyBase.HidePopupContent()
        End Sub
        Private Sub CopyingRows(view As TableView, list As BindingList(Of CopyPasteOutlookData))
            If view IsNot Nothing Then
                If view.Grid.SelectedItems.Count <> 0 Then
                    view.Grid.CopySelectedItemsToClipboard()
                ElseIf view.FocusedRowHandle <> DataControlBase.InvalidRowHandle Then
                    view.Grid.CopyRowsToClipboard(New Integer() {view.FocusedRowHandle})
                End If

                Dim clipboardDataObject As IDataObject = GetClipboardDataObject()
                Dim str = SafeClipboardWpf.FromDataObject(Of String)(clipboardDataObject, DataFormats.Text, forceSerialization:=True)
                Dim xmlStr As String = ToXmlString(view.Grid.SelectedItems.OfType(Of CopyPasteOutlookData)().ToArray())

                Dim portableDataObject = New DevExpress.Portable.Input.PortableDataObject()
                Dim dataObject = portableDataObject.ToPlatform()

                SafeClipboardWpf.ToDataObject(xmlStr, DataFormatXml, dataObject)
                SafeClipboardWpf.ToDataObject(str, DataFormats.Text, dataObject)
                SafeClipboardWpf.ToDataObject(str, DataFormats.StringFormat, dataObject)
                SafeClipboardWpf.Instance.SetDataObject(portableDataObject)
            Else
                textEdit.Copy()
            End If
        End Sub
        Private Sub RemoveRow(view As TableView, rowHandle As Integer)
            RemoveAnimationElement(view.Grid.GetListIndexByRowHandle(rowHandle))
            view.DeleteRow(rowHandle)
        End Sub
        Private Sub DeleteRows(view As TableView, list As BindingList(Of CopyPasteOutlookData))
            If view IsNot Nothing Then
                If view.Grid.SelectedItems.Count <> 0 Then
                    view.Grid.BeginDataUpdate()
                    Dim selectedList As List(Of Integer) = New List(Of Integer)(view.Grid.GetSelectedRowHandles())
                    selectedList.Sort(New Comparison(Of Integer)(AddressOf CompareForDeleteList))
                    For Each row In selectedList
                        RemoveRow(view, row)
                    Next
                    view.Grid.EndDataUpdate()
                ElseIf view.FocusedRowHandle <> DataControlBase.InvalidRowHandle Then
                    RemoveRow(view, view.FocusedRowHandle)
                End If
            Else
                textEdit.Delete()
            End If
        End Sub
        Private Sub CutRows(view As TableView, list As BindingList(Of CopyPasteOutlookData))
            CopyingRows(view, Nothing)
            DeleteRows(view, Nothing)
        End Sub
        Private ReadOnly maxAnimationRowsField As Integer = 30
        Friend ReadOnly Property MaxAnimationRows As Integer
            Get
                Return maxAnimationRowsField
            End Get
        End Property
        Friend Sub PasteRowsWithoutAnimation(ByRef positionNewRow As Integer, view As GridViewBase, list As BindingList(Of CopyPasteOutlookData), objectsForCopy As Object(), start As Integer, [end] As Integer)
            view.Grid.BeginDataUpdate()
            PasteRowsWithAnimation(positionNewRow, view, list, objectsForCopy, start, [end])
            view.Grid.EndDataUpdate()
        End Sub
        Private Sub PasteRowsWithAnimation(ByRef positionNewRow As Integer, view As GridViewBase, list As BindingList(Of CopyPasteOutlookData), objectsForCopy As Object(), start As Integer, [end] As Integer)
            Dim insertToEndOfRows = view.FocusedRowHandle = DataControlBase.InvalidRowHandle
            For i = start To [end] - 1
                Dim obj = CType(objectsForCopy(i), CopyPasteOutlookData)
                obj.UniqueID = Threading.Interlocked.Increment(Counter)
                If i = maxAnimationRowsField - 1 Then
                    pasteWithoutAnimation = New PasteHelper() With {
                        .List = list,
                        .ObjectsForCopy = objectsForCopy,
                        .Owner = Me,
                        .PositionNewRow = positionNewRow,
                        .View = view
                    }
                End If
                If PastUnderFocusedRow AndAlso list.Count <> 0 AndAlso Not insertToEndOfRows Then
                    list.Insert(positionNewRow, obj)
                    positionsNewRowsList.Add(positionNewRow)
                    positionNewRow += 1
                Else
                    list.Add(obj)
                    positionsNewRowsList.Add(list.Count - 1)
                End If
            Next
        End Sub
        Private positionsNewRowsList As List(Of Integer) = New List(Of Integer)()
        Private isPasting As Boolean = False
        Private pasteWithoutAnimation As PasteHelper = Nothing
        Private animationTarget As FocusedGrid = FocusedGrid.None
        Private Sub UpdateAnimationTarget()
            If Not animation Then animationTarget = FocusedGrid
        End Sub
        Private Sub PasteRows(view As GridViewBase, list As BindingList(Of CopyPasteOutlookData))
            If view IsNot Nothing Then
                positionsNewRowsList.Clear()
                pasteWithoutAnimation = Nothing
                animation = True
                StartPasteForCanCommands()
                Dim clipboardDataObject As IDataObject = GetClipboardDataObject()
                Dim xmlStr = SafeClipboardWpf.FromDataObject(Of String)(clipboardDataObject, DataFormatXml, forceSerialization:=True)
                Dim objectsForCopy = FromXmlString(xmlStr)
                Dim positionNewRow = If(view.FocusedRowHandle = DataControlBase.InvalidRowHandle, 0, view.Grid.GetListIndexByRowHandle(view.FocusedRowHandle) + 1)
                If maxAnimationRowsField > objectsForCopy.Length Then
                    PasteRowsWithAnimation(positionNewRow, view, list, objectsForCopy, 0, objectsForCopy.Length)
                Else
                    PasteRowsWithAnimation(positionNewRow, view, list, objectsForCopy, 0, maxAnimationRowsField)
                End If
                Dispatcher.BeginInvoke(New System.Action(AddressOf AnimationRowsOfPasted), DispatcherPriority.Background)
            Else
                textEdit.Paste()
            End If
        End Sub
        Private Sub StartPasteForCanCommands()
            Cursor = Cursors.Wait
            isPasting = True
            Call CommandManager.InvalidateRequerySuggested()
        End Sub
        Friend Sub EndPasteForCanCommands()
            Cursor = Cursors.Arrow
            isPasting = False
            Call CommandManager.InvalidateRequerySuggested()
        End Sub
        Private Sub AnimationRowsOfPasted()
            For i = 0 To positionsNewRowsList.Count - 1
                If i = positionsNewRowsList.Count - 1 Then
                    StartAnimation(positionsNewRowsList(i), pasteWithoutAnimation)
                    If pasteWithoutAnimation Is Nothing Then EndPasteForCanCommands()
                Else
                    StartAnimation(positionsNewRowsList(i), Nothing)
                End If
            Next
            animation = False
            UpdateAnimationTarget()
        End Sub
        Private Sub StartAnimation(positionNewRow As Integer, pasteWithoutAnimation As PasteHelper)
            Dim addingStoryboard = GetStoryboard("newRowStoryboard")
            Dim colorStoryboard = GetStoryboard("newRowColorStoryboard")
            If pasteWithoutAnimation IsNot Nothing Then
                pasteWithoutAnimation.ColorStoryboard = colorStoryboard
                AddHandler colorStoryboard.Completed, New EventHandler(AddressOf pasteWithoutAnimation.ColorStoryboardCompleted)
            End If
            If positionsNewRowsList(positionsNewRowsList.Count - 1) = positionNewRow Then
                Dim pasteHelper As PasteCompetedHelper = New PasteCompetedHelper() With {
                    .Owner = Me,
                    .ColorStoryboard = colorStoryboard
                }
                AddHandler colorStoryboard.Completed, New EventHandler(AddressOf pasteHelper.ColorStoryboardCompleted)
            End If
            StartStoryboard(addingStoryboard, positionNewRow, RowsAnimationElement.NewRowsProgressProperty)
            StartStoryboard(colorStoryboard, positionNewRow, RowsAnimationElement.NewRowsColorProperty)
        End Sub
        Friend Sub RaisePasteCompetedEvent(e As RoutedEventArgs)
            [RaiseEvent](e)
        End Sub
        Private Sub StartStoryboard(storyboard As Storyboard, indexElement As Integer, [property] As DependencyProperty)
            Call Storyboard.SetTargetProperty(storyboard, New PropertyPath([property].Name))
            storyboard.Begin(GetAnimationElement(indexElement), HandoffBehavior.SnapshotAndReplace)
        End Sub
        Private Function GetStoryboard(resourceKey As String) As Storyboard
            Return CType(FindResource(resourceKey), Storyboard).Clone()
        End Function
        Private Sub CommandExecute(actionForCommand As Action)
            If IsFocusedTextEdit() Then
                actionForCommand(Nothing, Nothing)
            Else
                Select Case FocusedGrid
                    Case FocusedGrid.First
                        actionForCommand(CType(firstGrid.View, TableView), firstList)
                    Case FocusedGrid.Second
                        actionForCommand(CType(secondGrid.View, TableView), secondList)
                End Select
            End If
        End Sub
        Private Function IsFocusedTextEdit() As Boolean
            Return textEdit IsNot Nothing AndAlso textEdit.IsKeyboardFocusWithin
        End Function
        Private Function IsSelectRows(view As TableView) As Boolean
            Return view.Grid.SelectedItems.Count <> 0 OrElse view.FocusedRowHandle <> DataControlBase.InvalidRowHandle
        End Function
        Private Function CanExecuteOutputCommands() As Boolean
            If IsFocusedTextEdit() Then Return textEdit.SelectionLength <> 0
            Return FocusedGrid <> FocusedGrid.None AndAlso IsSelectRows(CType(GridDictionary(FocusedGrid).View, TableView))
        End Function
        Private Function CanExecuteInputCommands() As Boolean
            If isPasting Then Return False
            Dim dataObject As IDataObject = GetClipboardDataObject()
            Dim textStr = SafeClipboardWpf.FromDataObject(Of String)(dataObject, DataFormats.Text, forceSerialization:=True)
            If IsFocusedTextEdit() Then
                Return Not String.IsNullOrEmpty(textStr)
            End If
            If FocusedGrid <> FocusedGrid.None Then
                Dim xmlStr = SafeClipboardWpf.FromDataObject(Of String)(dataObject, DataFormatXml, forceSerialization:=True)
                Return Not String.IsNullOrEmpty(xmlStr) AndAlso Not String.IsNullOrEmpty(textStr)
            End If
            Return False
        End Function
        Private Function CanCopyCommands() As Boolean
            If IsFocusedTextEdit() Then Return textEdit.SelectionLength <> 0
            If FocusedGrid <> FocusedGrid.None Then Return GridDictionary(FocusedGrid).ClipboardCopyMode <> ClipboardCopyMode.None
            Return False
        End Function

        Private Function GetClipboardDataObject() As IDataObject
            Return SafeClipboardWpf.Instance.GetDataObject().ToPlatform()
        End Function

        Private Sub CopyCommandBinding_Executed(sender As Object, e As ExecutedRoutedEventArgs)
            CommandExecute(New Action(AddressOf CopyingRows))
        End Sub
        Private Sub CutCommandBinding_Executed(sender As Object, e As ExecutedRoutedEventArgs)
            CommandExecute(New Action(AddressOf CutRows))
        End Sub
        Private Sub PasteCommandBinding_Executed(sender As Object, e As ExecutedRoutedEventArgs)
            CommandExecute(New Action(AddressOf PasteRows))
        End Sub
        Private Sub DeleteCommandBinding_Executed(sender As Object, e As ExecutedRoutedEventArgs)
            CommandExecute(New Action(AddressOf DeleteRows))
        End Sub
        Private Sub CopyCommandBinding_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = CanExecuteOutputCommands()
            If e.CanExecute Then e.CanExecute = CanCopyCommands()
            e.Handled = True
        End Sub
        Private Sub CutCommandBinding_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = CanExecuteOutputCommands()
            If e.CanExecute Then e.CanExecute = CanCopyCommands()
            e.Handled = True
        End Sub
        Private Sub PasteCommandBinding_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = CanExecuteInputCommands()
            e.Handled = True
        End Sub
        Private Sub DeleteCommandBinding_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = CanExecuteOutputCommands()
            e.Handled = True
        End Sub

        Private Sub Grid_CustomUnboundColumnData(sender As Object, e As GridColumnDataEventArgs)
            If e.Column IsNot Nothing AndAlso Equals(e.Column.FieldName, "AnimationElement") Then
                Dim index = GetIndexForAnimationElements(e.ListSourceRowIndex, e.Source.Equals(secondGrid))
                e.Value = GetAnimationElementCore(index)
            End If
        End Sub
        Private Function GetIndexForAnimationElements(index As Integer) As Integer
            Return GetIndexForAnimationElements(index, animationTarget = FocusedGrid.Second)
        End Function
        Private Function GetIndexForAnimationElements(index As Integer, isSecondGrid As Boolean) As Integer
            Return If(isSecondGrid, secondList(index).UniqueID, firstList(index).UniqueID)
        End Function
        Private animation As Boolean = False
        Private Function GetAnimationElement(index As Integer) As RowsAnimationElement
            Return GetAnimationElementCore(GetIndexForAnimationElements(index))
        End Function
        Private Function GetAnimationElementCore(index As Integer) As RowsAnimationElement
            Dim result As RowsAnimationElement = Nothing
            If animationElements.TryGetValue(index, result) Then Return result

            result = New RowsAnimationElement()
            animationElements.Add(index, result)
            If animation Then result.NewRowsProgress = 0
            Return result
        End Function
        Private Sub RemoveAnimationElement(index As Integer)
            index = GetIndexForAnimationElements(index)
            animationElements.Remove(index)
        End Sub
        Private Sub allowCopyingtoClipboardCheckEdit_Checked(sender As Object, e As RoutedEventArgs)
            SetPropertyToGrids(ClipboardCopyMode.Default)
        End Sub
        Private Sub allowCopyingtoClipboardCheckEdit_Unchecked(sender As Object, e As RoutedEventArgs)
            SetPropertyToGrids(ClipboardCopyMode.None)
        End Sub
        Private Sub copyHeaderCheckEdit_Checked(sender As Object, e As RoutedEventArgs)
            SetPropertyToGrids(ClipboardCopyMode.IncludeHeader)
        End Sub
        Private Sub copyHeaderCheckEdit_Unchecked(sender As Object, e As RoutedEventArgs)
            SetPropertyToGrids(ClipboardCopyMode.ExcludeHeader)
        End Sub
        Private Sub SetPropertyToGrids(copyMode As ClipboardCopyMode)
            firstGrid.ClipboardCopyMode = copyMode
            secondGrid.ClipboardCopyMode = copyMode
        End Sub

#Region "Xml serialization"
        Const DataFormatXml As String = "Xml"
        Private Function ToXmlString(array As CopyPasteOutlookData()) As String
            Using stringWriter = New StringWriter()
                SafeXml.Serialize(Of CopyPasteOutlookData())(stringWriter, array)
                Return stringWriter.ToString()
            End Using
        End Function
        Private Function FromXmlString(str As String) As CopyPasteOutlookData()
            Using stringReader = New StringReader(str)
                Return SafeXml.Deserialize(Of CopyPasteOutlookData())(str)
            End Using
        End Function
#End Region
    End Class
End Namespace
