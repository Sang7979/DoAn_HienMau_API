using DocumentFormat.OpenXml.Packaging;
using OpenXmlPowerTools;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Xml.Linq;

// Chỉ cần khi bạn dùng System.Drawing để xuất PNG
using System.Drawing;
using System.Drawing.Imaging;

namespace DoAn_HienMau_API.Services
{
    public static class DocxToHtml
    {
        private static readonly XNamespace xhtml = "http://www.w3.org/1999/xhtml";

        public static string Convert(byte[] docxBytes)
        {
            if (docxBytes == null || docxBytes.Length == 0)
                return "<p><i>Nội dung rỗng.</i></p>";

            try
            {
                // MemoryStream writable + editable=true để PowerTools không dính FileAccess
                using var ms = new MemoryStream();
                ms.Write(docxBytes, 0, docxBytes.Length);
                ms.Position = 0;

                using var wDoc = WordprocessingDocument.Open(ms, true);

                var settings = new WmlToHtmlConverterSettings
                {
                    PageTitle = "Tin tức",
                    FabricateCssClasses = true,
                    RestrictToSupportedLanguages = false,
                    RestrictToSupportedNumberingFormats = false,

                    // ✅ Embed ảnh trong docx thành data:image/png;base64,...
                    ImageHandler = imageInfo =>
                    {
                        try
                        {
                            if (imageInfo?.Bitmap == null)
                                return new XElement(xhtml + "span"); // bỏ qua ảnh lỗi

                            using var imgMs = new MemoryStream();
                            imageInfo.Bitmap.Save(imgMs, ImageFormat.Png);

                            var base64 = System.Convert.ToBase64String(imgMs.ToArray());

                            var img = new XElement(xhtml + "img",
                                new XAttribute("src", $"data:image/png;base64,{base64}")
                            );

                            if (!string.IsNullOrWhiteSpace((string?)imageInfo.ImgStyleAttribute))
                                img.Add(new XAttribute("style", imageInfo.ImgStyleAttribute));

                            if (!string.IsNullOrWhiteSpace(imageInfo.AltText))
                                img.Add(new XAttribute("alt", imageInfo.AltText));

                            return img;
                        }
                        catch
                        {
                            return new XElement(xhtml + "span"); // đừng để 1 ảnh làm chết cả bài
                        }
                    }
                };

                XElement fullHtml = WmlToHtmlConverter.ConvertToHtml(wDoc, settings);

                // ✅ CHỐT HẠ: chỉ lấy BODY fragment để Flutter render, né bug regex của flutter_html
                var body = fullHtml.Descendants(xhtml + "body").FirstOrDefault();
                var fragment = body != null
                    ? string.Concat(body.Nodes().Select(n => n.ToString(SaveOptions.DisableFormatting)))
                    : fullHtml.ToString(SaveOptions.DisableFormatting);

                return SanitizeForFlutter(fragment);
            }
            catch (Exception ex)
            {
                var msg = WebUtility.HtmlEncode(ex.ToString());
                return $"<p><b>Lỗi đọc Word:</b></p><pre>{msg}</pre>";
            }
        }

        // ✅ Dọn rác để flutter_html không bị “ngộ độc”
        private static string SanitizeForFlutter(string html)
        {
            if (string.IsNullOrWhiteSpace(html)) return "<p><i>Nội dung rỗng.</i></p>";

            // bỏ xml header nếu có
            html = System.Text.RegularExpressions.Regex.Replace(
                html,
                @"<\?xml[\s\S]*?\?>",
                "",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );

            // bỏ head/style nếu lỡ dính
            html = System.Text.RegularExpressions.Regex.Replace(
                html,
                @"<head[\s\S]*?</head>",
                "",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );

            // đôi khi PowerTools tạo span/pre weird – để nguyên vẫn ok
            return html.Trim();
        }
    }
}
