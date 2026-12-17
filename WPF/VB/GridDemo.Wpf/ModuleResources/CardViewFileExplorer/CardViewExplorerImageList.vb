Imports System
Imports System.Runtime.InteropServices

Namespace GridDemo.ModuleResources

    <StructLayout(LayoutKind.Sequential)>
    Public Structure RECT
        Public left, top, right, bottom As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure POINT
        Private x As Integer
        Private y As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure IMAGELISTDRAWPARAMS

        Public cbSize As Integer
        Public himl As IntPtr
        Public i As Integer
        Public hdcDst As IntPtr
        Public x As Integer
        Public y As Integer
        Public cx As Integer
        Public cy As Integer
        Public xBitmap As Integer
        Public yBitmap As Integer
        Public rgbBk As Integer
        Public rgbFg As Integer
        Public fStyle As Integer
        Public dwRop As Integer
        Public fState As Integer
        Public Frame As Integer
        Public crEffect As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure IMAGEINFO
        Public hbmImage As IntPtr
        Public hbmMask As IntPtr
        Public Unused1 As Integer
        Public Unused2 As Integer
        Public rcImage As RECT
    End Structure

    'need to disable warning because fix is change ComImportAttribute to GeneratedComInterfaceAttribute for NetCore projects
    'but for GeneratedComInterfaceAttribute we have to set AllowUnsafeBlocks = true
    'so that just let ComImportAttribute stay and suppress warning
    <ComImport>
    <GuidAttribute("46EB5926-582E-4017-9FDF-E8998DAA0950")>
    <InterfaceTypeAttribute(ComInterfaceType.InterfaceIsIUnknown)>
    Public Interface IImageList
        <PreserveSig>
        Function Add(hbmImage As IntPtr, hbmMask As IntPtr, ByRef pi As Integer) As Integer

        <PreserveSig>
        Function ReplaceIcon(i As Integer, hicon As IntPtr, ByRef pi As Integer) As Integer

        <PreserveSig>
        Function SetOverlayImage(iImage As Integer, iOverlay As Integer) As Integer

        <PreserveSig>
        Function Replace(i As Integer, hbmImage As IntPtr, hbmMask As IntPtr) As Integer

        <PreserveSig>
        Function AddMasked(hbmImage As IntPtr, crMask As Integer, ByRef pi As Integer) As Integer

        <PreserveSig>
        Function Draw(ByRef pimldp As IMAGELISTDRAWPARAMS) As Integer

        <PreserveSig>
        Function Remove(i As Integer) As Integer

        <PreserveSig>
        Function GetIcon(i As Integer, flags As Integer, ByRef picon As IntPtr) As Integer

        <PreserveSig>
        Function GetImageInfo(i As Integer, ByRef pImageInfo As IMAGEINFO) As Integer

        <PreserveSig>
        Function Copy(iDst As Integer, punkSrc As IImageList, iSrc As Integer, uFlags As Integer) As Integer

        <PreserveSig>
        Function Merge(i1 As Integer, punk2 As IImageList, i2 As Integer, dx As Integer, dy As Integer, ByRef riid As Guid, ByRef ppv As IntPtr) As Integer

        <PreserveSig>
        Function Clone(ByRef riid As Guid, ByRef ppv As IntPtr) As Integer

        <PreserveSig>
        Function GetImageRect(i As Integer, ByRef prc As RECT) As Integer

        <PreserveSig>
        Function GetIconSize(ByRef cx As Integer, ByRef cy As Integer) As Integer

        <PreserveSig>
        Function SetIconSize(cx As Integer, cy As Integer) As Integer

        <PreserveSig>
        Function GetImageCount(ByRef pi As Integer) As Integer

        <PreserveSig>
        Function SetImageCount(uNewCount As Integer) As Integer

        <PreserveSig>
        Function SetBkColor(clrBk As Integer, ByRef pclr As Integer) As Integer

        <PreserveSig>
        Function GetBkColor(ByRef pclr As Integer) As Integer

        <PreserveSig>
        Function BeginDrag(iTrack As Integer, dxHotspot As Integer, dyHotspot As Integer) As Integer

        <PreserveSig>
        Function EndDrag() As Integer

        <PreserveSig>
        Function DragEnter(hwndLock As IntPtr, x As Integer, y As Integer) As Integer

        <PreserveSig>
        Function DragLeave(hwndLock As IntPtr) As Integer

        <PreserveSig>
        Function DragMove(x As Integer, y As Integer) As Integer

        <PreserveSig>
        Function SetDragCursorImage(ByRef punk As IImageList, iDrag As Integer, dxHotspot As Integer, dyHotspot As Integer) As Integer

        <PreserveSig>
        Function DragShowNolock(fShow As Integer) As Integer

        <PreserveSig>
        Function GetDragImage(ByRef ppt As POINT, ByRef pptHotspot As POINT, ByRef riid As Guid, ByRef ppv As IntPtr) As Integer

        <PreserveSig>
        Function GetItemFlags(i As Integer, ByRef dwFlags As Integer) As Integer

        <PreserveSig>
        Function GetOverlayImage(iOverlay As Integer, ByRef piIndex As Integer) As Integer
    End Interface


End Namespace
