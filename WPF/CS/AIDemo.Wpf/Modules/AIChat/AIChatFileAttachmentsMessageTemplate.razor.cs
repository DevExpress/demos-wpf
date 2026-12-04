using System;
using System.Collections.Generic;
using DevExpress.AIIntegration.Blazor.Chat;
using Microsoft.AspNetCore.Components;

namespace AIDemo {
    public partial class AIChatFileAttachmentsMessageTemplate : ComponentBase {
        [Parameter] public BlazorChatMessage Context { get; set; }
        [Parameter] public List<string> ImageExtensions { get; set; }
        [Parameter] public string FileIconBase64 { get; set; }

        string GetImageSrc(AIChatUploadFileInfo file) {
            var base64 = Convert.ToBase64String(file.Data.ToArray());
#pragma warning disable DX0025 
            return string.Format("data:{0};base64,{1}", file.Type, base64);
#pragma warning restore DX0025
        }

        string GetFileIconStyle() {
            return string.Format("-webkit-mask-image: url('{0}'); mask-image: url('{0}');", FileIconBase64);
        }
    }
}
